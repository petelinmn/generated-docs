---
title: "Квиз: развёртыванию и наблюдаемости"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: развёртыванию и наблюдаемости

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Нужен ли SDK на сервере для опубликованного приложения?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой порт слушает образ ASP.NET Core по умолчанию?

- A) 80
- B) 8080
- C) 5000

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой код при `Unhealthy`?

<details><summary>Ответ</summary>

`503`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Найди ошибку

```csharp
logger.LogInformation($"User {userId} signed in");
```

<details><summary>Ответ</summary>

Интерполяция теряет структуру; нужен шаблон `"User {UserId} signed in"`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что в метке `http.route`?

<details><summary>Ответ</summary>

Шаблон маршрута. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что такое OpenTelemetry?

<details><summary>Ответ</summary>

Открытый стандарт и библиотеки для сбора телеметрии. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Нужна ли база в liveness-проверке?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что связывает лог с запросом в другом сервисе?

<details><summary>Ответ</summary>

Trace id. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Какой код при `Degraded` по умолчанию?

<details><summary>Ответ</summary>

`200`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что передаёт контекст трассировки по HTTP?

<details><summary>Ответ</summary>

`traceparent`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Зачем sampling?

<details><summary>Ответ</summary>

Уменьшить объём и стоимость трассировок. → [Экспертная теория](expert.ru.md)

</details>
