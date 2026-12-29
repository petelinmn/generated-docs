---
title: "Квиз: Архитектура приложения"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Архитектура приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кто в MVP решает, что делать по щелчку?

<details><summary>Ответ</summary>

Презентер. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что не должен знать презентер?

<details><summary>Ответ</summary>

Конкретные элементы формы. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Зачем интерфейс `IOrderView`?

<details><summary>Ответ</summary>

Чтобы подменить форму, например в тесте. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где передают зависимости?

<details><summary>Ответ</summary>

В конструкторе. → [Базовая](basics.ru.md)

</details>

## 5. 🟡 Чем модель представления связана с формой?

<details><summary>Ответ</summary>

Привязками и командами. → [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как получать новые диалоги из контейнера?

<details><summary>Ответ</summary>

Через фабрику. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какой пакет даёт Generic Host?

<details><summary>Ответ</summary>

`Microsoft.Extensions.Hosting`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🔴 Что будет с transient-формой с `IDisposable` из корня?

<details><summary>Ответ</summary>

Контейнер удерживает её до своего освобождения. → [Экспертная](expert.ru.md)

</details>

## 9. 🔴 Что такое Supervising Controller?

<details><summary>Ответ</summary>

Простое отображение — привязкой, сложное — презентером. → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем опасна подписка на событие синглтона?

<details><summary>Ответ</summary>

Утечкой формы. → [Экспертная](expert.ru.md)

</details>
