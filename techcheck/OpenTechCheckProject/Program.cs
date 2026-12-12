// Вспомогательная утилита tech check: создаёт новый проект в УЖЕ запущенной
// Renga (через COM), чтобы стала видна главная панель с кнопкой плагина
// "Hello World". Модель не модифицируется — транзакции не нужны.
using System.Runtime.InteropServices;

try
{
    var app = new Renga.Application(); // подключается к работающему экземпляру Renga
    app.Visible = true;

    if (!app.HasProject())
    {
        var result = app.CreateProject();
        if (result != 0)
        {
            Console.WriteLine("Не удалось создать проект (код " + result + "). Создайте проект вручную: Файл -> Создать.");
            return 1;
        }
    }

    Console.WriteLine("Проект открыт: " + app.ProductName + " " + app.VersionS);
    Console.WriteLine("SMP: на панели вкладка 'Test' -> кнопка 'Hello' (вывод в Окно сообщений Renga).");

    // Тот же вывод, что и в SMP-скрипте Hello.button/script.cs — в этой же
    // COM-сессии, где проект гарантированно открыт (модель только читается).
    var v = app.Version; // ProductVersion: Major, Minor, BuildNumber, Patch
    Console.WriteLine();
    Console.WriteLine("Hello World! Renga API подключен.");
    Console.WriteLine($"Stack: C# | Runtime: {RuntimeInformation.FrameworkDescription}");
    Console.WriteLine($"Renga Version: {v.Major}.{v.Minor}.{v.BuildNumber}");
    return 0;
}
catch (COMException)
{
    Console.WriteLine("Renga не запущена или COM недоступен. Запустите Renga и повторите.");
    return 1;
}
