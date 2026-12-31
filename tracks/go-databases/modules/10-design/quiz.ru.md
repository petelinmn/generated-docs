---
title: "Квиз: 10 · Слой доступа к данным"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Слой доступа к данным

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где в Go лучше объявить интерфейс `Store`?

- A) рядом с реализацией для PostgreSQL
- B) в пакете, который им пользуется
- C) в общем пакете `interfaces`
- D) в `main`

<details>
<summary>Ответ</summary>


**B.** Потребитель перечисляет только нужное. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт `orderspg`, если чая нет?

<details>
<summary>Ответ</summary>


`orders.ErrNoTea`, а не `pgx.ErrNoRows`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему функция в `InTx` получает `Store` параметром?

<details>
<summary>Ответ</summary>


Этот `Store` связан с транзакцией; другой пошёл бы мимо неё. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как проверить скидку без базы?

<details>
<summary>Ответ</summary>


Подделкой `Store` в памяти. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Кто должен вызывать `Commit`?

<details>
<summary>Ответ</summary>


Граница операции — `InTx`, а не метод хранилища. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему не отправить сообщение складу сразу после `COMMIT`?

<details>
<summary>Ответ</summary>


Программа может упасть между шагами, и оно потеряется. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Сообщение из ящика пришло дважды. Это ошибка?

<details>
<summary>Ответ</summary>


Нет, доставка «хотя бы один раз»; получатель отбрасывает повтор по номеру. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как собрать страницу из трёх таблиц?

<details>
<summary>Ответ</summary>


Одним запросом и структурой для чтения. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем опасен вызов банка внутри транзакции?

<details>
<summary>Ответ</summary>


Держит блокировки и соединение, а отменить оплату откатом нельзя. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 `InTx` повторяет функцию при `40001`. Чего в ней не должно быть?

<details>
<summary>Ответ</summary>


Внешних действий: они выполнятся дважды. → [Экспертная теория](expert.ru.md)


</details>
