---
title: "Ollama: advanced"
lang: en
track: llm
kind: library
doc: advanced
slug: ollama
part: 2
tags: [ollama, local-models, quantization, llm-api]
versions: "Ollama (REST API), ollama Python 0.6.5"
status: draft
updated: 2026-12-07
---

# Ollama: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). API features.

## Generation options

```python
from fake_ollama import LOG, client, message

llm = client(message("ok"))
llm.chat(model="MODEL", messages=[{"role": "user", "content": "hi"}],
         options={"temperature": 0, "seed": 42, "num_ctx": 8192}, keep_alive="10m")
body = LOG[0][2]
print(body["options"], body["keep_alive"])
```

```text
{'temperature': 0, 'seed': 42, 'num_ctx': 8192} 10m
```

| Option | Meaning |
|---|---|
| `temperature`, `top_p`, `top_k` | sampling |
| `seed` | reproducibility, other things equal |
| `num_ctx` | context size |
| `num_predict` | reply length limit |
| `stop` | stop strings |
| `keep_alive` (outside `options`) | how long to keep the model in memory |

A larger `num_ctx` needs more memory. Input longer than the context is partly dropped without an error.

## Structured output

```python
from pydantic import BaseModel
from fake_ollama import LOG, client, message


class City(BaseModel):
    name: str
    population: int


llm = client(message('{"name": "Paris", "population": 2100000}'))
r = llm.chat(model="MODEL", messages=[{"role": "user", "content": "Describe Paris as JSON."}],
             format=City.model_json_schema())
print(City.model_validate_json(r.message.content))
print(LOG[0][2]["format"]["required"])
```

```text
name='Paris' population=2100000
['name', 'population']
```

A schema constrains the shape, not the truth of the values; validate the result anyway.

## Tools

```python
from fake_ollama import LOG, client, message


def get_weather(city: str) -> str:
    """Get the current weather.

    Args:
        city: City name.
    """
    return f"{city}: 18 C"


llm = client(message("", tool={"tool_calls": [{"function": {"name": "get_weather", "arguments": {"city": "Oslo"}}}]}),
             message("It is 18 C in Oslo."))
messages = [{"role": "user", "content": "Weather in Oslo?"}]
r = llm.chat(model="MODEL", messages=messages, tools=[get_weather])
messages.append(r.message)
for call in r.message.tool_calls:
    result = {"get_weather": get_weather}[call.function.name](**call.function.arguments)
    messages.append({"role": "tool", "tool_name": call.function.name, "content": result})
print(llm.chat(model="MODEL", messages=messages).message.content)
print(LOG[0][2]["tools"][0]["function"]["parameters"]["required"])
print([m["role"] for m in LOG[1][2]["messages"]])
```

```text
It is 18 C in Oslo.
['city']
['user', 'assistant', 'tool']
```

The client built the schema from a Python function. Not every model can call tools — check the model card.

## Embeddings

```python
from fake_ollama import LOG, client

llm = client({"model": "EMBED", "embeddings": [[1.0, 0.0], [0.6, 0.8]]})
r = llm.embed(model="EMBED", input=["cat", "kitten"])
a, b = r.embeddings
print(LOG[0][1], len(r.embeddings), sum(x * y for x, y in zip(a, b)))
```

```text
/api/embed 2 0.6
```

Use the same embedding model for indexing and searching.

## Related materials

- [Expert theory](expert.en.md)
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
