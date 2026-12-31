---
title: "Квиз: 13 · Эксплуатация"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# Квиз: 13 · Эксплуатация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делят два процесса, запущенные `--workers 2`?

- A) глобальные переменные
- B) кэш `lru_cache`
- C) порт, на котором приходят запросы
- D) пул соединений

<details>
<summary>Ответ</summary>


**C.** Всё, что в памяти, у каждого процесса своё. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 База недоступна. Какая проверка должна отказать?

<details>
<summary>Ответ</summary>


Готовность. Перезапуск базу не вернёт. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что делает сервер с начатым запросом при `SIGTERM`?

<details>
<summary>Ответ</summary>


Дорабатывает, в пределах `--timeout-graceful-shutdown`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему `CMD` пишут списком?

<details>
<summary>Ответ</summary>


Иначе сигнал получит оболочка, а не Uvicorn. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Когда уместен `--reload`?

<details>
<summary>Ответ</summary>


Только при разработке. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Поставщик завис. Как не зависнуть самому?

<details>
<summary>Ответ</summary>


`asyncio.timeout` вокруг вызова и ответ `504`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что вернёт сервер сверх `--limit-concurrency`?

<details>
<summary>Ответ</summary>


`503` сразу, без очереди. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем полезен `x-request-id` в ответе?

<details>
<summary>Ответ</summary>


По номеру из жалобы клиента находятся все строки журнала. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 После обновления за балансировщиком видны редкие `502`. Что проверить?

<details>
<summary>Ответ</summary>


`--timeout-keep-alive` больше простоя балансировщика, паузу перед остановкой. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 4 процесса, пул 5+10, 10 подов. Сколько соединений возможно?

<details>
<summary>Ответ</summary>


600: 4 × 15 × 10. Для PostgreSQL с пределом 100 это слишком много. → [Экспертная теория](expert.ru.md)


</details>
