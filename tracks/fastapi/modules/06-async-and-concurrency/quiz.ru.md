---
title: "Квиз: 06 · Асинхронность"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 06 · Асинхронность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где выполняется обработчик `def`?

<details>
<summary>Ответ</summary>


В пуле потоков. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Пять запросов к `async def` с `time.sleep(0.2)` займут около:

- A) 0,2 с
- B) 1 с
- C) 0,04 с
- D) 5 с

<details>
<summary>Ответ</summary>


**B.** Цикл обслуживает их по очереди. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какой статус уместен, если внешняя служба не ответила вовремя?

<details>
<summary>Ответ</summary>


504. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как ждать цену и остаток одновременно?

<details>
<summary>Ответ</summary>


`TaskGroup` или `gather`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 80 запросов по 0,2 с к `def`-обработчику:

<details>
<summary>Ответ</summary>


Около 0,4 с: в пуле 40 потоков. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Как вызвать блокирующую функцию из `async def`?

<details>
<summary>Ответ</summary>


`await run_in_threadpool(func, ...)`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Переживёт ли фоновая задача перезапуск сервера?

<details>
<summary>Ответ</summary>


Нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Прервёт ли `asyncio.timeout` блокирующий вызов в потоке?

<details>
<summary>Ответ</summary>


Поток доработает: отменить его нельзя. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Счётчик в переменной при 4 workers:

<details>
<summary>Ответ</summary>


У каждого процесса свой. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Зачем хранить ссылку на задачу из `create_task`?

<details>
<summary>Ответ</summary>


Иначе её может удалить сборщик мусора. → [Экспертная теория](expert.ru.md)


</details>
