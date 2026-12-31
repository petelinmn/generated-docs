---
title: "Квиз: 09 · Тестирование"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как подменить текущего пользователя в тесте?

- A) изменить обработчик
- B) `app.dependency_overrides`
- C) переменной окружения
- D) отдельным приложением

<details>
<summary>Ответ</summary>


**B.** Приложение остаётся прежним. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Выполнится ли `lifespan` у `TestClient(app)` без `with`?

<details>
<summary>Ответ</summary>


Нет. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Кто вернул `422` на `count = 0`?

<details>
<summary>Ответ</summary>


Схема Pydantic; обработчик не вызывался. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что проверить кроме статуса при отказе?

<details>
<summary>Ответ</summary>


Что склад и письма не изменились. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему замены очищают?

<details>
<summary>Ответ</summary>


Приложение одно на все тесты, замены достались бы следующим. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Обработчик вызвал `commit()`. Почему данные всё равно исчезли?

<details>
<summary>Ответ</summary>


Он завершил точку сохранения внутри внешней транзакции, а её откатили. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делает `MockTransport`?

<details>
<summary>Ответ</summary>


Отвечает вместо внешнего сервиса, без сети. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Запускает ли `ASGITransport` `lifespan`?

<details>
<summary>Ответ</summary>


Нет, нужен `asgi-lifespan` или замена ресурсов. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Замена `lambda name: ...` даёт `422`. Почему?

<details>
<summary>Ответ</summary>


FastAPI считает `name` обязательным параметром запроса. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Как заметить удалённый адрес, если его тест тоже удалили?

<details>
<summary>Ответ</summary>


Сравнить схему OpenAPI с прошлым выпуском. → [Экспертная теория](expert.ru.md)


</details>
