---
title: "Compaction and long context: fundamentals"
lang: en
track: claude
kind: module
doc: basics
slug: 13-long-context
part: 3
tags: [claude, context-window, compaction, context-editing, token-counting]
versions: "Claude 5.5 family; anthropic 2.14.0; beta compact-2026-09-04, compact-2026-01-12, context-management-2025-06-27; Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Compaction and long context: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md), [05 · Prompt caching](../05-prompt-caching/overview.en.md)

## What this module is about

The history of a conversation with the API grows with every request: the client sends it anew while the context window is limited. The module explains what belongs to the window, how to count tokens in advance, what happens on overflow and how to trim the history in the simplest way without breaking the pairs "tool call — result". The through scenario in Python shows how naive trimming differs from safe trimming. It builds on [module 02](../02-messages-api/basics.en.md) (the message history and the absence of state on the API side), [module 05](../05-prompt-caching/basics.en.md) (a cache does not free room in the window) and [module 07](../07-tool-use/basics.en.md) (the pairs `tool_use` and `tool_result`).

By the end of the module the reader can:

- list what takes room in the window;
- count the tokens of a request before sending;
- explain what happens on overflow;
- trim the history without leaving a `tool_result` without its `tool_use`.

## How this was checked

There is no API key. The code ran with the `anthropic` 2.14.0 SDK against a local stand-in: request shapes and client-side logic were checked, not summary quality or real token counts. `/compact` was checked in Claude Code 2.1.332 the same way. Limits and service behaviour come from the documentation.

## The context window

The window is everything the model works with in one request, the reply included: system prompt, all messages, tool results, images, documents, tool definitions and the output with thinking. The API is stateless: you resend the history each time and it grows.

| Models | Window |
|---|---|
| Fable 5–5.2, Mythos 5–5.2, Mythos Preview, Opus 4.6–5.5, Sonnet 4.6–5.5, Haiku 5.5 | 1M tokens |
| others | 200k |

On 1M models the window is the default at standard pricing; the exception is Haiku 5.5, where prompts over 100,000 tokens cost more. More context is not automatically better: quality degrades as it grows.

## Counting in advance

```python
import anthropic

client = anthropic.Anthropic()
count = client.messages.count_tokens(model="claude-opus-5-5", messages=messages, system=system, tools=tools)
print(count.input_tokens)          # an estimate; counting itself is free
```

## What happens on overflow

| Situation | Result |
|---|---|
| the input alone exceeds the window | 400 `invalid_request_error`, `prompt is too long` |
| input + `max_tokens` exceeds it (4.5 and newer) | accepted; on reaching the limit `stop_reason: "model_context_window_exceeded"` |

## The simplest way: trim the history

```python
# history.py
def trim(messages, keep_last):
    """Keep the last `keep_last` messages without starting on an orphaned tool_result."""
    start = max(0, len(messages) - keep_last)
    while start > 0 and is_tool_result(messages[start]):
        start -= 1
    return messages[start:]


def is_tool_result(message):
    content = message["content"]
    return isinstance(content, list) and any(block.get("type") == "tool_result" for block in content)
```

Cutting blindly is wrong: a `tool_result` without its `tool_use` is an error. The function steps back to the start of the pair. Trimming loses information and breaks the cache — the [next level](advanced.en.md) shows better ways.

## Common beginner mistakes

- Thinking caching frees room: cached tokens occupy the window just the same.
- Putting huge tool results into history.
- Handling only `end_turn`.

## An analogy: a desk of limited size

The context window is a desk: all papers the work involves fit on it, including the sheet for the answer. When the desk is full some papers must be removed. They can be removed only in complete sets: a letter without the document attached to it is meaningless like a tool result without the call itself.

```mermaid
flowchart TD
  H[history grows every turn] --> C{fits in the window?}
  C -->|yes| OK[send the request]
  C -->|input alone too big| E[400 prompt is too long]
  C -->|input fits, output does not| S[stop_reason model_context_window_exceeded]
  E --> T[trim or summarize the history]
  S --> T
  T --> OK
```

## A scenario: safe trimming of the history

`trim` is the function from the module: it steps back until a message with a `tool_result` is inside a pair. `naive` simply takes the last messages. `orphans` looks for results without a call. `approx_tokens` is a rough estimate of "4 characters per token", the script's own rule; the real count is done by the API `count_tokens`. The script `trim.py` uses only the standard library (Python 3.13):

