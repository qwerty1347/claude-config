# 전역 지침

## 프론트엔드 UI 작업

- **UI 작업은 기존이든 신규든 `ui-ux-pro-max` 플러그인의 스킬을 적극 쓴다**: `ui-ux-pro-max`(스타일·팔레트·폰트 검색)·`design-system`·`ui-styling` 위주, 필요하면 `banner-design`·`brand`·`slides`. 메인 세션·에이전트 모두 해당.
  - `design` 스킬의 이미지 생성(외부 API·유료)은 요청할 때만 쓴다.
- **기존 디자인 토큰·컴포넌트가 있으면** 스킬 결과를 그대로 쓰지 말고 기존 색·폰트·간격·컴포넌트에 맞게 고쳐 동화시킨다. 새 토큰·컴포넌트는 맞는 게 없을 때만 만들고 그렇다고 알린다.
- **신규(디자인 기준이 없는) 화면이면** AI 가 만든 티가 나지 않게 사람이 만든 UI 처럼 만든다(흔한 그라디언트·과한 카드·이모지 아이콘·획일적인 여백 같은 템플릿 느낌을 피하고 의도가 보이는 선택을 한다).
- 일반 수정(스타일·문구·작은 컴포넌트 변경)은 메인 세션에서 `frontend-design` 스킬 기준으로 한다.
- 새 화면·새 컴포넌트 작성, 화면 단위 개편만 `ui-designer` 에이전트(Agent 도구, `subagent_type: "ui-designer"`)에 맡긴다.
- MR 전 UI 검토는 `web-design-guidelines` 스킬로 한다.

## 계획서·작업 문서 (md)

목적: 세션이 바뀌어도 다음 세션이 이전 작업(무엇을·왜 바꿨는지)을 알고 작업하게 한다.
대상은 git 프로젝트. 날짜는 모두 `YYMMDD`(만드는 날 기준).
파일·폴더 이름의 단어는 공백 대신 `_` 로 잇는다(예: `261221_게시판_ERD.md`, `.claude/docs/261221_게시판_ERD/1_게시판_계획서.md`).

```
<project>/
  CLAUDE.local.md                  ← 세션 시작 시 항상 로드. 작업 한 줄 목록(최신이 위) + 꼭 지킬 결정 몇 줄
  .claude/rules/YYMMDD_작업명.md    ← paths 의 파일을 읽거나 고칠 때 자동 로드. 핵심 결정·주의점 + 상세 경로
  .claude/docs/YYMMDD_작업명/       ← 상세. 작업 1건 = 폴더 1개 (티켓 있으면 `YYMMDD_AX-123_작업명`)
    1_xxx_계획서.md
    2_xxx_작업내역.md
    3_xxx_코드리뷰.md
```

- 계획서는 작업을 시작할 때 `.claude/docs/YYMMDD_작업명/` 에 쓴다.
- 계획서뿐 아니라 프로젝트 작업 중 Claude 가 새로 만드는 md(분석 메모·조사 결과·정리 문서 등)도 모두 같은 작업 폴더에 `N_제목_종류.md` 로 만든다.
  - 제외: 이름·위치가 다른 규칙이나 도구로 정해진 md(`CLAUDE.md`·`CLAUDE.local.md`·`README.md`·rules·에이전트·`SKILL.md`·메모리·`/pre-mr-review` 보고서 등).
- 프로젝트 밖(git 프로젝트가 아닌 곳)에서 새로 만드는 md 는 바탕화면(`[Environment]::GetFolderPath('Desktop')`)에 `YYMMDD_제목.md` 로 만든다. 위 제외 대상은 그대로 둔다.
- 같은 작업을 다시 손볼 때는 새 폴더를 만들지 않고 같은 폴더에 다음 번호로 `N_차수_종류.md` 를 추가한다. 날짜가 바뀌어도 폴더 이름은 그대로 둔다.
  - 예: `.claude/docs/261208_매칭등급/4_2차_계획서.md`, `5_2차_작업내역.md`
- `CLAUDE.local.md` 한 줄: `- [YYMMDD] 무엇을 했는지 (티켓) — .claude/docs/YYMMDD_작업명/`
  - 상세 문서는 `@` 로 import 하지 않는다(매 세션 통째로 로드된다). 경로만 적는다.
