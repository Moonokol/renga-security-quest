# Renga SDK: Security Quest — решение

Решение хакатона по информационной безопасности и безопасной разработке
(ГОСТ Р 56939-2024): аудит BIM-модели Renga, защищённый от подмены отчёт и
безопасный модуль устранения уязвимостей.

Стек: **C# / .NET 8**, Renga COM API (Renga Professional 9.4), xUnit.
Рабочая модель: `true_data/security_audit_model.rnp`.

## Структура решения

| Проект | Назначение |
|---|---|
| `src/RengaSecurity.Core` | Ядро: коннектор, аудитор, отчёт, безопасность, исправление, валидаторы |
| `src/RengaSecurity.Cli` | CLI `rengasec` — все команды этапов 1–4 и бонусов |
| `tests/RengaSecurity.Tests` | 61 автотест xUnit (без установленной Renga, на фейках) |
| `tools/ProbeModel` | Диагностический зонд модели (только чтение) |
| `techcheck/` | Материалы обязательного Tech Check (ScriptManagerPlugin, Hello World) |
| `artifacts/` | Артефакты аудита: отчёты `.json` + `.sha256`, резервные копии `.rnp` |
| `logs/` | Логи выполнения всех команд сквозного прогона |

Ключевые модули ядра:

- **Connector** — [`RengaSession`](src/RengaSecurity.Core/Connector/RengaSession.cs),
  [`RengaModelAccessor`](src/RengaSecurity.Core/Connector/RengaModelAccessor.cs),
  [`RengaTransaction`](src/RengaSecurity.Core/Connector/RengaTransaction.cs),
  [`ProjectBackup`](src/RengaSecurity.Core/Connector/ProjectBackup.cs).
- **Audit** — [`ModelAuditor`](src/RengaSecurity.Core/Audit/ModelAuditor.cs) (этапы 1–2),
  [`PropertyResolver`](src/RengaSecurity.Core/Audit/PropertyResolver.cs),
  [`AuditReportWriter`](src/RengaSecurity.Core/Audit/AuditReportWriter.cs).
- **Report** — [`ReportContract`](src/RengaSecurity.Core/Report/ReportContract.cs),
  [`CanonicalJson`](src/RengaSecurity.Core/Report/CanonicalJson.cs) (этап 3).
- **Security** — [`Sha256Hasher`](src/RengaSecurity.Core/Security/Sha256Hasher.cs),
  [`AesGcmCipher`](src/RengaSecurity.Core/Security/AesGcmCipher.cs),
  [`EnvSecretsProvider`](src/RengaSecurity.Core/Security/EnvSecretsProvider.cs),
  [`SecureLog`](src/RengaSecurity.Core/Security/SecureLog.cs),
  [`PathValidator`](src/RengaSecurity.Core/Security/PathValidator.cs).
- **Patching** — [`RemediationService`](src/RengaSecurity.Core/Patching/RemediationService.cs) (этап 4).
- **Validation** — [`ModelValidator`](src/RengaSecurity.Core/Validation/ModelValidator.cs) (бонус).

## Сборка и тесты

```bat
dotnet build RengaSecurity.slnx -c Debug
dotnet test tests\RengaSecurity.Tests\RengaSecurity.Tests.csproj
```

Результат: **61/61 тестов пройдено**. Тесты покрывают каждый модуль:
критерии этапов 1–2 (включая `None`/пробелы/отсутствие свойства и дубликаты
свойств), канонизацию и SHA-256, транзакционный откат, идемпотентность,
валидаторы, AES-256-GCM и работу с ключами.

> Примечание: `<COMFileReference>` не поддерживается .NET SDK (MSB4803),
> поэтому используется заранее сгенерированная interop-сборка
> `lib/RengaCOMAPI.Interop.dll` (TlbImp из `RengaSDK/tlb/RengaCOMAPI.tlb`).

## Запуск (этапы 1–4)

CLI: `dotnet src\RengaSecurity.Cli\bin\Debug\rengasec.dll <команда> ...`
(или собранный `rengasec.exe`).

### Этап 1–2–3: аудит + отчёт + хеш

```bat
rengasec report true_data\security_audit_model.rnp artifacts\report.json
```

Создаёт канонический `report.json` (рекурсивная сортировка ключей, компактные
разделители, UTF-8 **без BOM**) и `report.sha256` (64 символа lowercase hex,
без пробелов и имени файла). Фактический результат на рабочей модели совпадает
с `true_data/answer_key.json`:

```json
{"top_secret":[{"id":100016,"name":"Стена: 200,00 мм"},{"id":100017,"name":"Стена: 200,00 мм"},{"id":100019,"name":"Стена: 200,00 мм"},{"id":100021,"name":"Стена: 200,00 мм"}],"vulnerable_objects":[{"id":100016,"issue":"Missing Encryption","name":"Стена: 200,00 мм"},{"id":100017,"issue":"Missing Encryption","name":"Стена: 200,00 мм"}]}
```

