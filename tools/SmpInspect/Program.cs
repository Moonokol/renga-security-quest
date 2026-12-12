// Диагностика SMP: перечисляет типы/методы плагина (поиск схемы GUID кнопок)
// и, в режиме trigger, подключается к работающей Renga и вызывает IAction.Trigger
// для действия с указанным GUID (подтверждённый API: IUI.GetAction(Guid), IAction.Trigger).
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;

var smpDir = @"C:\Program Files\Renga Professional\Plugins\ScriptManagerPlugin";

if (args.Length > 0 && args[0] == "types")
{
    var alc = new AssemblyLoadContext("smp", isCollectible: true);
    alc.Resolving += (context, name) =>
    {
        var candidate = Path.Combine(smpDir, name.Name + ".dll");
        if (File.Exists(candidate))
        {
            return context.LoadFromAssemblyPath(candidate);
        }

        var rengaCandidate = Path.Combine(@"C:\Program Files\Renga Professional", name.Name + ".dll");
        return File.Exists(rengaCandidate) ? context.LoadFromAssemblyPath(rengaCandidate) : null;
    };

    var assembly = alc.LoadFromAssemblyPath(Path.Combine(smpDir, "ScriptManagerPlugin.dll"));

    Type?[] types;
    try
    {
        types = assembly.GetTypes();
    }
    catch (ReflectionTypeLoadException exception)
    {
        types = exception.Types;
    }

    foreach (var type in types)
    {
        if (type is null)
        {
            continue;
        }

        MethodInfo[] methods;
        try
        {
            methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static |
                                      BindingFlags.Public | BindingFlags.NonPublic |
                                      BindingFlags.DeclaredOnly);
        }
        catch
        {
            continue;
        }

        foreach (var method in methods)
        {
            if (method.Name.Contains("Action", StringComparison.OrdinalIgnoreCase) ||
                method.Name.Contains("Button", StringComparison.OrdinalIgnoreCase) ||
                method.Name.Contains("Guid", StringComparison.OrdinalIgnoreCase) ||
                method.Name.Contains("Trigger", StringComparison.OrdinalIgnoreCase))
            {
                var parameters = string.Join(",", method.GetParameters().Select(p => p.ParameterType.Name));
                Console.WriteLine($"{type.FullName} :: {method.Name}({parameters})");
            }
        }
    }

    return 0;
}

