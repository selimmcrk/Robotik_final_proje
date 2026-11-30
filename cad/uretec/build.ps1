# RobotKolUretec.exe derleme betigi (.NET Framework 4 csc + SolidWorks interop)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$redist = 'C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist'
$bin = Join-Path $here 'bin'
New-Item -ItemType Directory -Force $bin | Out-Null
foreach ($d in 'SolidWorks.Interop.sldworks.dll', 'SolidWorks.Interop.swconst.dll') {
    Copy-Item (Join-Path $redist $d) $bin -Force
}
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $csc /nologo /platform:x64 /target:exe /out:"$bin\RobotKolUretec.exe" `
    /r:"$bin\SolidWorks.Interop.sldworks.dll" /r:"$bin\SolidWorks.Interop.swconst.dll" `
    "$here\RobotKolUretec.cs"
if ($LASTEXITCODE -ne 0) { throw "Derleme basarisiz" }
Write-Output "Derlendi: $bin\RobotKolUretec.exe"
