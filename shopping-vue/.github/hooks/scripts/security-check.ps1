#!/usr/bin/env pwsh
# security-check.ps1 — preToolUse hook：阻擋危險指令

# 從 stdin 讀取 JSON input
$InputText = [Console]::In.ReadToEnd()

$Tool = ""
$Args = $InputText

try {
    $Payload = $InputText | ConvertFrom-Json -ErrorAction Stop
    if ($null -ne $Payload.toolName) { $Tool = [string]$Payload.toolName }
    if ($null -ne $Payload.toolArgs) { $Args = [string]$Payload.toolArgs }
} catch {
    $Tool = ""
    $Args = $InputText
}

# 檢查危險指令（僅針對 bash 工具）
if ($Tool -eq "bash") {
    $DangerousPatterns = "rm -rf|DROP TABLE|DROP DATABASE|git push --force|chmod 777|curl.*\| bash|wget.*\| sh"

    if ($Args -match $DangerousPatterns) {
        $Timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
        $LogDir = ".github/hooks/logs"
        $LogFile = Join-Path $LogDir "security.log"
        New-Item -ItemType Directory -Path $LogDir -Force | Out-Null
        Add-Content -Path $LogFile -Value "[$Timestamp] ⚠️  BLOCKED dangerous command: $Args"

        # 輸出訊息以拒絕工具呼叫（exit code 非 0 表示拒絕）
        [Console]::Error.WriteLine("⚠️  Security hook: 偵測到潛在危險指令，請確認後再執行")
        exit 2
    }
}

# 允許繼續執行
exit 0
