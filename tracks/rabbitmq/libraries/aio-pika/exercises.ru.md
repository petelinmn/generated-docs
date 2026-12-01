---
title: "Упражнения: aio-pika"
lang: ru
track: rabbitmq
kind: library
doc: exercises
slug: aio-pika
part: 2
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# Упражнения: aio-pika

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Отправить и прочитать

**Задача:** отправьте три сообщения и прочитайте итератором.

<details><summary>Решение</summary>

Пример из [основ](basics.ru.md#публикация-и-чтение) с тремя публикациями.

</details>

## 2. 🟡 Измерить параллельность

**Задача:** поменяйте prefetch на 1 и 20 и сравните пик.

<details><summary>Решение</summary>

В примере из [продвинутой теории](advanced.ru.md#параллельные-обработчики) пик равен prefetch, пока сообщений не меньше.

</details>

## 3. 🟡 Не терять публикации

**Задача:** сделайте так, чтобы отсутствие маршрута вызывало исключение.

<details><summary>Решение</summary>

`await connection.channel(on_return_raises=True)`.

</details>

## 4. 🔴 Корректная остановка

**Задача:** по сигналу остановки дождитесь текущих обработчиков.

<details><summary>Решение</summary>

Отмените потребителя `await queue.cancel(tag)`, считайте активные задачи и дождитесь `asyncio.Event`, затем закройте соединение.

</details>
