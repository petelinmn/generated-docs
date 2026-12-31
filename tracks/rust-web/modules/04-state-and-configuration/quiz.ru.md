---
title: "Квиз: 04 · Состояние и конфигурация"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# Квиз: 04 · Состояние и конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что произойдёт, если забыть `with_state`?

- A) ошибка 500 при запросе
- B) паника при запуске
- C) ошибка компиляции
- D) состояние по умолчанию

<details>
<summary>Ответ</summary>


**C.** `Router<AppState>` нельзя запустить. Ошибка 500 характерна для забытого `Extension`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему счётчик лежит в `Arc`?

<details>
<summary>Ответ</summary>


Иначе каждый запрос менял бы свою копию. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда разбирать настройки?

<details>
<summary>Ответ</summary>


Один раз при запуске. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Нужен ли `Arc` вокруг `reqwest::Client`?

<details>
<summary>Ответ</summary>


Нет, он уже дёшево клонируется. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что должно быть в сообщении о неверной настройке?

<details>
<summary>Ответ</summary>


Имя переменной, значение и причина; для секретов — без значения. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Зачем `FromRef`?

<details>
<summary>Ответ</summary>


Чтобы обработчик получал только нужную часть состояния. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как проверить маршруты без базы?

<details>
<summary>Ответ</summary>


Положить в состояние трейт-объект с поддельной реализацией. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Когда вызывать `with_state` у вложенного маршрутизатора со своим состоянием?

<details>
<summary>Ответ</summary>


До `nest`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем поможет `#[axum::debug_handler]`?

<details>
<summary>Ответ</summary>


Даёт понятную ошибку, почему функция не подходит как обработчик. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Как не напечатать ключ вместе с настройками?

<details>
<summary>Ответ</summary>


Обёртка со своим `Debug` или крейт `secrecy`. → [Экспертная теория](expert.ru.md)


</details>
