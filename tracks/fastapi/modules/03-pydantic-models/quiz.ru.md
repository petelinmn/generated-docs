---
title: "Квиз: 03 · Модели и ответы"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 03-pydantic-models
part: 1
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 03 · Модели и ответы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `response_model`?

- A) проверяет вход
- B) фильтрует и проверяет ответ
- C) задаёт путь
- D) шифрует тело

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Код для повторной регистрации того же email:

- A) 200
- B) 404
- C) 409
- D) 500

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как вернуть 404?

- A) `return 404`
- B) `raise HTTPException(404)`
- C) `return HTTPException(404)`
- D) `print(404)`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Функция вернула данные, не подходящие под модель ответа. Клиент получит:

- A) 422
- B) 500
- C) 200 с данными
- D) 404

<details>
<summary>Ответ</summary>


**B.** Это ошибка сервера. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Что отличает «поле не прислали»?

- A) `exclude_none`
- B) `exclude_unset`
- C) `by_alias`
- D) `strict`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Зачем `responses={404: {"model": Error}}`?

- A) чтобы вернуть 404 автоматически
- B) чтобы описать этот код в схеме
- C) чтобы перехватить исключение
- D) это обязательно для `HTTPException`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что верно о `model_copy(update=…)`?

- A) проверяет новые значения
- B) не проверяет
- C) меняет исходный объект
- D) работает только с `dict`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Вернули `JSONResponse(record)` при `response_model=UserOut`. Что в ответе?

<details>
<summary>Ответ</summary>


Вся запись: объект ответа отправляется как есть. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Аннотация `-> UserOut`, возвращён `UserInDB(UserOut)` с `password_hash`:

- A) поле попадёт в ответ
- B) поле будет отфильтровано
- C) 500
- D) 422

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Зачем `from_attributes=True`?

<details>
<summary>Ответ</summary>


Чтобы модель читала атрибуты объекта, например из ORM. → [Экспертная теория](expert.ru.md)


</details>
