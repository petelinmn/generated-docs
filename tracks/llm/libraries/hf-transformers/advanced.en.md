---
title: "Hugging Face Transformers: advanced"
lang: en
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

# Hugging Face Transformers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Controlling generation.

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

The output includes the prompt, so new tokens are sliced off by the input length. The reply is cut by the `max_new_tokens` limit.

## What temperature does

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

The model produces scores (logits) for every vocabulary token; softmax turns them into probabilities. A lower temperature favours the leader more.

## Batches and padding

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

Strings of different lengths are padded. For generation with decoder-only models pad on the **left**.

## Streaming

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

`TextStreamer` prints as it generates; `TextIteratorStreamer` hands pieces to another thread.

## Related materials

- [Expert theory](expert.en.md)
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
