---
title: "How LLMs work: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 01-how-llms-work
part: 1
tags: [llm,token,tokenization,bpe,next-token-prediction,temperature,sampling,context-window,hallucination]
versions: "Python 3.12+ (checked on 3.15); no model or provider specifics"
status: draft
updated: 2026-12-03
---

# How LLMs work: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run on Python 3.15 without a network and without an API key. These are **toy** models: they show the mechanism, not the quality of real ones. Outputs are copied from the runs.

## What an LLM is

A model receives a sequence of tokens and for each position outputs the probabilities of the next token. There is nothing more "magical" in it: "understanding", translation, programming are consequences of the fact that predicting the next token over a huge corpus made the model learn the structure of language and of the world.

| Concept | What it is |
|---|---|
| Token | a piece of text: a word, a part of a word, a sign, a space |
| Vocabulary | a fixed set of tokens known to the model |
| Logits | the raw scores of the model for each vocabulary token |
| Probabilities | logits turned into probabilities by the softmax function |
| Sampling | choosing one token from the distribution |
| Context window | the maximum number of tokens the model sees at once |

## Tokens

Text is cut not into words but into **tokens**. Frequent words are one token, rare ones fall into parts, unknown ones into separate characters or bytes. Most vocabularies are built with the **byte-pair encoding** (BPE) algorithm: start from characters and repeatedly merge the most frequent adjacent pair. A toy version:
```python
from collections import Counter

# A toy byte-pair-encoding trainer: start from characters, repeatedly merge the most frequent adjacent pair
corpus = ["low", "low", "low", "lower", "lowest", "newer", "newer", "wider"]

def train(words, merges):
    seqs = [list(w) for w in words]
    learned = []
    for _ in range(merges):
        pairs = Counter()
        for s in seqs:
            pairs.update(zip(s, s[1:]))
        if not pairs: break
        (a, b), n = pairs.most_common(1)[0]            # ties resolve by first occurrence
        learned.append((a, b))
        for s in seqs:                                 # apply the merge everywhere
            i = 0
            while i < len(s) - 1:
                if (s[i], s[i + 1]) == (a, b):
                    s[i:i + 2] = [a + b]
                else:
                    i += 1
    return learned

def encode(word, merges):
    s = list(word)
    for a, b in merges:                                # replay merges in the order they were learned
        i = 0
        while i < len(s) - 1:
            if (s[i], s[i + 1]) == (a, b):
                s[i:i + 2] = [a + b]
            else:
                i += 1
    return s

merges = train(corpus, 6)
print("merges:", [a + b for a, b in merges])
for w in ["lower", "lowest", "newest", "wild"]:
    print(f"{w:7} -> {encode(w, merges)}")
```

```text
merges: ['lo', 'low', 'er', 'ne', 'new', 'newer']
lower   -> ['low', 'er']
lowest  -> ['low', 'e', 's', 't']
newest  -> ['new', 'e', 's', 't']
wild    -> ['w', 'i', 'l', 'd']
```

The words `lower` and `newer`, which were frequent in the corpus, became almost whole tokens, while `wild`, which was absent, fell apart into characters. That is why the length of a text in tokens does not equal its length in words: rare words, numbers, names and texts in languages poorly represented in training are "more expensive".

## Predicting the next token

The model computes the probability of every vocabulary token. Even a tiny frequency table does the same in essence; what matters is the length of the context on which the forecast is built:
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

With a context of one token `is` the model does not know which country is meant and takes the first of the equal options. With the context `spain is` it finds the right continuation. A real LLM uses tens of thousands of tokens of context and a neural network instead of a frequency table, but the principle is the same: the forecast depends on what is in the context.

## Sampling and temperature

Probabilities are obtained from logits with the **softmax** function. **Temperature** divides the logits before softmax: low makes the distribution sharper, high makes it flatter. Then a token is chosen: greedily (the most probable) or randomly by probability:
```python
import math, random

tokens = ["Paris", "Lyon", "France", "the", "banana"]
logits = [4.0, 2.5, 2.0, 1.0, -1.0]                   # raw scores from the model for the next token

def softmax(logits, temperature=1.0):
    scaled = [x / temperature for x in logits]
    m = max(scaled)                                    # subtract the maximum for numerical stability
    exps = [math.exp(x - m) for x in scaled]
    total = sum(exps)
    return [e / total for e in exps]

for t in (0.5, 1.0, 2.0):
    probs = softmax(logits, t)
    print(f"T={t}: " + ", ".join(f"{tok} {p:.2f}" for tok, p in zip(tokens, probs)))

def top_k(probs, k):
    keep = sorted(range(len(probs)), key=lambda i: -probs[i])[:k]
    mass = sum(probs[i] for i in keep)
    return {i: probs[i] / mass for i in keep}          # renormalise the survivors

def top_p(probs, p):
    keep, total = {}, 0.0
    for i in sorted(range(len(probs)), key=lambda i: -probs[i]):
        keep[i] = probs[i]; total += probs[i]
        if total >= p: break                           # the smallest set whose mass reaches p
    mass = sum(keep.values())
    return {i: v / mass for i, v in keep.items()}

probs = softmax(logits, 1.0)
print("greedy:", tokens[max(range(len(probs)), key=probs.__getitem__)])
print("top-k=2:", {tokens[i]: round(v, 2) for i, v in top_k(probs, 2).items()})
print("top-p=0.9:", {tokens[i]: round(v, 2) for i, v in top_p(probs, 0.9).items()})

rng = random.Random(0)                                 # a fixed seed makes sampling repeatable
draws = rng.choices(tokens, weights=probs, k=1000)
print("1000 samples at T=1:", {t: draws.count(t) for t in tokens})
```

