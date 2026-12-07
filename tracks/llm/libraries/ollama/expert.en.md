---
title: "Ollama: expert"
lang: en
track: llm
kind: library
doc: expert
slug: ollama
part: 2
tags: [ollama, local-models, quantization, llm-api]
versions: "Ollama (REST API), ollama Python 0.6.5"
status: draft
updated: 2026-12-07
---

# Ollama: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## The REST API

| Method and path | Purpose |
|---|---|
| `POST /api/chat` | a dialogue |
| `POST /api/generate` | completion of a prompt |
| `POST /api/embed` | embeddings |
| `GET /api/tags` | local models |
| `GET /api/ps` | loaded models |
| `POST /api/show` | model information |
| `POST /api/pull`, `DELETE /api/delete` | download and delete |
| `POST /api/create` | a custom model |
| `/v1/...` | OpenAI-compatible paths |

## Modelfile

```dockerfile
FROM llama3.2
PARAMETER temperature 0.2
PARAMETER num_ctx 8192
SYSTEM You are a concise assistant for our team.
```
```bash
ollama create team-assistant -f Modelfile
```
`FROM` may point to a local GGUF file.

> ⚠️ Check: the Modelfile and `ollama create` were not run.

## Server settings

| Variable | Meaning |
|---|---|
| `OLLAMA_HOST` | server address and port |
| `OLLAMA_MODELS` | model directory |
| `OLLAMA_KEEP_ALIVE` | default retention time |
| `OLLAMA_NUM_PARALLEL` | concurrent requests per model |
| `OLLAMA_MAX_LOADED_MODELS` | how many models in memory |
| `OLLAMA_CONTEXT_LENGTH` | default context |

> ⚠️ Check: the defaults of these variables depend on the version and the amount of video memory — see the FAQ.

## Errors and gotchas

```python
import ollama
from fake_ollama import client

llm = client({"error": "model 'nope' not found"})
try:
    llm.chat(model="nope", messages=[{"role": "user", "content": "hi"}])
except ollama.ResponseError as e:
    print(e.status_code, e.error)
```

```text
404 model 'nope' not found
```

- The first request after idling is slow: the model is being loaded.
- Layers that do not fit in video memory run on the CPU — speed drops sharply (`ollama ps` shows the share).
- `OLLAMA_HOST=0.0.0.0` exposes a passwordless API to the network.
- OpenAI compatibility is partial.
- An unspecified tag (`latest`) may later mean different weights: pin the tag.

## Interview questions

<details><summary>1. How does `list` differ from `ps`?</summary>

`list` shows downloaded, `ps` loaded in memory.

→ [basics](basics.en.md#commands)

</details>

<details><summary>2. In which units are durations?</summary>

Nanoseconds.

→ [basics](basics.en.md#a-first-request-from-python)

</details>

<details><summary>3. What does `num_ctx` set?</summary>

The context window size.

→ [advanced](advanced.en.md#generation-options)

</details>

<details><summary>4. Does `format` guarantee correct values?</summary>

No, only the shape.

→ [advanced](advanced.en.md#structured-output)

</details>

<details><summary>5. Who executes a tool?</summary>

Your code.

→ [advanced](advanced.en.md#tools)

</details>

<details><summary>6. Why not change the embedding model without reindexing?</summary>

Vectors of different models are not comparable.

→ [advanced](advanced.en.md#embeddings)

</details>

<details><summary>7. Which path serves embeddings?</summary>

`/api/embed`.

→ [expert](expert.en.md#the-rest-api)

</details>

<details><summary>8. Why a Modelfile?</summary>

To fix a base model, parameters and system prompt.

→ [expert](expert.en.md#modelfile)

</details>

<details><summary>9. Why is the first request slow?</summary>

The model is loading.

→ [expert](expert.en.md#errors-and-gotchas)

</details>

<details><summary>10. Why is `OLLAMA_HOST=0.0.0.0` risky?</summary>

An unauthenticated API reaches the network.

→ [expert](expert.en.md#errors-and-gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
