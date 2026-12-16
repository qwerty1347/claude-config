# CLAUDE.md 구조 한눈에 보기

전역 지침(`CLAUDE.md`)과 그 지침이 프로젝트에 만들게 하는 md 들의 위치·내용 요약.
원본은 이 repo 의 `CLAUDE.md`. 이 문서는 요약이라 **둘이 다르면 `CLAUDE.md` 가 맞다.**

> `CLAUDE.md`·`sync.ps1` 의 구조(섹션·경로·파일 규칙)를 바꾸면 이 문서도 같이 고친다(전역 `CLAUDE.md` 의 규칙).

## 1. 전체 지도

```
[전역]  모든 프로젝트·모든 세션에 적용
~/.claude/
  CLAUDE.md                ← 이 repo CLAUDE.md 의 복사본 (sync.ps1 이 복사)
  agents/  → junction → <repo>/agents/
  skills/  → junction → <repo>/skills/
  claude-config-path.txt   ← repo 위치 (sync.ps1 이 기록)

[repo]  D:\projects\claude-config  (원본, git 으로 PC 간 공유)
  CLAUDE.md                ← 전역 지침 원본
  CLAUDE-구조.md           ← 이 문서
  README.md                ← 에이전트·스킬·플러그인 표 + 변경 이력
  sync.ps1                 ← junction·복사·플러그인 목록($plugins)
  agents/  skills/  project-skills/

[프로젝트]  git 프로젝트마다 (git 에서 제외: .git/info/exclude)
<project>/
  CLAUDE.local.md                  ← 작업 한 줄 목록 + 꼭 지킬 결정
  .claude/rules/YYMMDD_작업명.md    ← 핵심 결정·주의점 + 상세 경로
  .claude/docs/YYMMDD 작업명/       ← 작업 1건 = 폴더 1개
    1 xxx_계획서.md
    2 xxx_작업내역.md
    3 xxx_코드리뷰.md
    4 2차_계획서.md                 ← 같은 작업을 다시 손볼 때 (번호 이어 붙임)
```

## 2. 파일별 역할

| 파일 | 위치 | 언제 읽히나 | 무엇을 적나 |
|---|---|---|---|
| `CLAUDE.md` (원본) | repo | 직접 읽히지 않음 | 전역 지침. 고칠 땐 여기를 고치고 `sync.ps1` |
| `CLAUDE.md` (복사본) | `~/.claude/` | 모든 세션 시작 시 | 원본과 같음. 직접 고치지 않는다(다음 sync 때 덮어씀) |
| `CLAUDE.local.md` | 프로젝트 루트 | 그 프로젝트 세션 시작 시 | `- [YYMMDD] 무엇을 했는지 (티켓) — .claude/docs/YYMMDD 작업명/` 한 줄씩, 최신이 위. 200줄 가까우면 오래된 줄 삭제 |
| `.claude/rules/YYMMDD_작업명.md` | 프로젝트 | frontmatter `paths:` 의 파일을 읽거나 고칠 때 | 핵심 결정·주의점 몇 줄 + 상세 문서 경로 |
| `.claude/docs/YYMMDD 작업명/*.md` | 프로젝트 | 자동 로드 안 됨(경로만 참조) | 계획서·작업내역·코드리뷰 상세 |

## 3. 전역 `CLAUDE.md` 섹션

| 섹션 | 요지 |
|---|---|
| 프론트엔드 UI 작업 | 기존 디자인 토큰·컴포넌트 우선. 일반 수정은 `frontend-design`, 새 화면은 `ui-designer` 에이전트, MR 전 검토는 `web-design-guidelines`, 새 스타일은 `ui-ux-pro-max` |
| 계획서·작업 문서 (md) | 위 1·2번의 프로젝트 구조, 이름 규칙(아래 4번), 커밋할 때 기록 절차(아래 5번) |
| 에이전트·스킬·플러그인 변경 | repo 가 원본. pull → 변경 → README 표·변경 이력 → 커밋. push 는 요청 시만 |
| claude-config 저장소 커밋 계정 | 항상 `qwertys1347@gmail.com`. 아니면 커밋하지 않고 알림. `--global` 은 안 바꿈 |

## 4. 이름 규칙

| 대상 | 형식 | 예 |
|---|---|---|
| 작업 폴더 | `YYMMDD 작업명` (티켓 있으면 `YYMMDD AX-123 작업명`) | `261208 매칭등급` |
| 폴더 안 문서 | `N 제목_종류.md` (N = 폴더 안 순번) | `1 매칭등급_계획서.md` |
| 같은 작업 재작업 | 같은 폴더에 다음 번호 `N 차수_종류.md`. 날짜가 바뀌어도 폴더 이름 유지 | `4 2차_계획서.md` |
| rules 파일 | `YYMMDD_작업명.md` | `261208_매칭등급.md` |

날짜는 모두 `YYMMDD`(만드는 날 기준). 이미 있는 문서 이름은 커밋 정리 때나 요청할 때만 바꾼다.

## 5. 흐름

| 시점 | 할 일 |
|---|---|
| 작업 시작 | `.claude/docs/YYMMDD 작업명/` 에 계획서 작성 |
| 커밋할 때 | ① 형식 안 맞는 md 를 작업 폴더로 옮기고 이름 정리 ② 작업내역 갱신 ③ `CLAUDE.local.md` 맨 위 한 줄 ④ rules 작성(`paths` 는 `git show --name-only HEAD`) ⑤ 결과 보고 |
| 커밋 없이 끝남 | "기록해줘" 하면 같은 절차 |
| 전역 지침 변경 | repo `CLAUDE.md` 수정 → `sync.ps1` → (구조가 바뀌면) 이 문서 수정 → 커밋 |
