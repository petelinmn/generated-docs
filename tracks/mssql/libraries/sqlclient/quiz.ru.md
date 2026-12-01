---
title: "Квиз: SqlClient"
lang: ru
track: mssql
kind: library
doc: quiz
slug: sqlclient
part: 2
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Квиз: SqlClient

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Метод для одного значения?

<details><summary>Ответ</summary>

`ExecuteScalarAsync`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как передать значение в запрос?

<details><summary>Ответ</summary>

Параметром. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что отключает `TrustServerCertificate=True`?

<details><summary>Ответ</summary>

Проверку сертификата сервера. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `Max Pool Size` по умолчанию?

<details><summary>Ответ</summary>

100. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Найдите ошибку: команда создана без `tx` внутри транзакции.

<details><summary>Ответ</summary>

`InvalidOperationException`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `Number` при таймауте команды?

<details><summary>Ответ</summary>

-2. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем грузить много строк?

<details><summary>Ответ</summary>

`SqlBulkCopy`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Риск `AddWithValue` со строками?

<details><summary>Ответ</summary>

`nvarchar` против `varchar` и разные планы. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что можно повторять?

<details><summary>Ответ</summary>

Идемпотентные операции. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: под нагрузкой «timeout expired» при получении соединения из пула.

<details><summary>Ключевые пункты ответа</summary>

Незакрытые соединения, долгие запросы и блокировки, размер пула — искать причину, а не только увеличивать пул.

→ [Экспертная теория](expert.ru.md)

</details>
