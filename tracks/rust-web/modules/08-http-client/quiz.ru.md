---
title: "Квиз: 08 · HTTP-клиент"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · HTTP-клиент

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сервер вернул 500. Что вернёт `send().await`?

- A) `Err`
- B) `Ok` с ответом
- C) панику
- D) повторит запрос

<details>
<summary>Ответ</summary>


**B.** Ответ получен; статус проверяют отдельно. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Сколько ждёт `reqwest::Client::new()`?

<details>
<summary>Ответ</summary>


Бесконечно: предела по умолчанию нет. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Где хранить клиент в сервисе на axum?

<details>
<summary>Ответ</summary>


В состоянии приложения, один на всех. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему параметры передают через `query`, а не строкой?

<details>
<summary>Ответ</summary>


Они кодируются, и спецсимволы не меняют запрос. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем прятать `reqwest` за типом `Supplier`?

<details>
<summary>Ответ</summary>


Адреса, пределы и формат чужого API в одном месте; легко подменить в тесте. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Стоит ли повторять ответ 400?

<details>
<summary>Ответ</summary>


Нет, запрос неверен и останется неверным. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Платёж завершился по таймауту. Можно ли отправить его снова?

<details>
<summary>Ответ</summary>


Только с тем же ключом идемпотентности, который понимает сервер. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что вернёт разомкнутый размыкатель?

<details>
<summary>Ответ</summary>


Отказ сразу, без обращения к серверу. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем опасен `json()` для чужого сервера?

<details>
<summary>Ответ</summary>


Читает тело любого размера в память. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Сервер закрывает простаивающие соединения через 60 с. Что настроить?

<details>
<summary>Ответ</summary>


`pool_idle_timeout` меньше 60 с. → [Экспертная теория](expert.ru.md)


</details>
