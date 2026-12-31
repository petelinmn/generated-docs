---
title: "Квиз: 12 · Производительность и поставка"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · Производительность и поставка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем собирают программу для сервера?

- A) `cargo run`
- B) `cargo build`
- C) `cargo build --release`
- D) `cargo check`

<details>
<summary>Ответ</summary>


**C.** Без `--release` нет оптимизаций, а `check` файла не создаёт. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что означает p99 = 1,2 мс?

<details>
<summary>Ответ</summary>


99% запросов уложились в 1,2 мс. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Клиентов стало 1000, пропускная способность не выросла. Что вырастет?

<details>
<summary>Ответ</summary>


Задержка. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему числа из опыта нельзя обещать заказчику?

<details>
<summary>Ответ</summary>


Генератор делил процессор с сервисом, а обработчик не ходил в базу. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что сильнее всего изменил профиль `small`?

<details>
<summary>Ответ</summary>


Размер файла: вдвое. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему файл копируют из `target` в том же `RUN`?

<details>
<summary>Ответ</summary>


`target` лежит в кэше сборки и в слой не попадает. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Сервис в контейнере недоступен снаружи, хотя работает. Частая причина?

<details>
<summary>Ответ</summary>


Слушает `127.0.0.1` вместо `0.0.0.0`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что гарантирует `--locked`?

<details>
<summary>Ответ</summary>


Сборку с версиями из `Cargo.lock`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем открытый генератор честнее закрытого?

<details>
<summary>Ответ</summary>


Он не снижает частоту, когда сервис замирает. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему `panic = "abort"` плох для сервиса?

<details>
<summary>Ответ</summary>


Паника одного запроса завершит процесс. → [Экспертная теория](expert.ru.md)


</details>
