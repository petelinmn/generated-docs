---
title: "How LLMs work: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 01-how-llms-work
part: 1
tags: [llm,token,tokenization,bpe,next-token-prediction,temperature,sampling,context-window,hallucination]
versions: "Python 3.12+ (checked on 3.15); no model or provider specifics"
status: draft
updated: 2026-12-03
---

# How LLMs work: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. Concrete numbers (window sizes, vocabularies, prices) depend on the model and version: consult the provider's documentation, they are not given here.

## Reference

### The generation pipeline

| Step | What happens |
|---|---|
| 1. Tokenization | the text becomes a sequence of integers (token identifiers) |
| 2. Embeddings | each identifier is replaced by a vector |
| 3. Transformer layers | the vectors are updated with context by the attention mechanism |
| 4. Logits | the last layer gives a score for every vocabulary token |
| 5. Softmax with temperature | the scores become probabilities |
| 6. Sampling | a token is chosen (greedy, top-k, top-p) |
| 7. Append and repeat | the token is appended, the loop runs until the end token or the limit |

### Generation parameters

| Parameter | What it does | Typical caution |
|---|---|---|
| `temperature` | scales the logits | the range and the default depend on the provider |
| `top_p` | nucleus sampling | do not change together with temperature without reason |
| `top_k` | the number of best candidates | not every API has it |
| `max_tokens` (and analogs) | the limit of the answer length | cuts the answer off, does not "ask" it to be shorter |
| stop sequences | interrupt generation on a given string | handy for formats |
| a seed (`seed`) | makes sampling repeatable where supported | does not guarantee full identity |

### Main model types by purpose

| Type | What it can do |
|---|---|
| Base | continues text |
| Instruction-tuned (chat) | follows requests and message roles |
| Reasoning | spends tokens on intermediate reasoning before the answer |
| Embedding | returns a vector, not text (module 06) |

## Internals

- **The tokenizer is separate from the model:** it is fixed after training, so the same string gives a different number of tokens in different model families (tokenizers of different families are incompatible).
- **BPE works over bytes or characters:** the algorithm of Sennrich et al. (2016) adapted a data compression idea to subword units; byte-level variants eliminate "unknown" characters (verified on the toy version: words outside the corpus fell apart into characters).
- **Softmax with temperature** is `exp(z/T) / Σ exp(z/T)`; as `T → 0` the distribution tends to greedy, as `T → ∞` to uniform (verified: at `T=2` "banana" got 0.04, at `T=0.5` almost 0).
- **Autoregression:** a token depends only on the previous ones; so a model cannot be "asked to think backwards", and the answer tokens are generated sequentially (a key cause of latency, see module 15).
- **The KV cache:** during generation the attention keys and values for already processed tokens are kept and not recomputed; the memory and latency of long contexts depend on it (module 13).
- **Scaling laws:** quality grows with model size, data volume and compute; the work of Hoffmann et al. (2022, "Chinchilla") showed that for a given compute budget the model and the data must be scaled together.

## Gotchas

### 1. Tokens are not words

The same sentence in different languages and with different numbers takes a different number of tokens; limits and price are counted in tokens. Verified on the toy version: `wild` fell apart into four tokens, `lower` into two.

### 2. Temperature `0` does not guarantee repeatability

Parallel computation and batch processing can change the result. Tests on properties are needed, not on a string.

### 3. "The model knows" ≠ "the model checked"

A confident tone is not a sign of truth: the calibration of models' confidence is imperfect. Facts need a source.

### 4. The answer and the prompt share one window

If the input context almost fills the window, few tokens remain for the answer and it will be cut off (verified on the toy budget model: the reserve is subtracted from the budget).

### 5. Order in the context matters

A model uses the beginning, middle and end of the context differently; the position of important information affects quality.

### 6. Excess sampling parameters

Lowering `top_p` and temperature at the same time narrows the choice a lot and may lead to repetitions.

