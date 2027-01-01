---
title: "Квиз: 11 · Потоки и ограничения"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# Квиз: 11 · Потоки и ограничения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `TcpStream::connect` в браузере. Что будет?

- A) не соберётся
- B) соберётся и вернёт `Unsupported`
- C) соединится
- D) зависнет

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чем заменить `std::time::Instant`?

<details>
<summary>Ответ</summary>


`web_time::Instant`: он спрашивает `performance.now()`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Расчёт на 400 мс завернули в `async fn` без `.await`. Замрёт ли страница?

- A) нет
- B) да
- C) только в Firefox
- D) только один раз

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что общего у страницы и Worker с одним `.wasm`?

- A) память
- B) только код, память у каждого своя
- C) DOM
- D) всё

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Нужен ли Worker для расчёта на 1 мс?

- A) да
- B) нет, сообщения дороже
- C) только в Chrome
- D) всегда

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему частей больше, чем рабочих?

<details>
<summary>Ответ</summary>


Части разной тяжести: свободный рабочий берёт следующую, и никто не ждёт одного. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `SharedArrayBuffer` не определён. Чего не хватает?

- A) HTTPS-сертификата
- B) заголовков COOP и COEP
- C) Rust nightly
- D) Worker

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Два потока делают `load`, `add`, `store` над общей ячейкой. Что будет?

- A) верный ответ
- B) часть прибавлений потеряется
- C) ловушка
- D) взаимная блокировка

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Worker бросил исключение, а `Promise` ждёт вечно. Что забыли?

- A) `await`
- B) `onerror`
- C) `terminate`
- D) `id`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Чем запустить `wasm32-wasip1-threads` сегодня?

- A) Wasmtime с флагом
- B) современный Wasmtime его уже не поддерживает
- C) браузером
- D) `cargo run`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Сервер записал `usize` в файл, браузер читает ерунду. Почему?

<details>
<summary>Ответ</summary>


8 байтов против 4: в формате нужен тип с точным размером. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 `par_iter` ускорил расчёт, но страница замирает. Что делать?

- A) больше потоков
- B) запускать весь расчёт из Worker
- C) `async`
- D) `sleep`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
