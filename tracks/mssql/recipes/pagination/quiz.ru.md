---
title: "Квиз: пагинация"
lang: ru
track: mssql
kind: recipe
doc: quiz
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: пагинация

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Нужен ли `ORDER BY` для `OFFSET`?

<details><summary>Ответ</summary>

Да. → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Зачем `id` в сортировке?

<details><summary>Ответ</summary>

Однозначность. → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟢 Что делает `FETCH NEXT 3 ROWS ONLY`?

<details><summary>Ответ</summary>

Берёт три строки после пропуска. → [Минимальное решение](basics.ru.md)

</details>

## 4. 🟡 Почему страница 30000 медленнее первой?

<details><summary>Ответ</summary>

Читаются пропущенные строки. → [Production](advanced.ru.md)

</details>

## 5. 🟡 Что передаёт клиент при keyset?

<details><summary>Ответ</summary>

Ключ последней строки. → [Production](advanced.ru.md)

</details>

## 6. 🟡 Найдите ошибку: `WHERE created < @c` при повторяющихся `created`.

<details><summary>Ответ</summary>

Строки с тем же `created` пропадут; нужен второй ключ. → [Production](advanced.ru.md)

</details>

## 7. 🟡 Какой индекс?

<details><summary>Ответ</summary>

`(created DESC, id DESC)` с нужными столбцами. → [Production](advanced.ru.md)

</details>

## 8. 🔴 Что теряет keyset?

<details><summary>Ответ</summary>

Переход к произвольной странице. → [Масштаб](expert.ru.md)

</details>

## 9. 🔴 Как не считать `COUNT(*)`?

<details><summary>Ответ</summary>

Запросить на строку больше. → [Масштаб](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: пользователь выбирает любую из пяти сортировок по таблице на 100 млн строк.

<details><summary>Ключевые пункты ответа</summary>

Ограничить сочетания и фильтры, индексы под популярные, keyset, поисковый движок для остального.

→ [Масштаб](expert.ru.md)

</details>
