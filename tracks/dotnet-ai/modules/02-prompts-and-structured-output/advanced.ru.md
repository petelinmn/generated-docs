---
title: "02 · Промпты и структурированный ответ: продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 02-prompts-and-structured-output
part: 1
tags: [dotnet, llm, prompt-engineering, structured-output, json-schema]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 02 · Промпты и структурированный ответ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Примеры в промпте

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, messages.Count > 2 ? "refund" : "The customer seems to want the money back."));

ChatMessage rules = new(ChatRole.System, "Name the topic of the letter: delivery, refund or other.");
ChatMessage letter = new(ChatRole.User, "The tea smells of fish, take it back.");

Console.WriteLine(await client.GetResponseAsync([rules, letter]));
Console.WriteLine(await client.GetResponseAsync(
[
    rules,
    new(ChatRole.User, "Where is my parcel?"), new(ChatRole.Assistant, "delivery"),
    new(ChatRole.User, "Do you sell cups?"), new(ChatRole.Assistant, "other"),
    letter,
]));
```

```text
The customer seems to want the money back.
refund
```

Примеры передают парами «вопрос — ответ», как будто диалог уже был. Они показывают формат и границы между темами лучше длинных объяснений. Достаточно 2–5 разных примеров, включая спорный случай. Подставной клиент здесь лишь изображает эффект; на настоящей модели пользу примеров [измеряют](../../../llm/modules/10-evals/overview.ru.md).

## Проверка и повтор

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

Queue<string> answers = new(["""{"stars":11,"text":"Great"}""", """{"stars":5,"text":"Great"}"""]);
using IChatClient client = new FakeChatClient((messages, _) =>
{
    Console.WriteLine($"request: {messages.Count} message(s), the last one: {messages[^1].Text}");
    return new(ChatRole.Assistant, answers.Dequeue());
});

var review = await client.AskAsync<Review>("Rate the letter: 'Great tea!'",
    r => r.Stars is < 1 or > 5 ? "stars must be from 1 to 5" : null);
Console.WriteLine(review);

record Review(int Stars, string Text);

static class StructuredExtensions
{
    public static async Task<T> AskAsync<T>(this IChatClient client, string question,
        Func<T, string?> validate, int attempts = 3, CancellationToken cancellationToken = default)
    {
        List<ChatMessage> history = [new(ChatRole.User, question)];
        for (var attempt = 1; ; attempt++)
        {
            var response = await client.GetResponseAsync<T>(history, cancellationToken: cancellationToken);
            var error = response.TryGetResult(out var result) ? validate(result) : "the answer is not valid JSON";
            if (error is null)
                return result!;
            if (attempt == attempts)
                throw new InvalidOperationException($"No valid answer after {attempts} attempts: {error}");
            history.AddMessages(response);
            history.Add(new(ChatRole.User, $"Correct the answer: {error}."));
        }
    }
}
```

```text
request: 1 message(s), the last one: Rate the letter: 'Great tea!'
request: 3 message(s), the last one: Correct the answer: stars must be from 1 to 5.
Review { Stars = 5, Text = Great }
```

Форма верна, но оценка 11 не имеет смысла. Ответ и замечание добавляются в историю, и модель видит, что исправить. Число попыток ограничено: каждая стоит денег, а после трёх неудач дело обычно в промпте.

Проверять стоит диапазоны, связи между полями и существование сущностей: «заказ 1042 принадлежит этому покупателю».

## Как проектировать тип

| Приём | Почему |
|---|---|
| плоские записи, мало вложенности | меньше ошибок, дешевле |
| перечисление с вариантом `Other` | модель не втискивает чужое в известные темы |
| поле `Reason` **до** решения | модель генерирует по порядку и сначала рассуждает |
| `null` и описание для неизвестного | вместо выдумки |
| числа отдельно от единиц: `WeightGrams` | нет разбора «четверть кило» |
| отдельный тип для модели | доменная модель не меняется ради промпта |

Порядок полей схемы повторяет порядок свойств типа. У моделей с собственным режимом рассуждения поле `Reason` нужно реже.

## Где хранить промпты

Промпт — часть программы: он лежит в git, проходит ревью и тесты. Короткий — в коде, длинный — в ресурсе сборки. Хранить промпты в базе стоит, только если их правят без выпуска версии; тогда нужны версии и журнал, какой промпт дал какой ответ.

Подстановку чужого текста в шаблон делают один раз. Если текст письма сначала попадёт в шаблон, а потом шаблон разберут ещё раз, покупатель сможет вписать свои переменные.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `Result` без проверки | исключение на обрезанном ответе | `TryGetResult` и `FinishReason` |
| маленький `MaxOutputTokens` | JSON обрывается на середине | запас под весь объект |
| противоречивые правила | ответ то один, то другой | расставить приоритеты |
| весь каталог в схеме | дорого, есть предел размера | поиск или инструмент |

## Связанные материалы

- [Промпты](../../../llm/modules/02-prompt-engineering/overview.ru.md)
- [Структурированный ответ LLM](../../../llm/modules/04-structured-output/overview.ru.md)
- [Рефлексия и генераторы кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [ChatResponseFormat](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatresponseformat)
- [Structured Outputs: Supported schemas (OpenAI)](https://platform.openai.com/docs/guides/structured-outputs)