```text
T=0.5: Paris 0.93, Lyon 0.05, France 0.02, the 0.00, banana 0.00
T=1.0: Paris 0.71, Lyon 0.16, France 0.10, the 0.04, banana 0.00
T=2.0: Paris 0.47, Lyon 0.22, France 0.17, the 0.10, banana 0.04
greedy: Paris
top-k=2: {'Paris': 0.82, 'Lyon': 0.18}
top-p=0.9: {'Paris': 0.74, 'Lyon': 0.16, 'France': 0.1}
1000 samples at T=1: {'Paris': 716, 'Lyon': 148, 'France': 97, 'the': 36, 'banana': 3}
```

- At `T=0.5` almost all probability is on `Paris` (0.93), at `T=2.0` it is smeared: "banana" already has 0.04.
- Greedy choice always gives `Paris`; random choice at `T=1` gives `Paris` in about 70% of cases, the rest are other tokens. The exact numbers depend on the random seed.
- Temperature `0` in an API usually means nearly greedy choice: you cannot divide by zero, so providers handle this case separately.

Temperature is raised for ideas and prose and lowered for data extraction and code.

## The context window

The model sees only the last N tokens: they include the system instructions, the whole conversation history, pasted documents **and** the model's own answer. What did not fit disappears. The simplest strategy is to drop the oldest messages:
```python
def estimate_tokens(text):
    return max(1, round(len(text.split()) * 1.3))      # a rough rule of thumb, NOT a real tokenizer

def fit_to_window(system, history, window, reserve_for_answer):
    budget = window - reserve_for_answer - estimate_tokens(system)   # the system prompt is always kept
    kept, used = [], 0
    for role, text in reversed(history):                # walk from the newest message backwards
        cost = estimate_tokens(text)
        if used + cost > budget: break
        kept.append((role, text)); used += cost
    kept.reverse()
    return kept, budget - used

history = [("user", "My name is Alice and I live in Lyon " * 3),
           ("assistant", "Nice to meet you Alice " * 3),
           ("user", "What is a good book about distributed systems"),
           ("assistant", "Designing Data Intensive Applications is a popular choice"),
           ("user", "What is my name")]
kept, left = fit_to_window("You are a helpful assistant.", history, window=60, reserve_for_answer=20)
print(f"kept {len(kept)} of {len(history)} messages, {left} tokens of budget left")
for role, text in kept:
    print(f"  {role}: {text[:40]}")
print("the first message (with the name) was dropped:", history[0] not in kept)
```

```text
kept 3 of 5 messages, 9 tokens of budget left
  user: What is a good book about distributed sy
  assistant: Designing Data Intensive Applications is
  user: What is my name
the first message (with the name) was dropped: True
```

The first message, where the user gave their name, dropped out, and the model will not be able to answer "what is my name?". The counting here is rough (words × 1.3): real tokenizers count more precisely, and the number of tokens in a request is usually returned by the API itself. Better techniques are in module 12.

## Common beginner mistakes

- ❌ Counting length in words and characters → ✅ count tokens.
- ❌ Expecting exact facts from a model without a source → ✅ provide a document or a tool.
- ❌ A high temperature for data extraction → ✅ a low one.
- ❌ Forgetting that the answer also takes the window → ✅ leave a reserve for the answer.
- ❌ Thinking the model "remembers" past conversations → ✅ it sees only the current context.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Next module: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md)
- Context in practice: 12 · Context engineering

## Sources

- [Tokenizer summary — Hugging Face](https://huggingface.co/docs/transformers/tokenizer_summary)
- [Neural Machine Translation of Rare Words with Subword Units (Sennrich et al., 2016)](https://arxiv.org/abs/1508.07909)
- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
