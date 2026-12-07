---
title: "Chat with Claude: advanced"
lang: en
track: claude
kind: recipe
doc: advanced
slug: chat-with-history
part: 1
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Chat with Claude: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). A session class fit for an application.

## A session with a context budget

```python
class Chat:
    """Conversation state lives on our side: the API is stateless."""

    def __init__(self, client, system, budget_tokens):
        self.client, self.system, self.budget = client, system, budget_tokens
        self.history = []

    def _count(self, messages):
        return self.client.messages.count_tokens(
            model="claude-sonnet-5-5", system=self.system, messages=messages).input_tokens

    def _fit(self):
        # drop the oldest user/assistant pair until the request fits; keep the new question
        while len(self.history) > 1 and self._count(self.history) > self.budget:
            del self.history[:2]

    def ask(self, question):
        self.history.append({"role": "user", "content": question})
        try:
            self._fit()
            reply = self.client.messages.create(
                model="claude-sonnet-5-5", max_tokens=1024, system=self.system, messages=self.history)
        except Exception:
            self.history.pop()  # keep history consistent after a failed call
            raise
        self.history.append({"role": "assistant", "content": reply.content})
        text = "".join(b.text for b in reply.content if b.type == "text")
        if reply.stop_reason == "max_tokens":
            text += " [truncated]"
        return text
```

Before a request the history is shortened by question-answer pairs until the token count fits the budget:

```python
from chat import Chat
from fake import FakeAPI, message, text

def count(body):
    return {"input_tokens": 100 * len(body["messages"])}   # fake: 100 tokens per message

def answer(body):
    return count(body) if "max_tokens" not in body else message([text("ok")])

api = FakeAPI(*[answer] * 20)
chat = Chat(api.client(), system="Be brief.", budget_tokens=350)
for i in range(1, 5):
    chat.ask(f"question {i}")
    print(i, [m["content"] for m in chat.history if m["role"] == "user"])
```

```text
1 ['question 1']
2 ['question 1', 'question 2']
3 ['question 2', 'question 3']
4 ['question 3', 'question 4']
```

## Errors and a truncated reply

```python
import anthropic
from chat import Chat
from fake import FakeAPI, message, text, httpx

overloaded = httpx.Response(529, json={"type": "error", "error": {"type": "overloaded_error", "message": "Overloaded"}})

# a one-message history is never trimmed, so count_tokens is not called here
api = FakeAPI(overloaded, message([text("cut")], stop_reason="max_tokens"))
chat = Chat(api.client(), system="Be brief.", budget_tokens=1000)
try:
    chat.ask("first try")
except anthropic.APIStatusError as e:
    print(type(e).__name__, e.status_code, "history:", len(chat.history))
print(chat.ask("second try"))
print("history:", len(chat.history))
```

```text
OverloadedError 529 history: 0
cut [truncated]
history: 2
```

After the 529 the unanswered question is removed and the next request is valid. The SDK retries some errors itself (`max_retries`, 2 by default); retries are disabled here.

## What to do with a long history

| Strategy | Pros | Cons |
|---|---|---|
| Drop old pairs | simple and predictable | facts are lost |
| Summarise the old part | facts kept briefly | an extra call, possible distortion |
| Move facts to memory or a database | precision | extraction logic needed |
| Server-side compaction and context editing | less own code | beta features with their own rules |

Drop whole pairs; with tools do not separate a `tool_use` from its `tool_result`, and with extended thinking return the reply blocks unchanged.

> ⚠️ Check: server-side compaction and context editing were not run here; check their status and parameters in the documentation.

## Caching the prefix

A stable beginning of the request (instructions, documents) can be cached:

```python
from fake import FakeAPI, message, text

api = FakeAPI(message([text("ok")], input_tokens=12, cache_read_input_tokens=3000, cache_creation_input_tokens=0))
reply = api.client().messages.create(
    model="claude-sonnet-5-5", max_tokens=100,
    system=[{"type": "text", "text": "LONG STABLE INSTRUCTIONS", "cache_control": {"type": "ephemeral"}}],
    messages=[{"role": "user", "content": "hi"}])
u = reply.usage
print("total input:", u.input_tokens + u.cache_read_input_tokens + u.cache_creation_input_tokens)
print("sent system block:", api.requests[0]["system"][0]["cache_control"])
```

```text
total input: 3012
sent system block: {'type': 'ephemeral'}
```

`input_tokens` is only the uncached part; the total input is the sum of three fields. The cache works only if the prefix is byte-identical; it has a minimum size and a lifetime.

## Related materials

- [Expert theory](expert.en.md)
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
