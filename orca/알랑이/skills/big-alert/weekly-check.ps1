# 주간 요약 precheck: 월요일이거나, 이번 주 요약을 아직 확인 안 눌렀으면 exit 0(알림 실행)
$today = (Get-Date).Date
$mon = $today.AddDays(-(([int]$today.DayOfWeek + 6) % 7))
if ($today -eq $mon) { exit 0 }
if (Test-Path "$env:LOCALAPPDATA\Alangi\weekly-$($mon.ToString('yyyy-MM-dd')).ack") { exit 1 }
exit 0
