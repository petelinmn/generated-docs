---
title: "Квиз: интеграционным тестам"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 15-integration-testing
part: 2
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: интеграционным тестам

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что проверяет интеграционный тест API?

<details><summary>Ответ</summary>

Маршруты, middleware, привязку и сериализацию вместе. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Из какого пакета `WebApplicationFactory`?

<details><summary>Ответ</summary>

`Microsoft.AspNetCore.Mvc.Testing`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Нужен ли свободный порт?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Две регистрации интерфейса: какая победит?

<details><summary>Ответ</summary>

Последняя. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Чем заменить настоящую базу надёжнее всего?

- A) словарём
- B) InMemory-провайдером
- C) той же СУБД в контейнере

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
await Task.Delay(2000); // wait for the background job
Assert.Single(repository.Processed);
```

<details><summary>Ответ</summary>

Тест нестабилен и медленен: нужен сигнал о завершении или ожидание с условием. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что отключить, чтобы увидеть `302`?

<details><summary>Ответ</summary>

`AllowAutoRedirect`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Где должна жить тестовая схема аутентификации?

<details><summary>Ответ</summary>

Только в тестовом проекте. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Каков `RemoteIpAddress` в `TestServer`?

<details><summary>Ответ</summary>

`null`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему настройка из теста может не примениться?

<details><summary>Ответ</summary>

Приложение прочитало её раньше, чем тест добавил. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что нужно для браузерного теста?

<details><summary>Ответ</summary>

Настоящий порт: Kestrel. → [Экспертная теория](expert.ru.md)

</details>
