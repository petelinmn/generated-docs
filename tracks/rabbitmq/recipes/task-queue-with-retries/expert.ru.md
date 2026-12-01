---
title: "Очередь задач с повторами: выбор и подвохи"
lang: ru
track: rabbitmq
kind: recipe
doc: expert
slug: task-queue-with-retries
part: 2
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Очередь задач с повторами: выбор и подвохи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Варианты

| Способ | Плюсы | Минусы |
|---|---|---|
| Retry-очереди с TTL | любая версия, номер попытки под контролем | много объектов, публикация копии |
| Отложенный повтор quorum-очереди | без лишних очередей | 4.3+, только quorum |
| `nack` с `requeue=True` без задержки | просто | горячий цикл |
| Плагин отложенных сообщений | произвольные задержки | сторонний плагин, не рассматривался |
| Планировщик в базе | долгие и точные задержки | отдельный компонент |

## Подвохи

1. **Нет DLX — исчерпанное сообщение удаляется.**
2. **`basic.nack` с requeue не увеличивает счётчик лимита с 4.3** (по документации); `basic.reject` в опыте учитывался.
3. **Разные TTL в одной очереди** блокируют друг друга.
4. **Постоянная ошибка** (неверные данные) не лечится повтором: отправляйте сразу в parking.
5. **Парковочную очередь никто не смотрит** — поставьте метрику и тревогу.
6. **Копия без `mandatory` и подтверждений** может пропасть молча.
7. **Повторы меняют порядок задач.**

## Вопросы с собеседований

<details><summary>1. Как сделать задержку без плагинов?</summary>

Очередь с TTL и dead-letter обратно в рабочую.

</details>
<details><summary>2. Что такое ядовитое сообщение?</summary>

То, что всегда вызывает ошибку и без ограничения крутится бесконечно.

</details>
<details><summary>3. Где хранить число попыток?</summary>

В заголовке копии или использовать счётчик доставок quorum-очереди.

</details>
<details><summary>4. Почему возможен дубликат?</summary>

Падение между публикацией копии и ack.

</details>
<details><summary>5. Что с порядком?</summary>

Не сохраняется.

</details>
<details><summary>6. Что такое exponential backoff?</summary>

Растущая пауза между попытками.

</details>
<details><summary>7. Зачем jitter?</summary>

Чтобы повторы не приходили одновременной волной.

</details>
<details><summary>8. Как вернуть сообщения из parking?</summary>

После исправления причины переопубликовать, например shovel-ом.

</details>
<details><summary>9. Какой лимит по умолчанию у quorum-очереди?</summary>

20 доставок с 4.0.

</details>
<details><summary>10. Вопрос с подвохом: `nack(requeue=True)` — это повтор с задержкой?</summary>

Нет, без настройки отложенного повтора сообщение доступно сразу.

</details>

## Связанные материалы

- [Federation и Shovel](../../modules/12-federation-and-shovel/overview.ru.md)

## Источники

- [Quorum queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Dead letter exchanges](https://www.rabbitmq.com/docs/dlx)
- [TTL](https://www.rabbitmq.com/docs/ttl)
