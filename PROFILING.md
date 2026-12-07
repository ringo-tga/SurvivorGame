# Profiling Notes

Unity 6 서바이벌 게임의 성능 문제를 측정, 분석, 개선한 기록입니다.

## 환경

- Unity 6000.6.12f1, 에디터 재생, URP 2D
- PC: i5-13600KF / 4070Ti Super, 모니터 주사율 상한 163Hz
- 공통 조건: 적 200마리 고정, 플레이어 무적, 공격 on
- 측정 도구: DebugStats (Enemies, FPS 표시), Unity Profiler

## 이슈 목록

<details>
<summary><b>이슈 1: 적이 겹쳐 이동할 때 프레임 급락</b></summary>

## 이슈 1

### 증상

- 적 200마리가 한 점에 겹친 채 추적하며 이동하면 163fps에서 약 30~38fps로 하락
- 정지 상태에서는 163fps 유지

### 원인 분석

Profiler 단독으로는 원인이 드러나지 않아, 구성 요소를 하나씩 끄는 실험으로 범위를 좁혔습니다.

| 실험 | 결과 |
|---|---|
| 적 이동(EnemyChase) 해제 | 163fps 유지. 적이 움직일 때만 발생 |
| 공격(PlayerAttack) 해제 | 변화 없음 |
| Player Rigidbody2D를 Kinematic으로 변경 | 변화 없음 |
| Enemy Box Collider 2D 해제 | 163fps 유지. 콜라이더 접촉 계산이 원인 |

- 적은 전부 Trigger 콜라이더이고, 한 점에 겹치면 겹치는 쌍이 약 2만 개
- 이동하면 접촉 계산이 매 프레임 반복되는 것으로 추정
- 게임상 적끼리의 접촉은 불필요

### 해결

- 레이어를 Player / Enemy / Bullet / Gem으로 분리
- Layer Collision Matrix에서 Player x Enemy, Enemy x Bullet, Player x Gem만 유지하고 나머지 해제

### 결과

| 항목 | Before | After |
|---|---|---|
| 이동 중 FPS | 약 30~38 | 163 (주사율 상한) |
| 정지 중 FPS | 163 | 163 |

![before](docs/before_38fps.png)

![after](docs/after_163fps.png)

### 배운 점

- Tag는 코드에서 상대를 구분하는 용도이고 물리 계산을 줄이지 못함
- Layer는 충돌 매트릭스를 통해 엔진이 접촉 계산 자체를 건너뜀
- 컴포넌트 체크 해제는 Update 계열만 멈추고 물리 콜백은 계속 호출됨

### 한계와 다음 계획

- 163fps는 주사율 상한이라 CPU ms 기준 비교를 추가할 예정
- 에디터 기준 측정이며 Android 실기기 측정 예정
- 예정 최적화: FindNearestEnemy 개선, 오브젝트 풀링

</details>

<details>
<summary><b>이슈 2: 1000마리 겹침 이동 시 프레임 급락</b></summary>

## 이슈 2

### 증상

- 레이어 매트릭스 적용 후에도 적 1000마리가 한 점에 뭉쳐 이동하면 프레임이 한 자리수까지 하락

### 분석

- Profiler(에디터, 반전된 계층 구조) 기준 Physics2D.FindNewContacts 45.27ms (프레임 CPU 60.16ms의 75.2%)
- Player 콜라이더 해제, 피격 콜백 제거, 공격 해제, 콜라이더 모양 변경은 효과 없음
- Enemy 콜라이더를 끄면 해결되어 적 콜라이더가 비용의 원인임을 확인

### 해결

- 적의 Collider2D, Rigidbody2D 제거
- EnemyManager가 적 리스트를 관리하고 sqrMagnitude 거리 비교로 피격, 총알 명중, 최근접 탐색 처리

### 결과

| 항목 | Before | After |
|---|---|---|
| 물리 접촉 탐색 | Physics2D.FindNewContacts 45.27ms | 상위 항목에서 사라짐 |
| 거리 판정 | - | EnemyManager.Update 약 0.07~0.15ms |
| 적 이동 | - | EnemyChase.Update 약 0.5ms (약 900회) |
| 프레임 CPU | 60.16ms | 6.78 ~ 12.13ms (에디터 대기 포함) |

![before](docs/profiler_before.png)

![after](docs/profiler_after.png)

- 측정은 에디터 기준이며, 적 마릿수와 공격 on/off 조건 차이는 위에 명시한 대로임

</details>

<details>
<summary><b>이슈 3: 총알 오브젝트 풀링 (학습/예방 목적)</b></summary>

## 이슈 3

### 측정

- 조건: 적 1000마리, fireInterval 0.05, 에디터
- 풀링 전: 발사 프레임에 Instantiate 약 72B (0.03~0.08ms), 그래프에서 GC 스파이크는 관측되지 않음

### 적용

