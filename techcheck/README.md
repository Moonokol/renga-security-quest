# Tech check: ScriptManagerPlugin (SMP) для Renga

Tech check хакатона по официальной инструкции: плагин **ScriptManagerPlugin (SMP)**
со страницы <https://rg2bim.github.io/MySite/smp.html>
(репозиторий <https://github.com/RG2BIM/ScriptManagerPlugin>, релиз **v5.8**)
+ тестовый скрипт «Hello World», который выводит в консоль скриптов Renga
стек, версию .NET и версию Renga.

Основной проект `RengaSecurity` не затронут — всё лежит в `techcheck/`.

## Состав

| Путь | Назначение |
|---|---|
| `SMP/ScriptManagerPlugin.v5.8.7z` | Скачанный архив SMP v5.8 (GitHub Releases) |
| `SMP/extracted/` | Распакованный SMP + добавленный тестовый скрипт |
| `SMP/extracted/Scripts/Test.folder/Hello.button/script.cs` | Тестовый скрипт: Hello World + стек / .NET / Renga Version |
| `install_smp.cmd` | Установка SMP в `Plugins` Renga (от администратора) |
| `update_hello.cmd` | Обновление только `script.cs` в установленных `Plugins` (от администратора) |
| `OpenTechCheckProject/` | Утилита: создаёт проект в запущенной Renga по COM |
| `ScriptManagerPlugin/` | Самодельный минимальный плагин (первая итерация, оставлен как справка; в Renga НЕ установлен) |
| `install.cmd` | Установка самодельного плагина (не используется для официального tech check) |

## 1. .NET 8 SDK

Проверка: `dotnet --list-sdks` — должна быть версия 8.0.x.
Установлено: **8.0.428** (`winget install Microsoft.DotNet.SDK.8`).
Также установлен .NET 8 Desktop Runtime (`Microsoft.DotNet.DesktopRuntime.8`) —
без него Net8-плагины не загружаются («Inititialization for runtime config failed»).

## 2. Установка SMP

Архив скачан с GitHub Releases и распакован 7-Zip в `SMP/extracted/`.
Установка (закрыть Renga, запустить **от администратора**):

```cmd
techcheck\install_smp.cmd
```

Скрипт удаляет предыдущую версию и копирует SMP целиком в
`C:\Program Files\Renga Professional\Plugins\ScriptManagerPlugin\`
(dll, rndesc, Roslyn `Microsoft.CodeAnalysis*.dll`, `Scripts/` и др.).

## 3. Тестовый скрипт

Структура (суффиксы `.folder` / `.button` — convention SMP):

```
Plugins\ScriptManagerPlugin\Scripts\
  config.json                      -> { "Items": ["Test.folder"] }
  Test.folder\
    config.json                    -> { "Title": "Test", "Items": ["Hello.button"] }
    Hello.button\
      config.json                  -> { "Title": "Hello", "ToolTip": "Tech check: Hello World" }
      script.cs                    -> Hello World + Stack/Runtime + Renga Version
```

Содержимое `script.cs` (адаптация присланного кода под среду SMP):

```csharp
using System;
using System.Runtime.InteropServices;

var app = RengaApp;   // глобальный объект SMP; new Renga.Application() внутри плагина не создаём
var v = app.Version;  // ProductVersion: Major, Minor, BuildNumber, Patch (RengaSDK Docs)

Print("Hello World! Renga API подключен.");
Print($"Stack: C# | Runtime: {RuntimeInformation.FrameworkDescription}");
Print($"Renga Version: {v.Major}.{v.Minor}.{v.BuildNumber}");

```

Отличия от исходного примера (осознанные, «использовать с осторожностью»):
- `new Renga.Application()` заменён на глобальный `RengaApp` SMP — плагин уже работает
  внутри процесса Renga, повторное создание COM-объекта приложения избыточно;
- `Console.WriteLine` заменён на `Print(...)` — именно `Print` пишет в консоль
  скриптов / «Окно сообщений» Renga (стандартный stdout плагина не виден в UI);
- счётчик объектов модели убран по запросу — скрипт только читает версию приложения.

После правки скрипта в `SMP/extracted/` синхронизируйте его в установленные Plugins:
`techcheck\update_hello.cmd` (от администратора), затем перезапустите Renga.

> `Scripts/config.json` перечисляет отображаемые элементы — папка `Test.folder`
> добавлена в список `Items`, иначе SMP её не покажет.

## 4. Запуск и скриншот

1. Запустите Renga Professional (журнал: `Plugin 'Script Manager' is loaded successfully`).
2. Откройте/создайте проект (можно утилитой):
   ```cmd
   dotnet run --project techcheck\OpenTechCheckProject\OpenTechCheckProject.csproj -c Release
   ```
3. На верхней панели появится вкладка/меню **Test** с кнопкой **Hello**.
4. Нажмите **Hello** — в консоли скриптов / «Окне сообщений» Renga выведется:
   ```
   Hello World! Renga API подключен.
   Stack: C# | Runtime: .NET 8.0.x
   Renga Version: 9.4.34553
   ```
5. Сделайте скриншот окна Renga с вкладкой Test и сообщением (`Win + Shift + S`),
   сохраните как `techcheck/screenshot.png`.

## Диагностика

Журнал Renga: `%LOCALAPPDATA%\Renga Software\Renga Professional\AecApp.log`.
- «Inititialization for runtime config failed» → нет .NET 8 Desktop Runtime x64;
- плагин не виден → имя папки должно совпадать с именем `.rndesc`;
- кнопка не видна → нет открытого проекта либо папка не перечислена в `Scripts/config.json`.
