---
title: "Квиз: 03 · Пул и context"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Квиз: 03 · Пул и context

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько соединений откроет пул с `MaxConns = 3` под девятью запросами?

<details>
<summary>Ответ</summary>


Не больше трёх. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Пул занят, у контекста дедлайн. Что будет?

- A) откроется лишнее соединение
- B) ожидание, затем ошибка дедлайна
- C) паника
- D) запрос выполнится без соединения

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что вызвать после `Acquire`?

<details>
<summary>Ответ</summary>


`defer conn.Release()`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `pgx.Conn` из нескольких горутин:

<details>
<summary>Ответ</summary>


Нельзя; нужен пул. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `MaxConns` по умолчанию в pgxpool:

- A) 1
- B) max(4, число процессоров)
- C) 100
- D) без ограничения

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Код SQLSTATE при `statement_timeout`:

<details>
<summary>Ответ</summary>


`57014`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как безопасно изменить настройку на время операции?

<details>
<summary>Ответ</summary>


`SET LOCAL` в транзакции. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Где регистрировать свои типы?

<details>
<summary>Ответ</summary>


В `AfterConnect`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Запрос внутри цикла по `pool.Query` при маленьком пуле:

<details>
<summary>Ответ</summary>


Может привести к взаимной блокировке. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Подключается ли `pgxpool.New` сразу?

<details>
<summary>Ответ</summary>


Не обязательно; проверяют `Ping`. → [Экспертная теория](expert.ru.md)


</details>
