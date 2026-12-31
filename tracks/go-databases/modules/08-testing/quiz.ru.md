---
title: "Квиз: 08 · Тестирование"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В запросе перепутаны столбцы одного типа. Какой тест это найдёт?

- A) с подделкой драйвера
- B) с подделкой хранилища
- C) на настоящей базе
- D) проверка типов Go

<details>
<summary>Ответ</summary>


**C.** Остальные запрос не выполняют. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как тест с транзакцией убирает за собой?

<details>
<summary>Ответ</summary>


Отменяет её, ничего не сохраняя. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему функции принимают интерфейс, а не пул?

<details>
<summary>Ответ</summary>


Чтобы тест или бизнес-операция передали свою транзакцию. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Когда выполняется `TestMain`?

<details>
<summary>Ответ</summary>


Один раз на пакет, вокруг всех тестов. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему проверка ошибки базы должна быть последней в транзакции?

<details>
<summary>Ответ</summary>


После ошибки транзакция не принимает запросы. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему продажу последней пачки проверяют на отдельной базе?

<details>
<summary>Ответ</summary>


Нужны несколько соединений и настоящий `COMMIT`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Два пакета упали с «database already exists». Причина?

<details>
<summary>Ответ</summary>


Пакеты идут параллельно и используют одно имя шаблона. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Где запускать контейнер: в каждом тесте или в `TestMain`?

<details>
<summary>Ответ</summary>


В `TestMain`: запуск длится секунды. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему нельзя ждать `id = 1` даже после отката?

<details>
<summary>Ответ</summary>


Последовательности не откатываются. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Очистка в `t.Cleanup` падает с `context canceled`. Почему?

<details>
<summary>Ответ</summary>


`t.Context()` уже отменён. → [Экспертная теория](expert.ru.md)


</details>
