$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$bin = Join-Path $root "bin"
$out = Join-Path $bin "MonitorAltTab.Tests.exe"
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (-not (Test-Path -LiteralPath $csc)) {
    throw "C# compiler not found: $csc"
}

New-Item -ItemType Directory -Force -Path $bin | Out-Null

& $csc /nologo /warn:4 /target:exe /out:$out `
    "$root\tests\MonitorAltTab.Tests.cs" `
    "$root\src\WindowModels.cs" `
    "$root\src\WindowBoundsSelector.cs" `
    "$root\src\WindowFilter.cs" `
    "$root\src\WindowCycler.cs" `
    "$root\src\SwitchPlanner.cs" `
    "$root\src\AltTabSession.cs"

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

& $out
exit $LASTEXITCODE
