# CLAUDE.md 구조 한눈에 보기

전역 지침(`CLAUDE.md`)과 그 지침이 프로젝트에 만들게 하는 md 들의 위치·내용 요약.
원본은 이 repo 의 `CLAUDE.md`. 이 문서는 요약이라 **둘이 다르면 `CLAUDE.md` 가 맞다.**

> `CLAUDE.md`·`sync.ps1` 의 구조(섹션·경로·파일 규칙)를 바꾸거나 에이전트·스킬·플러그인을 추가·삭제하면 이 문서도 같이 고친다(전역 `CLAUDE.md` 의 규칙).

## 1. 전체 지도

```
[전역]  모든 프로젝트·모든 세션에 적용
~/.claude/
  CLAUDE.md                ← 이 repo CLAUDE.md 의 복사본 (sync.ps1 이 복사)
  agents/  → junction → <repo>/agents/     (에이전트 33개, 아래 1-1)
  skills/  → junction → <repo>/skills/     (전역 스킬 7개, 아래 1-2)
  plugins/                 ← 플러그인 설치본 (sync.ps1 의 $plugins 와 맞춤, 아래 1-3)
  claude-config-path.txt   ← repo 위치 (sync.ps1 이 기록)
  settings.json            ← 권한·훅 등 설정 (동기화 안 함)
  projects/<폴더>/memory/  ← 자동 메모리 (PC 마다 따로, 동기화 안 함)
  plans/                   ← plan 모드 계획 파일 (자동 생성)

[repo]  D:\projects\claude-config  (원본, git 으로 PC 간 공유)
  CLAUDE.md                ← 전역 지침 원본
  CLAUDE-구조.md           ← 이 문서
  README.md                ← 에이전트·스킬·플러그인 상세 표 + 변경 이력
  sync.ps1                 ← junction·복사·플러그인 목록($plugins, $marketplaces)
  agents/                  ← 에이전트 원본 (*.md 1개 = 에이전트 1개)
  skills/<이름>/SKILL.md   ← 전역 스킬 원본
  project-skills/fastapi/  ← 프로젝트에 복사해 쓰는 스킬 (설치 안 함)
  orca/<봇 이름>/          ← Orca 봇 백업 (SOUL·MEMORY·memory·skills, 복원법은 orca/README.md)

[프로젝트]  git 프로젝트마다 (git 에서 제외: .git/info/exclude)
<project>/
  CLAUDE.local.md                  ← 작업 목록(지금·흐름) + 꼭 지킬 것
  .claude/rules/YYMMDD_작업명.md    ← 핵심 결정·주의점 + 상세 경로
  .claude/docs/YYMMDD_작업명/       ← 작업 1건 = 폴더 1개
    1_xxx_계획서.md
    2_xxx_작업내역.md
    3_xxx_코드리뷰.md
    4_2차_계획서.md                 ← 같은 작업을 다시 손볼 때 (번호 이어 붙임)
  .claude/skills/  .claude/agents/  ← 그 프로젝트 전용 (전역 규칙 대상 아님)
```

상세 설명·출처·바꾼 내용은 `README.md` 에 있다. 아래는 이름과 한 줄 용도만.

### 1-1. 에이전트 (33개, `agents/`)

| 분류 | 에이전트 | 비고 |
|---|---|---|
| 원본에서 바꾼 것 | `ui-designer`, `fastapi-developer` | 새 화면·컴포넌트는 `ui-designer` 에 맡긴다(전역 UI 규칙) |
| 직접 만든 것 (리팩토링 파이프라인) | `legacy-analyzer` → `refactoring-strategist` → `refactoring-engineer` → `modernization-reviewer` | 진단 → 전략 → 실행 → 검토 |
| 코드 품질·리뷰 | `code-reviewer`, `security-auditor`, `architect-reviewer`, `qa-expert`, `test-automator`, `ui-ux-tester`, `refactoring-specialist` | `pre-mr-review` 스킬이 /code-review·security-auditor·ui-ux-tester 를 병렬 실행 |
| 인프라·성능 | `docker-expert`, `deployment-engineer`, `dependency-manager`, `performance-engineer`, `performance-monitor`, `microservices-architect`, `webhook-engineer` | |
| 문서·글 | `api-documenter`, `readme-generator`, `ai-writing-auditor`, `prompt-engineer` | |
| 멀티 에이전트·지식 관리 | `agent-organizer`, `multi-agent-coordinator`, `task-distributor`, `workflow-orchestrator`, `context-manager`, `memory-curator`, `knowledge-synthesizer`, `error-coordinator` | |
| 기타 | `agent-installer` | 에이전트 검색·설치 |

### 1-2. 전역 스킬 (7개, `skills/`)

| 스킬 | 용도 |
|---|---|
| `pre-mr-review` | MR 전 셀프 리뷰(통합 테스트·병렬 리뷰·재현·dev 확인·보고서·터미널 요약 표) |
| `api-doc` | Laravel API 명세서 HTML |
| `autoprompt` | 요청을 프롬프트로 다듬기 |
| `excalidraw-diagram-generator` | Excalidraw 다이어그램 |
| `security-review` | ISMS 49개 항목 보안성 검토 |
| `emil-design-eng` | 인터랙션·애니메이션 다듬기 (외부) |
| `web-design-guidelines` | MR 전 UI 검토 (외부, GitHub 에서 규칙 받음) |

