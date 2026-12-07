---
title: "Hugging Face Transformers: продвинутая теория"
lang: ru
track: llm
kind: library
doc: advanced
slug: hf-transformers
part: 2
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Hugging Face Transformers: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## generate

```python
import torch
from common import model, tokenizer

inputs = tokenizer.apply_chat_template([{"role": "user", "content": "What is the capital of France?"}],
                                       add_generation_prompt=True, return_tensors="pt", return_dict=True)
with torch.inference_mode():
    out = model.generate(**inputs, max_new_tokens=4, do_sample=False)
new = out[0][inputs["input_ids"].shape[1]:]
print(inputs["input_ids"].shape[1], "prompt tokens,", len(new), "new")
print(repr(tokenizer.decode(new, skip_special_tokens=True)))
```

```text
37 prompt tokens, 4 new
'The capital of France'
```

Выход содержит и промпт, поэтому новые токены вырезаются по длине входа. Ответ оборван лимитом `max_new_tokens`.

## Что стоит за temperature

```python
import torch
from common import model, tokenizer

inputs = tokenizer("The capital of France is", return_tensors="pt")
with torch.inference_mode():
    logits = model(**inputs).logits[0, -1]
for temperature in (1.0, 0.5):
    probs = torch.softmax(logits / temperature, dim=-1)
    top = torch.topk(probs, 3)
    print(temperature, [(tokenizer.decode(i), round(float(p), 3)) for p, i in zip(top.values, top.indices)])
```

```text
1.0 [(' Paris', 0.469), (' the', 0.266), (' located', 0.083)]
0.5 [(' Paris', 0.737), (' the', 0.236), (' located', 0.023)]
```

Модель выдаёт оценки (logits) для всех токенов словаря; softmax превращает их в вероятности. Меньшая температура сильнее выделяет лидера.

## Батчи и padding

```python
import torch
from common import model, tokenizer

tokenizer.padding_side = "left"                  # new tokens must follow the real text
batch = tokenizer(["Hello", "The capital of France is"], return_tensors="pt", padding=True)
print(batch["input_ids"].shape, batch["attention_mask"].tolist())
with torch.inference_mode():
    out = model.generate(**batch, max_new_tokens=4, do_sample=False, pad_token_id=tokenizer.pad_token_id)
print(out.shape)
```

```text
torch.Size([2, 5]) [[0, 0, 0, 0, 1], [1, 1, 1, 1, 1]]
torch.Size([2, 9])
```

Строки разной длины дополняются токенами-заполнителями. Для генерации моделями без encoder дополнять нужно **слева**.

## Стриминг

```python
from transformers import TextStreamer
from common import model, tokenizer

inputs = tokenizer("Once upon a time", return_tensors="pt")
model.generate(**inputs, max_new_tokens=8, do_sample=False, pad_token_id=tokenizer.eos_token_id,
               streamer=TextStreamer(tokenizer, skip_prompt=False))
```

```text
Once upon a time, I was a young man, a
```

`TextStreamer` печатает по мере генерации; для передачи в другой поток есть `TextIteratorStreamer`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
