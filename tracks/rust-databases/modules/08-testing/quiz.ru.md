---
title: "Квиз: 08 · Тестирование кода с базой"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Тестирование кода с базой

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что получает тест с `#[sqlx::test]`?

- A) подделку базы
- B) пул к новой базе с миграциями
- C) соединение с рабочей базой
- D) SQLite в памяти

<details>
<summary>Ответ</summary>


**B.** Для каждого теста создаётся своя база. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему два теста могут менять один товар параллельно?

<details>
<summary>Ответ</summary>


Базы разные. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что такое фикстура?

<details>
<summary>Ответ</summary>


Готовый набор данных для теста. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Найдёт ли подделка опечатку в SQL?

<details>
<summary>Ответ</summary>


Нет, SQL она не выполняет. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что остаётся после упавшего теста?

<details>
<summary>Ответ</summary>


Его база: данные можно посмотреть. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Когда тест с откатом невозможен?

<details>
<summary>Ответ</summary>


Код сам делает `commit` или берёт другое соединение. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему обычный тест не заметил перепродажу?

<details>
<summary>Ответ</summary>


В нём нет одновременных покупателей. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем построитель лучше общей фикстуры?

<details>
<summary>Ответ</summary>


В тесте видно только важное для него. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 После фикстуры с явными `id` вставка падает на уникальности. Почему?

<details>
<summary>Ответ</summary>


Последовательность не сдвинулась. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Можно ли на десяти строках проверить, что индекс используется?

<details>
<summary>Ответ</summary>


Нет: планировщик выберет полный просмотр. → [Экспертная теория](expert.ru.md)


</details>
