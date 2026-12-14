---
title: "Квиз: контроллерам и MVC"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: контроллерам и MVC

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой путь у `TodosController` с `[Route("[controller]")]`?

<details><summary>Ответ</summary>

`/todos`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт любой путь без `MapControllers()`?

<details><summary>Ответ</summary>

`404`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `ActionResult<T>`?

<details><summary>Ответ</summary>

Вернуть и значение, и код ошибки, сохранив тип для описания. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что ответит действие с `[ApiController]` на невалидную модель?

- A) вызовется действие
- B) `400` с ProblemDetails без вызова действия
- C) `500`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что напечатается первым в примере с `TraceFilter`?

<details><summary>Ответ</summary>

`before Get`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
public class CartController : ControllerBase
{
    private readonly List<string> items = [];
    [HttpPost("add")] public void Add(string id) => items.Add(id);
}
```

<details><summary>Ответ</summary>

Контроллер создаётся на каждый запрос, список всегда пуст. → [Базовая теория](basics.ru.md)

</details>

## 7. 🟡 Что защищает от XSS в представлении Razor?

<details><summary>Ответ</summary>

Кодирование вывода `@value`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Где подключают фильтр для всех действий?

<details><summary>Ответ</summary>

`AddControllers(o => o.Filters.Add<T>())`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Какой фильтр выполняется раньше привязки модели?

- A) action
- B) resource
- C) result

<details><summary>Ответ</summary>

**B** (и authorization). → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что получит действие, если поле `int Amount` с `[Required]` не прислали?

<details><summary>Ответ</summary>

`0`, ошибки не будет. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Поймает ли фильтр исключений ошибку записи ответа?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>
