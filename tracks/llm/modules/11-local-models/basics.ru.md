---
title: "Локальные модели: основы"
lang: ru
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

# Локальные модели: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-llm-apis/overview.ru.md). Рантаймы и модели не запускались: код показывает расчёты и форму запроса; запускался на Python 3.15. Команды и порты инструментов сверяйте с их документацией.

## Зачем

- Данные не покидают машину.
- Нет платы за токен, но есть стоимость железа и электричества.
- Работа без сети.
- Полный контроль над версией: модель не изменится «снаружи».

## Сколько памяти нужно

Веса занимают `параметры × биты / 8` байт; сверху идут KV-кэш и активации, растущие с длиной контекста:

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

Это оценка только весов: на практике нужен запас.

## Как запускают

- **Ollama** — менеджер и сервер локальных моделей: скачивает модели и отдаёт API.
- **llama.cpp** — рантайм на C/C++ для запуска моделей, в том числе на обычном процессоре; использует формат GGUF.
- Другие серверы (vLLM и подобные) ориентированы на производительность.

## Клиент

Многие локальные серверы предоставляют маршрут, совместимый с форматом облачных чат-API; тогда меняется только адрес:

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

Порт и путь — конфигурация конкретного сервера: проверьте документацию. Запрос здесь только собран, сеть не вызывалась.

## Типичные ошибки новичков

- ❌ Считать только веса → ✅ учесть KV-кэш.
- ❌ Выбрать самую большую модель, не влезающую в память → ✅ сначала бюджет памяти.
- ❌ Не проверять лицензию → ✅ читать условия.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [10 · Evals](../10-evals/overview.ru.md)

## Источники

- [Ollama documentation](https://github.com/ollama/ollama/tree/main/docs)
- [llama.cpp repository](https://github.com/ggml-org/llama.cpp)
