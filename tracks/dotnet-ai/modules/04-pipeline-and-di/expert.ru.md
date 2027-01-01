---
title: "04 · Конвейер и внедрение зависимостей: экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Конвейер и внедрение зависимостей: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник

| Элемент | Особенности |
|---|---|
| `ChatClientBuilder(IChatClient)` или `(Func<IServiceProvider, IChatClient>)` | второй вариант откладывает создание до `Build` |
| `Use(Func<IChatClient, IChatClient>)` | слой-класс |
| `Use(Func<IChatClient, IServiceProvider, IChatClient>)` | то же с сервисами |
| `Use(shared)` | одна функция для обоих вызовов; ответ ей не виден |
| `Use(getResponse, getStreaming)` | две функции; если дана одна, вторая выводится из неё |
| `AddChatClient(…, lifetime)` | по умолчанию `Singleton` |
| `AddKeyedChatClient(key, …)` | несколько моделей в одном контейнере |
| `ConfigureOptions(o => …)` | работает с копией настроек вызова |
| `DistributedCachingChatClient.CacheKeyAdditionalValues` | добавка к ключу: покупатель, версия промпта |
| `RoutingChatClient.Create` | выбор клиента для каждого запроса, экспериментальный |

## Ключ кэша и стриминг

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.Caching.Memory@11.0.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

var calls = 0;
IDistributedCache cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, $"answer {++calls}"))
    .AsBuilder().UseDistributedCache(cache).Build();

await Ask("the first", "When?", null);
await Ask("the same", "When?", null);
await Ask("one space more", "When? ", null);
await Ask("temperature 0", "When?", new() { Temperature = 0 });
await Ask("temperature 0 again", "When?", new() { Temperature = 0 });

var pieces = 0;
await foreach (var _ in client.GetStreamingResponseAsync("When?")) pieces++;
Console.WriteLine($"streaming: pieces {pieces}, calls of the model {calls}");

async Task Ask(string name, string question, ChatOptions? options) =>
    Console.WriteLine($"{name,-20} {await client.GetResponseAsync(question, options)}");
```

```text
the first            answer 1
the same             answer 1
one space more       answer 2
temperature 0        answer 3
temperature 0 again  answer 3
streaming: pieces 2, calls of the model 4
```

Ключ — хеш от сообщений и настроек. Лишний пробел даёт новый ключ, а «temperature 0 again» попал в кэш. Стриминг хранится под отдельным ключом: модель вызвана ещё раз, хотя обычный ответ на тот же вопрос уже был. Похожие, но разные вопросы объединяет **семантический кэш** по [близости векторов](../05-embeddings-and-vector-search/overview.ru.md); он может вернуть ответ на другой вопрос, поэтому требует осторожного порога.

Время жизни записи задаёт хранилище: в реализации по умолчанию записи кладутся без срока, поэтому предел ставят переопределением `WriteCacheAsync` или настройкой Redis.

## Трассировка

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Diagnostics;
using Microsoft.Extensions.AI;

using ActivityListener listener = new()
{
    ShouldListenTo = source => source.Name == "TeaShop.AI",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
    ActivityStopped = a => Console.WriteLine($"{a.DisplayName}\n  {string.Join("\n  ", a.TagObjects.Select(t => $"{t.Key} = {t.Value}"))}"),
};
ActivitySource.AddActivityListener(listener);

using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow."))
    .AsBuilder().UseOpenTelemetry(sourceName: "TeaShop.AI").Build();
await client.GetResponseAsync("When will order 1042 arrive?", new() { ModelId = "demo", Temperature = 0 });
```

```text
chat demo
  gen_ai.operation.name = chat
  gen_ai.request.model = demo
  gen_ai.provider.name =
  gen_ai.request.temperature = 0
```

Имена тегов `gen_ai.*` — соглашение OpenTelemetry, поэтому их понимают готовые панели. Текста сообщений среди тегов нет: он появится при `EnableSensitiveData = true` или переменной `OTEL_INSTRUMENTATION_GENAI_CAPTURE_MESSAGE_CONTENT=true`, вместе с личными данными. В приложении источник подключают через `AddSource("TeaShop.AI")`. Слой ставят внутрь инструментов, чтобы видеть каждое обращение, или снаружи, чтобы видеть целое.

## Подвохи

- Слой со своим состоянием в одиночке получает одновременные вызовы: поля требуют синхронизации.
- `messages` — `IEnumerable`: двойной перебор может выполнить запрос к базе дважды. Повторяющий слой сначала делает список.
- Слой, который дописывает системное сообщение в переданный список, добавит его столько раз, сколько было попыток: создавайте новый список.
- `Dispose` конвейера закрывает весь стек до клиента поставщика.
- `GetService<FunctionInvokingChatClient>()` находит слой внутри готового конвейера: так проверяют, что он есть.
- `AddHttpClient().AddStandardResilienceHandler()` прерывает попытку через 10 секунд по умолчанию: длинному ответу модели этого мало.

## Вопросы с собеседований

<details>
<summary>В каком порядке выполняются слои?</summary>


Первый добавленный — внешний. Запрос идёт снаружи внутрь, ответ обратно.


</details>

<details>
<summary>Где поставить кэш относительно инструментов?</summary>


Внутри, если инструменты читают живые данные. Снаружи — только для постоянных ответов.


</details>

<details>
<summary>Почему кэш почти не срабатывает?</summary>


Точный ключ: дата в промпте, идентификаторы, история. Постоянное отделяют от меняющегося.


</details>

<details>
<summary>Как повторить оборвавшийся стрим?</summary>


До первого кусочка — обычным повтором. После — начать заново и заменить текст на экране.


</details>

<details>
<summary>Одиночка или на запрос?</summary>


Клиент и слои без состояния — одиночки. Инструменты, знающие пользователя, — на запрос.


</details>

<details>
<summary>Как использовать две модели?</summary>


Именованные регистрации: дешёвая сортирует, сильная отвечает. Или маршрутизирующий клиент.


</details>

<details>
<summary>Чем слой лучше HTTP-обработчика?</summary>


Видит сообщения, настройки и расход, не зависит от поставщика. HTTP-обработчик видит коды и заголовки.


</details>

<details>
<summary>Что записывать в журнал?</summary>


Длительность, модель, токены, причину окончания, идентификатор диалога. Тексты — только осознанно и с очисткой.


</details>

<details>
<summary>Как проверить свой слой?</summary>


Подставной клиент внутри, два теста: обычный вызов и стриминг.


</details>

<details>
<summary>Запасная модель сработала. Что проверить?</summary>


Формат ответа, поддержку инструментов и схемы, предел контекста, оповещение о переключении.


</details>

## Чек-лист code review

- Слои собраны в одном месте, порядок объяснён.
- Свой слой обрабатывает стриминг и отмену.
- Кэш не смешивает покупателей и не хранит живые данные.
- Повторы ограничены и не удваиваются.
- В журнале и трассировке нет личных данных.
- Инструменты на запрос не попали в одиночку.
- Временный предел рассчитан на длинный ответ.

## Связанные материалы

- [DI, конфигурация, журнал](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [LLM в эксплуатации](../../../llm/modules/15-production/overview.ru.md)

## Источники

- [ChatClientBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatclientbuilder)
- [Semantic conventions for generative AI](https://opentelemetry.io/docs/specs/semconv/gen-ai/)
- [Build resilient HTTP apps](https://learn.microsoft.com/dotnet/core/resilience/http-resilience)
