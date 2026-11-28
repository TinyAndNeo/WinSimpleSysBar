param(
  [string]$OutDir
)
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
if (-not $OutDir) { $OutDir = Join-Path $root 'dist' }
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir | Out-Null }

$csc = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "csc.exe not found at $csc (Windows .NET Framework 4.x is required)" }

$exe = Join-Path $OutDir 'WinSimpleSysBar.exe'
$icon = Join-Path $root 'assets\app.ico'

& $csc /nologo /target:winexe /optimize+ /platform:anycpu `
  "/out:$exe" `
  "/win32icon:$icon" `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  (Join-Path $root 'src\AssemblyInfo.cs') `
  (Join-Path $root 'src\WinSimpleSysBar.cs')

if ($LASTEXITCODE -ne 0) { throw "compile failed ($LASTEXITCODE)" }
"built $exe ($((Get-Item $exe).Length) bytes)"
