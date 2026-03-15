@echo off
powershell -command "Get-ChildItem -Include bin,obj -Attributes Directory+Hidden, Directory -Recurse | Remove-Item -Recurse -Force"
powershell -command "Get-ChildItem -Include .config,.git,.vs -Recurse | ForEach-Object { $_.Attributes = $_.Attributes -bor 'Hidden' }"
powershell -command "Get-ChildItem src -Recurse -Directory | Sort-Object -Property FullName -Descending | Where-Object { $($_ | Get-ChildItem -Force | Select-Object -First 1).Count -eq 0 } | Remove-Item -Force"
