# Скриншот окна Renga с открытой моделью security_audit_model (tech check 1).
# Выводит окно на передний план и снимает его клиентскую область вместе с рамкой.
param(
    [string]$TitlePattern = 'security_audit_model - Renga',
    [string]$OutFile = "$PSScriptRoot\screenshots\techcheck_1_renga_model.png"
)

Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class Win32Cap {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int n);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
}
"@

$proc = Get-Process Renga -ErrorAction SilentlyContinue |
    Where-Object { $_.MainWindowTitle -like "*$TitlePattern*" } |
    Select-Object -First 1

if (-not $proc) {
    Write-Output "[ERROR] Окно Renga с '$TitlePattern' не найдено."
    exit 1
}

$h = $proc.MainWindowHandle
[Win32Cap]::ShowWindow($h, 9) | Out-Null   # SW_RESTORE
[Win32Cap]::SetForegroundWindow($h) | Out-Null
Start-Sleep -Milliseconds 1200

$rect = New-Object Win32Cap+RECT
[Win32Cap]::GetWindowRect($h, [ref]$rect) | Out-Null
$w = $rect.R - $rect.L
$hh = $rect.B - $rect.T

$bmp = New-Object System.Drawing.Bitmap $w, $hh
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.CopyFromScreen($rect.L, $rect.T, 0, 0, (New-Object System.Drawing.Size($w, $hh)))

New-Item -ItemType Directory -Force -Path (Split-Path $OutFile) | Out-Null
$bmp.Save($OutFile, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()
Write-Output "[OK] Screenshot saved: $OutFile ($w x $hh), window: $($proc.MainWindowTitle)"
