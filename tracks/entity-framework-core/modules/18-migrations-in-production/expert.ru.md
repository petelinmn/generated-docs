---
title: "Миграции в production: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Миграции в production: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Код: [Schema.cs](code/Examples/Schema.cs), [Ex01_ExpandContract.cs](code/Examples/Ex01_ExpandContract.cs).

## Устройство изнутри

**Как EF Core находит миграции.** Миграция — класс-наследник `Migration` с атрибутами `[DbContext(typeof(...))]` и `[Migration("id")]`; идентификатор — метка времени и имя, порядок задаёт сортировка. Применённые идентификаторы хранятся в таблице `__EFMigrationsHistory`. `IMigrator.Migrate(target)` сравнивает список с историей и выполняет `Up` недостающих или `Down` лишних.

**`Down` возвращает форму, но не данные.** Проверено: после `Contract` откат на `AddFullName` снова создал столбец `Name`, но значение `Ada` не вернулось — столбец содержит пустую строку (`[""]` вместо `["Ada"]`). Документация советует реализовывать `Down` только когда исходные значения можно восстановить, и предпочитать корректирующую миграцию вперёд. Откат бандлом выполняет `Down` всех миграций новее целевой и «может привести к потере данных».

**Транзакции.** По документации EF Core оборачивает каждую миграцию в свою транзакцию; для команды, которую нельзя выполнять в транзакции, у `migrationBuilder.Sql` есть параметр `suppressTransaction: true`. В скрипте выше это видно: `BEGIN TRANSACTION … COMMIT;` на каждую миграцию. Явно оборачивать `MigrateAsync` в транзакцию не поддерживается; в EF Core 9 все ожидающие миграции шли одной транзакцией, а в EF Core 10 это вернули обратно.

**Блокировка миграций.** Начиная с EF Core 9 `Migrate`/`MigrateAsync` (а также `dotnet ef database update` и бандлы) берут блокировку на всю базу перед применением, чтобы две реплики не применяли миграции одновременно. SQL-скрипты блокировкой не защищены. Блокировка держится всё время выполнения миграции, включая начальные данные; у SQLite она реализована таблицей, которая может «зависнуть» при аварийном завершении процесса. Это ещё один довод против долгих шагов внутри миграции.

**Проверка расхождения модели.** По документации, начиная с EF Core 9 `Migrate` бросает исключение, если модель отличается от последней миграции (`RelationalEventId.PendingModelChangesWarning`); для CI предлагается `dotnet ef migrations has-pending-model-changes`.

В примерах модуля миграции написаны вручную и снимка модели (`ModelSnapshot`) нет, поэтому `Migrate` в них отрабатывает без исключения; в обычном проекте снимок создаёт `dotnet ef migrations add`.

## Справочник

| Что | Как |
|---|---|
| Скрипт всех миграций | `dotnet ef migrations script` |
| Идемпотентный скрипт в файл | `dotnet ef migrations script --idempotent --output artifacts/migrations.sql` |
| Скрипт между миграциями | `dotnet ef migrations script From To`; если `From` новее `To` — скрипт отката |
| Бандл | `dotnet ef migrations bundle --output artifacts/efbundle` (`--self-contained --target-runtime linux-x64`, `--force`) |
| Запуск бандла | `efbundle --connection "..."`; откат — `efbundle PreviousMigration` или `0` |
| Миграции в коде | `GetAppliedMigrations()`, `GetPendingMigrations()`, `IMigrator.GenerateScript` |
| Сырой SQL | `migrationBuilder.Sql(...)` (учтите провайдер: `ActiveProvider`) |
| Расхождение модели | `dotnet ef migrations has-pending-model-changes` |

## Подвохи

### Подвох 1. Переименование — это удаление и добавление

Изменив имя свойства, получите `DropColumn` + `AddColumn`: данные столбца пропадут. Правьте миграцию на `RenameColumn` или идите через expand/contract.

### Подвох 2. SQLite не умеет `DropColumn` без модели

Провайдер SQLite перестраивает таблицу по модели; у написанной вручную миграции без модели операция падает: `NotSupportedException: SQLite does not support this migration operation ('DropColumnOperation')`. В примере пришлось написать `ALTER TABLE ... DROP COLUMN` через `Sql`. Это же ограничивает проверку на SQLite: миграции, работающие там, могут вести себя иначе на сервере.

### Подвох 3. Сырой SQL обходит проверку по типам операций

Проверка, ищущая `DropColumnOperation`, не увидит `migrationBuilder.Sql("ALTER TABLE ... DROP COLUMN ...")`. Сканируйте текст `SqlOperation` отдельно.

### Подвох 4. Идемпотентный скрипт на SQLite

`MigrationsSqlGenerationOptions.Idempotent` не поддерживается: `NotSupportedException`. Для проверки такого скрипта нужен серверный провайдер.

### Подвох 5. Дозаполнение после миграции

Старый релиз продолжает писать строки без нового столбца: после expand нужно повторное заполнение (в примере `Linus` попал в базу после миграции и получил `FullName` только после `ExecuteUpdate`).

### Подвох 6. Contract раньше выхода старого релиза

