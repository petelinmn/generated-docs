---
title: "A chatbot with history: basics"
lang: en
track: llm
kind: recipe
doc: basics
slug: chat-with-history
part: 1
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# A chatbot with history: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The stub answers only from what it sees in the messages, which shows the role of history.

## History

```python
# stub.py
def model(messages):
    """Stands for any chat API: answers from what it can see in the messages."""
    text = " ".join(m["content"] for m in messages)
    last = messages[-1]["content"]
    if "my name" in last.lower() and last.endswith("?"):
        return "Your name is Ann." if "Ann" in text else "I don't know your name."
    return "Noted."
```

```python
from stub import model

SYSTEM = {"role": "system", "content": "You are a concise assistant."}


def ask(history, question):
    history.append({"role": "user", "content": question})
    answer = model([SYSTEM, *history])
    history.append({"role": "assistant", "content": answer})
    return answer


history = []
print(ask(history, "My name is Ann."))
print(ask(history, "What is my name?"))
print(ask([], "What is my name?"))
```

```text
Noted.
Your name is Ann.
I don't know your name.
```

With an empty history the name is unknown: there is no memory inside the model between requests.

## Streaming

```python
def stream(answer):
    for word in answer.split(" "):          # stands for chunks arriving from the API
        yield word + " "


def ask(history, question):
    history.append({"role": "user", "content": question})
    parts = []
    try:
        for chunk in stream("Streaming keeps the user informed."):
            parts.append(chunk)
            print(repr(chunk), end=" ")
    except Exception:
        history.pop()                        # an unfinished turn must not stay
        raise
    history.append({"role": "assistant", "content": "".join(parts).strip()})


history = []
ask(history, "Why stream?")
print()
print(history[-1]["content"])
```

```text
'Streaming ' 'keeps ' 'the ' 'user ' 'informed. ' 
Streaming keeps the user informed.
```

Show the pieces at once but put only the finished reply into the history.

## Roles

| Role | Holds |
|---|---|
| `system` | behaviour rules set by the application |
| `user` | the person's input |
| `assistant` | model replies |
| `tool` | tool results |

User text must not go into `system`.

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Working with APIs](../../modules/03-llm-apis/overview.en.md)
- [12 · Context engineering](../../modules/12-context-engineering/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Chat with Claude](../../../claude/recipes/chat-with-history/overview.en.md)

## Sources

- [OpenAI conversation state](https://platform.openai.com/docs/guides/conversation-state)
- [Anthropic Messages API](https://platform.claude.com/docs/en/api/messages)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Python sqlite3](https://docs.python.org/3/library/sqlite3.html)
