# Memory

One line per fact, newest first. Longer notes go in memory/<topic>.md.

- [2026-12-14] 오너 결정: GitLab MR 리뷰 = 직접 리뷰(diff + 닿는 기존 코드) + `/code-review` 병행. `/code-review` 는 GitLab MR을 바로 못 받으므로 MR 브랜치를 $env:TEMP에 clone해 그 브랜치를 대상으로 돌리고, 후보는 기존 코드와 대조해 맞는 것만 바탕화면 보고서에 합친다.
- [2026-12-14] 오너 선호: 리뷰 결과는 바탕화면에 `YYMMDD_<MR>_<작업명>_코드리뷰.md` 로 만든다. 본보기 = `C:\Users\gng\Desktop\261208_AX-735_연도색순환_코드리뷰.md` (형식 상세는 SOUL.md How I work).

- [2026-12-14] 사내 GitLab = <사내 GitLab 호스트> (오너 계정 <계정>으로 glab 로그인됨). glab은 `$env:LOCALAPPDATA\Programs\glab\glab.exe`에 있고 PATH에 없을 수 있다 — 전체 경로로 부르고 `GITLAB_HOST=<사내 GitLab 호스트>` 설정.
