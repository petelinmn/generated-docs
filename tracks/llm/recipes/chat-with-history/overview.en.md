---
title: "A chatbot with history"
lang: en
track: llm
kind: recipe
doc: overview
slug: chat-with-history
part: 1
levels: [1, 2, 3, 4]
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# A chatbot with history

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a chatbot that remembers the conversation, does not overflow the context and survives a restart.

## In short

Model APIs do not keep the conversation: the history is a list of messages on your side and you send it every time. Hence three tasks: fit the context, persist sessions, not mix up parallel requests. The examples are provider-independent: a stub function stands for the model, and tokens are counted by the real tokenizer of a small open model.

## Key ideas

- The model sees only what you send.
- The system prompt survives trimming.
- Trim in question-answer pairs.
- A session belongs to a user and is checked.
- Turns of one session run one at a time.

## Minimal example

```python
history.append({"role": "user", "content": question})
answer = model([system, *history])
history.append({"role": "assistant", "content": answer})
```

## When to use and when not

| Task | Solution |
|---|---|
| Your own chat in an application | this recipe |
| A single question without context | one request |
| Answers from documents | RAG |
| Actions in external systems | an agent with tools |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | history, the system prompt, streaming |
| [2. Advanced theory](advanced.en.md) | token budgets, summarisation, SQLite storage, concurrency |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm chat-with-history level 5` |
| 6. Tests | not created yet — `/learn llm chat-with-history level 6` |

## Related materials

- [03 · Working with APIs](../../modules/03-llm-apis/overview.en.md)
- [12 · Context engineering](../../modules/12-context-engineering/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Chat with Claude](../../../claude/recipes/chat-with-history/overview.en.md)
