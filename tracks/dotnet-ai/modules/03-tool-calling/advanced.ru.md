---
title: "03 · Вызов инструментов: продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Вызов инструментов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Ошибки инструментов

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"the model sees: {((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = -5 })]));

AIFunction throws = AIFunctionFactory.Create((int id) =>
    id > 0 ? "ok" : throw new InvalidOperationException("connection to db-17 failed"), "find_order");
AIFunction explains = AIFunctionFactory.Create((int id) =>
    id > 0 ? "ok" : "Error: the number of an order is positive, ask the customer for it", "find_order");

using IChatClient quiet = model.AsBuilder().UseFunctionInvocation().Build();
using IChatClient detailed = model.AsBuilder()
    .UseFunctionInvocation(configure: c => c.IncludeDetailedErrors = true).Build();

Console.WriteLine(await quiet.GetResponseAsync("?", new() { Tools = [throws] }));
Console.WriteLine(await detailed.GetResponseAsync("?", new() { Tools = [throws] }));
Console.WriteLine(await quiet.GetResponseAsync("?", new() { Tools = [explains] }));
```

```text
the model sees: Error: Function failed.
the model sees: Error: Function failed. Exception: connection to db-17 failed
the model sees: Error: the number of an order is positive, ask the customer for it
```

- По умолчанию модель видит лишь «Function failed»: текст исключения может раскрыть устройство системы.
- `IncludeDetailedErrors` удобен при разработке, в эксплуатации он опасен.
- Предвиденную ошибку возвращают текстом с подсказкой, что делать дальше: модель исправит аргумент или спросит покупателя.

После нескольких подряд неудачных обращений (`MaximumConsecutiveErrorsPerRequest`, по умолчанию 3) слой прекращает попытки и выбрасывает исключение.

## Подтверждение человеком

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"Result: {((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "refund", new Dictionary<string, object?> { ["orderId"] = 1042, ["amount"] = 15 })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

AIFunction refund = AIFunctionFactory.Create(
    (int orderId, decimal amount) => $"{amount} returned for order {orderId}", "refund", "Returns money for an order");
ChatOptions options = new() { Tools = [new ApprovalRequiredAIFunction(refund)] };

foreach (var decision in new[] { true, false })
{
    List<ChatMessage> history = [new(ChatRole.User, "Return the money for order 1042")];
    ChatResponse response = await client.GetResponseAsync(history, options);
    history.AddMessages(response);

    var request = response.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>().Single();
    var call = (FunctionCallContent)request.ToolCall;
    Console.WriteLine($"employee, is it allowed? {call.Name}({call.Arguments!["orderId"]}, {call.Arguments["amount"]}) -> {decision}");

    history.Add(new(ChatRole.User, [request.CreateResponse(decision, decision ? null : "the order is not paid")]));
    Console.WriteLine(await client.GetResponseAsync(history, options));
}
```

```text
employee, is it allowed? refund(1042, 15) -> True
Result: 15 returned for order 1042
employee, is it allowed? refund(1042, 15) -> False
Result: Tool call invocation rejected. the order is not paid
```

`ApprovalRequiredAIFunction` не выполняется сразу: вместо ответа возвращается `ToolApprovalRequestContent`. Приложение показывает сотруднику имя и аргументы, добавляет решение в историю и повторяет запрос. При отказе модель узнаёт причину и отвечает покупателю.

Между запросом и решением могут пройти часы, поэтому историю сохраняют. Аргументы показывают именно те, что будут выполнены, а не пересказ модели.

## Чей это запрос

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, $"{((FunctionResultContent)messages[^1].Contents[0]).Result}")
    : new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })]));
using IChatClient client = model.AsBuilder().UseFunctionInvocation().Build();

foreach (var customer in new[] { "anna", "boris" })         // the name comes from the sign-in, not from the model
{
    OrderTools tools = new(customer);
    Console.WriteLine($"{customer}: {await client.GetResponseAsync("Where is order 1042?", new() { Tools = [.. tools.All] })}");
}

sealed class OrderTools(string customer)
{
    private static readonly (int Id, string Owner, string Status)[] Orders = [(1042, "anna", "on its way")];

    public IEnumerable<AITool> All => [AIFunctionFactory.Create(FindOrder, "find_order")];

    private string FindOrder(int id) =>
        Orders.Where(o => o.Id == id && o.Owner == customer).Select(o => o.Status).FirstOrDefault()
        ?? "no such order";
}
```

```text
anna: on its way
boris: no such order
```

Инструменты создаются на каждый запрос и знают покупателя из входа в систему. Параметра «имя покупателя» в схеме нет: модель не может его подменить, даже если письмо об этом просит. Борис получает «нет такого заказа», а не «чужой заказ»: второй ответ подтвердил бы, что заказ есть.

Сервисы берут из контейнера: параметр типа `IServiceProvider` или `AIFunctionArguments` заполняет библиотека и не показывает его в схеме.

## Выбор инструмента

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((_, options) => new(ChatRole.Assistant,
    $"mode: {options!.ToolMode switch { null => "default (auto)", RequiredChatToolMode r => $"required {r.RequiredFunctionName ?? "any"}", var m => m.GetType().Name }}"));
AIFunction find = AIFunctionFactory.Create((int id) => "...", "find_order");

foreach (var mode in new ChatToolMode?[] { null, ChatToolMode.None, ChatToolMode.RequireAny, ChatToolMode.RequireSpecific("find_order") })
    Console.WriteLine(await model.GetResponseAsync("?", new() { Tools = [find], ToolMode = mode }));
```

```text
mode: default (auto)
mode: NoneChatToolMode
mode: required any
mode: required find_order
```

| Режим | Когда |
|---|---|
| по умолчанию, `Auto` | модель решает сама |
| `None` | описания видны, вызовы запрещены |
| `RequireAny`, `RequireSpecific` | первый шаг обязателен; после вызова слой сам снимает требование |

Каждое описание входит в каждый запрос и стоит токенов. При десятках инструментов модель чаще ошибается: передают лишь нужные этой странице или роли.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| повтор действия при повторе запроса | двойной возврат денег | ключ идемпотентности |
| весь список заказов в результате | дорого, окно контекста заполнено | страница из нескольких строк |
| проверка прав только в промпте | обход письмом | проверка в методе |
| нет тайм-аута у инструмента | запрос висит | `CancellationToken` параметром |

## Связанные материалы

- [Инструменты LLM](../../../llm/modules/05-tool-use/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)

## Источники

- [FunctionInvokingChatClient](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.functioninvokingchatclient)
- [ApprovalRequiredAIFunction](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.approvalrequiredaifunction)
