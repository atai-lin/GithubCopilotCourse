#!/usr/bin/env pwsh
# log-prompt.ps1 — userPromptSubmitted hook：記錄每次 prompt 的稽核日誌

$LogDir = ".github/hooks/logs"
$LogFile = Join-Path $LogDir "prompts.log"
New-Item -ItemType Directory -Path $LogDir -Force | Out-Null

$Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"

# 從 stdin 讀取 JSON input
$InputText = [Console]::In.ReadToEnd()

# 提取 prompt 內容，解析失敗則原始記錄
$Prompt = "(raw) $InputText"
try {
    $Payload = $InputText | ConvertFrom-Json -ErrorAction Stop
    if ($null -ne $Payload.prompt -and [string]$Payload.prompt -ne "") {
        $Prompt = [string]$Payload.prompt
    } elseif ($null -ne $Payload.userPrompt -and [string]$Payload.userPrompt -ne "") {
        $Prompt = [string]$Payload.userPrompt
    } else {
        $Prompt = "unknown"
    }
} catch {
    $Prompt = "(raw) $InputText"
}

Add-Content -Path $LogFile -Value "[$Timestamp] PROMPT: $Prompt"