```python
"""Trim a conversation without orphaning a tool_result (the trim from the module)."""

def is_tool_result(message):
    content = message["content"]
    return isinstance(content, list) and any(b.get("type") == "tool_result" for b in content)

def trim(messages, keep_last):
    start = max(0, len(messages) - keep_last)
    while start > 0 and is_tool_result(messages[start]):
        start -= 1
    return messages[start:]

def naive(messages, keep_last):
    return messages[-keep_last:]

def orphans(messages):
    """Return tool_result ids that have no tool_use earlier in the list."""
    seen, bad = set(), []
    for m in messages:
        if not isinstance(m["content"], list):
            continue
        for b in m["content"]:
            if b.get("type") == "tool_use":
                seen.add(b["id"])
            if b.get("type") == "tool_result" and b["tool_use_id"] not in seen:
                bad.append(b["tool_use_id"])
    return bad

def approx_tokens(messages):
    """Rough estimate: 4 characters per token (the script's own rule of thumb)."""
    return sum(len(str(m["content"])) for m in messages) // 4

history = [
    {"role": "user", "content": "Find the bug"},
    {"role": "assistant", "content": [{"type": "tool_use", "id": "t1", "name": "read", "input": {}}]},
    {"role": "user", "content": [{"type": "tool_result", "tool_use_id": "t1", "content": "x" * 4000}]},
    {"role": "assistant", "content": "It is in line 3."},
    {"role": "user", "content": "Thanks, now fix it"},
]
for keep in (2, 3, 4):
    a, b = naive(history, keep), trim(history, keep)
    print(f"keep_last={keep}: naive len={len(a)} orphans={orphans(a)} | trim len={len(b)} orphans={orphans(b)}")
print("tokens before:", approx_tokens(history), "after trim(3):", approx_tokens(trim(history, 3)))
```

```text
keep_last=2: naive len=2 orphans=[] | trim len=2 orphans=[]
keep_last=3: naive len=3 orphans=['t1'] | trim len=4 orphans=[]
keep_last=4: naive len=4 orphans=[] | trim len=4 orphans=[]
tokens before: 1042 after trim(3): 1039
```

### Walkthrough

- With `keep_last=3` naive trimming starts with a `tool_result` message: `orphans=['t1']`, the API would return an error. `trim` steps back one message and takes the whole pair (`len=4`), there are no orphans. With 2 and 4 both variants coincide because the boundary does not cut a pair.
- The last line: trimming to three messages hardly reduced the estimate (1042 → 1039) because the big tool result stayed inside the pair. Trimming by the number of messages controls size badly; that is why big results are not put into the history.

## When to use what

| Method | Suits | Does not suit, better |
|---|---|---|
| trimming the last messages | short dialogues, simplicity matters | early information is needed: summarization, the [advanced level](advanced.en.md) |
| `count_tokens` before sending | checking the budget | an eyeball estimate for critical requests |
| keeping big documents in the window | one document per request | many requests with one document: a [cache](../05-prompt-caching/basics.en.md) |
| a 1M window | large inputs | if 200k is enough: quality degrades as context grows |

Comparison: RAG ([LLM, module 07](../../../llm/modules/07-rag/basics.en.md)) puts only found fragments into the window while long context puts all the material. RAG is cheaper on large corpora, long context is simpler when the whole document is needed.

## Try it yourself

1. Which `keep_last` gives four messages and zero orphans, other than 4?
2. What happens if `x * 4000` in the history is replaced with `x * 40`?
3. Does prompt caching free room in the window?

<details>
<summary>Answers</summary>

1. Any value above 4, for example 10: `start` is zero and the whole history is taken.
2. The token estimate falls to a few dozen and trimming stops being needed; size is determined by the content of messages and not by their number.
3. No: cached tokens occupy the window just the same, a cache lowers price and latency.

</details>

## Summary

- The window is everything the model processes in a request, including the output; the API keeps no state so the history grows.
- Tokens are counted by `count_tokens` before sending.
- Overflow of the input gives a 400 error, overflow with the output gives the `stop_reason` `model_context_window_exceeded`.
- Trimming must not break a pair `tool_use` and `tool_result`; big results are not put into the history.

**Next:** how to check that changes to prompts and trimming did not worsen quality — in the module [Evals](../14-evals/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [06 · Documents](../06-documents-and-citations/overview.en.md)

## Sources

- [Context windows](https://platform.claude.com/docs/en/build-with-claude/context-windows)
- [Token counting](https://platform.claude.com/docs/en/build-with-claude/token-counting)
