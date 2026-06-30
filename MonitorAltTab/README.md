# MonitorAltTab

듀얼/멀티 모니터 환경에서 `Alt+Tab`을 누를 때 현재 활성 창이 있는 모니터의 창만 순환하는 Windows 트레이 앱입니다.

## 실행

빌드된 실행 파일:

```powershell
C:\Users\qkddj12\Documents\기타\MonitorAltTab\bin\MonitorAltTab.exe
```

더블클릭으로 실행하면 트레이에 아이콘이 생깁니다.

## 사용법

- `Alt+Tab`: 현재 활성 창이 있는 모니터의 다음 창으로 전환
- `Alt+Shift+Tab`: 현재 활성 창이 있는 모니터의 이전 창으로 전환
- `Alt`를 누르고 있는 동안 현재 모니터의 창 목록 오버레이를 보여줍니다.
- 현재 모니터에 창이 1개뿐이어도 오버레이를 보여줍니다.
- 최소화된 창도 복원 위치 기준으로 현재 모니터 목록에 포함합니다.
- 오버레이에는 창 제목, 앱 아이콘, 가능하면 창 미리보기 썸네일이 표시됩니다.
- 실제 창 전환은 `Alt` 키를 놓은 뒤 실행됩니다.
- 현재 모니터에 전환할 창이 부족하면 Windows 기본 전체 `Alt+Tab` 목록을 띄우지 않고 아무것도 하지 않습니다.
- 트레이 아이콘 우클릭:
  - `Pause`: 앱을 잠시 끄고 Windows 기본 전체 `Alt+Tab` 사용
  - `Resume`: 다시 앱 동작
  - `Exit`: 앱 종료

## 다시 빌드

이 PC에는 .NET SDK가 없어 Windows 기본 .NET Framework 컴파일러로 빌드합니다.

```powershell
cd C:\Users\qkddj12\Documents\기타\MonitorAltTab
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

테스트:

```powershell
cd C:\Users\qkddj12\Documents\기타\MonitorAltTab
powershell -ExecutionPolicy Bypass -File .\build-tests.ps1
```

## 제한사항

- 관리자 권한으로 실행된 앱은 이 앱도 관리자 권한으로 실행해야 전환이 안정적일 수 있습니다.
- UAC, 보안 화면, 잠금 화면은 제어하지 않습니다.
- 일부 전체화면 게임이나 특수 창은 Windows 보안/포커스 정책 때문에 전환되지 않을 수 있습니다.
- 첫 버전은 썸네일 UI 없이 바로 창을 전환합니다.
