---
title: "08 · Агенты: экспертная теория"
lang: ru
track: dotnet-ai
kind: module
doc: expert
slug: 08-agents
part: 2
tags: [dotnet, llm, ai-agents, agent-framework, agent-memory]
versions: ".NET 11; Microsoft Agent Framework 1.29; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 08 · Агенты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник

| Элемент | Назначение |
|---|---|
| `AIAgent` | общий класс: `RunAsync`, `RunStreamingAsync`, `RunAsync<T>` |
| `ChatClientAgent` | агент поверх `IChatClient`, его создаёт `AsAIAgent` |
| `ChatClientAgentOptions` | `ChatOptions`, `ChatHistoryProvider`, `AIContextProviders` |
| `AgentSession.StateBag` | данные поставщиков, сохраняются вместе с сеансом |
| `AsBuilder()…Build()` | слои: `Use`, `UseLogging`, `UseOpenTelemetry`, `UseToolApproval` |
| `AsAIFunction()` | агент как инструмент |
| `AsIChatClient()` | агент там, где ждут `IChatClient` |
| `TextSearchProvider` | поиск до вызова или инструментом |
| `AgentSessionStore` | договор хранилища сеансов |
| `TodoProvider`, `LoopAgent`, `BackgroundAgentsProvider` | длинные задачи; часть экспериментальна |

Агенты бывают и удалёнными: поставщик хранит историю у себя, а сеанс содержит лишь идентификатор. Код вызова при этом тот же.

## Длинная история

`app.cs`:

```csharp
#:property NoWarn=MEAI001
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent agent = new FakeChatClient((messages, _) => new(ChatRole.Assistant, $"{messages.Count} messages in the request"))
    .AsAIAgent(new ChatClientAgentOptions
    {
        ChatHistoryProvider = new InMemoryChatHistoryProvider(new() { ChatReducer = new MessageCountingChatReducer(4) }),
    });
AgentSession session = await agent.CreateSessionAsync();
for (var i = 1; i <= 5; i++)
    Console.WriteLine(await agent.RunAsync($"question {i}", session));
```

```text
1 messages in the request
3 messages in the request
5 messages in the request
5 messages in the request
5 messages in the request
```

Сокращатель из [модуля 01](../01-first-chat/overview.ru.md) работает перед каждым запросом: прошлые сообщения сжимаются до четырёх, плюс новый вопрос. Для агентов с инструментами важно резать целыми группами «просьба — результат». Это учитывают стратегии из пространства имён `Compaction`: сначала сворачивают старые результаты инструментов, потом пересказывают, затем отбрасывают.

## Поиск как контекст

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
TextSearchProvider rules = new((query, _) => Task.FromResult<IEnumerable<TextSearchProvider.TextSearchResult>>(
[
    new() { SourceName = "refund.md", Text = "Tea is returned within 30 days." },
]));
AIAgent agent = new FakeChatClient((messages, _) => new(ChatRole.Assistant,
        $"(the model receives)\n{string.Join("\n---\n", messages.Select(m => m.Text))}"))
    .AsAIAgent(new ChatClientAgentOptions { AIContextProviders = [rules] });
Console.WriteLine(await agent.RunAsync("How do I return tea?"));
```

```text
(the model receives)
How do I return tea?
---
## Additional Context
Consider the following information from source documents when responding to the user:
SourceDocName: refund.md
Contents: Tea is returned within 30 days.
----
Include citations to the source document with document name and link if document name and link is available.
```

`TextSearchProvider` соединяет [RAG](../../overview.ru.md#дорожная-карта) с агентом: принимает вашу функцию поиска и сам добавляет найденное сообщением с просьбой указать источники. Другой режим, `OnDemandFunctionCalling`, отдаёт поиск инструментом.

## Цикл до результата

`app.cs`:

```csharp
#:property NoWarn=MAAI001
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
var step = 0;
AIAgent worker = new FakeChatClient((_, _) => new(ChatRole.Assistant, ++step < 3 ? $"part {step} is ready" : "everything is ready DONE"))
    .AsAIAgent(name: "worker");