프로젝트 스킬: `project-skills/fastapi` (FastAPI 공식 스킬, 프로젝트 `.claude/skills/` 에 복사해 씀).

### 1-3. 플러그인 (`sync.ps1` 의 `$plugins`)

| 플러그인 | 포함 스킬 | 용도 |
|---|---|---|
| frontend-design | frontend-design | 일반 UI 수정 기준 |
| ui-ux-pro-max | ui-ux-pro-max, banner-design, brand, design, design-system, slides, ui-styling | UI 작업에 적극 사용. `design` 의 이미지 생성(유료 API)은 요청 시만 |
| skill-creator | skill-creator | 스킬 제작 |
| ponytail | ponytail, -audit, -debt, -gain, -help, -review | 최소 변경 모드 |
| superpowers (Anthropic 공식 마켓) | brainstorming, writing-plans, executing-plans, test-driven-development, systematic-debugging, subagent-driven-development, using-git-worktrees, requesting-code-review 등 15개 | 설계→계획→TDD→리뷰 개발 워크플로 |

## 2. 파일별 역할

| 파일 | 위치 | 언제 읽히나 | 무엇을 적나 |
|---|---|---|---|
| `CLAUDE.md` (원본) | repo | 직접 읽히지 않음 | 전역 지침. 고칠 땐 여기를 고치고 `sync.ps1` |
| `CLAUDE.md` (복사본) | `~/.claude/` | 모든 세션 시작 시 | 원본과 같음. 직접 고치지 않는다(다음 sync 때 덮어씀) |
| `CLAUDE.local.md` | 프로젝트 루트 | 그 프로젝트 세션 시작 시 | `- [YYMMDD] 작업 (티켓, MR) — .claude/docs/YYMMDD_작업명/` + 하위 「지금」·「흐름」(날짜별, 폐기·되돌림 표시), 최신이 위. 아래에 「꼭 지킬 것」 |
| `.claude/rules/YYMMDD_작업명.md` | 프로젝트 | frontmatter `paths:` 의 파일을 읽거나 고칠 때 | 핵심 결정·주의점 몇 줄 + 상세 문서 경로 |
| `.claude/docs/YYMMDD_작업명/*.md` | 프로젝트 | 자동 로드 안 됨(경로만 참조) | 계획서·작업내역·코드리뷰 상세 |

## 3. 전역 `CLAUDE.md` 섹션

| 섹션 | 요지 |
|---|---|
| 프론트엔드 UI 작업 | 기존·신규 모두 `ui-ux-pro-max` 플러그인 스킬(`ui-ux-pro-max`·`design-system`·`ui-styling` 등) 적극 사용. 기존 토큰이 있으면 그에 맞게 고쳐 동화, 신규면 사람이 만든 UI 처럼. 일반 수정은 `frontend-design`, 새 화면은 `ui-designer` 에이전트, MR 전 검토는 `web-design-guidelines` |
| 계획서·작업 문서 (md) | 위 1·2번의 프로젝트 구조, 이름 규칙(아래 4번), 커밋할 때 기록 절차(아래 5번) |
| 코드를 고칠 때 주석도 맞춘다 | 기능을 바꾸면(리뷰·피드백 반영 포함) 관련 주석·docstring·SQL/설정 주석도 같은 변경에서 고친다(grep 으로 다른 파일까지). 적용된 마이그레이션·남 담당 파일은 고치지 않고 보고 |
| MR 전 코드 리뷰 | 모든 git 프로젝트(claude-config 제외). 커밋은 리뷰 없이, MR 만들기 전 `/pre-mr-review` 한 번(셀프 리뷰). 보고서 `코드리뷰/`·바탕화면 + 터미널 표. 확인된 HIGH 면 MR 보류, 나머지는 MR 본문 「남은 지적」 |
| superpowers 플러그인 | 사용자가 지정할 때만 사용("superpowers 로 해줘" 등). 지정한 작업은 superpowers 지침 그대로(문서 `docs/superpowers/`·커밋·리뷰 포함), 전역 규칙·ponytail 보다 우선 |
| 에이전트·스킬·플러그인 변경 | repo 가 원본. pull → 변경 → README 표·변경 이력 → 커밋. push 는 요청 시만 |
| Orca 봇 백업 | 모든 봇(새 봇 포함)의 SOUL·MEMORY·memory·skills 가 바뀌면 `orca/<봇 이름>/` 에 복사 → `orca/README.md` 복원 안내도 맞춤 → 커밋 → push. 공개 repo 라 사내 접속 정보는 가림 |
| claude-config 저장소 커밋 계정 | 항상 `qwertys1347@gmail.com`. 아니면 커밋하지 않고 알림. `--global` 은 안 바꿈 |

## 4. 이름 규칙

