---
title: "Chat with Claude"
lang: en
track: claude
kind: recipe
doc: overview
slug: chat-with-history
part: 1
levels: [1, 2, 3, 4]
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Chat with Claude

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a chat that remembers the conversation, shows the answer as it is generated and does not overflow the context.

## In short

The Messages API is **stateless**: for Claude to "remember", you send the whole history with every request. A chat is a list of messages on your side plus a `system` prompt with instructions. Streaming keeps it responsive, token counting with trimming or summarising handles long conversations, prompt caching saves money. The examples run the real SDK against a fake transport, with no key or network.

## Key ideas

- The history is yours: append both the user turn and the reply.
- `system` is a separate parameter, not a message with a role.
- A reply is a list of blocks; text is in `type == "text"` blocks.
- Check `stop_reason`.
- Context is finite and paid for every time.
- After an error the history must stay consistent.

## Minimal example

```python
from fake import FakeAPI, message, text

api = FakeAPI(message([text("Hi Ann!")]), message([text("Your name is Ann.")]))
client = api.client()
history = []

def ask(question):
    history.append({"role": "user", "content": question})
    reply = client.messages.create(model="claude-sonnet-5-5", max_tokens=1024,
                                   system="You are a concise assistant.", messages=history)
    history.append({"role": "assistant", "content": reply.content})
    return "".join(b.text for b in reply.content if b.type == "text")

print(ask("My name is Ann."))
print(ask("What is my name?"))
for request in api.requests:
    print([m["role"] for m in request["messages"]])
```

```text
Hi Ann!
Your name is Ann.
['user']
['user', 'assistant', 'user']
```

## When to use and when not

| Task | Solution |
|---|---|
| Your own chat in an application | this loop |
| One question, one answer | no history |
| An agent with tools and long work | tool use or the Agent SDK |
| Sessions stored on Anthropic's side | Managed Agents |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | message history, the system prompt, streaming |
| [2. Advanced theory](advanced.en.md) | trimming and counting context, caching, errors, storing sessions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn claude chat-with-history level 5` |
| 6. Tests | not created yet — `/learn claude chat-with-history level 6` |

## Related materials

- [02 · Messages API](../../modules/02-messages-api/overview.en.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.en.md)
- [13 · Compaction and long context](../../modules/13-long-context/overview.en.md)
- [Anthropic SDK](../../libraries/anthropic-sdk/overview.en.md)
