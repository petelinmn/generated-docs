---
title: "Квиз: 04 · Внедрение зависимостей"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 04 · Внедрение зависимостей

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что передают в `Depends`?

- A) результат функции
- B) саму функцию
- C) строку с именем
- D) словарь

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где выполняется код после `yield`?

<details>
<summary>Ответ</summary>


После обработчика, это уборка. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зависимость бросила 401. Обработчик вызовется?

<details>
<summary>Ответ</summary>


Нет. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Видны ли параметры зависимости в OpenAPI?

<details>
<summary>Ответ</summary>


Да. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как заменить зависимость в тесте?

<details>
<summary>Ответ</summary>


`app.dependency_overrides`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Две зависимости используют `settings`. Сколько вызовов за запрос?

<details>
<summary>Ответ</summary>


Один. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делает `Depends()` без аргумента у параметра типа `Limits`?

<details>
<summary>Ответ</summary>


Создаёт `Limits` из параметров запроса. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как защитить все маршруты `/admin`?

<details>
<summary>Ответ</summary>


`dependencies` у маршрутизатора. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Какой `scope` нужен для потокового ответа из базы?

<details>
<summary>Ответ</summary>


`request`: ресурс должен жить, пока пишется тело. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему не получается подменить `require("admin")`?

<details>
<summary>Ответ</summary>


Каждый вызов фабрики — новый объект функции. → [Экспертная теория](expert.ru.md)


</details>