| 대상 | 형식 | 예 |
|---|---|---|
| 작업 폴더 | `YYMMDD_작업명` (티켓 있으면 `YYMMDD_AX-123_작업명`) | `261208_매칭등급` |
| 폴더 안 문서 | `N_제목_종류.md` (N = 폴더 안 순번) | `1_매칭등급_계획서.md` |
| 같은 작업 재작업 | 같은 폴더에 다음 번호 `N_차수_종류.md`. 날짜가 바뀌어도 폴더 이름 유지 | `4_2차_계획서.md` |
| rules 파일 | `YYMMDD_작업명.md` | `261208_매칭등급.md` |
| 프로젝트에서 Claude 가 새로 만드는 md | 작업 폴더에 `N_제목_종류.md` (이름·위치가 정해진 md 는 제외) | `3_매칭등급_조사.md` |
| 프로젝트 밖에서 새로 만드는 md | 바탕화면에 `YYMMDD_제목.md` (위 제외 대상 동일) | `261221_회의정리.md` |

날짜는 모두 `YYMMDD`(만드는 날 기준). 이름의 단어는 공백 대신 `_` 로 잇는다. 이미 있는 문서 이름은 커밋 정리 때나 요청할 때만 바꾼다.

## 5. 흐름

| 시점 | 할 일 |
|---|---|
| 작업 시작 | `.claude/docs/YYMMDD_작업명/` 에 계획서 작성 |
| 커밋할 때 | ① 형식 안 맞는 md 를 작업 폴더로 옮기고 이름 정리 ② 작업내역 갱신 ③ `CLAUDE.local.md` 맨 위에 작업(지금·흐름) ④ rules 작성(`paths` 는 `git show --name-only HEAD`) ⑤ 결과 보고 |
| MR 만들 때 | `/pre-mr-review <브랜치>` → 확인된 HIGH 없으면 MR(남은 지적은 본문에) |
| 커밋 없이 끝남 | "기록해줘" 하면 같은 절차 |
| 전역 지침 변경 | repo `CLAUDE.md` 수정 → `sync.ps1` → (구조가 바뀌면) 이 문서 수정 → 커밋 |

## 6. 프로젝트별 현황 (이 PC, 261216 기준)

> 스냅샷이다. 프로젝트 쪽 파일은 이 repo 가 관리하지 않아 자동으로 맞춰지지 않는다. 다시 조사하려면 Claude 에게 "프로젝트별 현황 갱신해줘".
> `CLAUDE.md` 는 루트 또는 `.claude/CLAUDE.md`. rules·docs 는 전역 「계획서·작업 문서」 규칙으로 생긴 것.

### C:\xampp\htdocs\www

| 프로젝트 | CLAUDE.md | CLAUDE.local.md | skills | agents | rules | 기타 |
|---|---|---|---|---|---|---|
| `ai-mcp/domeggook-mcp` | ✅ (.claude) | ✅ | | | `261208_상품검색_카드view` | docs 1, 공유 문서 md 2 |
| `ai-mcp/es-mcp-local` | | | | | | 공유 문서 md 1 |
| `ai-md/domeggook-ax` | ✅ (.claude) | | fastapi | | | 인수인계서 md |
| `ai-md/domeggook-ax/md_approval` | ✅ | ✅ | | | `261105_MD현장실사_페이지` | docs 1 |
| `ai-wish` (상위 폴더) | ✅ | | fastapi | | | |
| `ai-wish/category-analysis` | | ✅ | | | `261202_앱푸시_발송요일_설정` | docs 1 |
| `ai-wish/wish_app_push_product` | ✅ (.claude) | ✅ | | | `261030_앱푸시결정발송`, `261125_앱푸시결정발송_리스트`, `261202_앱푸시_발송요일_설정`, `local-dev-worktree` | docs 3 |
| `ai-wish/wish-landing-page` | | ✅ | | | `261202_앱푸시_발송요일_설정` | docs 1 |
| `local-dev` | ✅ | | | | | |
| `projects/claude-admin` | ✅ (+ backend/) | ✅ | fastapi | | (빈 폴더) | hooks 1, settings.json |
| `projects/harness` | ✅ | | | | | |
| `projects/harness-refactor` | | | refactor | 전역과 같은 33개 사본 | | |
| `projects/sk-hynix-report` | ✅ | | hynix-* 6개, web-* 5개, report-to-webpage | 분석가 6 + 웹 제작 4 (design-lead, frontend-engineer, motion-designer, visualization-engineer, web-qa 등) | | |
| `domeggook-mobile-web`, `domeggook-product-api` | | | | | | settings.local.json 만 |

### D:\projects

| 프로젝트 | CLAUDE.md | CLAUDE.local.md | skills | agents | rules | 기타 |
|---|---|---|---|---|---|---|
| `claude-config` | ✅ (전역 원본) | | | | | 이 repo |
| `fastapi-init` | ✅ | ✅ | fastapi | | | hooks 1, settings.json |
| `local-FastAPI` | ✅ | | fastapi | | | hooks 1, settings.json |
| `awesome-claude-code-subagents` | ✅ | | | | | 에이전트 원본 저장소 |
| `dev-notes`, `portfolio` | | | | | | settings 만 |
