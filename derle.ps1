# Sandpop.cs dosyasini Windows ile gelen derleyiciyle Sandpop.exe yapar.
$ErrorActionPreference = 'Stop'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$ortak = '/nologo', '/codepage:65001', '/optimize+', '/target:winexe', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll'
$ico = "$PSScriptRoot\Sandpop.ico"

if (-not (Test-Path $ico)) {
    # Simge, uygulamanin kendi cizim koduyla uretilir.
    $gecici = Join-Path $env:TEMP "Sandpop_$PID.exe"
    & $csc $ortak "/out:$gecici" "$PSScriptRoot\Sandpop.cs"
    if ($LASTEXITCODE) { exit 1 }
    Add-Type -AssemblyName System.Drawing
    $asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($gecici))
    Remove-Item $gecici
    $kucuk = $asm.GetType('Cizici')::Ciz($asm.GetType('Tema')::Hepsi[0], 0.6, 300, 'Akiyor', 0, 1)
    $buyuk = New-Object Drawing.Bitmap 256, 256
    $g = [Drawing.Graphics]::FromImage($buyuk)
    $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
    $g.DrawImage($kucuk, 0, 0, 256, 256)
    $ms = New-Object IO.MemoryStream
    $buyuk.Save($ms, [Drawing.Imaging.ImageFormat]::Png)
    $w = New-Object IO.BinaryWriter ([IO.File]::Create($ico))
    $w.Write([byte[]](0,0,1,0,1,0, 0,0,0,0,1,0,32,0)); $w.Write([int]$ms.Length); $w.Write([int]22); $w.Write($ms.ToArray())
    $w.Close()
}

& $csc $ortak "/win32icon:$ico" "/out:$PSScriptRoot\Sandpop.exe" "$PSScriptRoot\Sandpop.cs"
if ($LASTEXITCODE) { exit 1 }
'Sandpop.exe hazir.'
