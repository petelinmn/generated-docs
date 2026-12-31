---
title: "Квиз: 09 · Тестирование сервиса"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Тестирование сервиса

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `oneshot`?

- A) открывает порт на один запрос
- B) передаёт запрос сервису без сети
- C) вызывает обработчик, минуя маршруты
- D) создаёт канал

<details>
<summary>Ответ</summary>


**B.** Запрос проходит все слои и маршрутизатор. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем приложение собирают отдельной функцией?

<details>
<summary>Ответ</summary>


Чтобы её вызывали и `main`, и тесты. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `app.clone()` видит те же заказы?

<details>
<summary>Ответ</summary>


Копируется `Arc`, а данные общие. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как проверить поведение при отказе банка?

<details>
<summary>Ответ</summary>


Передать подделку, возвращающую ошибку. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чего не увидит прямой вызов обработчика?

<details>
<summary>Ответ</summary>


Ошибок в пути, методе, извлекателях и слоях. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Зачем порт 0?

<details>
<summary>Ответ</summary>


Система выберет свободный. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему JSON не сравнивают с сериализованной структурой?

<details>
<summary>Ответ</summary>


Переименование поля изменит обе стороны. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Нужен ли `sleep` перед первым запросом к серверу?

<details>
<summary>Ответ</summary>


Нет: слушатель открыт до запуска задачи, соединение подождёт в очереди. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Когда axum сообщает о пересечении маршрутов?

<details>
<summary>Ответ</summary>


При построении, паникой. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему `collect()` на SSE повесит тест?

<details>
<summary>Ответ</summary>


Поток не заканчивается. → [Экспертная теория](expert.ru.md)


</details>
