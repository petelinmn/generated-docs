---
title: "Inference and model serving: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (stable docs, December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Inference and model serving: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Memory for the KV cache

The [KV cache](../11-local-models/advanced.en.md) stores the keys and values of all past tokens of every request.

```python
def kv_bytes_per_token(layers: int, kv_heads: int, head_dim: int, bytes_per_value: int) -> int:
    return 2 * layers * kv_heads * head_dim * bytes_per_value  # 2: keys and values


per_token = kv_bytes_per_token(layers=32, kv_heads=8, head_dim=128, bytes_per_value=2)
print(f"{per_token} bytes per token")
for requests, tokens in [(1, 8192), (32, 8192), (256, 8192)]:
    print(f"{requests} x {tokens} tokens: {requests * tokens * per_token / 2**30:.1f} GiB")
```

```text
131072 bytes per token
1 x 8192 tokens: 1.0 GiB
32 x 8192 tokens: 32.0 GiB
256 x 8192 tokens: 256.0 GiB
```

The parameters correspond to an 8B-class model with grouped-query attention. The weights of such a model in fp16 are about 16 GiB, and the cache of 32 long dialogues is twice that. So context length and concurrency are the main knobs.

## Main vLLM parameters

| Parameter | Meaning |
|---|---|
| `--max-model-len` | limit of "prompt + answer"; by default from the model config |
| `--gpu-memory-utilization` | share of GPU memory; by default 1.0 with the extensible KV cache, otherwise 0.92 |
| `--max-num-seqs` | how many requests are processed per step |
| `--tensor-parallel-size` | number of GPUs sharing one model; default 1 |
| `--quantization` | weight quantization method |
| `--dtype` | type of weights and activations; default `auto` |
| `--enable-prefix-caching` | reuse of KV for a shared beginning |

Defaults change between versions: check `vllm serve --help` of yours.

## Speed-up techniques

| Technique | Gives | Price |
|---|---|---|
| quantization | less memory, higher speed | possible quality loss |
| prefix caching | a cheap shared system prompt | helps only with a shared beginning |
| chunked prefill | a long prompt does not stall others' generation | its TTFT is a bit longer |
| speculative decoding | fewer steps of the large model | a second model or head |
| tensor parallel | a model that does not fit one GPU | communication between GPUs |

## Scaling

Several replicas behind a balancer are simpler and more reliable than one big one. Balance by queue and cache fill rather than round-robin; send requests with a shared prefix to one replica. Autoscaling watches queue length: GPU utilization is almost always high and says nothing. Start-up is long (loading weights), so keep headroom in advance.

## Load testing

Take the length distribution from your logs, raise the request rate and plot p50/p95 TTFT and TPOT. The operating point is the highest rate at which p95 meets the target. Then the token price = the GPU hour cost / tokens per hour at that point.

## Best practices

- Pin versions of the server, model and parameters.
- Bound the queue and answer 429 instead of piling up.
- Set timeouts and cancel generation when the client disconnects.

## Common mistakes

- ❌ Maximum context "just in case" → ✅ by real lengths.
- ❌ Comparing with an API price at 100% load → ✅ at actual load.
- ❌ Exposing the server port → ✅ behind a gateway with authentication.

## Comparison with other tracks

Queues and backpressure are the same as in [system design](../../../system-design/modules/09-reliability-patterns/overview.en.md).

## Related materials

- [LLMs in production](../15-production/advanced.en.md)

## Sources

- [vLLM: Engine Arguments](https://docs.vllm.ai/en/stable/configuration/engine_args.html)
- [vLLM: Optimization and tuning](https://docs.vllm.ai/en/stable/configuration/optimization.html)
