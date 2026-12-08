---
title: "Конвейер exactly-once: экспертная теория"
lang: ru
track: kafka
kind: recipe
doc: expert
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Конвейер exactly-once: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Масштабирование и ребалансировка

- С `send_offsets_to_transaction` и метаданными группы брокер отклоняет смещения от участника из старого поколения группы (KIP-447), поэтому достаточно одного продюсера на экземпляр, а не на партицию.
- Давайте каждому экземпляру свой `transactional.id` (например, по порядковому номеру пода в StatefulSet).
- При отзыве партиций завершайте или отменяйте открытую транзакцию в `on_revoke`.
- Открытая транзакция удерживает `read_committed`-читателей: они не видят ничего после неё (last stable offset).

> ⚠️ Проверить: 

## Цена и настройки

- Каждая транзакция добавляет служебные записи и обращения к координатору: фиксируйте пачками, а не по одной записи.
- Большие пачки уменьшают накладные расходы, но увеличивают задержку видимости и объём повторной работы.
- `transaction.timeout.ms` (по умолчанию 60 с) ограничивает длительность транзакции; брокер отменит зависшую.
- Транзакции требуют внутренней темы `__transaction_state` с репликацией 3 в рабочем кластере.
- Идемпотентность и `acks=all` включаются автоматически при `transactional.id`.

## Где гарантия заканчивается

- HTTP-вызов, письмо, запись в базу внутри обработки могут повториться. Используйте ключи идемпотентности.
- Для базы-приёмника надёжный приём: хранить смещения в той же транзакции базы и при старте делать `seek`.
- Перенос между кластерами (MirrorMaker 2) требует отдельной настройки и не даёт той же гарантии по умолчанию.
- Дубликаты, созданные источником до входной темы, транзакции не убирают.

## Вопросы с собеседований

<details><summary>1. Откуда дубликаты при at-least-once?</summary>

Сбой между записью и фиксацией.

→ [основы](basics.ru.md#почему-не-хватает-at-least-once)

</details>

<details><summary>2. Кто фиксирует смещения в транзакции?</summary>

Продюсер.

→ [основы](basics.ru.md#конвейер)

</details>

<details><summary>3. Что видит `read_committed`?</summary>

Только подтверждённое.

→ [основы](basics.ru.md#сбой-и-перезапуск)

</details>

<details><summary>4. Что делает `init_transactions` со старым экземпляром?</summary>

Отсекает его по эпохе.

→ [продвинутая](advanced.ru.md#отсечение-старого-экземпляра)

</details>

<details><summary>5. Почему после abort нужен `seek`?</summary>

Позиция потребителя уже ушла вперёд.

→ [продвинутая](advanced.ru.md#перемотка-после-отмены)

</details>

<details><summary>6. Что такое last stable offset?</summary>

Граница до первой открытой транзакции.

→ [эксперт](expert.ru.md#масштабирование-и-ребалансировка)

</details>

<details><summary>7. Почему не фиксировать по одной записи?</summary>

Накладные расходы.

→ [эксперт](expert.ru.md#цена-и-настройки)

</details>

<details><summary>8. Покрывает ли транзакция запись в базу?</summary>

Нет.

→ [эксперт](expert.ru.md#где-гарантия-заканчивается)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [12 · Потоковая обработка](../../modules/12-stream-processing/overview.ru.md)
- [Потребитель с повторами и DLT](../../recipes/consumer-with-retries/overview.ru.md)
- [Transactional outbox](../outbox/overview.ru.md)
- [System design: распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)

## Источники

- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
- [KIP-447: producer scalability for exactly once](https://cwiki.apache.org/confluence/display/KAFKA/KIP-447%3A+Producer+scalability+for+exactly+once+semantics)
- [confluent-kafka transactional API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-producer)