- rules 파일은 frontmatter `paths:` 에 그 작업에서 고친 파일을 적는다.
  ```
  ---
  paths:
    - "src/push/**"
  ---
  # YYMMDD_작업명 (티켓)
  - 핵심 결정·주의점
  - 상세: .claude/docs/YYMMDD_작업명/
  ```
- `CLAUDE.local.md`·`.claude/` 가 git 에서 빠지는지 `git check-ignore` 로 확인한다. 안 빠지면 `.git/info/exclude` 에 넣는다(`.gitignore` 는 고치지 않는다).

**커밋할 때 (커밋은 Claude 를 통해 한다)**
1. `.claude/docs/` 안에서 위 형식에 안 맞는 md(사용자가 임의로 만든 것)를 이번 작업 폴더로 옮기고 `N_제목_종류.md` 로 이름을 바꾼다. 다른 문서의 경로 참조도 고친다.
   - 어느 작업인지 애매하면 옮기지 말고 묻는다. `.claude/docs/` 밖의 md 는 건드리지 않는다.
2. 작업내역(`2_xxx_작업내역.md`)을 이번 커밋 내용으로 갱신한다.
3. `CLAUDE.local.md` 맨 위에 한 줄 추가(같은 작업이면 그 줄을 고친다).
4. rules 를 만들거나 고친다. `paths` 는 `git show --name-only HEAD` 의 파일에서 뽑는다.
5. 커밋 결과와 함께 옮긴 문서·기록한 내용을 보고한다.

커밋 없이 끝난 작업은 사용자가 "기록해줘" 하면 같은 절차로 기록한다.
이미 있는 문서의 이름은 커밋 정리 때나 사용자가 요청할 때만 바꾼다.

## 코드를 고칠 때 주석도 맞춘다

기능을 바꾸면(리뷰·피드백 반영 포함) 그 동작을 설명하는 주석·docstring·SQL/설정 주석도 같은 변경에서 고친다. 옛 설명이 남으면 다음 사람이(다음 세션도) 주석을 믿고 잘못 고친다.
- 바꾼 함수·상수·쿼리의 주석, 그 값을 언급하는 다른 파일의 주석(호출하는 쪽·짝이 되는 코드)까지 `grep` 으로 찾아 맞춘다.
- 예외: 적용된 마이그레이션 SQL 처럼 프로젝트 규칙이 수정을 막은 파일, 내 작업 범위가 아닌 파일(다른 사람 담당)은 고치지 않고 어긋난 곳을 보고한다.

## MR 전 코드 리뷰

모든 git 프로젝트에 적용한다(claude-config repo 자체는 제외).
- 커밋은 리뷰 없이 한다.
- MR(PR)을 만들기 전에 `/pre-mr-review <현재 브랜치>` 를 한 번 돌린다(셀프 리뷰). 사용자가 MR 생성을 요청한 경우에도 먼저 돌린다.
- 보고서는 `<repo>/코드리뷰/` 와 바탕화면에 만들고, 터미널에는 지적 표로 요약한다.
- 「확인됨」 HIGH 가 있으면 MR 을 만들지 않고 보고한다 — 고칠지 사용자가 정한다. 그 밖의 지적(MEDIUM·LOW·추정·설계 미정)은 MR 본문 「남은 지적」에 적고 MR 을 만든다.
- 사용자가 이번에는 리뷰를 건너뛰라고 하면 건너뛴다.

## 에이전트·스킬·플러그인 변경 (claude-config repo)

전역 에이전트·스킬·플러그인·이 지침은 claude-config repo 가 원본이고 여러 PC 가 git 으로 공유한다.

**repo 위치**: `~/.claude/claude-config-path.txt` 에 적힌 경로(`sync.ps1` 이 기록한다). 파일이 없으면 `D:\projects\claude-config`. 둘 다 없으면 작업하지 말고 알린다. 아래 `<repo>` 는 이 경로다.

