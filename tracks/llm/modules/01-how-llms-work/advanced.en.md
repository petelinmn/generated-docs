---
title: "How LLMs work: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 01-how-llms-work
part: 1
tags: [llm,token,tokenization,bpe,next-token-prediction,temperature,sampling,context-window,hallucination]
versions: "Python 3.12+ (checked on 3.15); no model or provider specifics"
status: draft
updated: 2026-12-03
---

# How LLMs work: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## How a model is trained

| Stage | What it does | Result |
|---|---|---|
| Pretraining | predicts the next token over a huge text corpus | a "base" model: continues text well but follows requests poorly |
| Supervised fine-tuning (SFT) | learns from pairs "request — good answer" | the model answers questions instead of continuing them |
| Preference training (RLHF and related methods) | adapts to ratings by people or another model | answers are more useful, polite and safe |

The RLHF approach (reinforcement learning from human feedback) is described, for example, in the InstructGPT paper. What matters in practice is the consequence: a model's behavior is the result of several stages, and "temperature" or the prompt control only the last step, sampling. The details of fine-tuning are in module 14.

## Sampling strategies

| Strategy | How it works | Effect |
|---|---|---|
| Greedy | always the most probable token | repeatable but may loop |
| Temperature | divides logits before softmax | controls variety |
| top-k | keep the `k` most probable, renormalize | cuts off the "tail" of improbable tokens |
| top-p (nucleus) | keep the smallest set whose probabilities sum to `p` | the number of candidates adapts |

In the example above `top-k=2` kept `Paris` and `Lyon` (0.82 and 0.18), while `top-p=0.9` kept three tokens because the first two gave only 0.87. The parameters can be combined, but with many APIs it is useful to change one of them rather than all at once.

## Token economics

- **Price and limits** are counted in input and output tokens separately; output ones are usually more expensive.
- **The history grows:** in each request you send the whole conversation again, so the cost of a long dialogue grows faster than the number of messages (see [module 03](../03-llm-apis/overview.en.md)).
- **Language and format affect the number of tokens:** text in less represented languages, numbers, JSON with long keys and code usually give more tokens for the same information.
- **Prompt caching** lowers the price of a repeating beginning of a request ([caching in Claude](../../../claude/modules/05-prompt-caching/overview.en.md)).

## Nondeterminism

Even at temperature `0` identical requests may give different answers: floating-point computations on parallel hardware do not always go in the same order, and requests of different users are combined into batches. So tests for "exact text match" are brittle: check the properties of an answer (format, key facts), not the whole string (module 10).

## Context: length and attention

The context window is an upper bound, not a guarantee of equal attention to all parts. In the "Lost in the Middle" study answers to questions got worse when the needed information lay in the middle of a long context rather than at the beginning or the end. The practical conclusion: put the most important thing at the beginning or the end and do not fill the window without need ([long context in Claude](../../../claude/modules/13-long-context/overview.en.md)).

## Hallucinations

A **hallucination** is a plausible but wrong answer. The cause is in the training objective: the model continues text the way it is probable and does not check facts. Rare facts, exact quotations, links and numbers are especially risky. The risk is lowered like this:

- give the model a source (a document in the context) and ask it to rely only on it (RAG);
- give a tool for checking (search, calculation, a database) (tools);
- allow the answer "I do not know" and require quotations;
- check the result programmatically.

## How to choose

| Task | Temperature | Other |
|---|---|---|
| Data extraction, classification | low or `0` | a strict format |
| Code | low | checking with tests |
| Work emails, summaries | low or medium | — |
| Ideas, creative writing | higher | allow variability |
| An answer from documents | low | provide a source, require quotations |

## Best practices

- Count the API's tokens, not words.
- Leave a window reserve for the answer.
- Do not rely on the exact text of an answer in tests.
- Back factual answers with sources and checks.
- Change one sampling parameter at a time.

## Common mistakes

- ❌ Temperature `0` as a guarantee of identical text → ✅ check properties.
- ❌ A whole document "just in case" in the context → ✅ only what is needed.
- ❌ Trusting a quotation or a link without checking → ✅ check the source.
- ❌ Changing `temperature` and `top_p` at once → ✅ one at a time.

## Related materials

- Before: [basic theory](basics.en.md)
- Next: [expert theory](expert.en.md)
- Practice: 12 · Context engineering, 07 · RAG

## Sources

- [Training language models to follow instructions with human feedback (Ouyang et al., 2022)](https://arxiv.org/abs/2203.02155)
- [The Curious Case of Neural Text Degeneration — top-p sampling (Holtzman et al., 2019)](https://arxiv.org/abs/1904.09751)
- [Lost in the Middle (Liu et al., 2023)](https://arxiv.org/abs/2307.03172)
- [Tokenizer summary — Hugging Face](https://huggingface.co/docs/transformers/tokenizer_summary)
