#!/usr/bin/env pwsh
# session-end.ps1 — 對應 .gemini/hooks/end.js 的 Copilot CLI SessionEnd hook

$LogDir = ".github/hooks/logs"
$LogFile = Join-Path $LogDir "session.log"
New-Item -ItemType Directory -Path $LogDir -Force | Out-Null

$Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"

# 讀取 stdin 的 JSON input（sessionEnd 事件提供的資料）
$InputText = [Console]::In.ReadToEnd()

Add-Content -Path $LogFile -Value "[$Timestamp] 🔴 Copilot CLI session ended"

# 輸出今日 commit 摘要（輔助 daily-report skill）
$Today = Get-Date -Format "yyyy-MM-dd"
$Commits = git log --since="$Today 00:00:00" --pretty=format:"  [%h] %s" 2>$null

Write-Output ""
Write-Output "🔴 Copilot CLI session ended — $Timestamp"
if ($Commits) {
    Write-Output ""
    Write-Output "📋 今日 Git commits:"
    Write-Output $Commits
}
Write-Output ""
Write-Output "💡 提示：執行 'git diff --staged' 後使用 commit-message prompt 生成提交訊息"
