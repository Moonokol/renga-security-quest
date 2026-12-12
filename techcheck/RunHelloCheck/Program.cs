// Тот же код, что в SMP-скрипте Hello.button/script.cs, но запускается
// отдельной .NET 8 программой и подключается к УЖЕ запущенной Renga по COM.
// Модель только читается (GetObjects) — транзакции не нужны.
using System.Runtime.InteropServices;

try
{
    var app = new Renga.Application(); // attach к работающему экземпляру Renga
    var v = app.Version;               // ProductVersion: Major, Minor, BuildNumber, Patch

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
