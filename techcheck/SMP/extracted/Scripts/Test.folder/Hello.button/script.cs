using System;
using System.Runtime.InteropServices;

// Tech check: стек, версия .NET и версия Renga в консоли скриптов Renga.
// RengaApp — глобальный объект SMP (подключение к текущему экземпляру Renga),
// new Renga.Application() внутри плагина не создаём.
var app = RengaApp;
var v = app.Version; // ProductVersion: Major, Minor, BuildNumber, Patch (сверено с RengaSDK Docs)

Print("Hello World! Renga API подключен.");
Print($"Stack: C# | Runtime: {RuntimeInformation.FrameworkDescription}");
Print($"Renga Version: {v.Major}.{v.Minor}.{v.BuildNumber}");
