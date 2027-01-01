---
title: "01 · The first chat"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 01-first-chat
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · The first chat

🌐 [Русский](overview.ru.md) · **English**

> `IChatClient` is a common interface to language models: a list of messages as input, a response as output. The provider is changed in one line.

## In brief

The module is about the first conversation with a model from C#: how to send a message, how a model "remembers" a dialog, how to show a response as it appears.

## Key ideas

- The application code depends on `IChatClient`, not on the library of a provider.
- A message has a role: system, user, assistant, tool.
- A model remembers nothing: the whole history is passed in every request.
- Streaming gives the response in pieces and shows the text at once.
- A fake client lets you write and check code without a network and a key.

## Minimal example

The file `FakeChatClient.cs` from the section "Preparation" of the [basics](basics.en.md) is needed.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"I have received: {messages[^1].Text}"));

ChatResponse response = await client.GetResponseAsync("Where is my order 1042?");
Console.WriteLine(response.Text);
```

```text
I have received: Where is my order 1042?
```

## When to use it and when not

| Task | Choice |
|---|---|
| answers to questions, texts, parsing letters | a model through `IChatClient` |
| exact rules, money, statuses | ordinary code |
| a rare feature of one provider is needed | its library directly |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `IChatClient`, messages and roles, history, streaming |
| [2. Advanced](advanced.en.md) | request options, a response from the inside, pictures, reducing history, errors |
| [3. Expert](expert.en.md) | reference, your own client, `GetService`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 01-first-chat level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 01-first-chat level 6` |

## Related materials

- [LLM APIs](../../../llm/modules/03-llm-apis/overview.en.md)
- [How LLMs work](../../../llm/modules/01-how-llms-work/overview.en.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.en.md)
