---
name: big-alert
description: 리마인드 알림을 화면 가운데 팝업(알랑이 창)으로 띄운다. 일정 알림이 울릴 때 채팅 메시지와 함께 쓴다.
---

# 팝업 알림 띄우기

PowerShell에서 실행한다. 창은 사용자가 "확인"을 누를 때까지 떠 있으니 띄운 뒤 닫거나 kill 하지 않는다.

```powershell
Start-Process 'C:\Users\gng\.orca\bots\bot-3\skills\big-alert\Alangi.exe' -ArgumentList '"<일정 제목>" "<M월 D일(요일)까지>" "<태그>"'
```

- 1번째: 일정 제목 요약
- 2번째: 마감, 예 `12월 18일(금)까지`. 당일이면 `12월 18일(금) 오늘까지`
- 3번째: 마감 당일이면 `오늘 마감`, 그 전이면 `다가오는 일정`(생략 가능)
- 4번째(선택): 확인 기록 파일 경로. 주인이 "확인"을 누르면 이 파일이 생긴다. 주간 요약은 `%LOCALAPPDATA%\Alangi\weekly-<그 주 월요일 yyyy-MM-dd>.ack` 를 쓰고, weekly-check.ps1(precheck)이 이 파일이 없으면 다음 날 다시 알리게 한다.

## 고칠 때

- 소스는 Alangi.cs, 아이콘은 G1.ico(Orca 마스코트 G1에서 만듦). 작업표시줄 아이콘이 exe 아이콘을 따르기 때문에 PowerShell 스크립트가 아니라 exe로 만들었다.
- 다시 빌드: CSharpCodeProvider 로 `/target:winexe /codepage:65001 /win32icon:G1.ico`, 참조 System, System.Drawing, System.Windows.Forms.
