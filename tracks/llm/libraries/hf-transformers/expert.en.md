---
title: "Hugging Face Transformers: expert"
lang: en
track: llm
kind: library
doc: expert
slug: hf-transformers
part: 2
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Hugging Face Transformers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Generation parameters

| Parameter | Meaning |
|---|---|
| `max_new_tokens` | limit of new tokens |
| `do_sample` | sampling instead of greedy choice |
| `temperature`, `top_p`, `top_k`, `min_p` | shape of the distribution (with `do_sample=True`) |
| `num_beams` | beam search |
| `repetition_penalty`, `no_repeat_ngram_size` | against repetition |
| `eos_token_id`, `pad_token_id` | end and padding tokens |
| `streamer`, `stopping_criteria` | streaming and stop conditions |

Defaults come from the model's `generation_config.json`.

## Model size and memory

```python
from common import model

params = sum(p.numel() for p in model.parameters())
print(f"{params / 1e6:.1f}M parameters")
print(f"{params * 4 / 1e9:.2f} GB at float32, {params * 2 / 1e9:.2f} GB at 16 bit")
print(model.config.num_hidden_layers, model.config.hidden_size, model.config.max_position_embeddings)
```

```text
134.5M parameters
0.54 GB at float32, 0.27 GB at 16 bit
30 576 8192
```

That is the weights only: generation also needs memory for the KV cache, which grows with context length and batch size.

## Devices, precision, quantisation

| Setting | Meaning |
|---|---|
| `dtype` | weight type: `float32`, `float16`, `bfloat16`, `"auto"` |
| `device_map="auto"` | spread the model over GPU and CPU (needs `accelerate`) |
| `quantization_config` | 8 or 4 bits via `bitsandbytes` and others |
| `attn_implementation` | attention implementation: `sdpa`, `flash_attention_2`, `eager` |

In transformers 5 the type parameter is `dtype`; older code uses `torch_dtype`.

> ⚠️ Check: GPU, `device_map` and quantisation were not run here.

## Gotchas and safety

- Without `inference_mode` memory is spent on gradients.
- A base model does not follow instructions: take an instruct version.
- Right padding spoils batched generation.
- `trust_remote_code=True` executes code from the repository.
- Prefer safetensors: pickle files can execute code on load.
- Pin `revision` — repository contents may change.
- Greedy mode is reproducible on the same hardware but need not match across different hardware.

## Interview questions

<details><summary>1. What is `Ġ` in tokens?</summary>

A marker of a preceding space.

→ [basics](basics.en.md#the-tokenizer)

</details>

<details><summary>2. Why a chat template?</summary>

The model was trained with its own role markers.

→ [basics](basics.en.md#the-chat-template)

</details>

<details><summary>3. What does `generate` return?</summary>

The prompt and new tokens together.

→ [advanced](advanced.en.md#generate)

</details>

<details><summary>4. What are logits?</summary>

Token scores before softmax.

→ [advanced](advanced.en.md#what-temperature-does)

</details>

<details><summary>5. Which side to pad for generation?</summary>

The left.

→ [advanced](advanced.en.md#batches-and-padding)

</details>

<details><summary>6. When does `temperature` apply?</summary>

With `do_sample=True`.

→ [expert](expert.en.md#generation-parameters)

</details>

<details><summary>7. What uses memory besides weights?</summary>

The KV cache.

→ [expert](expert.en.md#model-size-and-memory)

</details>

<details><summary>8. What does `device_map="auto"` do?</summary>

Spreads layers over devices.

→ [expert](expert.en.md#devices-precision-quantisation)

</details>

<details><summary>9. Why is safetensors safer than pickle?</summary>

Loading runs no code.

→ [expert](expert.en.md#gotchas-and-safety)

</details>

<details><summary>10. Why `revision`?</summary>

To pin an exact model version.

→ [expert](expert.en.md#gotchas-and-safety)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
