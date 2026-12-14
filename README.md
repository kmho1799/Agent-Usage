# Agent Usage

Codex, Claude, Antigravity의 남은 사용량과 초기화 시간을 한눈에 보여주는 Windows 데스크톱 위젯입니다.

## 주요 기능

- Codex 5시간 세션 및 주간 남은 사용량 표시
- Claude 5시간 세션 및 주간 남은 사용량 표시
- Antigravity Gemini 모델의 5시간·주간 남은 사용량 표시
- 초기화까지 남은 시간과 날짜 표시
- 5분마다 자동 갱신 및 수동 새로고침
- 항상 위, 트레이 숨김·복원 지원

## 설치

저장소 전체가 필요하지 않다면 아래 설치 파일 하나만 다운로드해 실행하세요.

[AgentUsage-Setup-1.3.0.0.exe 다운로드](https://github.com/kmho1799/Agent-Usage/releases/download/v1.3.0/AgentUsage-Setup-1.3.0.0.exe)

.NET을 별도로 설치할 필요는 없습니다.

Codex와 Claude 사용량을 확인하려면 Codex CLI와 Claude Code가 각각 설치되고 로그인되어 있어야 합니다. Antigravity는 기본 경로에 설치한 Antigravity CLI v1.5.22 이상에서 Google 계정으로 로그인해야 합니다. 사용하지 않는 서비스는 위젯 설정에서 끌 수 있습니다.

## 소스에서 실행

- Windows 10 또는 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- 로그인된 Codex CLI
- 로그인된 Claude Code
- Antigravity 사용 시 기본 경로(`%LOCALAPPDATA%\agy\bin\agy.exe`)에 설치하고 Google 계정으로 로그인한 Antigravity CLI v1.5.22 이상

```powershell
dotnet run --project .\AgentUsage.csproj
```

## Antigravity 사용량

설정의 **Antigravity 사용**을 켜면 [공식 CLI 사용량 명령](https://antigravity.google/docs/cli/commands/usage/)인 `agy usage --json`으로 로그인한 계정의 Gemini 공유 한도를 조회합니다. 원형 게이지에는 5시간 잔여량을, 막대에는 주간 잔여량을 표시합니다. Antigravity의 Claude 및 GPT 한도는 제외합니다.

초기화 시각이 없으면 잔여량만 표시합니다. 잔여량을 확인할 수 없는 경우에는 `정보 없음`으로 표시합니다. Gemini API 키 로그인은 지원하지 않습니다.

## 설치 파일 만들기

[Inno Setup](https://jrsoftware.org/isdl.php)을 설치한 뒤 다음 명령을 실행합니다.

```powershell
.\installer\build.ps1
```

설치 파일은 `installer\Output`에 생성되며 Git에는 포함하지 않습니다. 배포는 GitHub Release에 올립니다.

> 설치 파일에 코드 서명을 하지 않았으므로 Windows에서 알 수 없는 게시자 경고가 표시될 수 있습니다.

## 인증과 개인정보

- Codex 인증은 로컬 Codex CLI를 통해 사용하며 앱에 저장하지 않습니다.
- Antigravity 인증은 로컬 CLI가 처리하며 위젯은 인증 파일을 직접 읽거나 저장하지 않습니다.
- Claude 인증은 사용자 폴더의 `.claude\.credentials.json`을 복사하거나 앱에서 직접 수정하지 않습니다. 토큰이 만료된 경우에만 Claude Code CLI를 한 번 호출하며, CLI가 자격 증명을 갱신합니다.
- 토큰, 이메일, 사용자 이름 같은 개인정보는 저장소에 포함하지 않습니다.
- 로컬 개발 도구 기록, 디자인 산출물, 실제 계정 화면 캡처는 `.gitignore`로 제외합니다.

> Claude와 Codex의 내부 사용량 응답 형식이 변경되면 조회 기능이 동작하지 않을 수 있습니다.

## 라이선스

[MIT](LICENSE)