Если проект не открыт или свойство отсутствует — пустой валидный отчёт,
без падения:

```
[WARN] No Renga project is open; producing an empty report.
{"top_secret":[],"vulnerable_objects":[]}
```

### Этап 3: проверка целостности

```bat
rengasec verify artifacts\report.json artifacts\report.sha256
```

Нетронутый отчёт → `OK` (код 0). После любого ручного изменения:

```
[ERROR] Контрольная сумма отчёта не совпадает.
[SECURITY ALERT] Отчет был скомпрометирован!
```

Код возврата 3.

### Этап 4: безопасное исправление

```bat
rengasec patch artifacts\model.rnp artifacts\report.json artifacts\report.sha256
```

Перед изменением проверяются: SHA-256, схема JSON, существование каждого ID
в модели и `Security_Level = Top_Secret`. Изменения — только в одной
транзакции `IOperation` (`Start()`/`Apply()`), при ошибке — `Rollback()`.
Перед стартом создаётся резервная копия `.rnp` в `backups/`.

Пример лога «было → стало» (реальный прогон):

```
[INFO] Перед изменением создана резервная копия модели.
object id=100016 (Стена: 200,00 мм): значение обновлено; было='None' → стало='AES-256'
object id=100017 (Стена: 200,00 мм): значение обновлено; было='None' → стало='AES-256'
[INFO] Targets in report: 2; updated: 2; already compliant: 0.
```

Идемпотентность — повторный запуск (реальный прогон):

```
object id=100016 (Стена: 200,00 мм): уже соответствует, без изменений; было='AES-256' → стало='AES-256'
object id=100017 (Стена: 200,00 мм): уже соответствует, без изменений; было='AES-256' → стало='AES-256'
[INFO] Targets in report: 2; updated: 0; already compliant: 2.
```

Повторный запуск не сохраняет модель и не дублирует изменения.
Попытка патча по подменённому отчёту отклоняется **до** открытия транзакции:

```
[SECURITY ALERT] Отчет был скомпрометирован!
```

### Бонусы: резервная копия, откат, валидация, «до/после»

```bat
rengasec backup artifacts\model.rnp                          :: копия .rnp с меткой времени
rengasec restore artifacts\backups\model_....rnp artifacts\model.rnp  :: откат (текущее состояние сохраняется)
rengasec validate artifacts\model.rnp artifacts\report_after.json :: отчёт против модели
rengasec diff artifacts\backups\model_....rnp artifacts\model.rnp :: сравнение версий модели
```

`validate` проверяет целостность и схему отчёта, существование объектов,
ручные изменения `Security_Level`, устаревшие уязвимости и новые Top_Secret
объекты вне отчёта. Примеры (реальные прогоны):

```
:: отчёт после исправления соответствует исправленной модели
[INFO] Validation passed: the report matches the model.
OK

:: старый отчёт против исправленной модели
[STALE_VULNERABILITY] Объект id=100016 больше не уязвим — отчёт устарел или модель изменена.
[STALE_VULNERABILITY] Объект id=100017 больше не уязвим — отчёт устарел или модель изменена.

:: diff «до/после»
[PROPERTY_CHANGED] Объект id=100016, свойство Encryption_Status: 'None' → 'AES-256'.
[PROPERTY_CHANGED] Объект id=100017, свойство Encryption_Status: 'None' → 'AES-256'.
```

После `restore` валидация исходного отчёта снова проходит (`OK`) — откат
полностью восстанавливает состояние «до».

### Защита самого отчёта (доп.)

```bat
rengasec encrypt artifacts\report.json artifacts\report.json.enc
rengasec decrypt artifacts\report.json.enc artifacts\report_decrypted.json
```

AES-256-GCM; ключ **только** из переменной окружения `RENGA_AES_KEY` или
`.env` (см. `.env.example`), поддерживаются hex/base64/raw, хардкод запрещён.

## Особенность рабочей модели: дубликаты свойств

Зондирование реальной модели (`tools/ProbeModel`) показало, что в проекте
**дважды зарегистрированы** свойства с одинаковыми именами:

| Имя | GUID со значением | GUID-пустышка |
|---|---|---|
| `Security_Level` | `6f1d2c3a-8b4e-4a57-9c21-3e5d7a90b1f4` | `a288d248-c715-4796-a911-83b2dcd4bdd9` |
| `Encryption_Status` | `b7a94e52-0d3c-4f68-a1e9-52c8d4f6730b` | `b399e359-d826-5807-ba22-94c3ede5ceea` |

Каждая стена несёт обе копии; значение заполнено только у одной.
[`PropertyResolver`](src/RengaSecurity.Core/Audit/PropertyResolver.cs) и
[`RengaModelAccessor`](src/RengaSecurity.Core/Connector/RengaModelAccessor.cs)
разрешают имя в пользу копии с `IProperty.HasValue() == true`, поэтому
аудит и запись свойства устойчивы к этой ловушке (покрыто тестами
`DuplicateProperties_*`).

## Соответствие ГОСТ Р 56939-2024

