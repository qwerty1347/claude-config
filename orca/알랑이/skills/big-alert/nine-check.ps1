# 09:00 alert precheck: skip (exit 1) on a day the weekly summary was sent at 08:59, otherwise run (exit 0).
# Summary is sent on Monday, and again each later day until weekly-<Monday>.ack exists.
$today = (Get-Date).Date
$mon = $today.AddDays(-(([int]$today.DayOfWeek + 6) % 7))
if ($today -eq $mon) { exit 1 }
$ack = "$env:LOCALAPPDATA\Alangi\weekly-$($mon.ToString('yyyy-MM-dd')).ack"
if (-not (Test-Path $ack)) { exit 1 }
if ((Get-Item $ack).LastWriteTime.Date -eq $today) { exit 1 }
exit 0
