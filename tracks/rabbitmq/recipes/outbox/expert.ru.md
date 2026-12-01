---
title: "Outbox: выбор и подвохи"
lang: ru
track: rabbitmq
kind: recipe
doc: expert
slug: outbox
part: 2
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Outbox: выбор и подвохи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Альтернативы

| Подход | Суть | Проблема |
|---|---|---|
| Публиковать после commit | просто | падение между ними теряет событие |
| Публиковать до commit | просто | событие о том, чего нет |
| Транзакции AMQP | атомарность внутри брокера | не связывают базу и брокер |
| Outbox с опросом | надёжно | задержка и нагрузка опроса |
| CDC по журналу базы | без опроса | отдельная инфраструктура |

## Подвохи

1. **Пометить отправленной до подтверждения** — потеря.
2. **Без `mandatory`** событие без подходящей очереди пропадёт, а брокер всё равно подтвердит.
3. **Новый `message_id` при каждой попытке** ломает дедупликацию: идентификатор создаётся при записи в outbox.
4. **Дедупликация в памяти** не переживает перезапуск.
5. **Подписчик, появившийся позже**, не получит прошлые события.
6. **Несколько relay без блокировок** множат дубликаты.
7. **Временная очередь у получателя** теряет события при отключении.

## Вопросы с собеседований

<details><summary>1. Какую проблему решает outbox?</summary>

Двойную запись в базу и брокер без общей транзакции.

</details>
<details><summary>2. Гарантирует ли exactly-once?</summary>

Нет: минимум один раз плюс идемпотентность.

</details>
<details><summary>3. Что такое inbox?</summary>

Таблица обработанных сообщений на стороне получателя.

</details>
<details><summary>4. Когда помечать строку?</summary>

После подтверждения брокера.

</details>
<details><summary>5. Почему возможны дубликаты?</summary>

Падение между подтверждением и пометкой.

</details>
<details><summary>6. Что даёт `mandatory`?</summary>

Ошибку, если сообщение никуда не попало.

</details>
<details><summary>7. Как ускорить relay?</summary>

Пачки, асинхронные подтверждения, несколько экземпляров с блокировками.

</details>
<details><summary>8. Чем CDC отличается от опроса?</summary>

Читает журнал изменений вместо таблицы.

</details>
<details><summary>9. Как следить за здоровьем?</summary>

По возрасту старейшей неотправленной строки.

</details>
<details><summary>10. Вопрос с подвохом: подтверждение брокера значит, что получатель обработал событие?</summary>

Нет, только что брокер принял сообщение.

</details>

## Связанные материалы

- [Очередь задач с повторами](../task-queue-with-retries/overview.ru.md)

## Источники

- [Consumer acknowledgements and publisher confirms](https://www.rabbitmq.com/docs/confirms)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
