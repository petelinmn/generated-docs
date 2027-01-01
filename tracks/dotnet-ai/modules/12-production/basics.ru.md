---
title: "12 · Эксплуатация: базовая теория"
lang: ru
track: dotnet-ai
kind: module
doc: basics
slug: 12-production
part: 3
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 12 · Эксплуатация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [конвейер](../04-pipeline-and-di/overview.ru.md), [безопасность](../11-safety/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Помощника открыли для покупателей. Через неделю пришёл счёт втрое больше ожидаемого, а в среду он час не отвечал, и узнали об этом из жалоб. После модуля читатель умеет:

- посчитать цену ответа и найти, что её увеличивает;
- ограничить расход на покупателя и в день;
- видеть запросы к модели в трассировке и метриках.

## Модель: такси со счётчиком

Обычный метод — своя машина: сколько ни вызывай, цена одна. Модель — такси: счётчик идёт за каждое слово туда и обратно, причём **в каждую поездку вы заново везёте весь прошлый разговор**. Машина может не приехать, а компания — сменить водителя. Поэтому смотрят на счётчик, ставят предел и знают телефон второго такси.

```mermaid
flowchart LR
  Q["вопрос"] --> L{"лимит"}
  L -->|исчерпан| N["вежливый отказ"]
  L --> C{"есть в кэше?"}
  C -->|да| A["ответ"]
  C -->|нет| M["модель"] --> A
  M --> T["токены, время, версия<br/>→ метрики"]
```

## Подготовка

Рядом с `app.cs` лежит подставной клиент из [модуля 01](../01-first-chat/basics.ru.md#подготовка). Слои из этого модуля без изменений работают с настоящим поставщиком.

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

## Цена ответа

Поставщик берёт отдельно за входные и выходные токены; выходные обычно в несколько раз дороже. Сколько их было, говорит `response.Usage`. В [обзоре](overview.ru.md) слой `CostClient` складывает цену по функциям:

```text
chat: 2 calls, 0.006129
delivery: 1 calls, 0.000075
```

- Название функции передано в `AdditionalProperties`. Общая сумма ответила бы «дорого», а эта таблица — «дорог чат».
- Цены в примере условные. В программе их хранят в настройках вместе с датой: они меняются.
- `CountingModel` считает слова вместо токенов; у настоящего поставщика `Usage` заполнен сам.

Почему чат дорожает? У модели нет памяти: программа отправляет всю историю с каждым вопросом. Посчитаем для 20 000 диалогов в день по шесть вопросов:

`app.cs`:

```csharp
// 20 000 dialogs a day, 6 messages each; the whole history is sent every time.
const decimal input = 3m / 1_000_000, cached = 0.3m / 1_000_000, output = 15m / 1_000_000;
const int dialogs = 20_000, turns = 6, system = 1_500, question = 60, answer = 200;

decimal plain = 0, withCache = 0, shortHistory = 0;
for (var turn = 0; turn < turns; turn++)
{
    var history = turn * (question + answer);
    plain += (system + history + question) * input + answer * output;
    withCache += system * cached + (history + question) * input + answer * output;
    shortHistory += system * cached + (Math.Min(history, 2 * (question + answer)) + question) * input + answer * output;
}
Console.WriteLine($"plain: {plain * dialogs:0} a day");
Console.WriteLine($"cached prefix: {withCache * dialogs:0}");
Console.WriteLine($"and the last two turns only: {shortHistory * dialogs:0}");
```

```text
plain: 1156 a day
cached prefix: 670
and the last two turns only: 576
```

- **`plain`** — вся история и системный промпт каждый раз по полной цене.
- **`cached prefix`** — поставщик помнит неизменное начало запроса и берёт за него меньше.
- Последняя строка — ещё и короткая история. Как сокращать её, не теряя смысла, — [модуль 08](../08-agents/overview.ru.md).

## Предел расхода

Сначала — на покупателя. Ограничитель из .NET раздаёт жетоны: три сразу и по одному в минуту.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package System.Threading.RateLimiting@11.0.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using System.Threading.RateLimiting;
using IChatClient model = new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow."));
using var limiter = PartitionedRateLimiter.Create<string, string>(customer => RateLimitPartition.GetTokenBucketLimiter(customer, _ => new()
{
    TokenLimit = 3, TokensPerPeriod = 1, ReplenishmentPeriod = TimeSpan.FromMinutes(1), QueueLimit = 0,
}));

foreach (var customer in new[] { "anna", "anna", "anna", "anna", "boris" })
{
    using var lease = limiter.AttemptAcquire(customer);
    Console.WriteLine(lease.IsAcquired
        ? $"{customer}: {await model.GetResponseAsync("When?")}"
        : $"{customer}: 429, retry after {(lease.TryGetMetadata(MetadataName.RetryAfter, out var wait) ? wait.TotalSeconds : 0)} s");
}
```

```text
anna: Tomorrow.
anna: Tomorrow.
anna: Tomorrow.
anna: 429, retry after 60 s
boris: Tomorrow.
```

Анна исчерпала свои, Борис не пострадал. Отказ случился **до** обращения к модели и ничего не стоил. В веб-приложении то же делает готовый слой [ограничения запросов](../../../aspnet-core/overview.ru.md).

Второй предел — общий на день:

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using var client = new BudgetClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow.")), limit: 25);
for (var i = 1; i <= 4; i++)
    Console.WriteLine($"{i}: {await client.GetResponseAsync("one two three four five six seven eight nine")}");

sealed class BudgetClient(IChatClient inner, long limit) : DelegatingChatClient(inner)
{
    private long _spent;

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages.ToList();
        if (Interlocked.Read(ref _spent) >= limit)
            return new(new ChatMessage(ChatRole.Assistant, "The assistant is resting today. Write to an employee."));
        var response = await base.GetResponseAsync(list, options, cancellationToken);
        Interlocked.Add(ref _spent, response.Usage?.TotalTokenCount ?? list.Sum(m => m.Text.Split(' ').Length) + response.Text.Split(' ').Length);
        return response;
    }
}
```

```text
1: Tomorrow.
2: Tomorrow.
3: Tomorrow.
4: The assistant is resting today. Write to an employee.
```

Третий вопрос ещё прошёл: сумма проверяется до запроса, а растёт после. Небольшой перерасход возможен всегда, поэтому ставят ещё и предел в кабинете поставщика: он сработает, даже если в вашем коде ошибка.

## Что видно снаружи

`UseOpenTelemetry` записывает каждый запрос по общим правилам именования. Здесь приёмник печатает их на экран; в рабочей системе они уходят в [систему наблюдения](../../../observability/overview.ru.md).

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using System.Diagnostics;
using System.Diagnostics.Metrics;

using var spans = new ActivityListener
{
    ShouldListenTo = source => source.Name == "shop.ai",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
    ActivityStopped = span =>
    {
        Console.WriteLine($"span: {span.DisplayName}");
        foreach (var (key, value) in span.TagObjects.Where(tag => tag.Key.StartsWith("gen_ai")).OrderBy(tag => tag.Key))
            Console.WriteLine($"  {key} = {value}");
    },
};
ActivitySource.AddActivityListener(spans);
using var meters = new MeterListener { InstrumentPublished = (instrument, listener) => { if (instrument.Meter.Name == "shop.ai") listener.EnableMeasurementEvents(instrument); } };
meters.SetMeasurementEventCallback<int>((instrument, value, tags, _) => Console.WriteLine($"metric: {instrument.Name} = {value}"));
meters.SetMeasurementEventCallback<double>((instrument, _, _, _) => Console.WriteLine($"metric: {instrument.Name}"));
meters.Start();

using IChatClient client = new NamedModel().AsBuilder().UseOpenTelemetry(sourceName: "shop.ai").Build();
await client.GetResponseAsync("When will the tea arrive?", new() { ModelId = "small" });

sealed class NamedModel() : DelegatingChatClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow.")))
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        response.ModelId = "small-2026-11";
        response.Usage = new() { InputTokenCount = 9, OutputTokenCount = 2 };
        return response;
    }
}
```

```text
metric: gen_ai.client.operation.duration
metric: gen_ai.client.token.usage = 9
metric: gen_ai.client.token.usage = 2
span: chat small
  gen_ai.operation.name = chat
  gen_ai.provider.name =
  gen_ai.request.model = small
  gen_ai.response.model = small-2026-11
  gen_ai.usage.input_tokens = 9
  gen_ai.usage.output_tokens = 2
