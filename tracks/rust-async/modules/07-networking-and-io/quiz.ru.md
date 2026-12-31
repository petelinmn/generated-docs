---
title: "Квиз: 07 · Сеть и ввод-вывод"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 07-networking-and-io
part: 2
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Сеть и ввод-вывод

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Клиент дважды вызвал `write_all`. Сколько раз сработает `read` у сервера?

- A) ровно два
- B) один
- C) заранее неизвестно
- D) по числу строк

<details>
<summary>Ответ</summary>


**C.** TCP не сохраняет границ записи. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем `spawn` на каждое соединение?

<details>
<summary>Ответ</summary>


Медленный клиент не задерживает остальных. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что вернёт `next_line` после закрытия соединения?

<details>
<summary>Ответ</summary>


`Ok(None)`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем `write_all` надёжнее `write`?

<details>
<summary>Ответ</summary>


Записывает все байты, а не сколько получилось. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что делает `BufReader`?

<details>
<summary>Ответ</summary>


Копит байты и отдаёт целые строки. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что означает `Ok(None)` из `decode`?

<details>
<summary>Ответ</summary>


Кадр ещё не пришёл целиком. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему кадр ограничивают по длине?

<details>
<summary>Ответ</summary>


Чтобы чужие четыре байта не заставили выделить гигабайты. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Две задачи пишут в один сокет. Что не так?

<details>
<summary>Ответ</summary>


Части сообщений перемешаются; пишет одна задача. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Дошли ли данные, если `write_all` вернул `Ok`?

<details>
<summary>Ответ</summary>


Неизвестно: они в буфере ядра. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что потеряется без `flush` у `BufWriter`?

<details>
<summary>Ответ</summary>


Незаписанный остаток буфера. → [Экспертная теория](expert.ru.md)


</details>
