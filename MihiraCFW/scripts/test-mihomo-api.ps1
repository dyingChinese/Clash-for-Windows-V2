$ErrorActionPreference = "Stop"

param(
  [string]$Base = "http://127.0.0.1:9090",
  [string]$Secret = ""
)

function Invoke-MihomoApi {
  param(
    [Parameter(Mandatory=$true)][string]$Method,
    [Parameter(Mandatory=$true)][string]$Path
  )

  $headers = @{}
  if ($Secret -ne "") {
    $headers["Authorization"] = "Bearer $Secret"
  }

  Write-Host "`n=== $Method $Base$Path ===" -ForegroundColor Cyan
  curl.exe -sS -X $Method "$Base$Path" -H "Accept: application/json" @(
    if ($headers.ContainsKey("Authorization")) { "-H"; "Authorization: $($headers["Authorization"])" }
  )
  Write-Host ""
}

Invoke-MihomoApi -Method "GET" -Path "/version"
Invoke-MihomoApi -Method "GET" -Path "/proxies"
Invoke-MihomoApi -Method "GET" -Path "/connections"

Write-Host "`n提示：/traffic 与 /logs 为 WebSocket（curl 不方便测试）。" -ForegroundColor Yellow

