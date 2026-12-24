---
title: "Context engineering: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 12-context-engineering
part: 2
tags: [llm,context-engineering,context-window,prompt-caching,summarization,token-budget]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-24
---

# Context engineering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/basics.en.md#the-context-window). The code was run on Python 3.15; the token counts in the examples are set by hand.

## What this module is about

The context window is finite and instructions, tool definitions, found documents, dialog history and room for the answer all want in. If everything is put in a row the window overflows or hundreds of tokens go to outdated turns. Context engineering is the decision of what exactly, in what order and in what volume gets into the window at each step. The module shows the composition of the window, a budget with priorities, truncation instead of dropping and a policy for history. The running example is a shop help desk with documents and a history of questions. It builds on [module 01](../01-how-llms-work/basics.en.md) (tokens and the window), [module 07](../07-rag/basics.en.md) (documents come from search) and [module 08](../08-agents/basics.en.md) (history grows with every step of an agent).

By the end of the module the reader can:

- list the parts of the window and say which are stable and which grow;
- distribute a token budget taking into account a reserve for the answer;
- truncate a document and history by a budget;
- choose a policy for history: a window, a summary or an external storage;
- explain why an empty answer budget is an error.

## What goes into the window

| Part | Feature |
|---|---|
| System instructions | stable, high priority |
| Tool definitions | stable, take tokens every request |
| Documents and search results | large, changing |
| History | grows with every turn |
| Examples | useful but costly |
| Reserve for the answer | mandatory |

## Budget and priorities

```python
def allocate(window, reserve_answer, parts):
    # parts: list of (name, tokens, priority); lower priority number is kept first
    budget = window - reserve_answer
    kept, dropped = [], []
    for name, tokens, _ in sorted(parts, key=lambda p: p[2]):
        if tokens <= budget:
            kept.append(name)
            budget -= tokens
        else:
            dropped.append(name)
    return kept, dropped, budget

parts = [("system", 200, 0), ("question", 50, 0), ("docs", 900, 1), ("history", 600, 2), ("examples", 300, 3)]
print(allocate(2000, 500, parts))
print(allocate(1000, 500, parts))
```

```text
(['system', 'question', 'docs', 'examples'], ['history'], 50)
(['system', 'question'], ['docs', 'history', 'examples'], 250)
```

The parts are sorted by priority: system and question are always kept; then documents, history, examples. In the first run the history (600) did not fit, but the lower-priority examples (300) fit into the remainder. Decide whether that is acceptable: sometimes it is better to truncate than to skip entirely.

## History

