---
title: "Миграции схемы: масштаб и альтернативы"
lang: ru
track: mssql
kind: recipe
doc: expert
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Миграции схемы: масштаб и альтернативы

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Инструменты

| Инструмент | Подход |
|---|---|
| EF Core migrations | из модели в код; можно сгенерировать идемпотентный SQL |
| DbUp, Flyway, Liquibase | упорядоченные скрипты |
| SSDT / dacpac | желаемое состояние, инструмент строит разницу |

## Подвохи

- DDL берёт блокировку изменения схемы (`Sch-M`) и ждёт всех; следом встают новые запросы. Задавайте `LOCK_TIMEOUT` и повторяйте.
- Изменение типа большого столбца может переписывать всю таблицу.
- Откат миграции данных часто невозможен — нужен план вперёд и копия.
- Переименование ломает старую версию приложения.

## Правила

- Применённый скрипт не редактируется.
- Миграция проверяется на копии с реальным объёмом.
- Права на DDL — у процесса развёртывания, не у приложения.

## Вопросы с собеседований

**1. Зачем таблица версий?**

<details><summary>Ответ</summary>

Знать, что применено.

</details>

**2. Как избежать одновременного запуска?**

<details><summary>Ответ</summary>

`sp_getapplock`.

</details>

**3. Что такое expand and contract?**

<details><summary>Ответ</summary>

Поэтапное совместимое изменение.

</details>

**4. Откатывается ли `CREATE TABLE`?**

<details><summary>Ответ</summary>

Да, внутри транзакции.

</details>

**5. Подвох: почему «Invalid column name» после `ADD`?**

<details><summary>Ответ</summary>

Тот же пакет.

</details>

**6. Что мешает `DROP COLUMN`?**

<details><summary>Ответ</summary>

Зависимые объекты, например default.

</details>

**7. Почему порциями?**

<details><summary>Ответ</summary>

Короткие транзакции, меньше эскалации и роста журнала.

</details>

**8. Чем опасна `Sch-M`?**

<details><summary>Ответ</summary>

Останавливает остальные запросы к таблице.

</details>

**9. Править ли применённый скрипт?**

<details><summary>Ответ</summary>

Нет, писать новый.

</details>

**10. Кто выполняет миграции?**

<details><summary>Ответ</summary>

Отдельный шаг развёртывания с нужными правами.

</details>

## Шпаргалка

- Нумерованные скрипты.
- Совместимость на один шаг назад.
- Порции и таймауты.

## Источники

- [Applying EF Core migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying)
- [Transaction locking guide](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide?view=sql-server-ver16)

## Связанные материалы

- [Резервные копии](../../modules/12-backups-and-recovery/overview.ru.md)
