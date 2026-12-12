# Renga SDK: Security Quest — архитектура решения

## Тип приложения
Standalone .NET 8 консольное приложение (exe), подключается к запущенному Renga через COM
(`new Renga.Application()`) либо само фоново открывает `.rnp`. Модули — общая библиотека
`RengaSecurity.Core` + тонкий CLI-раннер `RengaSecurity.Cli` + xUnit-проект в одном solution.

## Структура
```
hackaton/
  RengaSecurity.sln
  .env.example
  src/
    RengaSecurity.Core/
      Connector/  IRengaSession, RengaSession, ProjectBackup, RengaTransaction
      Audit/      ModelAuditor, AuditModels, AuditReportWriter
      Security/   Sha256Hasher, AesGcmCipher, EnvSecretsProvider, SecureLog
      Patching/   ModelPatcher, VulnerabilityPolicy
    RengaSecurity.Cli/            # exe-раннер команд
  tests/
    RengaSecurity.Tests/          # xUnit
  backups/                        # создаётся в рантайме
  test_data/                      # тестовая модель модели .rnp для аудита
```

## Схема
```mermaid
flowchart TD
    CLI[RengaSecurity.Cli console] --> Core
    subgraph Core[RengaSecurity.Core]
        Conn[connector: session plus backup plus transaction]
        Aud[auditor: обход объектов и отчёт]
        Sec[security: SHA-256 и AES-GCM]
        Patch[patching: транзакционный патч]
    end
    Conn -->|COM x64| Renga[Renga Application]
    Conn --> Backup[backups .rnp копии]
    Aud --> AuditJson[audit_report.json]
    Sec --> Hash[audit_report.json.sha256]
    Sec --> Env[.env переменные окружения]
    Tests[RengaSecurity.Tests xUnit] --> Core
```

## Подтверждённые интерфейсы Renga API (v2.51)
- Транзакции: `IProject.CreateOperation()`, `IOperation.Start()/Apply()/Rollback()`,
  `IProject.HasActiveOperation()`, `IProject.CreateOperationWithUndo(modelId)`.
- Обход объектов: `IModel.GetObjects()` -> `IModelObjectCollection` (`Count`, `GetByIndex`, `GetIds`).
- Объект: `IModelObject.Id/Name/ObjectType/UniqueId`, `GetProperties()` -> `IPropertyContainer`
  (`GetIds()`, `Get(guid)`), `IProperty.Type` + типизированные геттеры.
- Приложение: `IApplication.OpenProject()/Project/Visible/Quit()/LastError`,
  `IProject.Save()/SaveAs()`, `IApplication.GetMainWindowHandle()`.

## ГОСТ Р 56939-2024
- Валидация путей и входных данных (`Path.GetFullPath`, проверка расширения `.rnp`, запрет traversal).
- Ключи/пароли только из окружения (`.env`), без хардкода; строгая проверка длины ключа AES-256.
- Безопасная обработка исключений: `SecureException` логирует только сообщение без системных путей и секретов.
- Любая модификация модели — в транзакции, с предварительным бэкапом `.rnp`.

## Сборка
- `TargetFramework net8.0-windows`, `PlatformTarget x64`.
- Основной вариант: `<COMFileReference Include="RengaSDK/tlb/RengaCOMAPI.tlb" />` c
  `EmbedInteropTypes=False` (интероп-сборка генерируется при сборке).
- Альтернатива: ссылка на готовую интероп-сборку `lib/RengaCOMAPI.dll` (`<Reference>`).
- `Renga.NET8.PluginUtility.dll` — опционально (только для событий/плагина).
- Рантайм-требование: установленный Renga, зарегистрированный как COM local-server.
- Тестовая модель: `test_data/secret_object_mock.rnp` (сценарий с уязвимым «секретным» объектом).

## Расширяемость критериев «уязвимости» (модуль patching)
Точные критерии уязвимых объектов на момент старта неизвестны. Поэтому модуль patching
проектируется как независимый от критериев:
- `IVulnerabilityPolicy` — определяет, какие объекты считаются уязвимыми. Сейчас: базовая
  реализация `MarkerPropertyPolicy`, которая помечает объект уязвимым по свойству-маркеру
  (имя/значение задаётся через `.env`, без хардкода).
- `IVulnerabilityRemediation` — определяет, как объект «лечится» (заменить/обнулить свойство,
  изменить значение). Сейчас: `PropertyResetRemediation`.
- `ModelPatcher` — оркестратор: принимает policy + remediation, прогоняет отбор, а всю
  модификацию выполняет в одной транзакции с предварительным бэкапом `.rnp`.
Когда станут известны точные критерии задания, правка сводится к добавлению/замене одной
реализации `IVulnerabilityPolicy` (лежит в `Patching/VulnerabilityPolicy.cs`) и её регистрации
в CLI — транзакционная логика, бэкап, аудит и тесты остаются без изменений.

## Тестируемость
- Криптография (SHA-256, AES-GCM) — самодостаточные тесты без Renga.
- Транзакции/патч — через `IRengaSession`: in-memory mock для логики отката + интеграционные
  тесты, помечаемые Skip при недоступности COM Renga.
- Отбор уязвимых объектов тестируется на `IVulnerabilityPolicy` независимо от Renga
  (mock-объекты с свойствами), что позволяет менять критерии без переписывания тестов транзакций.
