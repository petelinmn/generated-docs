---
title: "Квиз: архитектура Blazor"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: архитектура Blazor

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 От чего должен зависеть компонент списка заказов?

<details><summary>Ответ</summary>

От контракта вроде `IOrderSource`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где держать бизнес-правила? A. В разметке B. В модели предметной области C. В `_Imports.razor`

<details><summary>Ответ</summary>

B. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что кладут в `Shared`?

<details><summary>Ответ</summary>

Контракты и DTO, нужные серверу и клиенту. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как группировать файлы в растущем проекте?

<details><summary>Ответ</summary>

По фичам. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем view model?

<details><summary>Ответ</summary>

Проверять логику экрана без рендерера. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найдите ошибку: reducer добавляет элемент в существующий список и возвращает то же состояние.

<details><summary>Ответ</summary>

Ссылка не меняется, подписчики не узнают; создавайте новое состояние. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. Компонент отписывается в `Dispose`. B. `Reduce` обращается к базе. C. Фоновые действия требуют `InvokeAsync` у подписчика.

<details><summary>Ответ</summary>

A и C. `Reduce` — чистая функция. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Чем опасен singleton с корзиной пользователя на сервере?

<details><summary>Ответ</summary>

Корзина станет общей для всех. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как оболочка показывает виджет неизвестного типа?

<details><summary>Ответ</summary>

Через `DynamicComponent`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Сколько живёт scoped-сервис в WebAssembly?

<details><summary>Ответ</summary>

Всё время работы приложения. → [Экспертная теория](expert.ru.md)

</details>
