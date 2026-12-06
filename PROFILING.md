\# Profiling Notes



Unity 6 서바이벌 게임의 성능 문제를 측정, 분석, 개선한 기록입니다.



\## 환경



\- Unity 6000.6.12f1, 에디터 재생, URP 2D, 해상도 Free Aspect

\- PC: i5-13600KF / 4070Ti Super, 모니터 주사율 상한 163Hz

\- 공통 조건: 적 200마리 고정 (스포너 상한), 플레이어 무적 (Max Hp 9999999), 공격 on

\- 측정 도구: DebugStats (화면에 Enemies, FPS 표시), Unity Profiler



\## 이슈 1: 적이 겹쳐 이동할 때 프레임 급락



\### 증상



\- 적 200마리가 플레이어 위치에 한 점으로 겹친 채 추적하며 이동하면 163fps에서 약 30\~38fps로 하락

\- 정지 상태에서는 163fps 유지



\### 원인 분석



Profiler 단독으로는 원인이 드러나지 않아(스파이크 프레임이 에디터 오버헤드로 채워짐), 구성 요소를 하나씩 끄는 실험으로 범위를 좁혔습니다.



| 실험 | 결과 |

|---|---|

| 적 이동 (EnemyChase) 해제 | 163fps 유지. 적이 움직일 때만 발생 |

| 공격 (PlayerAttack) 해제 | 변화 없음 |

| Player Rigidbody2D를 Kinematic으로 변경 | 변화 없음 |

| Enemy Box Collider 2D 해제 | 163fps 유지. 콜라이더 접촉 계산이 원인 |



\- 적은 전부 Trigger 콜라이더이고, 한 점에 겹치면 겹치는 쌍이 약 2만 개 (200 x 199 / 2)

\- 정지 시에는 변화가 없어 비용이 작고, 이동하면 접촉 계산이 매 프레임 반복되는 것으로 추정

\- 게임상 적끼리의 접촉은 필요하지 않음



\### 해결



\- 레이어를 Player / Enemy / Bullet / Gem으로 분리

\- Physics 2D Layer Collision Matrix에서 필요한 조합만 유지

&#x20; - Player x Enemy (피격), Enemy x Bullet (명중), Player x Gem (줍기)

&#x20; - Enemy x Enemy 등 나머지는 해제



\### 결과



| 항목 | Before | After |

|---|---|---|

| 이동 중 FPS | 약 30\~38 | 163 (주사율 상한) |

| 정지 중 FPS | 163 | 163 |



!\[before](docs/before\_38fps.png)



!\[after](docs/after\_163fps.png)



\### 배운 점



\- Tag는 코드에서 상대를 구분하는 용도이고, 물리 계산을 줄이지 못함

\- Layer는 충돌 매트릭스를 통해 엔진이 접촉 계산 자체를 건너뜀

\- 컴포넌트 체크 해제는 Update 계열만 멈추고, 물리 콜백(OnTriggerStay2D 등)은 계속 호출됨



\## 한계와 다음 계획



\- 163fps는 주사율 상한이라 실제 여유는 이보다 큼. CPU ms 기준 비교를 추가할 예정

\- 에디터 기준 측정이며 Android 실기기(Development Build + Profiler) 측정 예정

\- 예정 최적화: FindNearestEnemy 개선, 오브젝트 풀링 (적 마릿수를 늘려 Before/After 측정)

