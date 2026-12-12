@echo off
rem ============================================================
rem  Tech check: установка плагина ScriptManagerPlugin в Renga.
rem  Запускать ОТ ИМЕНИ АДМИНИСТРАТОРА (запись в Program Files).
rem ============================================================
setlocal

set "SRC=%~dp0ScriptManagerPlugin\bin\Release"
set "RENGA=C:\Program Files\Renga Professional"
set "DEST=%RENGA%\Plugins\ScriptManagerPlugin"

if not exist "%SRC%\ScriptManagerPlugin.dll" (
  echo [ERROR] Плагин не собран. Выполните:
  echo   dotnet build techcheck\ScriptManagerPlugin\ScriptManagerPlugin.csproj -c Release
  exit /b 1
)

if not exist "%RENGA%" (
  echo [ERROR] Renga не найдена в "%RENGA%". Поправьте переменную RENGA.
  exit /b 1
)

mkdir "%DEST%" 2>nul
copy /y "%SRC%\ScriptManagerPlugin.dll"                "%DEST%\" >nul || goto :err
copy /y "%SRC%\ScriptManagerPlugin.rndesc"             "%DEST%\" >nul || goto :err
copy /y "%SRC%\ScriptManagerPlugin.deps.json"          "%DEST%\" >nul || goto :err
copy /y "%SRC%\ScriptManagerPlugin.runtimeconfig.json" "%DEST%\" >nul || goto :err
copy /y "%SRC%\Interop.Renga.dll"                      "%DEST%\" >nul || goto :err
copy /y "%SRC%\Renga.NET8.PluginUtility.dll"           "%DEST%\" >nul || goto :err
copy /y "%SRC%\hello_icon.png"                         "%DEST%\" >nul || goto :err

echo [OK] Плагин установлен: "%DEST%"
echo Перезапустите Renga - на главной панели появится кнопка "Hello World".
exit /b 0

:err
echo [ERROR] Не удалось скопировать файлы. Запустите скрипт от имени администратора.
exit /b 1