- `~/.claude/agents`, `~/.claude/skills` 는 `<repo>/agents`, `<repo>/skills` 로의 junction 이다. 여기서 고치면 곧 repo 를 고친 것이다.
- `~/.claude/CLAUDE.md` 는 `<repo>/CLAUDE.md` 의 **복사본**이다. 전역 지침을 바꿀 때는 `<repo>/CLAUDE.md` 를 고치고 `sync.ps1` 을 실행한다(복사본만 고치면 다음 sync 때 덮어써진다).
- `<repo>/CLAUDE-구조.md` 는 이 지침과 프로젝트 md 구조의 요약표다. 이 지침이나 `sync.ps1` 의 섹션·경로·파일 규칙을 바꾸거나 에이전트·스킬·플러그인을 추가·삭제하면 같은 커밋에서 이 문서도 고친다.
- 플러그인 목록의 원본은 `<repo>/sync.ps1` 의 `$plugins`·`$marketplaces` 다. `/plugin` 으로 설치·삭제했으면 이 목록도 맞춘다.

에이전트·스킬·플러그인을 추가·삭제·수정할 때(에이전트의 `skills:` 변경, 플러그인 켜기·끄기 포함):

1. 시작 전에 `git -C <repo> pull` (다른 PC 의 변경과 충돌하지 않게).
2. 변경한다. 플러그인이면 `$plugins` 를 고치고 `powershell -ExecutionPolicy Bypass -File <repo>\sync.ps1` 실행.
3. `README.md` 의 표(에이전트·스킬·플러그인)를 현재 상태에 맞게 고친다.
4. 「변경 이력」 **맨 위**에 한 줄 추가: `- [YYYY-MM-DD] 무엇을 설치·삭제·변경했는지 — 바뀐 파일 경로`
   - 에이전트·스킬·플러그인 자체의 변경만 적는다. 이 문서·repo·규칙 관리 같은 메타 작업은 적지 않는다.
5. 커밋한다(계정 규칙은 아래). 커밋 메시지는 이력에 적은 한 줄을 그대로 쓴다. push 는 요청받을 때만 한다.

`<repo>/project-skills/`(프로젝트에 복사해 쓰는 스킬 원본, 예: fastapi)는 설치되지 않는다. 직접 갱신하고 README 「프로젝트 스킬」에 적는다.
프로젝트 `.claude/` 안의 에이전트·스킬은 이 규칙의 대상이 아니다.

## Orca 봇 백업 (claude-config repo)

Orca 봇(`~/.orca/bots/<봇 폴더>`)은 모두 `<repo>/orca/<봇 이름>/` 에 백업한다. 새로 만든 봇도 포함한다. 봇 자신이 고치든 다른 세션이 고치든 같다.

- 대상 파일: `SOUL.md`, `MEMORY.md`, `memory/`, `skills/`. `bot.json`·`AGENTS.md`·`CLAUDE.md` 는 Orca 가 만드니 넣지 않는다.
- 이 파일이 바뀌면(새 봇 생성 포함) 그 턴 안에: `git -C <repo> pull` → 복사 → 새 봇이면 `<repo>/orca/README.md` 표에 한 줄 추가 → `orca/README.md` 의 복원 안내·주의(새 스크립트·precheck·경로 등)가 바뀐 내용과 맞는지 보고, 안 맞으면 묻지 말고 같이 고침 → 커밋 → **push 까지** 한다. 커밋 메시지: `Orca 봇 백업: <봇 이름> — <무엇을 바꿨는지>`.
- 공개 저장소다. 올리기 전에 비밀(토큰·비밀번호)이 없는지 보고, 사내 GitLab 호스트·계정 같은 사내 접속 정보는 `<사내 GitLab 호스트>`, `<계정>` 같은 자리표시로 가린다(원본 봇 파일은 그대로 둔다).
- 커밋 계정은 아래 규칙을 따른다.

## claude-config 저장소 커밋 계정

`<repo>` 의 git 커밋은 **항상 `qwertys1347` 계정**(`qwertys1347@gmail.com`)으로 한다.
- 커밋 전에 `git -C <repo> config user.email` 이 `qwertys1347@gmail.com` 인지 확인하고, 아니면 커밋하지 말고 알린다.
- 전역 git 설정(`--global`)은 바꾸지 않는다. 다르게 해야 하면 이 저장소의 로컬 설정만 쓴다.
