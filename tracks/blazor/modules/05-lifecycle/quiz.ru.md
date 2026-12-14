---
title: "Квиз: жизненный цикл"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: жизненный цикл

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Сколько раз вызывается `OnInitialized` у одного экземпляра?

<details><summary>Ответ</summary>

Один. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что увидит пользователь, пока `OnInitializedAsync` ждёт?

<details><summary>Ответ</summary>

Разметку с ещё не заполненными полями — обычно «Loading». → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где реагировать на смену параметра маршрута того же компонента?

- A) `OnInitialized`
- B) `OnParametersSet`
- C) Конструктор

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что случится раньше при асинхронной инициализации: первый `OnAfterRender` или `OnParametersSet`?

<details><summary>Ответ</summary>

`OnAfterRender(firstRender: true)`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `StateHasChanged` в `OnAfterRender` ставят под условие?

<details><summary>Ответ</summary>

Иначе отрисовка вызывает сама себя бесконечно. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выбери верное про `Dispose`

- [ ] A) Вызывается при удалении компонента
- [ ] B) Сам отменяет запущенные задачи
- [ ] C) Нужен для отписки от событий

<details><summary>Ответ</summary>

**A, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку

```csharp
protected override async Task OnParametersSetAsync() => user = await Load(Id);
```

<details><summary>Ответ</summary>

Запрос повторяется при любом изменении параметров и может перезаписать новый ответ старым. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Вызывается ли `ShouldRender` перед первой отрисовкой?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что не вызывается при статической отрисовке?

<details><summary>Ответ</summary>

`OnAfterRender`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: в логах два запроса к базе на одно открытие страницы. Почему?

<details><summary>Ключевые пункты ответа</summary>

- Пререндеринг и интерактивный экземпляр инициализируются по отдельности.
- Решения: сохранить состояние между ними (модуль 09) или кэшировать.

</details>
