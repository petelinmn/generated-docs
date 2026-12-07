---
title: "Ollama: basics"
lang: en
track: llm
kind: library
doc: basics
slug: ollama
part: 2
tags: [ollama, local-models, quantization, llm-api]
versions: "Ollama (REST API), ollama Python 0.6.5"
status: draft
updated: 2026-12-07
---

# Ollama: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Installers for macOS, Windows and Linux are on ollama.com; there is an official `ollama/ollama` Docker image.

## Commands

| Command | Purpose |
|---|---|
| `ollama pull <model>` | download a model |
| `ollama run <model>` | chat in the terminal |
| `ollama list` | downloaded models |
| `ollama ps` | models loaded in memory |
| `ollama show <model>` | parameters, template, licence |
| `ollama stop <model>` | unload from memory |
| `ollama rm <model>` | delete |
| `ollama serve` | start the server |

> ⚠️ Check: the CLI commands were not run: Ollama is not installed on this machine.

## A first request from Python

```python
from fake_ollama import LOG, client, message

llm = client(message("Paris.", done_reason="stop", prompt_eval_count=18, eval_count=3,
                     eval_duration=60_000_000))
r = llm.chat(model="MODEL", messages=[{"role": "user", "content": "Capital of France?"}])
print(r.message.content, r.done_reason, r.prompt_eval_count, r.eval_count)
print(f"{r.eval_count / (r.eval_duration / 1e9):.0f} tokens/s")
print(LOG[0][:2], LOG[0][2]["stream"])
```

```text
Paris. stop 18 3
50 tokens/s
('POST', '/api/chat') False
```

Durations in the API reply are in nanoseconds, hence the division by `1e9`. The request has `stream` set to `false`: the client does that, while the REST API itself streams by default.

## Streaming

```python
from fake_ollama import client, message

llm = client([message("Par", done=False), message("is.", done=False), message("", done_reason="stop")])
for part in llm.chat(model="MODEL", messages=[{"role": "user", "content": "hi"}], stream=True):
    print(repr(part.message.content), part.done)
```

```text
'Par' False
'is.' False
'' True
```

## Related materials

- [Advanced theory](advanced.en.md)
- [11 · Local models](../../modules/11-local-models/overview.en.md)
- [06 · Embeddings](../../modules/06-embeddings/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Hugging Face Transformers](../hf-transformers/overview.en.md)

## Sources

- [Ollama API](https://docs.ollama.com/api)
- [Modelfile reference](https://docs.ollama.com/modelfile)
- [FAQ](https://docs.ollama.com/faq)
- [OpenAI compatibility](https://docs.ollama.com/api/openai-compatibility)
- [Python library](https://github.com/ollama/ollama-python)
