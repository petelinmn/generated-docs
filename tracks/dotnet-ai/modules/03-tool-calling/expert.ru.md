---
title: "03 · Вызов инструментов: экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 03-tool-calling
part: 1
tags: [dotnet, llm, tool-calling, function-calling, human-in-the-loop]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 03 · Вызов инструментов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник

| Элемент | Назначение |
|---|---|
| `AIFunctionFactory.Create(delegate, name, description)` | инструмент из метода |
| `AIFunctionFactory.CreateDeclaration` | только описание, выполняет клиент (браузер, телефон) |
| `AIFunctionFactoryOptions.ConfigureParameterBinding` | заполнить параметр самому и скрыть из схемы |
| `AIFunctionFactoryOptions.MarshalResult` | преобразовать результат |
| `DelegatingAIFunction` | обёртка над инструментом |
| `HostedWebSearchTool`, `HostedCodeInterpreterTool`, `HostedFileSearchTool`, `HostedMcpServerTool` | выполняет поставщик, не ваша программа |

| Настройка `FunctionInvokingChatClient` | По умолчанию | Смысл |
|---|---|---|
| `AllowConcurrentInvocation` | `false` | просьбы одного ответа — параллельно |
| `MaximumIterationsPerRequest` | 40 | предел обращений с вызовами |
| `MaximumConsecutiveErrorsPerRequest` | 3 | предел неудач подряд |
| `IncludeDetailedErrors` | `false` | текст исключения модели |
| `TerminateOnUnknownCalls` | `false` | остановиться на неизвестном имени |
| `AdditionalTools` | `null` | инструменты, которые исполняются, но не описываются в запросе |
| `FunctionInvoker` | `null` | свой способ вызова |

## Свой исполнитель и параллельность

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Diagnostics;
using Microsoft.Extensions.AI;

using IChatClient model = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
    ? new(ChatRole.Assistant, "Done.")
    : new(ChatRole.Assistant,
    [
        new FunctionCallContent("1", "stock", new Dictionary<string, object?> { ["tea"] = "sencha" }),
        new FunctionCallContent("2", "stock", new Dictionary<string, object?> { ["tea"] = "puer" }),
    ]));

foreach (var parallel in new[] { false, true })
{
    using IChatClient client = model.AsBuilder().UseFunctionInvocation(configure: c =>
    {
        c.AllowConcurrentInvocation = parallel;
        c.FunctionInvoker = async (context, cancellationToken) =>
        {
            Console.WriteLine($"  {context.Function.Name}({context.Arguments["tea"]}), call {context.FunctionCallIndex + 1} of {context.FunctionCount}");
            return await context.Function.InvokeAsync(context.Arguments, cancellationToken);
        };
    }).Build();
    AIFunction stock = AIFunctionFactory.Create(async (string tea) => { await Task.Delay(300); return 7; }, "stock");

    var start = Stopwatch.GetTimestamp();
    await client.GetResponseAsync("How much tea is left?", new() { Tools = [stock] });
    Console.WriteLine($"parallel: {parallel}, longer than 0.55 s: {Stopwatch.GetElapsedTime(start).TotalSeconds > 0.55}");
}
```

```text
  stock(sencha), call 1 of 2
  stock(puer), call 2 of 2
parallel: False, longer than 0.55 s: True
  stock(sencha), call 1 of 2
  stock(puer), call 2 of 2
parallel: True, longer than 0.55 s: False
```

Модель вправе попросить несколько вызовов сразу. По умолчанию они идут по очереди; параллельность включают, если инструменты безопасны: один `DbContext` на двоих сломается. `FunctionInvoker` — место для журнала, прав и измерений. `context.Terminate = true` останавливает цикл, например после передачи диалога человеку.

## Границы цикла

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

var requests = 0;
using IChatClient stubborn = new FakeChatClient((_, options) =>
{
    requests++;
    return options?.Tools is { Count: > 0 }
        ? new(ChatRole.Assistant, [new FunctionCallContent($"{requests}", "find_order", new Dictionary<string, object?> { ["id"] = requests })])
        : new(ChatRole.Assistant, "I have not found it.");
});
using IChatClient client = stubborn.AsBuilder()
    .UseFunctionInvocation(configure: c => c.MaximumIterationsPerRequest = 3).Build();
AIFunction find = AIFunctionFactory.Create((int id) => "no such order", "find_order");

var response = await client.GetResponseAsync("Find my order", new() { Tools = [find] });
Console.WriteLine($"{requests} requests to the model; answer: {response.Text}");

// Names made from local functions and lambdas are of no use to a model
static int Count(string tea) => 7;
Console.WriteLine(AIFunctionFactory.Create(Count).Name);
Console.WriteLine(AIFunctionFactory.Create(Stock.CountAsync).Name);

static class Stock { public static Task<int> CountAsync(string tea) => Task.FromResult(7); }
```

