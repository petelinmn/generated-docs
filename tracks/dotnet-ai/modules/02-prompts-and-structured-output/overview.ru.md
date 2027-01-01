---
title: "02 · Промпты и структурированный ответ"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 02-prompts-and-structured-output
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, prompt-engineering, structured-output, json-schema]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 02 · Промпты и структурированный ответ

🌐 **Русский** · [English](overview.en.md)

> Промпт — инструкция для модели. Структурированный ответ — объект C# вместо текста: библиотека сама передаёт схему и разбирает JSON.

## Коротко

Модуль о том, как объяснить модели правила и получить ответ, с которым удобно работать программе.

## Ключевые идеи

- Правила — в системном сообщении, данные человека — отдельно и в явных границах.
- `GetResponseAsync<T>` передаёт модели схему типа и возвращает объект.
- Имена полей, `Description` и перечисления — тоже часть инструкции.
- Схема гарантирует форму, но не истинность: значения проверяет код.
- Ошибку проверки возвращают модели и просят исправить.

## Минимальный пример

Нужен файл `FakeChatClient.cs` из раздела «Подготовка» [базовой теории](basics.ru.md).

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.ComponentModel;
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, """{"topic":"Delivery","orderId":1042,"summary":"The order is late"}"""));

ChatResponse<Ticket> response = await client.GetResponseAsync<Ticket>(
    "Sort the letter: The tea is late. Order 1042.");

Ticket ticket = response.Result;
Console.WriteLine(ticket);
if (ticket is { Topic: Topic.Delivery, OrderId: int id })
    Console.WriteLine($"check the delivery of order {id}");

[Description("A letter of a customer, sorted")]
record Ticket(
    Topic Topic,
    [property: Description("The number of the order; null if the letter has none")] int? OrderId,
    [property: Description("One sentence for an employee")] string Summary);

enum Topic { Delivery, Refund, Other }
```

```text
Ticket { Topic = Delivery, OrderId = 1042, Summary = The order is late }
check the delivery of order 1042
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| данные из письма, классификация | структурированный ответ |
| текст для человека | обычный ответ |
| разбор строгого формата (CSV, дата ISO) | обычный парсер |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | системный промпт, данные в запросе, ответ в тип C# |
| [2. Продвинутая теория](advanced.ru.md) | примеры в промпте, проверка и повтор, проектирование типа, хранение промптов |
| [3. Экспертная теория](expert.ru.md) | схема изнутри, генератор JSON, строгий разбор, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 02-prompts-and-structured-output level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 02-prompts-and-structured-output level 6` |

## Связанные материалы

- [Промпты](../../../llm/modules/02-prompt-engineering/overview.ru.md)
- [Структурированный ответ LLM](../../../llm/modules/04-structured-output/overview.ru.md)
- [Рефлексия и генераторы кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
