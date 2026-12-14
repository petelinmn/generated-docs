---
title: "Квиз: конфигурации, DI и options"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: конфигурации, DI и options

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько раз создастся scoped-сервис за один запрос при двух параметрах его типа?

<details><summary>Ответ</summary>

Один. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что перекрывает значение из `appsettings.json`?

- A) переменная окружения
- B) значение по умолчанию в классе
- C) ничего

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Один ли transient у двух параметров?

<details><summary>Ответ</summary>

Нет, два разных. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Какой интерфейс options сообщает об изменениях?

<details><summary>Ответ</summary>

`IOptionsMonitor<T>`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Когда упадёт приложение с неверными настройками и `ValidateOnStart`?

<details><summary>Ответ</summary>

При запуске. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
app.MapPost("/send", (HttpContext context) =>
{
    _ = Task.Run(async () => { await Task.Delay(1000); Log(context.Request.Path); });
    return Results.Accepted();
});
```

<details><summary>Ответ</summary>

`HttpContext` используется после завершения запроса. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как различить две реализации интерфейса?

<details><summary>Ответ</summary>

Keyed services. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как получить сервис вне запроса?

<details><summary>Ответ</summary>

Создать scope. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет пример с `Holder` на втором запросе: `held` равен `current`?

<details><summary>Ответ</summary>

Нет: `held` остаётся от первого запроса. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где включена проверка scope по умолчанию?

<details><summary>Ответ</summary>

В Development. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Освободит ли контейнер экземпляр, переданный в `AddSingleton(instance)`?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>
