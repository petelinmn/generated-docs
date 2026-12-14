---
title: "Hugging Face Transformers: базовая теория"
lang: ru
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

# Hugging Face Transformers: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Установка: `uv add transformers torch`. `common.py` в примерах загружает модель один раз:

## Токенизатор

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

`Ġ` обозначает пробел перед токеном. Русская фраза заняла заметно больше токенов: словарь этой модели в основном английский.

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

## Шаблон чата

Список сообщений превращается в одну строку со служебными маркерами:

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

`add_generation_prompt=True` открывает реплику ассистента. Склеивать роли вручную нельзя: у каждой модели свои маркеры. Эта модель подставляет системное сообщение сама.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Как работают LLM](../../modules/01-how-llms-work/overview.ru.md)
- [13 · Трансформер изнутри](../../modules/13-transformer-internals/overview.ru.md)
- [14 · Дообучение](../../modules/14-fine-tuning/overview.ru.md)
- [11 · Локальные модели](../../modules/11-local-models/overview.ru.md)
- [Ollama](../../libraries/ollama/overview.ru.md)

## Источники

- [Text generation](https://huggingface.co/docs/transformers/llm_tutorial)
- [Pipelines](https://huggingface.co/docs/transformers/pipeline_tutorial)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Generation strategies](https://huggingface.co/docs/transformers/generation_strategies)
- [SmolLM2 model card](https://huggingface.co/HuggingFaceTB/SmolLM2-135M-Instruct)
