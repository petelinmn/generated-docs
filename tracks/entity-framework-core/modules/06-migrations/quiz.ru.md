---
title: "Квиз: миграции"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 06-migrations
part: 1
tags: [ef-core, migrations]
status: draft
updated: 2026-12-15
---

# Квиз: миграции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Из чего состоит миграция, созданная `migrations add`?

- A) только из SQL-файла
- B) файла с `Up`/`Down`, `Designer` и обновлённого снимка модели
- C) только из записи в базе
- D) из резервной копии схемы

<details><summary>Ответ</summary>

**B.** Три артефакта: миграция, Designer, снимок.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где EF Core хранит список применённых миграций?

- A) в файле `migrations.json`
- B) в таблице `__EFMigrationsHistory`
- C) в снимке модели
- D) в памяти процесса

<details><summary>Ответ</summary>

**B.** По строке на миграцию: `MigrationId` и `ProductVersion`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `GetPendingMigrations().Count()` на новой базе с тремя миграциями, и сколько после `Migrate()`?

- A) 0 и 0
- B) 3 и 0
- C) 3 и 3
- D) 1 и 0

<details><summary>Ответ</summary>

**B.** Проверено: `(3, 0, 3)` с числом применённых.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как откатить базу полностью до пустой?

- A) `database update 0`
- B) `database drop` только
- C) `migrations remove`
- D) нельзя

<details><summary>Ответ</summary>

**A.** Цель `0` выполняет `Down` всех миграций (проверено: таблицы исчезают). `migrations remove` убирает файл, но не трогает базу.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает `migrations bundle`?

- A) создаёт SQL для ревью
- B) создаёт самодостаточный исполняемый файл, применяющий миграции
- C) архивирует миграции
- D) публикует приложение

<details><summary>Ответ</summary>

**B.** Пакет не требует SDK и исходников. SQL для ревью даёт `migrations script`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что будет с `--idempotent` на SQLite?

- A) всё работает
- B) `NotSupportedException`
- C) скрипт пустой
- D) пропускаются только `Down`

<details><summary>Ответ</summary>

**B.** Проверено командой и через `GenerateScript`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как выполнить миграцию данных?

- A) в `OnModelCreating`
- B) `migrationBuilder.Sql(...)` в `Up`
- C) через `EnsureCreated`
- D) в снимке модели

<details><summary>Ответ</summary>

**B.** Существующие строки получили значения `5` и `2` (проверено).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что произойдёт при `Migrate()` после `EnsureCreated()`?

- A) миграции применятся поверх
- B) исключение: таблицы есть, истории нет
- C) база пересоздастся
- D) ничего

<details><summary>Ответ</summary>

**B.** `SqliteException` (проверено).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 С чем EF Core сравнивает модель при `migrations add`?

- A) с базой
- B) со снимком модели
- C) с предыдущей сборкой
- D) с историей

<details><summary>Ответ</summary>

**B.** Базу команда не открывает.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему нельзя править уже применённую миграцию?

- A) файл только для чтения
- B) она уже в истории других баз и повторно не выполнится
- C) исправление нарушит лицензию
- D) можно, без последствий

<details><summary>Ответ</summary>

**B.** Создайте новую миграцию.
→ [Экспертная](expert.ru.md)

</details>
