// Tech check: открывает модель .rnp в ВИДИМОЙ Renga, автоматически выполняет
// тестовый скрипт "Hello World" плагина ScriptManagerPlugin (Tech Check) через
// подтверждённый API IUI.GetAction(Guid) + IAction.Trigger() и держит окно
// открытым заданное время для снятия скриншотов.
// Модель только читается — транзакции и резервная копия не требуются.
using System.Runtime.InteropServices;

var projectPath = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.GetFullPath("true_data/security_audit_model.rnp");

var holdSeconds = args.Length > 1 && int.TryParse(args[1], out var parsed) ? parsed : 180;

// GUID действия из techcheck/ScriptManagerPlugin/ScriptManagerPlugin.cs
// (CreateActionWithId — детерминированный идентификатор, в отличие от CreateAction).
const string HelloActionId = "7e6a3f10-2b4c-4d5e-8f90-1a2b3c4d5e6f";
const string DialogTitle = "TechCheckHello — Hello World";

if (!File.Exists(projectPath))
{
    Console.WriteLine("[ERROR] Файл модели не найден.");
    return 1;
}

Renga.Application? app = null;
try
{
    app = new Renga.Application();
    app.Visible = true;

    var result = app.OpenProject(projectPath);
    if (result != 0)
    {
        Console.WriteLine($"[ERROR] Renga не смогла открыть проект (код {result}).");
        return 1;
    }

    Console.WriteLine($"[OK] Модель открыта: {app.ProductName} {app.VersionS}");
    Console.WriteLine($"[OK] Объектов в модели: {app.Project.Model.GetObjects().Count}");
    Console.WriteLine($"Окно открыто. Скриншот 1 можно снимать сразу; Hello World будет вызван через 8 секунд, окно держится {holdSeconds} с.");

    // Даём Renga время загрузить плагины и отрисовать интерфейс.
    Thread.Sleep(8000);

    // Trigger блокируется, пока модальное окно ShowMessageBox открыто,
    // поэтому вызываем его из фонового потока: основной поток в это время
    // держит окно для скриншота 2, затем закрывает диалог через WM_CLOSE.
    var triggerThread = new Thread(() =>
    {
        try
        {
            var localApp = new Renga.Application(); // attach к тому же экземпляру
            var action = localApp.UI.GetAction(Guid.Parse(HelloActionId));
            if (action is null)
            {
                Console.WriteLine("[ERROR] Действие Hello World не найдено (плагин не загружен?).");
                return;
            }

            Console.WriteLine($"[OK] Действие найдено: '{action.DisplayName}'. Выполняем скрипт Hello World...");
            action.Trigger();
            Console.WriteLine("[OK] Скрипт Hello World выполнен, диалог закрыт.");
            GC.KeepAlive(localApp);
        }
        catch (COMException exception)
        {
            Console.WriteLine($"[ERROR] COM: 0x{exception.HResult:X8}");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("[ERROR] Действие Hello World не найдено (плагин не загружен?).");
        }
    });
    triggerThread.IsBackground = true;
    triggerThread.Start();

    for (var i = 0; i < holdSeconds; i++)
    {
        Thread.Sleep(1000);
        GC.KeepAlive(app);
    }

    // Закрываем модальный диалог Hello World (если ещё открыт), чтобы Trigger вернулся.
    var dialog = NativeMethods.FindWindowW(null, DialogTitle);
    if (dialog != IntPtr.Zero)
    {
        NativeMethods.PostMessageW(dialog, 0x0010 /* WM_CLOSE */, IntPtr.Zero, IntPtr.Zero);
        Console.WriteLine("[OK] Диалог Hello World закрыт (WM_CLOSE).");
    }

    triggerThread.Join(5000);
    return 0;
}
catch (COMException)
{
    Console.WriteLine("[ERROR] Renga недоступна через COM.");
    return 1;
}
finally
{
    if (app is not null)
    {
        try
        {
            app.Quit();
        }
        catch (COMException)
        {
            // Сервер мог уже закрыться.
        }
    }
}

// P/Invoke для закрытия модального диалога Qt по заголовку окна.
internal static class NativeMethods
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "FindWindowW")]
    public static extern IntPtr FindWindowW(string? lpClassName, string? lpWindowName);

    [DllImport("user32.dll", EntryPoint = "PostMessageW")]
    public static extern bool PostMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
}
