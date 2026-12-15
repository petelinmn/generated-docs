---
title: "Квиз: миграции в production"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
status: draft
updated: 2026-12-15
---

# Квиз: миграции в production

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой способ применения миграций документация советует для автоматического выката?

- A) `Migrate()` при старте каждой реплики
- B) `dotnet ef database update` на сервере
- C) бандл миграций
- D) ручной `ALTER TABLE`

<details><summary>Ответ</summary>

**C.** Для автоматизации — бандл, для проверки DBA — SQL-скрипт.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как получить скрипт отката между миграциями?

- A) `script From To`, где `From` новее `To`
- B) `migrations remove`
- C) `database drop`
- D) нельзя

<details><summary>Ответ</summary>

**A.** Документация: `from` новее `to` даёт скрипт отката.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `GetPendingMigrations()` для базы, перенесённой до `AddFullName`?

- A) `Create`
- B) `AddFullName`
- C) ничего
- D) `DropName`

<details><summary>Ответ</summary>

**D.** Применены `Create` и `AddFullName`, ожидает `DropName`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Поддерживает ли SQLite идемпотентные скрипты миграций?

- A) да
- B) только для `CreateTable`
- C) нет, `NotSupportedException`
- D) только в транзакции

<details><summary>Ответ</summary>

**C.** Сообщение: «not currently supported for SQLite».
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что генерирует EF Core при простом переименовании свойства?

- A) `RenameColumn`
- B) ничего
- C) `AlterColumn`
- D) `DropColumn` и `AddColumn`

<details><summary>Ответ</summary>

**D.** Данные столбца пропадут, пока вы не замените операцию.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Каким добавляют новый столбец на шаге expand?

- A) `NULL`, затем копирование данных
- B) `NOT NULL` без значения
- C) внешним ключом
- D) индексом

<details><summary>Ответ</summary>

**A.** Старый релиз не замечает nullable-столбец.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем нужно дозаполнение после expand?

- A) миграция не копирует данные
- B) старый релиз продолжает писать строки без нового столбца
- C) индекс не построен
- D) нужно сжать таблицу

<details><summary>Ответ</summary>

**B.** `Linus` попал в базу после миграции и получил `FullName` только при дозаполнении.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сколько пачек нужно для 1000 строк по 300?

- A) 3
- B) 5
- C) 4
- D) 1000

<details><summary>Ответ</summary>

**C.** Диапазоны 0–300, 300–600, 600–900, 900–1200: `4` пачки.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Почему проверка миграций должна смотреть и на `SqlOperation`?

- A) сырой SQL может удалять данные, не создавая `DropColumnOperation`
- B) `SqlOperation` быстрее
- C) так требует CLI
- D) иначе не соберётся

<details><summary>Ответ</summary>

**A.** В примере `ALTER TABLE ... DROP COLUMN` находится только по тексту.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что содержит столбец `Name` после `Down` миграции `DropName`?

- A) прежние значения
- B) `NULL` для всех
- C) исключение
- D) пустую строку: форма вернулась, данные нет

<details><summary>Ответ</summary>

**D.** Вместо `Ada` получили `""`.
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что делает `MigrateAsync` в EF Core 9 и новее, чтобы две реплики не мигрировали одновременно?

- A) ничего
- B) запускает на другой реплике
- C) берёт блокировку на всю базу
- D) обёрнут в вашу транзакцию

<details><summary>Ответ</summary>

**C.** SQL-скрипты этой блокировкой не защищены.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему нельзя использовать текущие CLR-типы сущностей для переноса данных внутри миграции?

- A) они медленнее
- B) модель со временем меняется, а миграция должна работать как написана
- C) это запрещает компилятор
- D) они не поддерживают `Sql`

<details><summary>Ответ</summary>

**B.** Для переноса данных используйте SQL.
→ [Экспертная](expert.ru.md)

</details>