```

- Запрошена модель `small`, а ответила `small-2026-11`: имя без даты указывает на текущую версию, и поставщик может её сменить. Записывайте обе.
- Метрики — длительность и токены. Из них строят графики и предупреждения.
- Текстов вопроса и ответа здесь нет: они могут содержать личные данные и включаются отдельно.

Минимальный набор графиков: расход в день по функциям, время до первого слова, доля ошибок и отказов, доля ответов с отрицательной отметкой покупателя.

## Когда использовать

**Подходит:** любой помощник, которым пользуются посторонние.

**Можно проще:** внутренний инструмент на десять человек — хватит предела у поставщика и журнала.

| Способ снизить цену | Экономия | Чем платим |
|---|---|---|
| короче история | большая в чатах | забывает начало |
| кэш промпта у поставщика | большая при длинном промпте | порядок частей запроса |
| модель поменьше | в разы | качество, нужна оценка |
| свой кэш ответов | на повторах | устаревшие ответы |
| `MaxOutputTokens` | защищает от крайностей | обрыв ответа |

## Попробуйте сами

<details>
<summary>В расчёте увеличьте `turns` до 12. Во сколько раз вырастет `plain`?</summary>

Больше чем вдвое: к каждому вопросу добавляется всё более длинная история.

</details>

<details>
<summary>Поставьте `TokenLimit = 1`. Что увидит Анна?</summary>

Один ответ и три отказа.

</details>

<details>
<summary>Уберите `feature` из вопроса о доставке. Куда попадёт сумма?</summary>

В строку `unknown`. Если она растёт, кто-то забыл подписать вызов.

</details>

## Ошибки новичка

- ❌ Смотреть только на общий счёт → ✅ по функциям и покупателям.
- ❌ Повторять запрос бесконечно при ошибке 429 → ✅ ждать указанное время, две-три попытки.
- ❌ Имя модели в двадцати местах → ✅ в настройках.
- ❌ Ждать весь ответ целиком → ✅ стриминг: первое слово через доли секунды.

## Итоги

- Расход растёт из-за истории, а не из-за вопросов.
- Лимит на покупателя, предел на день и предел у поставщика дополняют друг друга.
- Записывают токены, время, версию модели — без личных данных.

Это последний модуль дорожной карты. Путь трека: первый запрос → инструменты → конвейер → свои данные → агенты → измерение → защита → работа. Хорошее продолжение — собрать помощника для своей задачи и начать с набора примеров из [модуля 10](../10-evaluation-and-testing/overview.ru.md).

## Связанные материалы

- [Конвейер и внедрение зависимостей](../04-pipeline-and-di/overview.ru.md)
- [Оценка и тесты](../10-evaluation-and-testing/overview.ru.md)
- [LLM в эксплуатации](../../../llm/modules/15-production/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Microsoft.Extensions.AI: IChatClient](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [OpenTelemetry: generative AI semantic conventions](https://opentelemetry.io/docs/specs/semconv/gen-ai/)
- [Rate limiting in .NET](https://learn.microsoft.com/dotnet/core/extensions/http-ratelimiter)
