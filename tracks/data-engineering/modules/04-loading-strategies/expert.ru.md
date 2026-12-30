---
title: "Стратегии загрузки: экспертная теория"
lang: ru
track: data-engineering
kind: module
doc: expert
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Стратегии загрузки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Почему теряются строки

Значение `updated_at` присваивается в момент инструкции (или начала транзакции), а видимой строка становится при фиксации. Порядок фиксации не совпадает с порядком отметок; то же с последовательностями `id`.

## Снимок плюс поток

Начальная загрузка CDC: согласованный снимок и чтение журнала с позиции снимка. Инкрементальные снимки делят таблицу на порции, не блокируя поток.

## Outbox

Приложение пишет изменение и событие в одной транзакции в таблицу `outbox`; CDC доставляет события. Решает проблему двойной записи.

## Подвохи

- `TRUNCATE` и изменения схемы требуют отдельной обработки.
- Массовый `UPDATE` порождает лавину событий.
- Без первичного ключа (replica identity) удаления неприменимы.
- Переключение на реплику может сбить позицию.
- Часы разных серверов расходятся.

## Компромиссы

CDC даёт полноту и свежесть ценой инфраструктуры и связи с внутренним устройством источника.

## Code review

Плохо:

```python
mark = datetime.now() - timedelta(hours=1)
rows = src.query("SELECT * FROM orders WHERE updated_at > %s", mark)
dst.insert(rows)
save_mark(datetime.now())
```

Замечания: окно привязано к часам загрузчика и запуску раз в час; сбой теряет час; дубли; отметка сохраняется отдельно.

Лучше: отметка из загруженных данных, перекрытие, upsert, сохранение в одной транзакции.

## Чек-лист code review

- Что будет с поздней фиксацией и удалением?
- Безопасен ли повтор?
- Где и когда сохраняется отметка?
- Чем проверяется полнота?

## Вопросы с собеседований

**1. Что такое водяной знак?**

<details><summary>Ответ</summary>

Граница уже загруженного.

</details>

**2. Почему инкремент теряет строки?**

<details><summary>Ответ</summary>

Фиксация позже присвоения времени.

</details>

**3. Как ловить удаления?**

<details><summary>Ответ</summary>

Мягкое удаление, сравнение ключей, CDC.

</details>

**4. Что такое CDC?**

<details><summary>Ответ</summary>

Изменения из журнала базы.

</details>

**5. Что такое upsert?**

<details><summary>Ответ</summary>

Вставка или обновление по ключу.

</details>

**6. Зачем перекрытие?**

<details><summary>Ответ</summary>

Подобрать опоздавших.

</details>

**7. Как применять события не по порядку?**

<details><summary>Ответ</summary>

Сравнивать версию или позицию.

</details>

**8. Что такое outbox?**

<details><summary>Ответ</summary>

Событие в той же транзакции.

</details>

**9. Чем опасен слот репликации?**

<details><summary>Ответ</summary>

Накопление WAL.

</details>

**10. Как делать backfill?**

<details><summary>Ответ</summary>

Порциями по периодам тем же кодом.

</details>

**11. Когда полная загрузка лучше?**

<details><summary>Ответ</summary>

Когда укладывается в окно.

</details>

## Шпаргалка

- Полная → `updated_at` + перекрытие + upsert → CDC; всегда сверка.

## Связанные материалы

- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [Debezium: Outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL: Transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html)
