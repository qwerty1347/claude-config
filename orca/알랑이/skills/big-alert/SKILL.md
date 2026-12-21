---
name: big-alert
description: 리마인드 알림을 화면 가운데 팝업(알랑이 창)으로 띄운다. 일정 알림이 울릴 때 채팅 메시지와 함께 쓴다.
---

# 팝업 알림 띄우기

**먼저 완료 여부를 본다**: 일정 알림이면 `%LOCALAPPDATA%\Alangi\done\<일정 제목>.done` 이 있는지 본다(제목은 1번째 인자와 똑같이, 파일 이름에 못 쓰는 문자는 `_`). 있으면 주인이 그 일정을 완료로 눌렀으니 팝업도 채팅 메시지도 내지 말고 최종 메시지를 NO_REPLY 로만 한다. 주간 요약은 완료된 일정을 남은 일정 표와 건수에서 빼고, 아래 "이번 주 완료한 일정"에 모은다(파일 안의 완료 시각이 이번 주인 것).

PowerShell에서 실행한다. 창은 사용자가 "확인"을 누를 때까지 떠 있으니 띄운 뒤 닫거나 kill 하지 않는다.

```powershell
Start-Process 'C:\Users\gng\.orca\bots\bot-3\skills\big-alert\Alangi.exe' -ArgumentList '"<일정 제목>" "<M월 D일(요일)까지>" "<태그>"'
```

- 1번째: 일정 제목 요약
- 2번째: 마감, 예 `12월 18일(금)까지`. 당일이면 `12월 18일(금) 오늘까지`. 글자 `\n` 은 줄바꿈이 되고 창이 그만큼 길어진다. 긴 줄은 창 폭을 넓혀 한 줄로 보여 준다(860px 넘으면 다음 줄로)(주간 요약은 일정마다 `<날짜> · <일정>` 한 줄씩).
- 3번째: 마감 당일이면 `오늘 마감`, 그 전이면 `다가오는 일정`(생략 가능)
- 일정 알림(4번째 인자 없음)에는 "확인" 옆에 "완료" 버튼이 있다. 누르면 위 .done 파일이 생겨 그 일정의 남은 알림이 모두 꺼진다. "확인"은 이번 알림만 닫는다.
- 09:00 알림 precheck: nine-check.ps1 — 주간 요약이 온 날(월요일, 미확인 재전송일)은 exit 1로 건너뛴다.
- 4번째(선택): 확인 기록 파일 경로. 이걸 주면 "완료" 버튼은 안 보인다. 주인이 "확인"을 누르면 이 파일이 생긴다. 주간 요약은 `%LOCALAPPDATA%\Alangi\weekly-<그 주 월요일 yyyy-MM-dd>.ack` 를 쓰고, weekly-check.ps1(precheck)이 이 파일이 없으면 다음 날 다시 알리게 한다.

## 고칠 때

- 소스는 Alangi.cs, 아이콘은 G1.ico(Orca 마스코트 G1에서 만듦). 작업표시줄 아이콘이 exe 아이콘을 따르기 때문에 PowerShell 스크립트가 아니라 exe로 만들었다.
- 다시 빌드: CSharpCodeProvider 로 `/target:winexe /codepage:65001 /win32icon:G1.ico`, 참조 System, System.Drawing, System.Windows.Forms.
