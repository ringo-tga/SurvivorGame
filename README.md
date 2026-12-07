# SurvivorGame

Unity 6 기반 2D 모바일 서바이벌 게임 (학습/포트폴리오 프로젝트)

## 구현 기능

- 플레이어 이동, 카메라 추적
- 적 추적/스폰, 자동 공격
- 경험치 드롭, 젬 자석, 레벨업 선택 UI
- 게임오버/재시작, HP/경험치 바
- 웨이브 데이터(ScriptableObject) 기반 스폰, 업그레이드 3종(공속/대미지/발사 수)
- 적 링 형태 추적 + 그리드 기반 분리, 터치 이동(모바일)
  
## 성능 최적화 기록

- 적 200마리 겹침 이동 시 30~38fps → 163fps (Layer Collision Matrix로 Enemy×Enemy 접촉 제거)
- 상세 분석: [PROFILING.md](PROFILING.md)
- Android 실기기(SM-S908N) 5000마리 이동 시 60fps 유지
- 에디터 FPS 요동은 프레임 제한 설정이 원인임을 빈 씬 실험으로 분리
  
## 진행 예정

- `FindNearestEnemy` 개선, 오브젝트 풀링
- ScriptableObject 데이터화, 에디터 툴
- Android 실기기 빌드 및 측정

- 1000마리 겹침 시 물리 접촉 탐색 45ms → 거리 판정(EnemyManager) 0.15ms
- 총알 오브젝트 풀링 적용 (효과는 실기기 측정으로 검증 예정)

## Assets

- Art: Kenney "Scribble Planes" (CC0) - https://kenney.nl/assets/scribble-planes
