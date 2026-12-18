# Orca 봇 백업

Orca 봇의 성격·기억·스킬 파일 백업. 새 PC에서 같은 봇을 다시 쓰기 위한 것.

| 폴더 | 봇 | 원래 위치 (이 PC) |
|---|---|---|
| `알랑이/` | 일정알림 봇 | `~/.orca/bots/bot-3` |
| `코봉이/` | GitLab MR 코드리뷰 봇 | `~/.orca/bots/bot-2` |

각 폴더에는 `SOUL.md`, `MEMORY.md`, `memory/`, `skills/`만 있다. `bot.json`, `AGENTS.md`, `CLAUDE.md`는 Orca가 만드는 파일이라 넣지 않았다.

## 새 PC에서 복원

1. Orca를 설치하고 같은 이름으로 봇을 만든다.
2. Orca가 만든 봇 폴더(`~/.orca/bots/bot-N`)에 이 폴더의 파일을 덮어쓴다.
3. 알랑이: 채팅에 "알림 다시 등록해줘"라고 한다. 등록된 알림(automation)은 Orca 앱 안에 있어서 여기 없다. 아래 목록을 보고 다시 만든다.
   - 이번 주 일정 요약: 매일 08:59, precheck `skills/big-alert/weekly-check.ps1` (월요일이거나 그 주 요약을 확인 안 눌렀을 때만 실행)
   - 개별 일정 알림: 옮길 때 "일정 목록 보여줘"로 받은 목록대로. 09:00 알림에는 precheck `skills/big-alert/nine-check.ps1`을 붙인다(주간 요약이 온 날은 건너뜀)
4. 코봉이: 새 PC에서 `glab` 설치와 사내 GitLab 로그인을 다시 한다. 공개 저장소라 `SOUL.md`·`MEMORY.md`의 사내 GitLab 호스트와 계정은 `<사내 GitLab 호스트>`, `<계정>`으로 가려 두었으니 복원할 때 실제 값으로 채운다.

## 주의

- 알랑이 팝업·precheck 경로에 `C:\Users\gng`가 들어 있다(`skills/big-alert/SKILL.md`, `SOUL.md`, automation 프롬프트·precheck). 사용자 이름이 다르면 고친다.
- `Alangi.exe`는 `Alangi.cs`에서 빌드한 것. 다시 빌드하는 법은 `skills/big-alert/SKILL.md`.
- 팝업 "확인" 기록(`%LOCALAPPDATA%\Alangi\*.ack`)은 PC마다 따로라 옮기지 않는다.
- 봇 파일이 바뀌면 그때마다 여기 복사하고 커밋·push 한다(전역 `CLAUDE.md` 「Orca 봇 백업」 규칙, 새 봇 포함).