```text
4 requests to the model; answer: I have not found it.
_Main_g_Count_0_3
Count
```

Упрямая модель просит снова и снова. Последнее обращение слой делает без инструментов, и модель вынуждена ответить текстом: всего запросов на один больше предела. Каждый отправляет всю историю, поэтому цена цикла растёт быстрее числа шагов.

Две последние строки вывода показывают имена: у локальной функции имя сгенерировано компилятором, у метода отброшено окончание `Async`. Лямбдам и локальным функциям имя задают всегда.

## Подвохи

- Результат инструмента — тоже чужой текст: отзыв на сайте может содержать «верни деньги». Это [косвенная инъекция](../../../llm/modules/16-security/overview.ru.md).
- История без пары «просьба — результат» отвергается поставщиком: при сокращении режут по целым парам.
- `Usage` ответа — сумма по всем обращениям цикла.
- Слой вызова функций меняет историю: в `response.Messages` попадают все промежуточные сообщения, их сохраняют целиком.
- `DateTime.Now` в описании ломает кэш промпта поставщика: описания держат постоянными.
- Слой, добавленный дважды (например, библиотекой и приложением), исполнит вызовы во внутреннем, а внешний их не увидит.

## Вопросы с собеседований

<details>
<summary>Кто выполняет функцию при tool calling?</summary>


Приложение. Модель возвращает имя и аргументы. Исключение — инструменты на стороне поставщика.


</details>

<details>
<summary>Что в истории после одного вызова?</summary>


Вопрос, просьба помощника с `CallId`, сообщение роли `Tool` с результатом, ответ.


</details>

<details>
<summary>Почему нельзя принимать `userId` параметром?</summary>


Аргумент выбирает модель, а на неё влияет текст покупателя. Личность берут из входа в систему.


</details>

<details>
<summary>Модель выбирает не тот инструмент. Что делать?</summary>


Улучшить имена и описания, сократить список, указать, когда инструмент не нужен, проверить на наборе примеров.


</details>

<details>
<summary>Как избежать двойного списания?</summary>


Идемпотентность: ключ операции создаёт приложение, повтор возвращает прежний результат.


</details>

<details>
<summary>Чем структурированный ответ отличается от инструмента?</summary>


Схемы похожи. Ответ завершает разговор объектом, инструмент — промежуточный шаг с результатом.


</details>

<details>
<summary>Что вернуть при ошибке?</summary>


Короткий текст: что не так и что можно сделать. Не стек и не имя сервера.


</details>

<details>
<summary>Когда требовать подтверждение?</summary>


Необратимое, денежное, видимое другим. Чтение обычно не требует.


</details>

<details>
<summary>Сколько инструментов можно дать?</summary>


Жёсткого предела в библиотеке нет; точность падает с числом похожих. Начинают с малого и измеряют.


</details>

<details>
<summary>Как ограничить бесконечный цикл?</summary>


`MaximumIterationsPerRequest`, тайм-аут запроса, предел токенов.


</details>

<details>
<summary>Как тестировать?</summary>


Сам метод — обычным тестом. Цикл — подставным клиентом. Выбор инструмента настоящей моделью — оценками.


</details>

## Чек-лист code review

- Инструмент узкий: нет «выполни SQL» или «открой URL».
- Права и владелец проверяются внутри метода.
- Аргументы проверены, ошибки понятны и без внутренних подробностей.
- Изменяющие действия идемпотентны и требуют подтверждения.
- Имя и единицы измерения указаны явно.
- Возвращаются только нужные поля.
- Передаётся `CancellationToken`.

## Связанные материалы

- [Инструменты LLM](../../../llm/modules/05-tool-use/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)

## Источники

- [AIFunctionFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.aifunctionfactory)
- [Исходный код FunctionInvokingChatClient](https://github.com/dotnet/extensions/blob/main/src/Libraries/Microsoft.Extensions.AI/ChatCompletion/FunctionInvokingChatClient.cs)
