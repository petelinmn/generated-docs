---
title: "02 · Prompts and structured output: advanced"
lang: en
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

# 02 · Prompts and structured output: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Examples in a prompt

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

Examples are passed as "question — answer" pairs, as if the dialog had already taken place. They show the format and the boundaries between topics better than long explanations. Two to five different examples are enough, including a disputable case. The fake client here only imitates the effect; with a real model the benefit of examples is [measured](../../../llm/modules/10-evals/overview.en.md).

## Validation and retry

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

The form is right, but a rating of 11 makes no sense. The response and the remark are added to the history, and the model sees what to correct. The number of attempts is limited: each costs money, and after three failures the problem is usually in the prompt.

It is worth checking ranges, relations between fields and the existence of entities: "order 1042 belongs to this customer".

## How to design the type

| Technique | Why |
|---|---|
| flat records, little nesting | fewer errors, cheaper |
| an enumeration with the variant `Other` | the model does not squeeze foreign things into known topics |
| the field `Reason` **before** the decision | the model generates in order and reasons first |
| `null` and a description for the unknown | instead of fiction |
| numbers apart from units: `WeightGrams` | no parsing of "a quarter of a kilo" |
| a separate type for the model | the domain model does not change for a prompt |

The order of the fields in the schema repeats the order of the properties of the type. Models with their own reasoning mode need the `Reason` field less often.

## Where to store prompts

A prompt is a part of the program: it lives in git and goes through review and tests. A short one is in the code, a long one in an assembly resource. It is worth storing prompts in a database only if they are edited without a release; then versions are needed and a log of which prompt gave which response.

Foreign text is substituted into a template once. If the text of a letter first gets into a template and then the template is parsed again, the customer can write in variables of their own.

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| `Result` without a check | an exception on a cut-off response | `TryGetResult` and `FinishReason` |
| a small `MaxOutputTokens` | the JSON breaks off in the middle | a reserve for the whole object |
| contradictory rules | now one answer, now another | set priorities |
| the whole catalog in the schema | expensive, there is a size limit | search or a tool |

## Related materials

- [Prompt engineering](../../../llm/modules/02-prompt-engineering/overview.en.md)
- [Structured output of LLMs](../../../llm/modules/04-structured-output/overview.en.md)
- [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [ChatResponseFormat](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatresponseformat)
- [Structured Outputs: Supported schemas (OpenAI)](https://platform.openai.com/docs/guides/structured-outputs)
