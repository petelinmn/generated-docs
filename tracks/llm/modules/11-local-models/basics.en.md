---
title: "Local models: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 11-local-models
part: 2
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-03
---

# Local models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-llm-apis/overview.en.md). Runtimes and models were not run: the code shows calculations and a request shape; it was run on Python 3.15. Check tool commands and ports against their documentation.

## Why

- Data does not leave the machine.
- No per-token fee, but there is the cost of hardware and electricity.
- Work without a network.
- Full control of the version: the model will not change "from outside".

## How much memory is needed

Weights take `parameters × bits / 8` bytes; on top come the KV cache and activations, growing with the context length:

```python
def weights_gb(params_billion, bits):
    # weights only; the KV cache and activations come on top
    return params_billion * 1e9 * bits / 8 / 1e9

for bits in (16, 8, 4):
    print(f"7B model at {bits}-bit: {weights_gb(7, bits):.1f} GB")
```

```text
7B model at 16-bit: 14.0 GB
7B model at 8-bit: 7.0 GB
7B model at 4-bit: 3.5 GB
```

This is an estimate of weights only: in practice a margin is needed.

## How they are run

- **Ollama** is a manager and server of local models: it downloads models and serves an API.
- **llama.cpp** is a C/C++ runtime for running models, including on an ordinary CPU; it uses the GGUF format.
- Other servers (vLLM and similar) focus on throughput.

## The client

Many local servers provide a route compatible with the format of cloud chat APIs; then only the address changes:

```python
import json

def chat_request(model, messages, base_url="http://localhost:11434"):
    # many local servers expose an OpenAI-compatible route; the host and port are configuration
    return {"url": f"{base_url}/v1/chat/completions",
            "body": {"model": model, "messages": messages}}

req = chat_request("<local-model>", [{"role": "user", "content": "Hi"}])
print(req["url"])
print(json.dumps(req["body"]))
print(chat_request("<local-model>", [], base_url="http://gpu-box:8000")["url"])
```

```text
http://localhost:11434/v1/chat/completions
{"model": "<local-model>", "messages": [{"role": "user", "content": "Hi"}]}
http://gpu-box:8000/v1/chat/completions
```

The port and path are the configuration of a particular server: check its documentation. The request here is only assembled, no network was called.

## Common beginner mistakes

- ❌ Counting only the weights → ✅ account for the KV cache.
- ❌ Picking the largest model that does not fit → ✅ the memory budget first.
- ❌ Not checking the license → ✅ read the terms.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [10 · Evals](../10-evals/overview.en.md)

## Sources

- [Ollama documentation](https://github.com/ollama/ollama/tree/main/docs)
- [llama.cpp repository](https://github.com/ggml-org/llama.cpp)
