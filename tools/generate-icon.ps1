# Generates a multi-resolution PNG-based .ico for Taskflow.App.
# Uses System.Drawing (Windows-only) to render a rounded blue tile with a white checkmark.
param(
    [string]$OutputPath = "$PSScriptRoot\..\Taskflow.App\Assets\app.ico"
)

Add-Type -AssemblyName System.Drawing

$sizes = @(16, 24, 32, 48, 64, 128, 256)
$pngBlobs = @()

function New-IconBitmap([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.Clear([System.Drawing.Color]::Transparent)

    # Rounded rectangle background path
    $margin = [Math]::Max(1, [int]($size * 0.06))
    $rect = New-Object System.Drawing.Rectangle($margin, $margin, ($size - 2 * $margin), ($size - 2 * $margin))
    $radius = [int]($size * 0.22)
    $d = $radius * 2
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddArc($rect.X, $rect.Y, $d, $d, 180, 90)
    $path.AddArc($rect.Right - $d, $rect.Y, $d, $d, 270, 90)
    $path.AddArc($rect.Right - $d, $rect.Bottom - $d, $d, $d, 0, 90)
    $path.AddArc($rect.X, $rect.Bottom - $d, $d, $d, 90, 90)
    $path.CloseFigure()

    # Vertical gradient (PrimaryColor -> PrimaryHoverColor)
    $c1 = [System.Drawing.Color]::FromArgb(255, 37, 99, 235)   # #2563EB
    $c2 = [System.Drawing.Color]::FromArgb(255, 29, 78, 216)   # #1D4ED8
    $brush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($rect, $c1, $c2, 90.0)
    $g.FillPath($brush, $path)

    # White checkmark
    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, [Math]::Max(1.5, $size * 0.11))
    $pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    $p1 = New-Object System.Drawing.PointF([single]($size * 0.30), [single]($size * 0.52))
    $p2 = New-Object System.Drawing.PointF([single]($size * 0.44), [single]($size * 0.66))
    $p3 = New-Object System.Drawing.PointF([single]($size * 0.71), [single]($size * 0.36))
    $pts = [System.Drawing.PointF[]]@($p1, $p2, $p3)
    $g.DrawLines($pen, $pts)

    $pen.Dispose()
    $brush.Dispose()
    $path.Dispose()
    $g.Dispose()
    return $bmp
}

foreach ($s in $sizes) {
    $bmp = New-IconBitmap $s
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngBlobs += , ($ms.ToArray())
    $ms.Dispose()
    $bmp.Dispose()
}

# Build ICO container with PNG-compressed images
$dir = [System.IO.Path]::GetDirectoryName($OutputPath)
if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }

$fs = [System.IO.File]::Open($OutputPath, [System.IO.FileMode]::Create)
$bw = New-Object System.IO.BinaryWriter($fs)

$count = $pngBlobs.Count
$bw.Write([UInt16]0)      # reserved
$bw.Write([UInt16]1)      # type: icon
$bw.Write([UInt16]$count) # number of images

$offset = 6 + (16 * $count)
for ($i = 0; $i -lt $count; $i++) {
    $size = $sizes[$i]
    $blob = $pngBlobs[$i]
    $wh = if ($size -ge 256) { 0 } else { $size }
    $bw.Write([Byte]$wh)        # width
    $bw.Write([Byte]$wh)        # height
    $bw.Write([Byte]0)          # color palette
    $bw.Write([Byte]0)          # reserved
    $bw.Write([UInt16]1)        # color planes
    $bw.Write([UInt16]32)       # bits per pixel
    $bw.Write([UInt32]$blob.Length)
    $bw.Write([UInt32]$offset)
    $offset += $blob.Length
}
foreach ($blob in $pngBlobs) { $bw.Write($blob) }

$bw.Flush(); $bw.Close(); $fs.Close()
Write-Host "Icon written to $OutputPath ($count sizes)"
