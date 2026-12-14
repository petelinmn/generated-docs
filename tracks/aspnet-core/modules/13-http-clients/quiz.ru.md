---
title: "Квиз: исходящим HTTP-вызовам"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: исходящим HTTP-вызовам

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Зачем `IHttpClientFactory`?

<details><summary>Ответ</summary>

Переиспользует соединения и обновляет обработчики. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Бросит ли `GetAsync` исключение на `404`?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что такое типизированный клиент?

<details><summary>Ответ</summary>

Класс, получающий настроенный `HttpClient` в конструктор. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Для чего `DelegatingHandler`?

<details><summary>Ответ</summary>

Общая логика для всех исходящих запросов клиента. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какой запрос опаснее всего повторять?

- A) `GET`
- B) `POST` создания платежа
- C) `HEAD`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
builder.Services.AddSingleton<PriceCache>(); // PriceCache(CatalogClient client)
```

<details><summary>Ответ</summary>

Singleton захватил типизированный клиент и его обработчик. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем передавать `CancellationToken` в исходящий вызов?

<details><summary>Ответ</summary>

Не тратить ресурсы, когда клиент уже ушёл. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что входит в стандартный обработчик устойчивости?

<details><summary>Ответ</summary>

Ограничитель, общий таймаут, повторы, предохранитель, таймаут попытки. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Совпадает ли scope обработчика со scope запроса?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какое исключение даёт таймаут `HttpClient`?

<details><summary>Ответ</summary>

`TaskCanceledException` с внутренним `TimeoutException`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Сколько живёт цепочка обработчиков по умолчанию?

<details><summary>Ответ</summary>

2 минуты. → [Экспертная теория](expert.ru.md)

</details>
