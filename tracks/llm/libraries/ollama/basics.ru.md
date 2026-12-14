---
title: "Ollama: базовая теория"
lang: ru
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

# Ollama: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Установщики для macOS, Windows и Linux лежат на ollama.com; есть официальный Docker-образ `ollama/ollama`.

## Команды

| Команда | Назначение |
|---|---|
| `ollama pull <model>` | скачать модель |
| `ollama run <model>` | чат в терминале |
| `ollama list` | скачанные модели |
| `ollama ps` | загруженные в память |
| `ollama show <model>` | параметры, шаблон, лицензия |
| `ollama stop <model>` | выгрузить из памяти |
| `ollama rm <model>` | удалить |
| `ollama serve` | запустить сервер |

> ⚠️ Проверить: команды CLI не запускались: Ollama на этой машине не установлен.

## Первый запрос из Python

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

Длительности в ответе API даны в наносекундах — отсюда деление на `1e9`. В запросе `stream` равен `false`: так делает клиент, хотя сам REST API по умолчанию стримит.

## Стриминг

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
