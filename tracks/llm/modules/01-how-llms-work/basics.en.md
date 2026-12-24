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
updated: 2026-12-24
---

# How LLMs work: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A large language model (LLM) is a program that predicts from a text which piece of text most likely comes next and repeats this step by step. That is enough to answer questions, write code and hold a dialogue. The module explains what parts such a process consists of (tokens, probabilities, sampling, the context window) and what practical consequences follow for a developer: cost, length limits, "forgetfulness". The running example of the track is the support chat of an online shop. This is the start of the track; the level of modules 01–08 of the [Python track](../../../python/overview.en.md) (functions, collections, strings) is assumed.

By the end of the module the reader can:

- explain what a token, a logit, a probability and sampling are;
- estimate the number of tokens and the cost of a request;
- explain why a model "forgets" the beginning of a long dialogue;
- understand what temperature does;
- tell the mechanism from "magic": where a model errs and why.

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

## An analogy: autocomplete with a memory of a limited number of words

An LLM is a very powerful autocomplete on a phone keyboard: from the text already typed it suggests a continuation. The difference is in scale: it has "read" a huge part of the internet and takes into account not the last two words but several thousand. But its memory is finite: the context window is the size of the sheet on which the conversation fits. When the sheet is full old entries are erased and the question "what was my order number again?" is left without an answer if the number remained in the erased part.

```mermaid
flowchart LR
    T[text] --> K[tokenizer]
    K --> W{fits the window?}
    W -->|no| X[drop the oldest turns]
    X --> M
    W -->|yes| M[model: logits for each token]
    M --> P[softmax: probabilities]
    P --> S[sampling with temperature]
    S --> O[next token]
    O -->|append and repeat| W
```

## A scenario: a support dialogue in a limited window

A toy token counter counts words and punctuation marks while long words cost more. The function `fit_to_window` keeps the system message and the newest turns that fit in a window of 60 tokens; old ones are dropped first. The prices in the example are illustrative. The script `chat.py` works without a network and without an API key (Python 3.13):

```python
import re

WINDOW = 60          # toy context window, in tokens
PRICE_PER_MTOK = {"input": 3.00, "output": 15.00}   # illustrative prices, USD per million tokens


def count_tokens(text: str) -> int:
    # a crude stand-in for a real tokenizer: words and punctuation marks are tokens,
    # long words cost one extra token per 6 characters
    pieces = re.findall(r"\w+|[^\w\s]", text)
    return sum(1 + len(p) // 6 for p in pieces)


def fit_to_window(messages, window):
    """Keep the system message and the newest turns that fit; drop the oldest ones first."""
    system, turns = messages[0], messages[1:]
    used = count_tokens(system["content"])
    kept = []
    for msg in reversed(turns):
        cost = count_tokens(msg["content"])
        if used + cost > window:
            break
        kept.append(msg)
        used += cost
    return [system] + list(reversed(kept)), used


def cost_usd(input_tokens: int, output_tokens: int) -> float:
    return (input_tokens * PRICE_PER_MTOK["input"] + output_tokens * PRICE_PER_MTOK["output"]) / 1_000_000


history = [
    {"role": "system", "content": "You are a support assistant for an online shop. Answer briefly."},
    {"role": "user", "content": "Where is my order 1042? It was due on Monday."},
    {"role": "assistant", "content": "Order 1042 left the warehouse on Tuesday and arrives on Friday."},
    {"role": "user", "content": "Can I change the delivery address to my office in Berlin?"},
    {"role": "assistant", "content": "Yes, until the parcel reaches the local depot. Send me the new address."},
    {"role": "user", "content": "Friedrichstrasse 12, 10117 Berlin. And what was my order number again?"},
]

for msg in history:
    print(f'{count_tokens(msg["content"]):3d} tokens  {msg["role"]:9} {msg["content"][:48]}')

kept, used = fit_to_window(history, WINDOW)
print(f"window {WINDOW}: kept {len(kept) - 1} of {len(history) - 1} turns, {used} tokens")
print("first kept turn:", kept[1]["content"][:40])
print("lost:", [m["content"][:22] for m in history[1:] if m not in kept])

answer_tokens = 30
total_in = used
print(f"cost of one call: ${cost_usd(total_in, answer_tokens):.6f}")
print(f"cost of a million such calls: ${cost_usd(total_in, answer_tokens) * 1_000_000:,.0f}")
```