Удалили столбец, пока часть реплик читает его: `no such column`. Contract — отдельный выкат, после которого старой версии нет нигде.

### Подвох 7. Данные внутри миграции через `DbContext`

Документация предупреждает: не использовать текущий `DbContext` и CLR-типы сущностей для переноса данных в миграции — модель изменится, а миграция должна работать как написана. Пишите SQL или используйте отдельные типы.

## Чек-лист code review

- [ ] Нет `Migrate()` при старте каждой реплики: применение — отдельный шаг выката (бандл или скрипт).
- [ ] Переименование столбца оформлено как `RenameColumn` или expand/contract, а не `DropColumn` + `AddColumn`.
- [ ] Новый столбец добавляется как `NULL`, обязательным становится отдельной миграцией после заполнения.
- [ ] Удаление (contract) отделено от expand и идёт после выхода старой версии из эксплуатации.
- [ ] Большое заполнение вынесено в пачки отдельным заданием, условие делает его повторяемым.
- [ ] CI проверяет миграции на разрушающие операции (включая текст сырого SQL) и расхождение модели.
- [ ] План отката — корректирующая миграция вперёд; `Down` не считается способом вернуть данные.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Бандл миграций | один исполняемый файл, удобно в конвейере | нужен отдельный шаг выката |
| SQL-скрипт | можно проверить и согласовать | без защиты блокировкой, нужен идемпотентный вариант |
| `Migrate()` при старте | проще всего | гонки реплик и права на схему у приложения |
| Expand/contract | выкат без простоя | несколько релизов и временное дублирование |
| Окно обслуживания | просто | простой |
| Корректирующая миграция вперёд | сохраняет историю | нужна, пока не поздно |

## Вопросы с собеседований

**1. Как применять миграции в production?**

<details><summary>Ответ</summary>

Для автоматизации — бандл, для проверки DBA — SQL-скрипт (`--idempotent`); `Migrate()` при старте каждой реплики документация не советует.

</details>

**2. (Подвох) Что произойдёт при переименовании свойства?**

<details><summary>Ответ</summary>

EF Core сгенерирует `DropColumn` + `AddColumn` и данные столбца потеряются; нужно заменить на `RenameColumn` или идти через expand/contract.

</details>

**3. Опишите expand/contract.**

<details><summary>Ответ</summary>

Добавить новое (nullable) и скопировать данные, выкатить код, пишущий в оба места, дозаполнить, перевести чтение, и только потом удалить старое.

</details>

**4. (Подвох) Вернёт ли `Down` удалённые данные?**

<details><summary>Ответ</summary>

Нет: после `Down` на `AddFullName` столбец `Name` есть, но пуст (`[""]`). Откатывайтесь вперёд корректирующей миграцией.

</details>

**5. Что будет, если удалить столбец раньше времени?**

<details><summary>Ответ</summary>

Старый релиз упадёт: `no such column: c.Name`.

</details>

**6. Как заполнить миллионы строк?**

<details><summary>Ответ</summary>

Пачками по диапазону идентификаторов отдельным заданием; условие `FullName == null` делает шаг повторяемым (`1000` строк по `300` — `4` пачки).

</details>

**7. Как предотвратить гонку при одновременном старте реплик?**

<details><summary>Ответ</summary>

Не применять миграции из каждой реплики. С EF Core 9 `Migrate` и бандл берут блокировку на всю базу, но скрипты ею не защищены.

</details>

**8. Чем бандл отличается от скрипта?**

<details><summary>Ответ</summary>

Бандл — исполняемый файл, который сам применяет миграции (`--connection`), скрипт — текст SQL для ревью и ручного применения.

</details>

**9. Можно ли проверить миграции в CI автоматически?**

<details><summary>Ответ</summary>

Да: перебрать `UpOperations` и найти `DropColumn`, `DropTable`, `RenameColumn` и сырой SQL с `DROP`; `dotnet ef migrations has-pending-model-changes` ловит расхождение модели.

</details>

**10. (Подвох) Работает ли идемпотентный скрипт на SQLite?**

<details><summary>Ответ</summary>

Нет: `NotSupportedException` («not currently supported for SQLite»).

</details>

**11. Почему нельзя пользоваться текущей моделью EF Core внутри миграции?**

<details><summary>Ответ</summary>

Модель со временем меняется, а миграция должна воспроизводиться как написана; для переноса данных используйте SQL.

</details>

**12. Как транзакции связаны с миграциями?**

<details><summary>Ответ</summary>

Каждая миграция идёт в своей транзакции; команды, которым она мешает, помечаются `suppressTransaction: true`. Обернуть `MigrateAsync` в свою транзакцию нельзя.

</details>

## Шпаргалка

```text
bundle            автоматизация   efbundle --connection "..."
script --idempotent   ревью DBA   нет защиты блокировкой
Migrate() при старте  осторожно   не из каждой реплики
Down              форма, не данные
expand -> мост -> дозаполнение -> переключение -> contract
CI                UpOperations + текст Sql + has-pending-model-changes
```

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md), [Миграции](../06-migrations/expert.ru.md), [Транзакции](../10-transactions/expert.ru.md).
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md).

## Источники

- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
