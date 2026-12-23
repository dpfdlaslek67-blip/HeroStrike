# HeroStrike

오리지널 모바일 FPS 영웅 슈터 프로토타입입니다. 기존 게임의 캐릭터·맵·음원·상표를 복제하지 않는 독립 프로젝트입니다.

## 개발 환경
- Unity 6000.0.30f1
- Android Build Support (SDK/NDK, OpenJDK)
- 세로/가로 화면 중 가로 모드 권장

## 실행
1. Unity Hub에서 이 저장소 폴더를 프로젝트로 엽니다.
2. Android Build Support 모듈을 설치합니다.
3. `Assets/Scenes/Main.unity`를 열고 Android 플랫폼으로 전환합니다.
4. Build Settings에서 Android를 선택하고 빌드합니다.

## 조작(프로토타입)
- 화면 왼쪽 아래 드래그: 이동
- 화면 오른쪽 드래그: 시점 회전
- FIRE 버튼: 발사
- PC 에디터: WASD 이동, 마우스 시점, 좌클릭 발사

## Android 자동 빌드
GitHub Actions의 `Android APK` 워크플로가 실행됩니다.
Unity Personal 라이선스 인증을 위해 저장소 Secrets에 `UNITY_LICENSE`가 필요합니다.
Unity 라이선스 파일은 Unity 계정에서 발급받아 안전하게 등록하세요. 라이선스 문자열을 저장소에 직접 커밋하지 마세요.

현재 단계는 기본 플레이 가능한 회색박스(placeholder) 프로토타입이며, 최종 게임 콘텐츠·밸런스·아트는 후속 개발 대상입니다.
