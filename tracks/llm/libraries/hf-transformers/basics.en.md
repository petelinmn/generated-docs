---
title: "Hugging Face Transformers: basics"
lang: en
track: llm
kind: library
doc: basics
slug: hf-transformers
part: 2
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Hugging Face Transformers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install with `uv add transformers torch`. `common.py` in the examples loads the model once:

## The tokenizer

```python
# common.py
import torch
from transformers import AutoModelForCausalLM, AutoTokenizer

NAME = "HuggingFaceTB/SmolLM2-135M-Instruct"
tokenizer = AutoTokenizer.from_pretrained(NAME)
model = AutoModelForCausalLM.from_pretrained(NAME, dtype=torch.float32)
model.eval()
torch.manual_seed(0)
```

```python
from common import tokenizer

ids = tokenizer("Tokenization isn't magic.")["input_ids"]
print(len(ids), ids[:4])
print(tokenizer.convert_ids_to_tokens(ids))
print(tokenizer.decode(ids))
print(len(tokenizer("Токенизация — не магия.")["input_ids"]))
```

```text
6 [20855, 1237, 3247, 982]
['Token', 'ization', 'Ġisn', "'t", 'Ġmagic', '.']
Tokenization isn't magic.
18
```

`Ġ` marks a space before a token. The Russian phrase took noticeably more tokens: this model's vocabulary is mostly English.

## pipeline

```python
from transformers import pipeline
from common import model, tokenizer

generate = pipeline("text-generation", model=model, tokenizer=tokenizer)
out = generate([{"role": "user", "content": "What is the capital of France?"}], max_new_tokens=20, do_sample=False)
reply = out[0]["generated_text"][-1]
print(reply["role"])
print(reply["content"])
```

```text
assistant
The capital of France is Paris.
```

## The chat template

A list of messages becomes one string with special markers:

```python
from common import tokenizer

print(tokenizer.apply_chat_template([{"role": "user", "content": "Hi"}], tokenize=False, add_generation_prompt=True))
```

```text
<|im_start|>system
You are a helpful AI assistant named SmolLM, trained by Hugging Face<|im_end|>
<|im_start|>user
Hi<|im_end|>
<|im_start|>assistant
```

`add_generation_prompt=True` opens the assistant turn. Do not glue roles by hand: each model has its own markers. This model inserts a system message by itself.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · How LLMs work](../../modules/01-how-llms-work/overview.en.md)
- [13 · Inside the transformer](../../modules/13-transformer-internals/overview.en.md)
- [14 · Fine-tuning](../../modules/14-fine-tuning/overview.en.md)
- [11 · Local models](../../modules/11-local-models/overview.en.md)
- [Ollama](../../libraries/ollama/overview.en.md)

## Sources

- [Text generation](https://huggingface.co/docs/transformers/llm_tutorial)
- [Pipelines](https://huggingface.co/docs/transformers/pipeline_tutorial)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Generation strategies](https://huggingface.co/docs/transformers/generation_strategies)
- [SmolLM2 model card](https://huggingface.co/HuggingFaceTB/SmolLM2-135M-Instruct)
