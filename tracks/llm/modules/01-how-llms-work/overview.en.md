---
title: "How LLMs work"
lang: en
track: llm
kind: module
doc: overview
slug: 01-how-llms-work
part: 1
levels: [1, 2, 3, 4]
tags: [llm,token,tokenization,bpe,next-token-prediction,temperature,sampling,context-window,hallucination]
versions: "Python 3.12+ (checked on 3.15); no model or provider specifics"
status: draft
updated: 2026-12-07
---

# How LLMs work

🌐 [Русский](overview.ru.md) · **English**

> A language model predicts the next token; from this single mechanism come tokens, temperature, the context window and hallucinations.

## In short

A **large language model** (LLM) is a neural network trained to predict the next **token** from the previous ones. Text is cut into tokens (pieces of words); the model outputs a probability distribution over all possible next tokens, one token is chosen from it, appended to the text, and the cycle repeats. The choice is controlled by **temperature** and other sampling parameters. Everything the model "sees" is a **context window** of fixed size. The model is optimized for a plausible continuation, not for truth, so **hallucinations** are possible. These ideas explain the behavior of any API, and the details of the transformer are in module 13.

## Key ideas

- **A model predicts a token, not a word and not meaning:** the output is a probability distribution.
- **A token is the unit of text and of money:** length, cost and limits are counted in tokens.
- **Generation is a loop:** predict, choose, append, repeat.
- **Temperature changes how sharp the distribution is:** low is predictable, high is varied.
- **The context window is a hard budget:** what did not fit is unavailable to the model.
- **Training has several stages:** pretraining on text, then tuning on instructions and preferences.
- **Plausible does not mean true:** without a source to rely on, the model can be confidently wrong.

## Minimal example

A tiny model that counts the frequencies of next words does the same as an LLM, but without a neural network. The length of the context decides whether it guesses the answer:

```python
from collections import Counter, defaultdict

text = ("the capital of france is paris . "
        "the capital of spain is madrid . "
        "the capital of italy is rome .").split()

def train(tokens, n):
    table = defaultdict(Counter)                       # context of n-1 tokens -> counts of the next token
    for i in range(len(tokens) - n + 1):
        table[tuple(tokens[i:i + n - 1])][tokens[i + n - 1]] += 1
    return table

def next_token(table, context):
    counts = table.get(tuple(context))
    return counts.most_common(1)[0][0] if counts else None     # greedy: the most frequent continuation

prompt = "the capital of spain is".split()
for n in (2, 3, 5):
    table = train(text, n)
    print(f"context of {n - 1} token(s): ...{prompt[-(n - 1):]} -> {next_token(table, prompt[-(n - 1):])}")
```

```text
context of 1 token(s): ...['is'] -> paris
context of 2 token(s): ...['spain', 'is'] -> madrid
context of 4 token(s): ...['capital', 'of', 'spain', 'is'] -> madrid
```

With one token of context the model chose `paris` (the first of equal options), with a longer context — `madrid`. All examples were run on Python 3.15. Details are in the [basic theory](basics.en.md).

## When the understanding is needed and when not

| Situation | What is useful to know |
|---|---|
| The answer is cut off or the model "forgot" the beginning | the context window and the output limit |
| The result differs between runs | temperature and sampling |
| The API bill is unexpectedly large | tokens and the size of the history |
| The model confidently invents a fact | the nature of prediction, relying on sources |
| You just need to call an API | the basic level is enough |

- ❌ Do not treat a model as a database: it does not look up facts, it continues text.
- ❌ Do not estimate length in characters or words: limits and price are in tokens.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | tokens, prediction, sampling and temperature, the context window |
| [2. Advanced theory](advanced.en.md) | training stages, top-k and top-p, token economics, nondeterminism, hallucinations |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 01-how-llms-work level 5` |
| 6. Tests | not created yet — `/learn llm 01-how-llms-work level 6` |

## Related materials

- Next: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md), [03 · Working with the API](../03-llm-apis/overview.en.md)
- Internals: 13 · The transformer from the inside
- In the Claude track: [The Claude family and model selection](../../../claude/modules/01-models/overview.en.md), [Long context](../../../claude/modules/13-long-context/overview.en.md)
- In Python: [Types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Hugging Face Transformers](../../libraries/hf-transformers/overview.en.md)