```text
 18 tokens  system    You are a support assistant for an online shop. 
 13 tokens  user      Where is my order 1042? It was due on Monday.
 16 tokens  assistant Order 1042 left the warehouse on Tuesday and arr
 17 tokens  user      Can I change the delivery address to my office i
 19 tokens  assistant Yes, until the parcel reaches the local depot. S
 18 tokens  user      Friedrichstrasse 12, 10117 Berlin. And what was 
window 60: kept 2 of 5 turns, 55 tokens
first kept turn: Yes, until the parcel reaches the local 
lost: ['Where is my order 1042', 'Order 1042 left the wa', 'Can I change the deliv']
cost of one call: $0.000615
cost of a million such calls: $615
```

### Walkthrough

- The first six output lines are the sizes of messages in tokens: from 13 to 19. The system message (18 tokens) goes into every request so its cost is paid on every call. Real tokenizers cut differently (parts of words, spaces) but the principle is the same: the size of a text is measured in tokens and not in characters or words.
- The line `window 60: kept 2 of 5 turns, 55 tokens` shows the main consequence of a limited window: of five turns two remained and the three oldest are "lost". Among the lost ones is the turn with order number 1042 and the customer's last question is "what was the order number?". The model receives only the surviving turns and will either admit it does not know or invent. The window is not an abstraction: it directly determines what the model "remembers".
- The strategy "drop the oldest" is simple but blind to importance: the delivery address survived and the order number did not. So in practice history is compressed by summarizing, important facts are kept separately and long sources are loaded on demand ([module 12 "Context engineering"](../12-context-engineering/basics.en.md), [module 07 "RAG"](../07-rag/basics.en.md)).
- The last two lines show the cost: about `$0.000615` per call and `$615` for a million such calls. The price depends on input and output tokens separately and output ones are more expensive (in the example 15 against 3 dollars per million). Cents per request turn into a budget at scale and a long system message and history are paid again in every call ([module 03 "API"](../03-llm-apis/basics.en.md)).

## When to use what

| Concept | What it is | Practical consequence |
|---|---|---|
| a token | a unit of text for a model | cost and limits are counted in tokens |
| the context window | the maximum of tokens per request | old data must be dropped or compressed |
| logits → probabilities | scores → a distribution (softmax) | a model chooses from probabilities and does not "know" |
| temperature | how "sharp" the distribution is | 0 is more stable, higher is more varied |
| training | predicting the next token on texts | knowledge goes stale, inventions are possible |
| the system message | permanent instructions | paid for in every call |

Comparison: an ordinary program carries out given rules and gives the same answer to the same input; an LLM gives a probabilistic answer so it cannot be tested like a function — sets of cases and quality evaluation are needed ([module 10 "Evals"](../10-evals/basics.en.md)). A search index finds existing documents while an LLM produces text that may not have existed and so can err in a confident tone. For exact facts a model is combined with search (RAG) and for exact calculations with tools ([module 05](../05-tool-use/basics.en.md)).

## Try it yourself

1. Set `WINDOW = 100` and then `WINDOW = 130`. How many turns are kept and what is lost?
2. Increase `answer_tokens` from 30 to 300. How does the cost of one call change?
3. Replace `break` with `continue` in `fit_to_window`. Does the result change for the window 60?

<details>
<summary>Answers</summary>

1. With 100 tokens 4 of 5 turns are kept (88 tokens) and only the first is lost — but the order number remained in the assistant's answer. With 130 all 5 are kept (101 tokens) with no losses.
2. The cost grows about 7.6 times: `$0.004665` instead of `$0.000615` per call (`$4,665` instead of `$615` per million) because output tokens are 5 times more expensive than input ones.
3. No, the result is the same: the newest turn that does not fit stops the selection with `break`; with `continue` older ones are also tried but they do not fit either. On other data `continue` could keep a short old turn after a long newer one, breaking the coherence of the dialogue — so `break` is a conscious choice here.

</details>

## Summary

- An LLM predicts the next token from the text already present and repeats the step until the answer ends.
- Text is measured in tokens; cost, speed and limits depend on their number.
- The context window is finite: what did not fit the model does not see and important things have to be preserved deliberately.
- The answer is chosen from probabilities so it is variable; temperature regulates the spread.
- A model can err confidently: facts and calculations are verified by external means.

**Next:** the behavior of a model can be steered by the text of the request: how to word instructions, show examples and set the answer format is in the module [Prompt engineering](../02-prompt-engineering/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Next module: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md)
- Context in practice: 12 · Context engineering

## Sources

- [Tokenizer summary — Hugging Face](https://huggingface.co/docs/transformers/tokenizer_summary)
- [Neural Machine Translation of Rare Words with Subword Units (Sennrich et al., 2016)](https://arxiv.org/abs/1508.07909)
- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
