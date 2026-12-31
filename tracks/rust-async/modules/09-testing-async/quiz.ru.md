---
title: "Квиз: 09 · Тестирование асинхронного кода"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Тестирование асинхронного кода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько настоящего времени займёт тест с `sleep` на час при `start_paused = true`?

- A) час
- B) около секунды на каждый час
- C) почти нисколько
- D) тест зависнет

<details>
<summary>Ответ</summary>


**C.** Часы прыгают к таймеру, когда всем задачам остаётся ждать. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Задача внутри теста запаниковала. Упадёт ли тест сам?

<details>
<summary>Ответ</summary>


Нет, нужно дождаться `JoinHandle`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Чем заменить `sleep` перед проверкой результата задачи?

<details>
<summary>Ответ</summary>


Ожиданием сообщения в канале или завершения задачи. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Какой `Instant` подчиняется остановленным часам?

<details>
<summary>Ответ</summary>


`tokio::time::Instant`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Включает ли `features = full` управление временем?

<details>
<summary>Ответ</summary>


Нет, нужна `test-util`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Как не обращаться к настоящему банку?

<details>
<summary>Ответ</summary>


Принимать трейт и подставить поддельную реализацию. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что проверяет `tokio_test::io::Builder`?

<details>
<summary>Ответ</summary>


Последовательность чтений и записей. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему `serve` обобщена по `AsyncRead + AsyncWrite`?

<details>
<summary>Ответ</summary>


Чтобы вместо сокета подставить поток в памяти. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем опасно остановленное время с настоящими сокетами?

<details>
<summary>Ответ</summary>


Таймаут сработает раньше ответа. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что показывает `is_woken()`?

<details>
<summary>Ответ</summary>


Разбудили ли задачу после `Pending`. → [Экспертная теория](expert.ru.md)


</details>
