---
title: "Квиз: фоновым сервисам"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: фоновым сервисам

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как зарегистрировать фоновый сервис?

<details><summary>Ответ</summary>

`AddHostedService<T>()`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 О чём сообщает `stoppingToken`?

<details><summary>Ответ</summary>

Приложение останавливается. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Найди ошибку

```csharp
class Cleanup(AppDbContext db) : BackgroundService
```

<details><summary>Ответ</summary>

Scoped-сервис в singleton. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что вернуть клиенту после постановки задания?

- A) `200`
- B) `202`
- C) `204`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Зачем ограничивать очередь?

<details><summary>Ответ</summary>

Чтобы память не росла без предела. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Где поставить `try/catch` в обработчике очереди?

<details><summary>Ответ</summary>

Вокруг обработки одного задания. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Сколько хост ждёт остановки по умолчанию?

<details><summary>Ответ</summary>

30 секунд. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что не так с `Task.Run` в обработчике запроса?

<details><summary>Ответ</summary>

Задача вне управления хоста. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что делает `RunAsync` в .NET 11, когда фоновый сервис упал?

<details><summary>Ответ</summary>

Бросает исключение. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 В каком порядке останавливаются сервисы?

<details><summary>Ответ</summary>

В обратном регистрации. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Ждёт ли `StartAsync` завершения `ExecuteAsync`?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>
