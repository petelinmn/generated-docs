---
title: "Chat with Claude: basics"
lang: en
track: claude
kind: recipe
doc: basics
slug: chat-with-history
part: 1
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Chat with Claude: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A real client is `anthropic.Anthropic()` (the key comes from the `ANTHROPIC_API_KEY` environment variable). Here a fake transport `FakeAPI` replaces the network and returns prepared replies, so the reply texts are invented while the SDK behaviour and request shapes are real.

## Two turns of a conversation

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

The second request holds three messages: without them the model would not know the name.

## Streaming

```python
from fake import FakeAPI, message, text

api = FakeAPI(message([text("Streaming arrives piece by piece.")], output_tokens=7))
client = api.client()

with client.messages.stream(model="claude-sonnet-5-5", max_tokens=1024,
                            messages=[{"role": "user", "content": "Say something"}]) as stream:
    for piece in stream.text_stream:
        print(repr(piece), end=" ")
    final = stream.get_final_message()
print()
print(final.stop_reason, final.usage.output_tokens)
```

```text
'Streaming' ' arrives' ' piece' ' by' ' piece.' 
end_turn 7
```

`text_stream` yields text pieces, `get_final_message()` the assembled message with `stop_reason` and `usage`; that is what you append to the history.

## Stop reasons

| `stop_reason` | What to do |
|---|---|
| `end_turn` | a normal answer |
| `max_tokens` | truncated: raise the limit or ask to continue |
| `tool_use` | run the tool and return a `tool_result` |
| `stop_sequence` | your stop string appeared |
| `pause_turn` | send the reply back to continue |
| `refusal` | the model refused: do not blindly resend |
| `model_context_window_exceeded` | the context window is exhausted |

> ⚠️ Check: the `stop_reason` values follow the documentation; only `end_turn` and `max_tokens` were reproduced here.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Messages API](../../modules/02-messages-api/overview.en.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.en.md)
- [13 · Compaction and long context](../../modules/13-long-context/overview.en.md)
- [Anthropic SDK](../../libraries/anthropic-sdk/overview.en.md)

## Sources

- [Messages API](https://platform.claude.com/docs/en/api/messages)
- [Streaming messages](https://platform.claude.com/docs/en/build-with-claude/streaming)
- [Token counting](https://platform.claude.com/docs/en/build-with-claude/token-counting)
- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Handling stop reasons](https://platform.claude.com/docs/en/build-with-claude/handling-stop-reasons)
- [Python SDK](https://github.com/anthropics/anthropic-sdk-python)
