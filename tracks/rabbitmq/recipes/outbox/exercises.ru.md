---
title: "Упражнения: outbox"
lang: ru
track: rabbitmq
kind: recipe
doc: exercises
slug: outbox
part: 2
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Упражнения: outbox

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Несколько заказов

**Задача:** создайте пять заказов и опубликуйте их.

<details><summary>Решение</summary>

Вызовите `create_order` пять раз перед `relay`; relay вернёт число отправленных строк.

</details>

## 2. 🟡 Откат

**Задача:** убедитесь, что при ошибке внутри транзакции нет ни заказа, ни события.

<details><summary>Решение</summary>

Бросьте исключение внутри блока `with db:` после обеих вставок и проверьте `SELECT COUNT(*)` в обеих таблицах — нули.

</details>

## 3. 🟡 Inbox

**Задача:** замените множество на таблицу.

<details><summary>Решение</summary>

Таблица `inbox(message_id TEXT PRIMARY KEY)`; в одной транзакции `INSERT`, при `sqlite3.IntegrityError` — дубликат, затем `basic_ack`.

</details>

## 4. 🔴 Очистка

**Задача:** удаляйте отправленные строки пачками.

<details><summary>Решение</summary>

`DELETE FROM outbox WHERE id IN (SELECT id FROM outbox WHERE sent = 1 ORDER BY id LIMIT 1000)` по расписанию.

</details>
