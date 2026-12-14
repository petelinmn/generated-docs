---
title: "Квиз: производительности и Native AOT"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: производительности и Native AOT

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 С чего начинать оптимизацию?

<details><summary>Ответ</summary>

С измерений. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Найди ошибку

```csharp
var data = repository.LoadAsync().Result;
```

<details><summary>Ответ</summary>

Поток пула заблокирован; нужен `await`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что добавляет middleware сжатия в ответ всегда (.NET 11)?

<details><summary>Ответ</summary>

`Vary: Accept-Encoding`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что нужно, чтобы таймаут прервал работу?

<details><summary>Ответ</summary>

Передать `CancellationToken` в операции. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какой код уместен при превышении частоты?

- A) `403`
- B) `429`
- C) `500`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Общий ли `AddFixedWindowLimiter` для всех клиентов?

<details><summary>Ответ</summary>

Да, без partitioned-политики. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `JsonSerializerContext`?

<details><summary>Ответ</summary>

Даёт сгенерированные метаданные сериализации. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Есть ли лимит общий для нескольких копий приложения?

<details><summary>Ответ</summary>

Нет, встроенные счётчики локальны. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что вернёт rate limiter при отказе по умолчанию?

<details><summary>Ответ</summary>

`503`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Поддерживает ли Native AOT контроллеры MVC?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Занимает ли поток ожидающий `await Task.Delay`?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>