| Пункт ГОСТ | Требование | Реализация | Доказательство |
|---|---|---|---|
| **5.3** Анализ и валидация входных данных | Проверка целостности и схемы перед изменением | `RemediationService.Patch`: SHA-256 → схема JSON → существование ID → `Security_Level = Top_Secret`; отказ до транзакции при любом нарушении | Тесты `Patch_TamperedReport_*`, `Patch_ObjectNotInModel_*`, `Patch_ObjectWithoutTopSecret_*`; прогон с подменой отчёта |
| **5.3** Транзакционность | Все изменения в одной операции, откат при ошибке | `RengaTransaction` (`Start/Apply/Rollback`), `CreateOperationWithUndo`; резервная копия `.rnp` до старта | Тесты `TransactionRollbackTests`, `Patch_ArtificialError_RollsBackAndDoesNotSave` |
| **5.5** Идемпотентность | Повторный запуск без ошибок и дублей | `EnsureStringPropertyValue` возвращает `AlreadyEqual`; повторный патч не сохраняет модель | Тест `Patch_SecondRun_IsIdempotent_NoChangesNoSave`; реальный повторный прогон (updated=0) |
| **5.8** Обработка исключений | COM, файлы, JSON, пустые значения | `SecureException` без утечки путей/стеков; перехват `COMException`, `IOException`, `JsonException`; пустой проект → пустой отчёт | Тесты `Patch_MissingReportFile_*`, `Patch_InvalidJson_*`, `NoProject_*`; `SecureLog.Redact` |
| **5.18** Аудит и журналирование | Лог «было → стало» по каждому объекту | `RemediationLogEntry.ToLogLine()`; журнал аудита и исправления | Примеры логов выше; тест `Patch_LogsBeforeAfter_PerObject` |
| **5.20** Документирование мер защиты | Доказательная база | Этот README: инструкция, примеры логов, таблица соответствия, описание ловушки дубликатов | Разделы «Запуск», «Особенность рабочей модели» |

Дополнительно: валидация всех путей (`PathValidator`), маскирование секретов
и системных путей в логах (`SecureLog`), ключи шифрования только из
окружения/`.env` (`EnvSecretsProvider`), сравнение хешей в постоянном времени
(`CryptographicOperations.FixedTimeEquals`).

## Tech Check

- **Скриншот 1 (готов):** `techcheck/screenshots/techcheck_1_renga_model.png` —
  окно Renga Professional 9.4 с открытой моделью `true_data/security_audit_model.rnp`.
- **Скриншот 2 (Hello World):** сдан ранее отдельно (C# / ScriptManagerPlugin, .NET 8).

Материалы в `techcheck/`: сторонний SMP v5.8 со скриптом `Test → Hello`
(`SMP/extracted/Scripts/Test.folder/Hello.button/script.cs`), собственный плагин
`TechCheckHello` (`ScriptManagerPlugin/`, действие с фиксированным GUID
`7e6a3f10-…` через `IUI.CreateActionWithId` — позволяет запускать скрипт
программно via `IUI.GetAction` + `IAction.Trigger`), установка
`install_techcheck_plugin.ps1` (от администратора).

Повторный автоматический прогон:

```cmd
dotnet build techcheck\TechCheckRunner\TechCheckRunner.csproj -c Release
dotnet techcheck\TechCheckRunner\bin\Release\techcheck_runner.dll true_data\security_audit_model.rnp 90
powershell -File techcheck\capture_renga.ps1
```

## Демонстрация «до/после»

Артефакты реального сквозного прогона сохранены в `artifacts/`:
`report_original.json`/`.sha256` (до), `report_after.json`/`.sha256` (после),
резервные копии в `artifacts/backups/`, логи выполнения — в `logs/`: аудит →
проверка целостности → подмена и `[SECURITY ALERT]` → отказ патча → патч с
логом «было → стало» → идемпотентный повтор → валидация → diff → откат.

## Состав репозитория (требования выгрузки, ветка main)

| Требование | Где лежит |
|---|---|
| 1. Исходный код | `src/RengaSecurity.Core`, `src/RengaSecurity.Cli`, `tests/`, `tools/`, `techcheck/` |
| 2. Артефакты аудита | `artifacts/*.json` + `artifacts/*.sha256`, `true_data/answer_key.json` |
| 3. Логи выполнения | `logs/demo_*.txt` (реальные выводы всех команд) |
| 4. Документация | `README.md` (этот файл), `plans/architecture.md`, `techcheck/README.md` |
| 5. Зависимости и вспомогательные | `*.csproj`, `RengaSecurity.slnx`, `lib/RengaCOMAPI.Interop.dll`, `.env.example`, `.gitignore` (исключает `bin/`, `obj/`, `.vs/`, `__pycache__/`, `.venv/`, `*.rnp~`, `*.bak`) |
| 6. Бонусные материалы | `artifacts/backups/*.rnp` (backup/откат), `tests/` (61 автотест), команды `validate`/`diff`, скриншоты `techcheck/screenshots/` |
