/*
 * Tech check для хакатона Renga: плагин TechCheckHello (.NET 8).
 *
 * Добавляет на основную панель Renga кнопку "Hello World".
 * По нажатию (или программному IAction.Trigger) выполняется тестовый скрипт:
 * через подтверждённый API IUI.ShowMessageBox выводится "Hello, World!"
 * с версией Renga; результат дополнительно пишется в файл и в top-level
 * окно Win32 MessageBox (для надёжного скриншота при программном вызове).
 *
 * Плагин НЕ модифицирует BIM-модель, поэтому транзакции и резервная копия
 * .rnp не требуются (правило 3 из rule.zoocoderules применяется только
 * к модификациям модели).
 *
 * API сверен с RengaSDK:
 *  - Renga.IPlugin / Initialize / Stop  — Docs/how-to-implement-a-plugin.html
 *  - IUI.CreateActionWithId / GetAction — Docs/interface_i_u_i.html
 *  - IUI.ShowMessageBox(MessageIcon, title, text) — Docs/interface_i_u_i.html
 *  - Samples/C#/Net8Buttons — паттерн кнопки и ActionEventSource
 */

using System.Runtime.InteropServices;
using System.Text;

namespace ScriptManagerPlugin;

public sealed class ScriptManagerPlugin : Renga.IPlugin
{
    /// <summary>
    /// Фиксированный GUID действия "Hello World". CreateActionWithId (подтверждённый
    /// API IUI) позволяет затем получить это же действие из внешнего процесса через
    /// IUI.GetAction(HelloWorldActionId) и вызвать IAction.Trigger() — автоматический
    /// tech check без ручного клика по кнопке Qt-интерфейса Renga.
    /// </summary>
    public const string HelloWorldActionId = "7e6a3f10-2b4c-4d5e-8f90-1a2b3c4d5e6f";

    private Renga.Application? _app;
    private Renga.ActionEventSource? _helloWorldEventSource;
    private string? _pluginFolder;

    /// <summary>Вызывается Renga при загрузке плагина.</summary>
    public bool Initialize(string pluginFolder)
    {
        // Валидация входных данных (ГОСТ Р 56939-2024, правило 2).
        if (string.IsNullOrWhiteSpace(pluginFolder))
            return false;

        try
        {
            _pluginFolder = pluginFolder;
            _app = new Renga.Application();
            var ui = _app.UI;

            var action = ui.CreateActionWithId(Guid.Parse(HelloWorldActionId));
            action.DisplayName = "Hello World";
            action.ToolTip = "Tech check: выполнить тестовый скрипт Hello World";

            // Иконка кнопки (IUI.CreateImage / IImage.LoadFromFile — подтверждённый API).
            var iconPath = Path.Combine(pluginFolder, "hello_icon.png");
            if (File.Exists(iconPath))
            {
                var image = ui.CreateImage();
                image.LoadFromFile(iconPath);
                action.Icon = image;
            }

            _helloWorldEventSource = new Renga.ActionEventSource(action);
            _helloWorldEventSource.Triggered += (_, _) => RunHelloWorldScript();

            var panelExtension = ui.CreateUIPanelExtension();
            panelExtension.AddToolButton(action);
            ui.AddExtensionToPrimaryPanel(panelExtension);

            return true;
        }
        catch (COMException)
        {
            // Без утечки системных путей и деталей в UI/логи (правило 2).
            return false;
        }
    }

    /// <summary>Вызывается Renga при выгрузке плагина.</summary>
    public void Stop()
    {
        _helloWorldEventSource?.Dispose();
        _helloWorldEventSource = null;
        _app = null;
    }

    /// <summary>Тестовый скрипт «Hello World» для скриншота tech check.</summary>
    private void RunHelloWorldScript()
    {
        if (_app is null)
            return;

        try
        {
            var text = $"Hello, World!\n\nТестовый скрипт выполнен успешно.\nПлагин: TechCheckHello (.NET 8)\nRenga: {_app.ProductName} {_app.VersionS}";

            // Фиксация результата в файл (доказательство выполнения скрипта).
            if (!string.IsNullOrEmpty(_pluginFolder))
            {
                File.WriteAllText(
                    Path.Combine(_pluginFolder, "techcheck_hello_result.txt"),
                    text, Encoding.UTF8);
            }

            // Top-level окно с результатом — видно на скриншоте поверх Renga
            // даже при программном Trigger (модальное окно Renga может не
            // отображаться при вызове из внешнего COM-процесса).
            MessageBoxW(IntPtr.Zero, text, "TechCheckHello — Hello World", 0x40 /* MB_ICONINFORMATION */);

            _app.UI.ShowMessageBox(
                Renga.MessageIcon.MessageIcon_Info,
                "ScriptManagerPlugin — Tech Check",
                text);
        }
        catch (COMException)
        {
            // Ошибка COM не должна ронять Renga; детали не раскрываем.
        }
        catch (IOException)
        {
            // Папка плагина может быть недоступна для записи — не критично.
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
    private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);
}
