---
title: "Квиз: clickhouse-connect"
lang: ru
track: clickhouse
kind: library
doc: quiz
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python]
status: draft
updated: 2026-12-10
---

# Квиз: clickhouse-connect

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами. Метка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Через какой интерфейс работает clickhouse-connect?

- A) Родной TCP-протокол, порт 9000
- B) HTTP, порт 8123 (8443 с TLS)
- C) Протокол MySQL
- D) gRPC

<details><summary>Ответ</summary>

**B.** Клиент использует HTTP-интерфейс и формат `Native` внутри него.
→ [Базовая теория](basics.ru.md#зачем-это-нужно)

</details>

## 2. 🟢 Какой метод подходит для `CREATE TABLE`?

- A) `client.query`
- B) `client.command`
- C) `client.insert`
- D) `client.query_df`

<details><summary>Ответ</summary>

**B.** `command` — для DDL и коротких ответов; `query` возвращает строки результата.
→ [Базовая теория](basics.ru.md#command-и-query)

</details>

## 3. 🟢 Как правильно передать значение пользователя в запрос?

- A) `client.query(f"SELECT ... WHERE user = {user}")`
- B) `client.query("SELECT ... WHERE user = {user:UInt32}", parameters={"user": user})`
- C) `client.query("SELECT ... WHERE user = " + str(user))`
- D) `client.query("SELECT ... WHERE user = ?", user)`

<details><summary>Ответ</summary>

**B.** Серверный параметр с явным типом: значение передаётся отдельно от SQL. f-строка и конкатенация открывают путь к инъекциям, а `?` здесь не поддерживается.
→ [Базовая теория](basics.ru.md#параметры-запроса)

</details>

## 4. 🟢 Какой тип Python вернётся для колонки `Decimal(10, 2)`?

- A) `float`
- B) `decimal.Decimal`
- C) `str`
- D) `int`

<details><summary>Ответ</summary>

**B.** Например, `Decimal('19.99')`. Передавать такие значения тоже лучше как `Decimal`, а не `float`.
→ [Базовая теория](basics.ru.md#результат-запроса)

</details>

## 5. 🟢 Нужно загрузить 100 000 строк. Как лучше?

- A) 100 000 вызовов `insert` по одной строке
- B) Несколько вызовов `insert` пакетами по десятки тысяч строк
- C) `command("INSERT ... VALUES ...")` для каждой строки
- D) Записать в файл и попросить администратора

<details><summary>Ответ</summary>

**B.** Каждая вставка создаёт на сервере кусок данных; пакеты снижают число кусков и HTTP-запросов.
→ [Базовая теория](basics.ru.md#вставка)

</details>

## 6. 🟡 Веб-приложение использует один клиент во всех потоках и иногда получает `Attempt to execute concurrent queries within the same session`. Как исправить? (несколько верных)

- A) Создавать клиента на поток
- B) Создать клиента с `autogenerate_session_id=False`
- C) Увеличить `max_threads`
- D) Включить `compress=False`

<details><summary>Ответ</summary>

**A и B.** Сервер запрещает одновременные запросы в одной сессии; без сессии или с отдельными клиентами ошибки нет.
→ [Продвинутая теория](advanced.ru.md#сессии-временные-таблицы-и-потоки)

</details>

## 7. 🟡 Как прочитать 50 млн строк, не держа их все в памяти?

- A) `query()` и `result_rows`
- B) `query_row_block_stream` внутри `with`
- C) `command()`
- D) `query_df()`

<details><summary>Ответ</summary>

**B.** Потоковые методы обрабатывают ответ блоками; `query` и `query_df` собирают весь результат.
→ [Продвинутая теория](advanced.ru.md#потоковое-чтение)

</details>

## 8. 🟡 Что нужно для `await clickhouse_connect.get_async_client(...)`?

- A) Ничего, всё есть в базовом пакете
- B) Установить дополнение `clickhouse-connect[async]` (aiohttp)
- C) Запустить сервер с флагом `--async`
- D) Использовать порт 9000

<details><summary>Ответ</summary>

**B.** Без aiohttp вызов падает с `ImportError` и подсказкой про `[async]`.
→ [Продвинутая теория](advanced.ru.md#асинхронный-клиент)

</details>

## 9. 🟡 Чем полезен `create_insert_context`?

<details><summary>Ответ</summary>

`insert` перед отправкой узнаёт типы колонок у сервера. Контекст делает это один раз; для следующих пакетов меняют только `ctx.data`.
→ [Продвинутая теория](advanced.ru.md#многократная-вставка-контекст)

</details>

## 10. 🟡 Временная таблица, созданная одним клиентом, не видна другому. Почему?

- A) Временные таблицы удаляются после каждого запроса
- B) Временные таблицы живут в сессии, у каждого клиента своя
- C) Нужен `COMMIT`
- D) Временные таблицы не поддерживаются по HTTP

<details><summary>Ответ</summary>

**B.** Клиент по умолчанию создаёт свою сессию (`session_id`).
→ [Продвинутая теория](advanced.ru.md#сессии-временные-таблицы-и-потоки)

</details>

## 11. 🔴 На машине в UTC+4 вставили `datetime(2026, 12, 1, 10, 0)` без пояса в колонку `DateTime` (сервер в UTC). Что вернёт `query`?

- A) `datetime(2026, 12, 1, 10, 0)`
- B) `datetime(2026, 12, 1, 6, 0)`
- C) `datetime(2026, 12, 1, 14, 0)`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** При вставке наивное время трактуется как местное (10:00 UTC+4 = 06:00 UTC), а при чтении возвращается наивное UTC.
→ [Экспертная теория](expert.ru.md#1-наивный-datetime-при-вставке--это-местное-время)

</details>

## 12. 🔴 Что происходит, когда `insert` получает строку `"abc"` для колонки `UInt32`?

- A) Сервер вернёт `DatabaseError`
- B) Клиент выбросит `ValueError` при сериализации, до отправки
- C) Значение станет 0
- D) Строка будет пропущена

<details><summary>Ответ</summary>

**B.** Клиент кодирует данные в `Native` по типам из `DESCRIBE` и не может превратить `"abc"` в число.
→ [Экспертная теория](expert.ru.md#почему-insert-сначала-спрашивает-сервер)

</details>
