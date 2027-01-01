---
title: "03 · Вызов инструментов"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 03-tool-calling
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Вызов инструментов

🌐 **Русский** · [English](overview.en.md)

> Инструмент — метод C#, который модель может попросить выполнить. Модель выбирает метод и аргументы, вызывает его программа.

## Коротко

Модуль о том, как дать модели доступ к данным и действиям магазина, не отдавая ей управление.

## Ключевые идеи

- `AIFunctionFactory.Create` превращает метод в инструмент: имя, описание, схема параметров.
- Модель ничего не исполняет: она возвращает просьбу о вызове.
- `UseFunctionInvocation` выполняет просьбы и возвращает результаты модели, пока не придёт текст.
- Аргументы от модели — непроверенный ввод.
- Опасные действия подтверждает человек: `ApprovalRequiredAIFunction`.

## Минимальный пример

Нужен файл `FakeChatClient.cs` из раздела «Подготовка» [базовой теории](basics.ru.md).

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.ComponentModel;
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) =>
{
    if (messages[^1].Role == ChatRole.Tool)                 // the result has arrived: answer the customer
        return new(ChatRole.Assistant, "Order 1042 is on its way, it will arrive tomorrow.");
    return new(ChatRole.Assistant,
        [new FunctionCallContent("call-1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]);
});
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

AIFunction findOrder = AIFunctionFactory.Create(Shop.FindOrder, "find_order");
Console.WriteLine($"{findOrder.Name}: {findOrder.Description}");
Console.WriteLine(findOrder.JsonSchema);

ChatResponse response = await client.GetResponseAsync("Where is order 1042?", new() { Tools = [findOrder] });
Console.WriteLine(response.Text);

static class Shop
{
    [Description("Finds an order of the shop by its number; returns null if there is no such order")]
    public static Order? FindOrder([Description("The number of the order, for example 1042")] int id)
    {
        Console.WriteLine($"  C#: FindOrder({id})");
        return id == 1042 ? new(id, "on its way", new(2027, 3, 2)) : null;
    }
}

record Order(int Id, string Status, DateOnly Arrives);
```

```text
find_order: Finds an order of the shop by its number; returns null if there is no such order
{"type":"object","properties":{"id":{"description":"The number of the order, for example 1042","type":"integer"}},"required":["id"]}
  C#: FindOrder(1042)
Order 1042 is on its way, it will arrive tomorrow.
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| модели нужны живые данные или действие | инструмент |
| данные нужны всегда | положить их в запрос сразу |
| порядок шагов известен заранее | обычный код с вызовами модели внутри |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `AIFunction`, описания параметров, цикл вызова |
| [2. Продвинутая теория](advanced.ru.md) | ошибки инструментов, подтверждение человеком, чей это запрос, выбор инструмента |
| [3. Экспертная теория](expert.ru.md) | справочник, свой исполнитель, параллельность, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 03-tool-calling level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 03-tool-calling level 6` |

## Связанные материалы

- [Инструменты LLM](../../../llm/modules/05-tool-use/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)