- UnityEngine.Pool.ObjectPool 기반 BulletPool
- Bullet은 Destroy 대신 풀로 반환, 재사용 시 Init에서 상태(age, 방향) 초기화
- 수명 타이머는 Destroy(gameObject, lifeTime) 대신 Update에서 직접 계산

### 결과

- Hierarchy의 Bullet(Clone) 수가 일정 수에서 멈추고, Instantiate는 초반에만 발생
- GC 스파이크 변화는 없음 (풀링 전에도 없었음). PC 에디터 기준 효과는 미미

![pool before](docs/pool_bullet_before.png)

![pool after](docs/pool_bullet_after.png)

### 이슈와 해결

- 재생 종료 시 actionOnDestroy에서 MissingReferenceException 발생
- 이미 파괴된 오브젝트에 접근하는 정리 순서 문제였고, null 체크로 해결

### 판단

- 현재 조건에서는 측정상 이득이 작아, 풀링 패턴 습득과 모바일 장시간 플레이 시 GC 안정성 확보가 목적
- 적/젬 풀링은 Android 실기기 측정에서 GC 문제가 확인되면 적용 예정

### 배운 점

- 풀링은 재사용 시 상태 초기화가 핵심이고, 효과는 측정으로 확인해야 함
- 생성자에 함수를 넘기는 방식은 람다식(델리게이트)을 사용

</details>

<details>
<summary><b>이슈 4: 모바일 실기기 측정 (SM-S908N)</b></summary>

## 이슈 4

### 조건

- Development Build, IL2CPP, ARM64, targetFrameRate 60
- 공격 on, 플레이어 무적, 터치 이동
- Profiler 연결: Wi-Fi/유선 혼합 환경이라 adb forward tcp:55000 사용

### 결과

| 마릿수 | 상태 | FPS | EnemyChase.Update |
|---|---|---|---|
| 1000 | 뭉침/이동 | 60 고정 | 0.56ms |
| 5000 | 이동 | 대체로 60, 간헐 스파이크 | 약 4ms |

![mobile 1000](docs/mobile_1000.png)

![mobile 5000](docs/mobile_5000.png)

### 분석

- 병목 1순위는 EnemyChase.Update (마릿수에 비례)
- 간헐 스파이크 프레임은 Semaphore.WaitForSignal 대기가 약 60%이고 게임 코드는 평소와 동일
- 스파이크는 코드가 아닌 대기에서 발생한 것으로 판단 (기기/렌더 스레드 변동 추정)

### 한계

- 마릿수 5000 초과, 장시간 발열 측정은 미실시
- 기본 모바일 30fps 제한을 targetFrameRate로 해제 후 60fps로 측정

</details>

<details>
<summary><b>이슈 5: 에디터 FPS 요동 원인 분리</b></summary>

### 증상

- 코드 최적화 후에도 에디터에서 FPS가 수백 단위로 요동하고 체감 끊김이 있었음

### 분석

- Profiler: WaitForLastPresentation(GPU 대기)이 80% 이상, 게임 코드 비용은 상위에 없음
- 모든 오브젝트를 비활성화한 빈 씬에서도 동일하게 요동
- Game 뷰 VSync ON에서 140~160fps로 안정
- targetFrameRate 값을 바꾸면 그 값 근처에서 움직임
- 모바일용으로 60을 설정한 뒤 스크립트를 꺼도 값이 유지되는 것으로 관찰됨 (전역 상태로 추정)

### 해결

- 에디터 측정은 Game 뷰 VSync ON 기준으로 고정
- FrameRateSetup은 #if UNITY_ANDROID && !UNITY_EDITOR로 감싸 안드로이드 실기기에서만 적용

### 배운 점

- Application.targetFrameRate, vSyncCount는 컴포넌트가 아닌 전역 설정이라 스크립트 on/off로 되돌려지지 않음
- 숫자가 요동하면 빈 씬 실험으로 환경 변수와 코드 변수를 분리할 것

</details>

<details>
<summary><b>이슈 6: 적 겹침 방지 (분리 로직)</b></summary>

### 문제

- 콜라이더를 제거한 뒤 적이 한 점에 완전히 겹쳐 한 마리처럼 보임, 플레이어 중심까지 파고듦

### 해결

- 적 개체마다 stopDistance를 랜덤(1.0~2.5)으로 두어 플레이어 둘레에 두께 있는 링 형태로 정지
- EnemyManager에서 공간 해시 그리드(셀 크기 1)로 인접 셀의 적만 검사해 겹치면 서로 밀어냄 (O(N²) 회피)
- 피격은 닿은 적 수에 비례해 피해 (쿨타임당 1회 합산)

### 결과

- 성능 영향 거의 없음 (Profiler 확인), 겹치지 않으면서 밀집하는 느낌 구현

### 배운 점

- 물리 쌍 계산을 제거하면 겹침 처리를 직접 설계해야 하며, 공간 분할로 비용을 통제할 수 있음

</details>
