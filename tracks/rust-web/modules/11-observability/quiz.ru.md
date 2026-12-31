---
title: "Квиз: 11 · Наблюдаемость"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Наблюдаемость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как запись в обработчике получает номер запроса?

- A) обработчик передаёт его в `info!`
- B) из спана, открытого слоем журнала
- C) из базы
- D) из глобальной переменной

<details>
<summary>Ответ</summary>


**B.** Поля спана добавляются ко всем записям внутри него. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему метка — `/orders/{id}`, а не `/orders/7`?

<details>
<summary>Ответ</summary>


Иначе рядов станет столько, сколько заказов. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какой тип метрики нужен для задержек?

<details>
<summary>Ответ</summary>


Гистограмма. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем возвращать номер клиенту?

<details>
<summary>Ответ</summary>


Чтобы он сообщил его поддержке. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что лучше для тревоги: журнал или метрики?

<details>
<summary>Ответ</summary>


Метрики: дешёвые и сводные. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что лежит в `traceparent`?

<details>
<summary>Ответ</summary>


Версия, номер трассы, номер родительского спана, флаги. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Поставщик ответил с третьей попытки. Какой уровень?

<details>
<summary>Ответ</summary>


`warn`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как включить `debug` для одного модуля без пересборки?

<details>
<summary>Ответ</summary>


Через `RUST_LOG` и `EnvFilter`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем опасна запись журнала прямо в stdout?

<details>
<summary>Ответ</summary>


Медленный читатель блокирует потоки исполнителя. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Какая выборка сохранит редкие ошибки?

<details>
<summary>Ответ</summary>


С решением в конце, в коллекторе. → [Экспертная теория](expert.ru.md)


</details>
