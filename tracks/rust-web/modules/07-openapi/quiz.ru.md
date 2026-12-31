---
title: "Квиз: 07 · OpenAPI"
lang: ru
track: rust-web
kind: module
doc: quiz
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · OpenAPI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Откуда берутся поля схемы при `ToSchema`?

- A) из базы данных
- B) из структуры Rust
- C) из первого запроса
- D) из `openapi.json`

<details>
<summary>Ответ</summary>


**B.** Макрос читает определение типа. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Обработчик возвращает 409, но в атрибуте этого нет. Что скажет компилятор?

<details>
<summary>Ответ</summary>


Ничего: ответы не проверяются. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем нужен `routes!`?

<details>
<summary>Ответ</summary>


Он регистрирует маршрут и описание вместе. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как в схеме выглядит `Option<String>`?

<details>
<summary>Ответ</summary>


Поле не входит в `required`, тип допускает `null`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Когда спецификацию пишут первой?

<details>
<summary>Ответ</summary>


Когда о договоре договариваются до разработки или у него несколько реализаций. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Отклонит ли сервер `quantity: 1000` при `maximum = 100` в схеме?

<details>
<summary>Ответ</summary>


Нет, если нет отдельной проверки данных. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Безопасно ли добавить обязательное поле в запрос?

<details>
<summary>Ответ</summary>


Нет: старые клиенты его не пришлют. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что даёт сохранённый `openapi.json` в ревью?

<details>
<summary>Ответ</summary>


Изменения договора видны как разница в файле. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Две структуры `Item` из разных модулей попали в описание. Чем это грозит?

<details>
<summary>Ответ</summary>


Одна схема заменит другую. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему большие `u64` отдают строками?

<details>
<summary>Ответ</summary>


JavaScript хранит числа точно только до 2⁵³. → [Экспертная теория](expert.ru.md)


</details>
