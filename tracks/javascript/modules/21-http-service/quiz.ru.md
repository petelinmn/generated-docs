---
title: "Квиз: HTTP-сервис на Node.js"
lang: ru
track: javascript
kind: module
doc: quiz
slug: 21-http-service
part: 3
tags: [http,nodejs,routing,middleware,graceful-shutdown,streams]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: HTTP-сервис на Node.js

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что содержит `req.url` на сервере `node:http`?

- A) Только строку запроса
- B) Путь и строку запроса
- C) Полный адрес с хостом
- D) Только путь

<details><summary>Ответ</summary>

**B.** Полный адрес собирают через `new URL`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой статус для неизвестного пути?

- A) 400
- B) 500
- C) 404
- D) 405

<details><summary>Ответ</summary>

**C.** 405 — путь есть, а метод не поддерживается.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем является `req`?

- A) Готовым объектом тела
- B) Промисом
- C) Строкой
- D) Читаемым потоком

<details><summary>Ответ</summary>

**D.** Тело читают по чанкам.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что значит порт `0` в `listen(0)`?

- A) Выбор свободного порта ОС
- B) Отключение сервера
- C) Порт 80
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Порт читают из `server.address().port`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой статус при слишком большом теле?

- A) 204
- B) 413
- C) 400
- D) 500

<details><summary>Ответ</summary>

**B.** Размер нужно считать при чтении.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `closeIdleConnections()`?

- A) Закрывает все соединения
- B) Ничего
- C) Закрывает простаивающие keep-alive соединения
- D) Останавливает сервер

<details><summary>Ответ</summary>

**C.** Все соединения закрывает `closeAllConnections()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чему равен `keepAliveTimeout` по умолчанию?

- A) 60 секунд
- B) 0
- C) 300 секунд
- D) 5 секунд

<details><summary>Ответ</summary>

**D.** `headersTimeout` — 60 с, `requestTimeout` — 300 с.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что передать клиенту при неожиданной ошибке?

- A) Общий ответ `500`, детали — в журнал
- B) `e.stack`
- C) `e.message`
- D) Ничего

<details><summary>Ответ</summary>

**A.** Внутренние детали раскрывают устройство.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что произойдёт при `res.writeHead` после `res.end`?

- A) Соединение закроется
- B) Ошибка `ERR_HTTP_HEADERS_SENT`
- C) Заголовки заменятся
- D) Ничего

<details><summary>Ответ</summary>

**B.** Ответ отправляют ровно один раз.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему долгий синхронный цикл в обработчике опасен?

- A) Ломает заголовки
- B) Закрывает порт
- C) Блокирует обработку всех запросов
- D) Увеличивает размер ответа

<details><summary>Ответ</summary>

**C.** Обработчики выполняются в одном потоке.
→ [Экспертная теория](expert.ru.md)

</details>
