---
title: "Упражнения: 03 · Вызов инструментов"
lang: ru
track: dotnet-ai
kind: module
doc: exercises
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Вызов инструментов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## 1. Стоимость доставки

**Задача:** инструмент `delivery_cost` с городом, весом в граммах и необязательной срочностью. Покажите схему и вызовите его дважды.

<details>
<summary>Подсказка</summary>


Необязательный параметр — обычное значение по умолчанию.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.ComponentModel;
using Microsoft.Extensions.AI;

AIFunction shipping = AIFunctionFactory.Create(Delivery.Cost, "delivery_cost");
Console.WriteLine(shipping.JsonSchema);
Console.WriteLine(await shipping.InvokeAsync(new() { ["city"] = "Riga", ["weightGrams"] = 1500 }));
Console.WriteLine(await shipping.InvokeAsync(new() { ["city"] = "Riga", ["weightGrams"] = 1500, ["express"] = true }));

static class Delivery
{
    [Description("The cost of delivery in euros")]
    public static decimal Cost(
        [Description("City in English")] string city,
        [Description("Weight in grams")] int weightGrams,
        [Description("Delivery on the next day")] bool express = false) =>
        (city == "Riga" ? 2m : 5m) + weightGrams / 1000m + (express ? 4m : 0m);
}
```

```text
{"type":"object","properties":{"city":{"description":"City in English","type":"string"},"weightGrams":{"description":"Weight in grams","type":"integer"},"express":{"description":"Delivery on the next day","type":"boolean","default":false}},"required":["city","weightGrams"]}
3.5
7.5
```

`express` не вошёл в `required`, а значение по умолчанию попало в схему.


</details>

## 2. Понятные отказы

**Задача:** возврат денег разрешён до 50 €. На остальные суммы инструмент отвечает так, чтобы модель знала, что делать.

<details>
<summary>Подсказка</summary>


Возвращайте строку, а не исключение.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"{((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "refund", new Dictionary<string, object?> { ["amount"] = int.Parse(messages[^1].Text) })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

AIFunction refund = AIFunctionFactory.Create((decimal amount) => amount switch
{
    <= 0 => "Error: the amount must be positive",
    > 50 => "Error: only an employee returns more than 50, offer to call one",
    _ => $"{amount} returned",
}, "refund");
foreach (var amount in new[] { "-1", "20", "500" })
    Console.WriteLine(await client.GetResponseAsync(amount, new() { Tools = [refund] }));
```

```text
Error: the amount must be positive
20 returned
Error: only an employee returns more than 50, offer to call one
```


</details>

## 3. Журнал вызовов

**Задача:** записывайте имя, аргументы и результат или ошибку каждого вызова, не меняя сами инструменты.

<details>
<summary>Подсказка</summary>


`FunctionInvoker`.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "Done.")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]));

List<string> journal = [];
using IChatClient client = model.AsBuilder().UseFunctionInvocation(configure: c =>
    c.FunctionInvoker = async (context, cancellationToken) =>
    {
        var arguments = string.Join(", ", context.Arguments.Select(a => $"{a.Key}={a.Value}"));
        try
        {
            var result = await context.Function.InvokeAsync(context.Arguments, cancellationToken);
            journal.Add($"{context.Function.Name}({arguments}) = {result}");
            return result;
        }
        catch (Exception error)
        {
            journal.Add($"{context.Function.Name}({arguments}) failed: {error.Message}");
            throw;
        }
    }).Build();

await client.GetResponseAsync("?", new() { Tools = [AIFunctionFactory.Create((int id) => "on its way", "find_order")] });
await client.GetResponseAsync("?", new() { Tools = [AIFunctionFactory.Create(string (int id) => throw new TimeoutException("the database is silent"), "find_order")] });
Console.WriteLine(string.Join("\n", journal));
```

```text
find_order(id=1042) = on its way
find_order(id=1042) failed: the database is silent
```


</details>

## 4. Отмена с подтверждением

**Задача:** консольная программа спрашивает сотрудника перед отменой заказа. Убедитесь, что до ответа ничего не отменено.

<details>
<summary>Подсказка</summary>


Запросов на подтверждение может быть несколько: ответьте на каждый.


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "Done.")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "cancel_order", new Dictionary<string, object?> { ["id"] = 1042 })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

HashSet<int> cancelled = [];
ChatOptions options = new()
{
    Tools = [new ApprovalRequiredAIFunction(AIFunctionFactory.Create((int id) => cancelled.Add(id), "cancel_order"))],
};
List<ChatMessage> history = [new(ChatRole.User, "Cancel order 1042")];
Console.SetIn(new StringReader("yes"));                     // remove this line to answer yourself

var response = await client.GetResponseAsync(history, options);
history.AddMessages(response);
List<AIContent> decisions = [];
foreach (var request in response.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>())
{
    Console.WriteLine($"{((FunctionCallContent)request.ToolCall).Name}? cancelled now: {cancelled.Count}");
    decisions.Add(request.CreateResponse(Console.ReadLine() == "yes"));
}
history.Add(new(ChatRole.User, decisions));
Console.WriteLine($"{await client.GetResponseAsync(history, options)} cancelled: {string.Join(", ", cancelled)}");
```

```text
cancel_order? cancelled now: 0
Done. cancelled: 1042
```


</details>
