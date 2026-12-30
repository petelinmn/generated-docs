---
title: "Квиз: 02 · Параметры и тело запроса"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 02 · Параметры и тело запроса

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `def create(item: Item)`, где `Item` — модель. Откуда берётся `item`?

- A) строка запроса
- B) JSON-тело
- C) заголовки
- D) путь

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Какой параметр обязателен?

- A) `q: str = "x"`
- B) `q: str | None = None`
- C) `q: str`
- D) `q: int = 0`

<details>
<summary>Ответ</summary>


**C.** Нет значения по умолчанию. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Аргумент `user_agent: str = Header()` читает заголовок:

- A) `user_agent`
- B) `User-Agent`
- C) `useragent`
- D) `X-User-Agent`

<details>
<summary>Ответ</summary>


**B.** Подчёркивания становятся дефисами. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Где не стоит передавать токен?

- A) в заголовке
- B) в cookie
- C) в строке запроса
- D) в теле `POST`

<details>
<summary>Ответ</summary>


**C.** Адреса пишутся в журналы. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Как принять `?tag=a&tag=b`?

- A) `tag: str`
- B) `tag: Annotated[list[str], Query()]`
- C) `tag: list[str]`
- D) `tag: tuple`

<details>
<summary>Ответ</summary>


**B.** Без `Query()` список ожидается в теле. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Обработчик с `Form()`, клиент прислал JSON:

- A) сработает
- B) 422
- C) 500
- D) 415 всегда

<details>
<summary>Ответ</summary>


**B.** Поля формы не найдены. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что верно об `UploadFile`? (несколько ответов)

- A) большой файл уходит на диск
- B) `filename` можно использовать как путь
- C) `content_type` задаёт клиент
- D) всегда весь в памяти

<details>
<summary>Ответ</summary>


**A, C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Модель `qty: int`, пришло `{"qty": "5", "x": 1}` в обычном режиме:

<details>
<summary>Ответ</summary>


Проходит: `qty` станет `5`, `x` отброшено. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `def f(tags: list[str] | None = None)` на `GET /f?tags=a`:

- A) `["a"]`
- B) `None`
- C) 422
- D) `"a"`

<details>
<summary>Ответ</summary>


**B.** Без `Query()` список читается из тела. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что делает `extra="forbid"` в модели параметров запроса?

<details>
<summary>Ответ</summary>


Незнакомый параметр приводит к 422, а не игнорируется. → [Экспертная теория](expert.ru.md)


</details>
