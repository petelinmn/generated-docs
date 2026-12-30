---
title: "Inference and model serving: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (stable docs, December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Inference and model serving: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Internals

**PagedAttention** (the basis of vLLM) stores the KV cache in fixed-size blocks, like virtual memory stores pages. No need to reserve room for the maximum length in advance, less fragmentation, and a shared prefix can be shared between requests.

**The scheduler** decides at every step which requests go into prefill and decode. When blocks run out, some requests are preempted: their cache is freed and later recomputed.

**Why decode is memory-bound.** Producing one token requires reading all the weights. With a batch this read is shared by all requests, so throughput grows with little growth in latency until compute runs out.

> ⚠️ Check: the exact scheduler behaviour changes between vLLM versions.

## Reference

| Term | Meaning |
|---|---|
| TTFT | time to first token |
| TPOT / ITL | time per next token / inter-token latency |
| throughput | output tokens per second across all requests |
| goodput | only requests meeting the latency target |
| continuous batching | the batch composition changes every step |
| chunked prefill | a prompt in parts together with decode |
| disaggregation | prefill and decode on different servers |
| tensor / pipeline / data parallel | split tensors / layers / requests |
| speculative decoding | a draft predicts several tokens, the large model verifies |

Response latency ≈ TTFT + TPOT × (output tokens − 1).

## Gotchas

### Average speed deceives

High total throughput is compatible with an individual user seeing a slow stream.

### Preemption under load

Latency jumps when the cache overflows and requests are recomputed. Watch the preemption counter.

### A quantized model is a different model

Answers change; run [evals](../10-evals/overview.en.md) after quantizing.

### Prefix cache and isolation

A cache shared between customers makes response time depend on other people's requests — a possible leak channel in multi-tenant systems.

## Trade-offs and alternatives

vLLM and SGLang support new models quickly; TensorRT-LLM gets more out of NVIDIA GPUs at the price of complexity; llama.cpp runs on almost any hardware. Managed endpoints remove operations for a markup.

> ⚠️ Check: the balance between engines changes fast; measure on your own load.

## Interview questions

**1. What is continuous batching?**

<details><summary>Answer</summary>

Re-forming the batch at every generation step.

</details>

**2. Why do TTFT and TPOT differ?**

<details><summary>Answer</summary>

Prefill is compute-bound, decode is memory-read-bound.

</details>

**3. What occupies GPU memory?**

<details><summary>Answer</summary>

Weights, KV cache, activations.

</details>

**4. How do you estimate the KV cache?**

<details><summary>Answer</summary>

`2 × layers × KV heads × head size × bytes × tokens × requests`.

</details>

**5. What does PagedAttention do?**

<details><summary>Answer</summary>

Stores the cache in blocks, reducing memory waste.

</details>

**6. Why chunked prefill?**

<details><summary>Answer</summary>

So a long prompt does not delay others' generation.

</details>

**7. When does prefix caching help?**

<details><summary>Answer</summary>

When requests share a beginning.

</details>

**8. Tensor parallel or replicas?**

<details><summary>Answer</summary>

Tensor parallel when the model does not fit; replicas for throughput.

</details>

**9. What does preemption do to latency?**

<details><summary>Answer</summary>

Adds recomputation and a tail spike.

</details>

**10. How do you compare self-hosting with an API?**

<details><summary>Answer</summary>

Token price at actual load plus operations.

</details>

## Cheat sheet

- Memory: weights + cache.
- Metrics: TTFT, TPOT, queue.
- Test on your own lengths.

## Related materials

- [Inside the transformer](../13-transformer-internals/advanced.en.md)

## Sources

- [PagedAttention (arXiv 2309.06180)](https://arxiv.org/abs/2309.06180)
- [vLLM documentation](https://docs.vllm.ai/en/stable/)