if (args.Length > 0 && args[0] == "il")
{
    // Разбор IL метода CreateActionFromButtonFolder: ищем схему вычисления GUID действия.
    var alc = new AssemblyLoadContext("smp-il", isCollectible: true);
    alc.Resolving += (context, name) =>
    {
        var candidate = Path.Combine(smpDir, name.Name + ".dll");
        if (File.Exists(candidate))
        {
            return context.LoadFromAssemblyPath(candidate);
        }

        var rengaCandidate = Path.Combine(@"C:\Program Files\Renga Professional", name.Name + ".dll");
        return File.Exists(rengaCandidate) ? context.LoadFromAssemblyPath(rengaCandidate) : null;
    };

    var assembly = alc.LoadFromAssemblyPath(Path.Combine(smpDir, "ScriptManagerPlugin.dll"));
    var type = assembly.GetType("ScriptManagerPlugin.ScriptManager")!;
    var module = type.Module;

    foreach (var methodName in new[] { "CreateActionFromButtonFolder", "ProcessActions" })
    {
        var method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Static |
                                               BindingFlags.Public | BindingFlags.NonPublic)!;
        var body = method.GetMethodBody()!;
        var il = body.GetILAsByteArray()!;
        Console.WriteLine($"=== {methodName} (IL {il.Length} bytes) ===");

        for (var i = 0; i < il.Length;)
        {
            var op = il[i++];
            if (op == 0x72) // ldstr
            {
                var token = BitConverter.ToInt32(il, i);
                i += 4;
                try
                {
                    Console.WriteLine($"  ldstr \"{module.ResolveString(token)}\"");
                }
                catch
                {
                    Console.WriteLine($"  ldstr <token {token:X8}>");
                }
            }
            else if (op == 0x28 || op == 0x6F) // call / callvirt
            {
                var token = BitConverter.ToInt32(il, i);
                i += 4;
                try
                {
                    var target = module.ResolveMethod(token);
                    Console.WriteLine($"  call {target?.DeclaringType?.Name}.{target?.Name}");
                }
                catch
                {
                    Console.WriteLine($"  call <token {token:X8}>");
                }
            }
            else if (op == 0xFE)
            {
                i++; // двухбайтовые опкоды без операндов (упрощённо)
            }
            else if (op is 0x2B or 0x2C or 0x2D or 0x2E or 0x2F or 0x30 or 0x31 or 0x32 or 0x33 or 0x34 or 0x35 or 0x36 or 0x37)
            {
                i++; // short branch
            }
            else if (op is 0x38 or 0x39 or 0x3A or 0x3B or 0x3C or 0x3D or 0x3E or 0x3F or 0x40 or 0x41 or 0x42 or 0x43 or 0x44)
            {
                i += 4; // long branch
            }
            else if (op is 0x20 or 0x22)
            {
                i += 4; // ldc.i4 / ldc.r4
            }
            else if (op is 0x21 or 0x23)
            {
                i += 8;
            }
            else if (op is 0x71 or 0x73 or 0x74 or 0x75 or 0x7B or 0x7C or 0x7D or 0x7E or 0x7F or 0x80 or 0x8C or 0x8D or 0xA3 or 0xA4 or 0xA5 or 0xD0 or 0x79 or 0x7A or 0x81 or 0x82 or 0x83 or 0x84 or 0x85 or 0x86 or 0x87 or 0x88 or 0x89 or 0x8A or 0x8B or 0x8E or 0x8F or 0x90 or 0x91 or 0x92 or 0x93 or 0x94 or 0x95 or 0x96 or 0x97 or 0x98 or 0x99 or 0x9A or 0x9B or 0x9C or 0x9D or 0x9E or 0x9F or 0xA0 or 0xA1 or 0xA2 or 0xC2 or 0xC6 or 0xD1 or 0xD2 or 0xD3 or 0xD4 or 0xD5 or 0xD6 or 0xD7 or 0xD8 or 0xD9 or 0xDA or 0xDB or 0xDC or 0xDD or 0xDE or 0xDF or 0xE0)
            {
                // операнды 4 байта (упрощённая таблица; для диагностики достаточно)
                if (op is 0x71 or 0x73 or 0x74 or 0x75 or 0x7B or 0x7C or 0x7D or 0x7E or 0x7F or 0x80 or 0x8C or 0x8D or 0xA3 or 0xA4 or 0xA5 or 0xD0 or 0x79 or 0xDD)
                {
                    i += 4;
                }
            }
            else if (op is 0x0E or 0x0F or 0x10 or 0x11 or 0x12 or 0x13 or 0x1F or 0x2B)
            {
                i++; // short operand
            }
        }
    }

    return 0;
}

if (args.Length > 0 && args[0] == "actions")
{
    // Перечисляет действия Renga, перебирая id 1..N через подтверждённый IUI.GetAction(Guid).
    var app = new Renga.Application();
    var max = args.Length > 1 && int.TryParse(args[1], out var m) ? m : 300;
    for (var i = 1; i <= max; i++)
    {
        var bytes = new byte[16];
        BitConverter.GetBytes(i).CopyTo(bytes, 0);
        var id = new Guid(bytes);
        try
        {
            var action = app.UI.GetAction(id);
            if (action is null)
            {
                continue;
            }

            Console.WriteLine($"id={i} guid={id:D} name='{action.DisplayName}' tooltip='{action.ToolTip}'");
        }
        catch (COMException)
        {
            // Действия с таким id нет.
        }
        catch (NullReferenceException)
        {
            // COM-обёртка может вернуть null вместо ошибки.
        }
    }

    return 0;
}

if (args.Length > 1 && args[0] == "trigger" && Guid.TryParse(args[1], out var actionId))
{
    try
    {
        var app = new Renga.Application();
        app.Visible = true;
        var action = app.UI.GetAction(actionId);
        Console.WriteLine($"Action: '{action.DisplayName}' (enabled={action.Enabled})");
        action.Trigger();
        Console.WriteLine("[OK] Triggered.");
        return 0;
    }
    catch (COMException exception)
    {
        Console.WriteLine($"[ERROR] COM: 0x{exception.HResult:X8}");
        return 1;
    }
}

Console.WriteLine("Usage: smp_inspect types | smp_inspect trigger <guid>");
return 1;
