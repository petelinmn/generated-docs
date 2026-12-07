---
title: "Ollama: продвинутая теория"
lang: ru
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

# Ollama: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Параметры генерации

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

| Параметр | Смысл |
|---|---|
| `temperature`, `top_p`, `top_k` | выборка |
| `seed` | воспроизводимость при прочих равных |
| `num_ctx` | размер контекста |
| `num_predict` | предел длины ответа |
| `stop` | стоп-строки |
| `keep_alive` (вне `options`) | сколько держать модель в памяти |

Увеличение `num_ctx` требует больше памяти. Если ввод длиннее контекста, часть его отбрасывается без ошибки.

## Структурированный вывод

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

Схема ограничивает форму, но не истинность значений; всё равно проверяйте результат.

## Инструменты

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

Клиент построил схему из функции Python. Не все модели умеют вызывать инструменты — смотрите карточку модели.

## Эмбеддинги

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

Используйте одну и ту же модель эмбеддингов при индексации и поиске.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [11 · Локальные модели](../../modules/11-local-models/overview.ru.md)
- [06 · Эмбеддинги](../../modules/06-embeddings/overview.ru.md)
- [SDK провайдеров](../../libraries/provider-sdks/overview.ru.md)
- [Hugging Face Transformers](../hf-transformers/overview.ru.md)

## Источники

- [Ollama API](https://docs.ollama.com/api)
- [Modelfile reference](https://docs.ollama.com/modelfile)
- [FAQ](https://docs.ollama.com/faq)
- [OpenAI compatibility](https://docs.ollama.com/api/openai-compatibility)
- [Python library](https://github.com/ollama/ollama-python)
