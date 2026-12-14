---
title: "Квиз: DI и состояние"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: DI и состояние

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Как получить сервис в разметке?

<details><summary>Ответ</summary>

`@inject Тип Имя`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что означает `Scoped` в Interactive Server?

<details><summary>Ответ</summary>

Один экземпляр на circuit. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Корзина в singleton. Что не так?

<details><summary>Ответ</summary>

Она общая для всех пользователей. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем событие `Changed`?

<details><summary>Ответ</summary>

Чтобы другие компоненты перерисовались. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Данные на странице мигают и запрашиваются дважды. Что сделать?

<details><summary>Ответ</summary>

`[PersistentState]`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Два компонента `@inherits OwningComponentBase<DbSession>`. Сколько экземпляров?

<details><summary>Ответ</summary>

Два. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Можно ли сохранить токен через `[PersistentState]`?

<details><summary>Ответ</summary>

Не стоит: значение попадает в HTML. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Почему чтение `localStorage` в `OnInitializedAsync` падает?

<details><summary>Ответ</summary>

При пререндеринге нет JS. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как внедрить реализацию по ключу?

<details><summary>Ответ</summary>

`[Inject(Key = "casual")]`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: пользователи иногда видят чужие данные. Где искать?

<details><summary>Ключевые пункты ответа</summary>

- Статические поля и singleton-сервисы с состоянием.
- Кэш без ключа пользователя.

</details>
