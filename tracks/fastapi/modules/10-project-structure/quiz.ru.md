---
title: "Квиз: 10 · Структура приложения"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Структура приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где открывать соединения с базой?

- A) при импорте модуля
- B) в `lifespan`
- C) в каждом обработчике
- D) в классе настроек

<details>
<summary>Ответ</summary>


**B.** Там же их закрывают. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что даёт `prefix` у `APIRouter`?

<details>
<summary>Ответ</summary>


Общее начало адресов всей группы. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем `payment_key` без значения по умолчанию?

<details>
<summary>Ответ</summary>


Приложение не запустится без него, и ошибка видна сразу. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Кто превращает `OutOfStock` в `409`?

<details>
<summary>Ответ</summary>


Обработчик исключений, зарегистрированный в `create_app`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что покажет `print(settings)` для `SecretStr`?

<details>
<summary>Ответ</summary>


Звёздочки. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Как защитить целую группу адресов?

<details>
<summary>Ответ</summary>


`dependencies=[...]` у маршрутизатора или при `include_router`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Когда слой лишний?

<details>
<summary>Ответ</summary>


Когда он только передаёт вызов дальше. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Нужна ли новая версия для необязательного поля?

<details>
<summary>Ответ</summary>


Нет, это совместимое изменение. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Действует ли `FastAPI(dependencies=...)` на приложение под `mount`?

<details>
<summary>Ответ</summary>


Нет, ему нужна своя защита. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему миграции не запускают в `lifespan`?

<details>
<summary>Ответ</summary>


Он выполняется в каждом процессе, и миграции пойдут одновременно. → [Экспертная теория](expert.ru.md)


</details>