LoopAgent agent = new(worker, new CompletionMarkerLoopEvaluator("DONE"), new() { MaxIterations = 5 });
var response = await agent.RunAsync("Describe every tea of the catalog. Write DONE at the end.");
Console.WriteLine($"{step} runs, the last text: {response.Messages[^1].Text}");
```

```text
3 runs, the last text: everything is ready DONE
```

Агент иногда останавливается раньше времени. `LoopAgent` запускает его снова, пока оценщик не признает задачу выполненной: по метке, по списку дел, по мнению второй модели или по вашей функции. Предел повторов обязателен. Лучший оценщик — код: тесты прошли, файл создан, сумма сошлась.

## Подвохи

- Сохранённый сеанс привязан к настройкам агента: смена поставщика истории или ключей состояния делает старые сеансы нечитаемыми. Версию агента хранят рядом.
- Отменённый стрим по умолчанию не попадает в историю: есть `PersistPartialMessagesOnCancellation`.
- Имя агента попадает в `AuthorName`, а при `AsAIFunction` — в имя инструмента: пишите его латиницей без пробелов.
- Восстановленный JSON из браузера нельзя считать историей: пользователь мог вписать туда ответы инструментов. Сеанс хранят на сервере.
- Инструкции — не граница безопасности: правами управляют инструменты.

## Вопросы с собеседований

<details>
<summary>Чем агент отличается от вызова модели с инструментами?</summary>


По сути ничем, это тот же цикл. Агент добавляет роль, сеанс, память и общие слои.


</details>

<details>
<summary>Агент — одиночка или на запрос?</summary>


Одиночка: состояния в нём нет. Сеанс — на диалог.


</details>

<details>
<summary>Где хранить историю?</summary>


В базе или кэше на сервере, по идентификатору диалога и с проверкой владельца.


</details>

<details>
<summary>Как сделать долгую память?</summary>


Извлекать факты после ответа, хранить отдельно от истории, добавлять подходящие до вызова.


</details>

<details>
<summary>Когда нужны несколько агентов?</summary>


Разные права, разные инструкции, слишком много инструментов. Не ради красоты схемы.


</details>

<details>
<summary>Как остановить агента?</summary>


Предел шагов, токенов и времени; отмена; подтверждение; `Terminate` в вызове функции.


</details>

<details>
<summary>Чем агент опасен?</summary>


Доступ к личным данным, чужой текст на входе и возможность отправить данные наружу вместе дают утечку. Хотя бы одно звено убирают.


</details>

<details>
<summary>Как отлаживать?</summary>


Трассировка: каждый вызов модели, инструмента и их аргументы. Без неё поведение не объяснить.


</details>

<details>
<summary>Agent Framework или Semantic Kernel?</summary>


Для нового — Agent Framework: он наследник Semantic Kernel и AutoGen. Существующий код переносят постепенно.


</details>

<details>
<summary>Как тестировать агента?</summary>


Инструменты — обычными тестами, цикл — подставной моделью, качество — набором задач с оценкой результата.


</details>

<details>
<summary>Можно ли сменить модель, не меняя агента?</summary>


Код — да. Поведение проверяют заново: модели по-разному выбирают инструменты.


</details>

## Чек-лист code review

- Агент обоснован: шаги действительно неизвестны.
- Сеанс один на диалог, сохраняется на сервере, есть владелец и срок.
- Поставщики контекста не хранят данных покупателя в полях.
- Деньги и удаление закрыты подтверждением и лимитом в коде.
- Есть предел шагов и времени.
- Память можно посмотреть и удалить.
- Трассировка включена.

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)

## Источники

- [Исходный код Agent Framework](https://github.com/microsoft/agent-framework/tree/main/dotnet)
- [Running agents](https://learn.microsoft.com/agent-framework/agents/running-agents)
- [Migration from Semantic Kernel](https://learn.microsoft.com/agent-framework/migration-guide/from-semantic-kernel/)
