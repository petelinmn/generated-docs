---
title: "Квиз: httpx"
lang: ru
track: python
kind: library
doc: quiz
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: httpx

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что вернёт `client.get(...)` при ответе 404?

- A) Поднимет `ConnectError`
- B) Объект `Response` со `status_code == 404`
- C) Поднимет `HTTPStatusError`
- D) `None`

<details><summary>Ответ</summary>

**B.** Ошибкой его делает `raise_for_status()`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тайм-аут у httpx по умолчанию?

- A) 30 секунд
- B) 1 секунда
- C) 5 секунд на фазу
- D) Нет тайм-аута

<details><summary>Ответ</summary>

**C.** `Timeout(5.0)`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как передать `?q=python&page=2`?

- A) `json={...}`
- B) `data={...}`
- C) `headers={...}`
- D) `params={"q": "python", "page": 2}`

<details><summary>Ответ</summary>

**D.** `params` — строка запроса.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему лучше `Client`, чем `httpx.get` в цикле?

- A) Пул соединений и общие настройки
- B) `httpx.get` асинхронный
- C) `httpx.get` не поддерживает JSON
- D) Разницы нет

<details><summary>Ответ</summary>

**A.** Переиспользование соединений.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как скачать файл в 2 ГБ?

- A) Увеличить тайм-аут
- B) `client.stream(...)` и `iter_bytes()`
- C) `r.content`
- D) `r.json()`

<details><summary>Ответ</summary>

**B.** Тело читается частями.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем подменить сеть в тестах?

- A) Локальный сервер обязателен
- B) Никак
- C) `httpx.MockTransport`
- D) `unittest.mock.patch("socket")`

<details><summary>Ответ</summary>

**C.** Транспорт — единственное место ввода-вывода.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как ограничить 5 одновременными запросами в asyncio?

- A) `timeout=5`
- B) `retries=5`
- C) `http2=True`
- D) `asyncio.Semaphore(5)` вокруг запроса

<details><summary>Ответ</summary>

**D.** Или `Limits(max_connections=5)`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что повторяет `HTTPTransport(retries=3)`?

- A) Только неудачные подключения
- B) Ответы 5xx
- C) Тайм-ауты чтения
- D) Всё

<details><summary>Ответ</summary>

**A.** Для 5xx — tenacity.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Поймает ли `except httpx.HTTPError` ошибку из `httpx2`?

- A) Только в async
- B) Нет, классы разные
- C) Да, это один пакет
- D) Только при `alias_httpx()`

<details><summary>Ответ</summary>

**B.** Разные пакеты и импорты.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему ответ 301 с пустым телом?

- A) Нужен HTTP/2
- B) Тайм-аут
- C) Редиректы по умолчанию не выполняются
- D) Сервер сломан

<details><summary>Ответ</summary>

**C.** `follow_redirects=True`.
→ [Экспертная теория](expert.ru.md)

</details>
