# Установка плагина TechCheckHello (Hello World с фиксированным GUID действия)
# в папку плагинов Renga. Требует прав администратора (Program Files).
$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot 'ScriptManagerPlugin\bin\Release'
$dst = 'C:\Program Files\Renga Professional\Plugins\TechCheckHello'

New-Item -ItemType Directory -Force -Path $dst | Out-Null
# Очищаем прошлую установку (старые ScriptManagerPlugin.* файлы).
Get-ChildItem $dst -File | Remove-Item -Force
Get-ChildItem $src -File | Where-Object { $_.Extension -ne '.pdb' } | ForEach-Object {
    Copy-Item $_.FullName $dst -Force
}
# По документации Renga SDK имя .rndesc должно совпадать с именем папки плагина.
Copy-Item (Join-Path $dst 'ScriptManagerPlugin.rndesc') (Join-Path $dst 'TechCheckHello.rndesc') -Force
Remove-Item (Join-Path $dst 'ScriptManagerPlugin.rndesc') -Force
Write-Output "[OK] Установлено в: $dst"
Get-ChildItem $dst | Select-Object -ExpandProperty Name
