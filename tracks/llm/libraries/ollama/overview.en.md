---
title: "Ollama"
lang: en
track: llm
kind: library
doc: overview
slug: ollama
part: 2
levels: [1, 2, 3, 4]
tags: [ollama, local-models, quantization, llm-api]
versions: "Ollama (REST API), ollama Python 0.6.5"
status: draft
updated: 2026-12-07
---

# Ollama

🌐 [Русский](overview.ru.md) · **English**

> A tool for running open models on your own machine: one command to download and an HTTP API.

## In short

Ollama is a local model server with a CLI and a REST API at `http://localhost:11434`. Data stays on your machine and there is no per-token charge, but quality and speed are bounded by your hardware. The CLI commands come from the documentation; the Python client was run against a fake server, so the replies and numbers are invented while the request shapes are real. `MODEL` stands for any downloaded model.

## Key ideas

- A model is downloaded once and stored locally.
- Quantisation saves memory at the cost of accuracy.
- Context length is a setting, and a small default truncates input.
- There is an OpenAI-compatible endpoint.
- The server has no authentication: do not expose it.

## Minimal example

```bash
ollama pull llama3.2
ollama run llama3.2 "Why is the sky blue?"
```

## When to use and when not

| Situation | Suitable? |
|---|---|
| Experiments and offline development | yes |
| Data must not leave | yes, with enough hardware |
| Best quality needed | a cloud API |
| Many concurrent users | a dedicated server such as vLLM |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | installation, commands, a first request |
| [2. Advanced theory](advanced.en.md) | parameters, streaming, tools, structured output, embeddings |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm ollama level 5` |
| 6. Tests | not created yet — `/learn llm ollama level 6` |

## Related materials

- [11 · Local models](../../modules/11-local-models/overview.en.md)
- [06 · Embeddings](../../modules/06-embeddings/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Hugging Face Transformers](../hf-transformers/overview.en.md)
