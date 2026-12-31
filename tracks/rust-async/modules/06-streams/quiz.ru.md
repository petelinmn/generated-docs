---
title: "Квиз: 06 · Потоки значений"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# Квиз: 06 · Потоки значений

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как прочитать поток до конца?

- A) `for x in stream`
- B) `while let Some(x) = stream.next().await`
- C) `stream.await`
- D) `stream.recv()`

<details>
<summary>Ответ</summary>


**B.** `for` работает только с итераторами, `await` — с будущими. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Поток создан, но не читается. Что происходит?

<details>
<summary>Ответ</summary>


Ничего: он ленив. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как сделать поток из `mpsc::Receiver`?

<details>
<summary>Ответ</summary>


Обернуть в `ReceiverStream`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем `Stream` лучше `Vec`, если данных много?

<details>
<summary>Ответ</summary>


Первые элементы доступны сразу, всё в памяти не нужно. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Кто задаёт темп?

<details>
<summary>Ответ</summary>


Потребитель. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Нужны 1000 запросов, не больше 10 сразу, порядок не важен. Что выбрать?

<details>
<summary>Ответ</summary>


`map(...).buffer_unordered(10)`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что вернёт `try_collect`, если второй элемент — ошибка?

<details>
<summary>Ответ</summary>


Эту ошибку; остальное не читается. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Когда `chunks_timeout(3, 50ms)` отдаст пачку из одного элемента?

<details>
<summary>Ответ</summary>


Когда за 50 мс больше ничего не пришло или поток закончился. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Что означает `Ready(None)`?

<details>
<summary>Ответ</summary>


Поток закончился. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему долгая работа между `next()` вредит `buffered`?

<details>
<summary>Ответ</summary>


Начатые будущие в это время не опрашиваются. → [Экспертная теория](expert.ru.md)


</details>
