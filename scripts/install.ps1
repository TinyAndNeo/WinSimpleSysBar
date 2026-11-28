param(
  [string]$Source = (Join-Path (Split-Path -Parent $PSScriptRoot) 'dist\WinSimpleSysBar.exe'),
  [switch]$NoAutostart,
  [switch]$NoStart
)
$ErrorActionPreference = 'Stop'

$target = Join-Path $env:LOCALAPPDATA 'WinSimpleSysBar'
$exe = Join-Path $target 'WinSimpleSysBar.exe'
New-Item -ItemType Directory -Path $target -Force | Out-Null

# The running copy holds the image file, and its single-instance mutex must be
# released before the replacement starts, or the new process exits at once.
Get-Process WinSimpleSysBar -ErrorAction SilentlyContinue | Stop-Process -Force
$deadline = (Get-Date).AddSeconds(10)
while ((Get-Process WinSimpleSysBar -ErrorAction SilentlyContinue) -and (Get-Date) -lt $deadline) {
  Start-Sleep -Milliseconds 150
}
Start-Sleep -Milliseconds 300

# Migrate from the pre-rename build (TaskbarHw): stop it and drop its leftovers.
Get-Process TaskbarHw -ErrorAction SilentlyContinue | Stop-Process -Force
foreach ($legacy in @((Join-Path $env:LOCALAPPDATA 'TaskbarHw'), (Join-Path $env:APPDATA 'TaskbarHw'))) {
  if (Test-Path $legacy) {
    Remove-Item -LiteralPath $legacy -Recurse -Force -ErrorAction SilentlyContinue
    "removed legacy: $legacy"
  }
}
Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'TaskbarHw' -ErrorAction SilentlyContinue

Copy-Item -LiteralPath $Source -Destination $exe -Force
"installed: $exe"

if (-not $NoAutostart) {
  $runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
  New-Item -Path $runKey -Force | Out-Null
  Set-ItemProperty -Path $runKey -Name 'WinSimpleSysBar' -Value ('"' + $exe + '"')
  "autostart: $((Get-ItemProperty -Path $runKey -Name WinSimpleSysBar).WinSimpleSysBar)"
}

if (-not $NoStart) {
  # Launch through the shell so the process gets the interactive user token
  # rather than inheriting this shell's sandbox.
  for ($attempt = 1; $attempt -le 3; $attempt++) {
    Start-Process -FilePath "$env:WINDIR\explorer.exe" -ArgumentList ('"' + $exe + '"')
    Start-Sleep -Seconds 2
    $proc = Get-Process WinSimpleSysBar -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($proc) { "running: pid=$($proc.Id) (attempt $attempt)"; break }
    "launch attempt $attempt did not stay up; retrying"
  }
  if (-not $proc) { "NOT running" }
}