## Trade-offs and alternatives

- **A big model against a small one:** more quality and price, higher latency; small models are enough for simple tasks ([model choice](../../../claude/modules/01-models/overview.en.md)).
- **Long context against RAG:** context is simpler but more expensive and less reliable for lookup; RAG is more precise and cheaper for large corpora (module 07).
- **Greedy choice against sampling:** repeatability against variety.
- **A cloud model against a local one:** quality and simplicity against privacy and control (module 11).

## Interview questions

<details><summary>1. How does an LLM generate text?</summary>

In a loop: from the context it computes the probabilities of the next token, chooses one, appends it and repeats until the end.

→ [Basics](basics.en.md#what-an-llm-is)

</details>

<details><summary>2. What is a token and why is it important?</summary>

A unit of text (a part of a word); limits, price and length are counted in tokens.

→ [Basics](basics.en.md#tokens)

</details>

<details><summary>3. What does temperature do?</summary>

It scales the logits before softmax: low makes the distribution sharper, high makes it flatter.

→ [Basics](basics.en.md#sampling-and-temperature)

</details>

<details><summary>4. How does top-p differ from top-k?</summary>

top-k keeps a fixed number of candidates, top-p keeps the smallest set with a given sum of probabilities.

→ [Advanced theory](advanced.en.md#sampling-strategies)

</details>

<details><summary>5. What stages does training consist of?</summary>

Pretraining on text, tuning on instructions, training on preferences.

→ [Advanced theory](advanced.en.md#how-a-model-is-trained)

</details>

<details><summary>6. Why does a model hallucinate?</summary>

It continues text plausibly and does not check facts; without a source it can be confidently wrong.

→ [Advanced theory](advanced.en.md#hallucinations)

</details>

<details><summary>7. Gotcha: does `temperature=0` guarantee identical answers?</summary>

No: because of floating-point computation and batch processing the result may differ.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>8. What is the context window and what does it include?</summary>

The maximum number of tokens seen at once: instructions, history, documents and the answer itself.

→ [Basics](basics.en.md#the-context-window)

</details>

<details><summary>9. Why does a long dialogue get more expensive faster than the number of messages?</summary>

Every request sends the whole history again, and input tokens accumulate.

→ [Advanced theory](advanced.en.md#token-economics)

</details>

<details><summary>10. What is the KV cache?</summary>

Stored attention keys and values for processed tokens so they are not recomputed when generating each new token.

→ [Expert theory](expert.en.md#internals)

</details>

<details><summary>11. How do you lower the risk of hallucinations?</summary>

Provide a source (RAG), a checking tool, allow "I do not know", require quotations and check the result.

→ [Advanced theory](advanced.en.md#hallucinations)

</details>

<details><summary>12. Why is a test "the answer equals a string" brittle?</summary>

The output is nondeterministic and depends on wording; test the properties of the answer.

→ [Advanced theory](advanced.en.md#nondeterminism)

</details>

## Cheat sheet

| Concept | In one phrase |
|---|---|
| Token | the unit of text and price |
| Temperature | the sharpness of the distribution |
| top-k / top-p | cutting the tail |
| Context window | a token budget for everything |
| Hallucination | plausible but wrong |
| KV cache | do not recompute past tokens |

## Related materials

- Before: [basic](basics.en.md) and [advanced theory](advanced.en.md)
- Next module: [02 · Prompt engineering](../02-prompt-engineering/overview.en.md)
- Internals: 13 · The transformer from the inside

## Sources

- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
- [Training Compute-Optimal Large Language Models (Hoffmann et al., 2022)](https://arxiv.org/abs/2203.15556)
- [Neural Machine Translation of Rare Words with Subword Units (Sennrich et al., 2016)](https://arxiv.org/abs/1508.07909)
- [Tokenizer summary — Hugging Face](https://huggingface.co/docs/transformers/tokenizer_summary)
