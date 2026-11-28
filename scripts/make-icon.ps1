Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent $PSScriptRoot
$outPath = Join-Path $root 'assets\app.ico'
$sizes = @(16, 24, 32, 48, 64, 128, 256)

function New-GaugeBitmap([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.Clear([System.Drawing.Color]::Transparent)

    # Draw on a 256-unit design and scale down, so every size shares the shape.
    $scale = $size / 256.0
    $g.ScaleTransform($scale, $scale)

    $arcColor = [System.Drawing.Color]::FromArgb(255, 74, 125, 190)
    $needleColor = [System.Drawing.Color]::FromArgb(255, 224, 163, 46)
    $tickColor = [System.Drawing.Color]::FromArgb(255, 167, 178, 191)

    # Dial arc: centre (128,168), radius 74, from 180 to 360 degrees.
    $penWidth = [Math]::Max(18.0, 256.0 / 14.0)
    $arcPen = New-Object System.Drawing.Pen($arcColor, $penWidth)
    $arcPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $arcPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $g.DrawArc($arcPen, 54, 94, 148, 148, 180, 180)
    $arcPen.Dispose()

    # Three outer ticks: 135, 90 and 45 degrees.
    $tickPen = New-Object System.Drawing.Pen($tickColor, [Math]::Max(9.0, 256.0 / 28.0))
    $tickPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $tickPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    foreach ($deg in 135, 90, 45) {
        $rad = $deg * [Math]::PI / 180.0
        $x1 = 128 + [Math]::Cos($rad) * 88
        $y1 = 168 - [Math]::Sin($rad) * 88
        $x2 = 128 + [Math]::Cos($rad) * 104
        $y2 = 168 - [Math]::Sin($rad) * 104
        $g.DrawLine($tickPen, [float]$x1, [float]$y1, [float]$x2, [float]$y2)
    }
    $tickPen.Dispose()

    # Needle pointing up-right, then the hub.
    $needlePen = New-Object System.Drawing.Pen($needleColor, [Math]::Max(16.0, 256.0 / 16.0))
    $needlePen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $needlePen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $angle = 50 * [Math]::PI / 180.0
    $g.DrawLine($needlePen, 128, 168, [float](128 + [Math]::Cos($angle) * 62), [float](168 - [Math]::Sin($angle) * 62))
    $needlePen.Dispose()

    $hub = New-Object System.Drawing.SolidBrush($arcColor)
    $g.FillEllipse($hub, 112, 152, 32, 32)
    $hub.Dispose()

    $g.Dispose()
    return $bmp
}

$images = @()
foreach ($size in $sizes) {
    $bmp = New-GaugeBitmap $size
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    $images += , @{ Size = $size; Bytes = $ms.ToArray() }
    $ms.Dispose()
}

$out = New-Object System.IO.MemoryStream
$writer = New-Object System.IO.BinaryWriter($out)
$writer.Write([UInt16]0)                  # reserved
$writer.Write([UInt16]1)                  # type: icon
$writer.Write([UInt16]$images.Count)
$offset = 6 + 16 * $images.Count
foreach ($image in $images) {
    $dim = if ($image.Size -ge 256) { 0 } else { $image.Size }
    $writer.Write([byte]$dim)
    $writer.Write([byte]$dim)
    $writer.Write([byte]0)                # palette
    $writer.Write([byte]0)                # reserved
    $writer.Write([UInt16]1)              # colour planes
    $writer.Write([UInt16]32)             # bits per pixel
    $writer.Write([UInt32]$image.Bytes.Length)
    $writer.Write([UInt32]$offset)
    $offset += $image.Bytes.Length
}
foreach ($image in $images) { $writer.Write([byte[]]$image.Bytes) }
$writer.Flush()
[System.IO.File]::WriteAllBytes($outPath, $out.ToArray())
$writer.Dispose(); $out.Dispose()

"wrote $outPath ($((Get-Item $outPath).Length) bytes, $($images.Count) sizes)"
