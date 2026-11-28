param([string]$Out = "$env:TEMP\taskbar-shot.png", [int]$Height = 90, [int]$FromBottom = 0)
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class ShotDpi {
  [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr ctx);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  public static void Enable() {
    try { if (SetProcessDpiAwarenessContext(new IntPtr(-4))) return; } catch { }
    try { SetProcessDPIAware(); } catch { }
  }
}
'@
[ShotDpi]::Enable() | Out-Null
$bounds = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
$h = [Math]::Min($Height, $bounds.Height)
$y = $bounds.Height - $h - $FromBottom
$bmp = New-Object System.Drawing.Bitmap($bounds.Width, $h)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen(0, $y, 0, 0, (New-Object System.Drawing.Size($bounds.Width, $h)))
$g.Dispose()
$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
"saved $Out ($($bounds.Width)x$h from y=$y)"
