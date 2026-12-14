---
title: "Квиз: хостинг и запуск приложения"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 01-hosting
part: 1
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: хостинг и запуск приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где регистрируют сервисы?

- A) после `app.Run()`
- B) в `builder.Services` до `Build`
- C) в обработчике запроса
- D) в `launchSettings.json`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какое окружение, если переменная не задана?

- A) `Development`
- B) `Staging`
- C) `Production`

<details><summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает порт `0` в адресе?

<details><summary>Ответ</summary>

Выбрать любой свободный порт. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Задано `Greeting` в `appsettings.json` и переменной окружения. Что победит?

<details><summary>Ответ</summary>

Переменная окружения. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Как назвать переменную для ключа `Logging:LogLevel:Default`?

<details><summary>Ответ</summary>

`Logging__LogLevel__Default`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт с запросом, выполняющимся в момент `StopAsync`?

<details><summary>Ответ</summary>

Он завершится, если уложится в тайм-аут остановки. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что раньше: `StartAsync` фонового сервиса или `ApplicationStarted`?

<details><summary>Ответ</summary>

`StartAsync` сервиса. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найди ошибку

```csharp
var app = builder.Build();
app.Run();
app.MapGet("/", () => "Hello");
```

<details><summary>Ответ</summary>

`Run` блокирует до остановки, конечная точка зарегистрируется слишком поздно. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выбрать для маленького сервиса с Native AOT?

<details><summary>Ответ</summary>

`CreateSlimBuilder`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Можно ли изменить окружение после `CreateBuilder`?

<details><summary>Ответ</summary>

Нет, `UseEnvironment` выбросит `NotSupportedException`; задаётся в `WebApplicationOptions`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что вернёт `Configuration["missing"]`?

<details><summary>Ответ</summary>

`null`. → [Экспертная теория](expert.ru.md)

</details>
