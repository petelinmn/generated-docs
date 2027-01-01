---
title: "03 · Вызов инструментов: базовая теория"
lang: ru
track: dotnet-ai
kind: module
doc: basics
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Вызов инструментов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [структурированный ответ](../02-prompts-and-structured-output/overview.ru.md), [инструменты LLM](../../../llm/modules/05-tool-use/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Помощник понимает письмо и находит в нём номер заказа ([модуль 02](../02-prompts-and-structured-output/overview.ru.md)), но не знает, где этот заказ: в обучающих данных модели его нет. Модуль даёт модели методы магазина. После него читатель умеет:

- превратить метод C# в инструмент;
- объяснить цикл «просьба — вызов — результат»;
- написать описание, по которому модель выбирает верно.

## Модель: оператор у телефона

Модель — эксперт, который сидит в комнате без компьютера. У него есть список телефонов с пояснениями: «склад: сколько чая осталось», «доставка: где заказ». Он не может открыть базу, но может попросить: «позвоните в доставку и спросите про 1042». Звонит помощник за дверью — программа — и приносит ответ.

```mermaid
sequenceDiagram
  participant U as покупатель
  participant A as приложение
  participant M as модель
  U->>A: где заказ 1042?
  A->>M: вопрос + список инструментов
  M-->>A: вызови find_order(1042)
  A->>A: FindOrder(1042)
  A->>M: вся история + результат
  M-->>A: едет, будет завтра
  A-->>U: ответ
```

## Подготовка

Рядом с `app.cs` лежит подставной клиент из [модуля 01](../01-first-chat/overview.ru.md). Его функция изображает решение модели: сначала просит инструмент, а получив результат, отвечает текстом.

<details>
<summary>Файл `FakeChatClient.cs` — тот же, что в модуле 01</summary>


`FakeChatClient.cs`:

```csharp
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

/// <summary>A model without a network: the answer is computed by your function.</summary>
public sealed class FakeChatClient(Func<IList<ChatMessage>, ChatOptions?, ChatMessage> reply) : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(reply([.. messages], options)));

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var message = reply([.. messages], options);
        if (message.Text.Length == 0)                       // a tool call comes in one piece
        {
            yield return new ChatResponseUpdate(message.Role, message.Contents);
            yield break;
        }
        foreach (var word in message.Text.Split(' '))
        {
            await Task.Delay(1, cancellationToken);
            yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ");
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
```


</details>

## Первый инструмент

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

- `AIFunctionFactory.Create` читает сигнатуру и `Description` и строит схему — вторая строка вывода. Это всё, что модель узнает о методе.
- `AsBuilder().UseFunctionInvocation().Build()` оборачивает клиента слоем, который исполняет просьбы. Слои разобраны в [модуле 04](../04-pipeline-and-di/overview.ru.md).
- Строка `C#: FindOrder(1042)` показывает, что метод вызвала программа. `GetResponseAsync` вернулся только после второго ответа модели.

Записи и коллекции возвращают как есть: библиотека превратит их в JSON.

## Что происходит внутри

Тот же цикл без слоя `UseFunctionInvocation`:

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "It is on its way.")
    : new(ChatRole.Assistant, [new FunctionCallContent("call-1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]));

AIFunction findOrder = AIFunctionFactory.Create((int id) => $"order {id}: on its way", "find_order");
ChatOptions options = new() { Tools = [findOrder] };
List<ChatMessage> history = [new(ChatRole.User, "Where is order 1042?")];

while (true)
{
    ChatResponse response = await model.GetResponseAsync(history, options);
    history.AddMessages(response);
    var calls = response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>().ToList();
    if (calls.Count == 0)
        break;                                              // the model has answered with text
    foreach (var call in calls)
    {
        object? result = await findOrder.InvokeAsync(new(call.Arguments));
        history.Add(new(ChatRole.Tool, [new FunctionResultContent(call.CallId, result)]));
    }
}

foreach (var message in history)
    Console.WriteLine($"{message.Role,-9} | {string.Join(", ", message.Contents.Select(c => c switch
    {
        FunctionCallContent f => $"call {f.Name}(id={f.Arguments!["id"]})",
        FunctionResultContent r => $"result: {r.Result}",
        _ => c.ToString(),
    }))}");
```

```text
user      | Where is order 1042?
assistant | call find_order(id=1042)
tool      | result: order 1042: on its way
assistant | It is on its way.
```

История показывает четыре сообщения: вопрос, просьба, результат, ответ. `CallId` связывает результат с просьбой. Модель вызвали дважды, и оба раза передали всю историю: инструменты стоят времени и денег. В приложениях этот цикл не пишут — он здесь, чтобы было видно, что магии нет.

## Хорошее описание

Модель выбирает инструмент по имени и описанию, поэтому их пишут как подсказку новому коллеге:

| Плохо | Хорошо |
|---|---|
| `Get`, «получает данные» | `find_order`, «находит заказ по номеру; null, если заказа нет» |
| параметр `s` | `city`, «город по-английски» |
| «вес» | `weightGrams`, «вес в граммах» |
| десять похожих методов | несколько разных по смыслу |

## Когда использовать

**Подходит:**

- ответ зависит от живых данных: заказ, остаток, цена;
- действие по просьбе человека: отменить, оформить;
- точные вычисления, в которых модель ошибается.

**Не подходит, лучше взять другое:**

- данные нужны в каждом ответе → положить в запрос, это дешевле;
- нужны большие тексты по смыслу → поиск по документам, [модуль 06](../06-rag/overview.ru.md);
- последовательность жёсткая → обычный код.

| Способ | Кто решает, что выполнить | Предсказуемость |
|---|---|---|
| код вызывает модель | программист | высокая |
| инструменты | модель в рамках списка | средняя |
| агент со многими шагами, [модуль 08](../08-agents/overview.ru.md) | модель | низкая |

## Попробуйте сами

<details>
<summary>Уберите `UseFunctionInvocation()`. Что выведет `response.Text`?</summary>


Пустую строку: ответ модели — просьба о вызове, текста в ней нет.


</details>

<details>
<summary>Модель просит `id = 7`. Что увидит модель?</summary>


Результат `null`. Описание «null, если заказа нет» объясняет ей, что это значит. Подставной клиент всё равно ответит про 1042: его фраза постоянна.


</details>

<details>
<summary>Уберите `Description` у параметра. Сломается ли пример?</summary>


Нет, схема останется рабочей. Но настоящей модели придётся угадывать смысл по имени.


</details>

## Ошибки новичка

- ❌ Думать, что модель выполняет код → ✅ она только просит.
- ❌ Верить аргументам → ✅ проверять, как ввод из веб-формы.
- ❌ Передавать в инструмент «выполни SQL» → ✅ узкие методы: найти заказ, узнать остаток.
- ❌ Возвращать всю строку таблицы → ✅ только нужные поля: лишнее стоит токенов и может быть тайной.
- ❌ Инструмент без проверки прав → ✅ имя покупателя берётся из входа в систему, а не из аргумента; пример — в [продвинутой теории](advanced.ru.md).

## Итоги

- Инструмент — метод с именем, описанием и схемой.
- Модель просит, программа выполняет и возвращает результат.
- Качество выбора зависит от описаний.

**Дальше:** слой вызова функций — один из многих. Как собирать кэш, журнал и повторы и подключить всё через внедрение зависимостей — [модуль 04](../04-pipeline-and-di/overview.ru.md).

## Связанные материалы

- [Инструменты LLM](../../../llm/modules/05-tool-use/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)

## Источники

- [Use function calling](https://learn.microsoft.com/dotnet/ai/quickstarts/use-function-calling)
- [AI tools overview](https://learn.microsoft.com/dotnet/ai/conceptual/ai-tools)
