---
title: "Квиз: Dapper"
lang: ru
track: mssql
kind: library
doc: quiz
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Квиз: Dapper

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что возвращает `ExecuteAsync`?

<details><summary>Ответ</summary>

Число затронутых строк. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Метод для «ноль или одна»?

<details><summary>Ответ</summary>

`QuerySingleOrDefaultAsync`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как передать `id`?

<details><summary>Ответ</summary>

`new { id }`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Нужно ли открывать соединение?

<details><summary>Ответ</summary>

Не обязательно. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем `QueryMultipleAsync`?

<details><summary>Ответ</summary>

Несколько наборов за один вызов. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `splitOn`?

<details><summary>Ответ</summary>

Делит строку на объекты. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как не загружать всё в память?

<details><summary>Ответ</summary>

`QueryUnbufferedAsync`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Найдите проблему: строка к `varchar`-столбцу и сканирование.

<details><summary>Ответ</summary>

Передаётся `nvarchar`; нужен `DbString` с `IsAnsi`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `ExecuteAsync` с 100 тысячами объектов?

<details><summary>Ответ</summary>

Команда на каждый; лучше bulk. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: когда смешивать Dapper и EF Core?

<details><summary>Ключевые пункты ответа</summary>

EF для изменений, Dapper для сложного чтения; общая транзакция и соединение; единые миграции.

→ [Экспертная теория](expert.ru.md)

</details>
