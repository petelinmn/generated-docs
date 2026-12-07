---
title: "Hugging Face Transformers"
lang: en
track: llm
kind: library
doc: overview
slug: hf-transformers
part: 2
levels: [1, 2, 3, 4]
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Hugging Face Transformers

🌐 [Русский](overview.ru.md) · **English**

> A library for loading and running open models: tokenizers, models and text generation in Python code.

## In short

Transformers gives direct access to a model: what the tokens are, the probabilities of the next one, how generation works. Two levels: `pipeline` for a ready task and the "tokenizer plus model" pair for control. The examples ran on a CPU with the very small `SmolLM2-135M-Instruct`: it shows the mechanics faithfully, while its answers are weak.

## Key ideas

- The tokenizer and the model come from the same repository.
- A chat model expects its own message template.
- `generate` returns the prompt together with the new tokens.
- `do_sample=False` is greedy selection.
- Memory is set by the parameter count and number type.

## Minimal example

```python
from transformers import pipeline

generate = pipeline("text-generation", model="HuggingFaceTB/SmolLM2-135M-Instruct")
print(generate("The capital of France is", max_new_tokens=5)[0]["generated_text"])
```

## When to use and when not

| Situation | Choice |
|---|---|
| Study, research or fine-tune a model | Transformers |
| Just a local chat | Ollama |
| High-load inference | vLLM and similar servers |
| No suitable hardware | a provider API |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the pipeline, the tokenizer, a first generation |
| [2. Advanced theory](advanced.en.md) | the chat template, generation settings, batching, memory |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm hf-transformers level 5` |
| 6. Tests | not created yet — `/learn llm hf-transformers level 6` |

## Related materials

- [01 · How LLMs work](../../modules/01-how-llms-work/overview.en.md)
- [13 · Inside the transformer](../../modules/13-transformer-internals/overview.en.md)
- [14 · Fine-tuning](../../modules/14-fine-tuning/overview.en.md)
- [11 · Local models](../../modules/11-local-models/overview.en.md)
- [Ollama](../../libraries/ollama/overview.en.md)
