---
title: "Квиз: 11 · Надёжность"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Надёжность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сервер перегружен всеми сразу. Каким кодом отклонить лишний запрос?

- A) 400
- B) 429
- C) 500
- D) 503

<details>
<summary>Ответ</summary>


**D.** 429 — когда превысил конкретный клиент. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Ведро вмещает 3 жетона. Сколько запросов подряд пройдёт у нового клиента?

<details>
<summary>Ответ</summary>


Три. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `RemoteAddr` не годится как ключ за прокси?

<details>
<summary>Ответ</summary>


Это адрес прокси, общий для всех. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делает `Shutdown` с начатыми запросами?

<details>
<summary>Ответ</summary>


Ждёт их до истечения срока. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем снимать готовность до `Shutdown`?

<details>
<summary>Ответ</summary>


Чтобы балансировщик перестал слать новых. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Поставщик лежит, запросы лавки ждут по 5 секунд. Что поможет?

<details>
<summary>Ответ</summary>


Размыкатель и короткий срок. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Предел 100 в минуту, копий сервера 4, счёт в памяти. Сколько получит клиент?

<details>
<summary>Ответ</summary>


До 400. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Отменяет ли `WriteTimeout` контекст запроса?

<details>
<summary>Ответ</summary>


Нет; срок контекста задают отдельно. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Обработчик запустил горутину, и она запаниковала. Спасёт ли `recover` в middleware?

<details>
<summary>Ответ</summary>


Нет: он ловит панику только своей горутины. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 `Shutdown` вернул `context deadline exceeded`. Что дальше?

<details>
<summary>Ответ</summary>


Часть запросов ещё идёт; вызвать `Close` и завершиться. → [Экспертная теория](expert.ru.md)


</details>
