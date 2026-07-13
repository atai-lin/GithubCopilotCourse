#!/usr/bin/env pwsh
# session-init.ps1 — 對應 .gemini/hooks/init.js 的 Copilot CLI SessionStart hook

$LogDir = ".github/hooks/logs"
$LogFile = Join-Path $LogDir "session.log"
New-Item -ItemType Directory -Path $LogDir -Force | Out-Null

$Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
$GitBranch = (git rev-parse --abbrev-ref HEAD 2>$null)
if (-not $GitBranch) { $GitBranch = "N/A" }

$GitHash = (git rev-parse --short HEAD 2>$null)
if (-not $GitHash) { $GitHash = "N/A" }

Add-Content -Path $LogFile -Value "[$Timestamp] ✅ Copilot CLI session started | branch: $GitBranch | commit: $GitHash"

# 輸出工作上下文（顯示於終端機）
Write-Output "🚀 Copilot CLI initialized"
Write-Output "   Branch : $GitBranch"
Write-Output "   Commit : $GitHash"
Write-Output "   Time   : $Timestamp"
