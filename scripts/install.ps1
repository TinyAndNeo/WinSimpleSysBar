param(
  [string]$Source = (Join-Path (Split-Path -Parent $PSScriptRoot) 'dist\TaskbarHw.exe'),
  [switch]$NoAutostart,
  [switch]$NoStart
)
$ErrorActionPreference = 'Stop'

$target = Join-Path $env:LOCALAPPDATA 'TaskbarHw'
$exe = Join-Path $target 'TaskbarHw.exe'
New-Item -ItemType Directory -Path $target -Force | Out-Null

# The running copy holds the image file, and its single-instance mutex must be
# released before the replacement starts, or the new process exits at once.
Get-Process TaskbarHw -ErrorAction SilentlyContinue | Stop-Process -Force
$deadline = (Get-Date).AddSeconds(10)
while ((Get-Process TaskbarHw -ErrorAction SilentlyContinue) -and (Get-Date) -lt $deadline) {
  Start-Sleep -Milliseconds 150
}
Start-Sleep -Milliseconds 300

Copy-Item -LiteralPath $Source -Destination $exe -Force
"installed: $exe"

if (-not $NoAutostart) {
  $runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
  New-Item -Path $runKey -Force | Out-Null
  Set-ItemProperty -Path $runKey -Name 'TaskbarHw' -Value ('"' + $exe + '"')
  "autostart: $((Get-ItemProperty -Path $runKey -Name TaskbarHw).TaskbarHw)"
}

if (-not $NoStart) {
  # Launch through the shell so the process gets the interactive user token
  # rather than inheriting this shell's sandbox.
  for ($attempt = 1; $attempt -le 3; $attempt++) {
    Start-Process -FilePath "$env:WINDIR\explorer.exe" -ArgumentList ('"' + $exe + '"')
    Start-Sleep -Seconds 2
    $proc = Get-Process TaskbarHw -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($proc) { "running: pid=$($proc.Id) (attempt $attempt)"; break }
    "launch attempt $attempt did not stay up; retrying"
  }
  if (-not $proc) { "NOT running" }
}
