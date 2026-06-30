$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$bin = Join-Path $root "bin"
$out = Join-Path $bin "MonitorAltTab.exe"
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (-not (Test-Path -LiteralPath $csc)) {
    throw "C# compiler not found: $csc"
}

New-Item -ItemType Directory -Force -Path $bin | Out-Null

& $csc /nologo /warn:4 /target:winexe /out:$out `
    /reference:System.dll `
    /reference:System.Core.dll `
    /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll `
    "$root\src\Program.cs" `
    "$root\src\TrayAppContext.cs" `
    "$root\src\KeyboardHook.cs" `
    "$root\src\NativeMethods.cs" `
    "$root\src\WindowModels.cs" `
    "$root\src\WindowBoundsSelector.cs" `
    "$root\src\WindowFilter.cs" `
    "$root\src\WindowCycler.cs" `
    "$root\src\SwitchPlanner.cs" `
    "$root\src\AltTabSession.cs" `
    "$root\src\WindowIconReader.cs" `
    "$root\src\OverlayForm.cs" `
    "$root\src\WindowEnumerator.cs" `
    "$root\src\AltTabController.cs"

exit $LASTEXITCODE
