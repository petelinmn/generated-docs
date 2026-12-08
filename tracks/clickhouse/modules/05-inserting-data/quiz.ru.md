---
title: "Квиз: загрузка данных"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: загрузка данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что лучше для 100 000 строк?

a) 100 000 запросов по строке / 100,000 single-row requests
b) один или несколько крупных пакетов / one or a few large batches
c) 1000 запросов по 100 строк параллельно / 1000 parallel requests of 100 rows

<details><summary>Ответ</summary>

**b.** Меньше частей и накладных расходов. Мелкие запросы смягчаются асинхронными вставками, но остаются дороже.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```sql
CREATE TABLE q (a UInt8, b UInt8) ENGINE = MergeTree ORDER BY a;
INSERT INTO q SELECT 1 AS b, 2 AS a;
SELECT a, b FROM q;
```

<details><summary>Ответ</summary>

`1` и `2`: колонки сопоставляются по позиции, псевдонимы не учитываются.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт клиенту вставка с неверными данными при `wait_for_async_insert = 0`?

a) ошибку разбора / a parsing error
b) успех / success
c) таймаут / a timeout

<details><summary>Ответ</summary>

**b.** Разбор происходит при сбросе буфера, уже после ответа.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что по умолчанию происходит с лишним полем в `JSONEachRow`?

a) ошибка / an error
b) пропускается / it is skipped
c) создаётся колонка / a column is created

<details><summary>Ответ</summary>

**b.** `input_format_skip_unknown_fields = 1`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `INSERT SELECT` на миллиард строк упал на середине. Что в таблице?

a) ничего / nothing
b) уже записанные блоки / the blocks already written
c) все строки / all rows

<details><summary>Ответ</summary>

**b.** Атомарен блок, а не весь запрос.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что нужно для дедупликации в обычном `MergeTree`?

a) ничего, включена / nothing, it is on
b) первичный ключ / a primary key
c) `non_replicated_deduplication_window`

<details><summary>Ответ</summary>

**c.** По умолчанию окно равно 0. Первичный ключ уникальность не обеспечивает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: при повторе пакета приложение добавляет колонку `inserted_at = now()` заново.

<details><summary>Ответ</summary>

Содержимое блока меняется, хеш не совпадает, и повтор записывается дубликатом. Значения фиксируют при создании пакета или передают токен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Два разных пакета отправлены с одним `insert_deduplication_token`. Что запишется?

a) оба / both
b) только первый / only the first
c) только второй / only the second

<details><summary>Ответ</summary>

**b.** Токен определяет идентичность пакета.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `SETTINGS insert_deduplicate = 0` не помог сохранить два одинаковых пакета?

<details><summary>Ответ</summary>

В 26.8 действует `deduplicate_insert = enable`, который главнее. Нужно `deduplicate_insert = 'disable'`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: спроектируй загрузку из Kafka в ClickHouse так, чтобы повторная обработка не давала дубликатов.

<details><summary>Ключевые пункты ответа</summary>

- Пакет определяется диапазоном смещений партиции; из него же строится токен дедупликации.
- Один и тот же диапазон всегда даёт тот же блок и порядок строк.
- Смещения фиксируются только после подтверждения вставки (`wait_for_async_insert = 1`).
- Окно дедупликации больше возможной глубины повтора.
- Для дубликатов вне окна — идентификатор события и `ReplacingMergeTree` или агрегация при чтении.

→ [Экспертная теория](expert.ru.md)

</details>