History is the main source of growth. Options: keep the last N turns, compress old ones into a summary ([module 08](../08-agents/basics.en.md#memory)), move facts into external storage and pull them by search ([module 07](../07-rag/overview.en.md)).

## Common beginner mistakes

- ❌ Not leaving a reserve for the answer → ✅ subtract it from the window.
- ❌ Counting words, not tokens → ✅ use the provider's token counter.
- ❌ Accumulating history without limit → ✅ a trimming policy.

## An analogy: a suitcase with a weight limit

You cannot throw everything into a suitcase with a weight limit. First go the things you cannot do without (documents and medicines — instructions and the question), then the necessary (clothes — found documents) and only then what is left to fit (souvenirs — old history). Part of the limit is left for the way back: that is the reserve for the answer. If an item does not fit whole sometimes it is better to take half than to leave with nothing.

```mermaid
flowchart TD
    W[window] --> R[reserve for the answer]
    W --> B[budget]
    B --> S[system + question: always]
    B --> D[documents: half of the rest, truncate]
    B --> H[history: newest turns that fit]
```

## A scenario: assembling a window for different sizes

`assemble` builds a window for the given size and reserve. The system and the question are always included. Half of the rest goes to documents; a document that does not fit is truncated and not skipped. The rest goes to history: the newest turns that fit are taken and old ones go first (`trim_history`). Token counting in the example is conditional — four characters per token; a real counter must be taken from the model vendor. The script `context.py` uses only the standard library (Python 3.13):

```python
def count(text):
    # toy token counter: about 4 characters per token (a real one comes from the provider)
    return max(1, len(text) // 4)

SYSTEM = "You are a help desk assistant. Answer only from the sources. Be brief."
DOCS = ["Refunds are issued within 14 days of purchase. " * 6,
        "Shipping takes 3 to 5 business days inside the EU. " * 6,
        "Gift cards cannot be refunded after activation. " * 6]
HISTORY = [("user", f"question number {i} about my order " * 3) for i in range(1, 9)]
QUESTION = "Can I refund a gift card?"

def trim_history(history, budget):
    """Keep the newest turns that fit; older ones go first."""
    kept, used = [], 0
    for role, text in reversed(history):
        t = count(text)
        if used + t > budget:
            break
        kept.append((role, text)); used += t
    return list(reversed(kept)), used

def truncate(text, budget):
    return text[: budget * 4]

def assemble(window, reserve):
    budget = window - reserve
    layout = {}
    for name, text in (("system", SYSTEM), ("question", QUESTION)):    # always kept
        budget -= count(text); layout[name] = count(text)
    docs_budget = budget // 2                                           # half for documents
    docs, used = [], 0
    for d in DOCS:
        t = count(d)
        if used + t > docs_budget:                                      # truncate instead of skipping
            d = truncate(d, docs_budget - used); t = count(d) if d else 0
        if t:
            docs.append(d); used += t
        if used >= docs_budget:
            break
    layout["docs"] = used
    budget -= used
    hist, hused = trim_history(HISTORY, budget)
    layout["history"] = hused
    layout["left for the answer"] = budget - hused + reserve
    return layout, len(docs), len(hist)

for window in (2000, 330, 200):
    layout, n_docs, n_turns = assemble(window, reserve=100)
    print(f"window {window:4}: docs {n_docs}/3, history {n_turns}/8 turns ->", layout)
```

```text
window 2000: docs 3/3, history 8/8 turns -> {'system': 17, 'question': 6, 'docs': 218, 'history': 192, 'left for the answer': 1567}
window  330: docs 2/3, history 4/8 turns -> {'system': 17, 'question': 6, 'docs': 103, 'history': 96, 'left for the answer': 108}
window  200: docs 1/3, history 1/8 turns -> {'system': 17, 'question': 6, 'docs': 38, 'history': 24, 'left for the answer': 115}
```

### Walkthrough

- Window 2000: everything fit — three documents, eight turns and 1567 tokens are left for the answer. There is nothing to optimize but a reserve is not a reason to put in extras: each input token is paid for and an extra document can distract a model.
- Window 330: two documents fit (the second one truncated: 70 + 33 tokens) and the four last turns out of eight. The first four turns will leave the context — these are old questions that influence the current one least. If they contained facts (an order number) these must not be lost: such facts are moved into a summary or a separate storage ([module 08](../08-agents/basics.en.md)).
- Window 200: the system, the question, a document truncated to 38 tokens and one turn remain. A truncated document may lose the needed phrase so in real systems documents are cut by meaning and ranked so that the most important chunk comes first (see [module 06](../06-embeddings/basics.en.md)).
- The reserve for the answer is always subtracted: without it the input would take the whole window and the model could not answer or the answer would be cut by the limit ([module 03](../03-llm-apis/basics.en.md), `stop_reason`). In the output the field `left for the answer` shows how much room the answer gets.

## When to use what

| History policy | Pros | Cons |
|---|---|---|
| the last N turns | simple, predictable | early facts are lost |
| a summary of old turns | keeps the gist | a summary loses details and costs a model call |
| external storage and search | grows without limit | search is needed, latency |
| do not keep history | cheap, no leaks between requests | no dialog |
| truncate nothing | maximum information | expensive, risk of overflow |

Comparison: the window is RAM and history in storage is the disk. As in a program an eviction policy is needed and stable parts (instructions, tool descriptions) are worth keeping unchanged: they can be cached by the vendor ([prompt caching](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)) and then the repeated input costs less.

## Try it yourself

1. Call `assemble(200, 150)`. What remains of the documents and history?
2. Call `trim_history(HISTORY, 0)`. What is returned?
3. Call `assemble(2000, 0)`. What happens to the field `left for the answer` and why is it a bad idea?

<details>
<summary>Answers</summary>

1. Documents 13 tokens (truncation), no history (`history: 0`) and 164 are left for the answer. The input is squeezed to a few words — the answer quality will most likely suffer: the window is too small for the task.
2. `([], 0)`: the budget is zero, no turn fit.
3. The field stays large (1567) because everything fit in this window but with a full window a reserve of 0 would mean there is no room left for the answer. The reserve is set regardless of how much managed to fit.

</details>

## Summary

- The window is divided between instructions, tools, documents, history and the answer.
- First room is reserved for the answer, then parts are put in by priority.
- A document is better truncated than skipped entirely but truncation can lose the needed.
- History is managed by a policy: the last turns, a summary or external storage.
- Stable parts are kept unchanged so that they can be cached.

**Next:** so far a model was a black box with tokens at input and output. How inside it manages to take the whole context into account at once is in the module [Transformer internals](../13-transformer-internals/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [11 · Local models](../11-local-models/overview.en.md)

## Sources

- [Prompt caching — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-caching)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)
