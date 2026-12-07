---
title: "Ollama: экспертная теория"
lang: ru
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

# Ollama: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## REST API

| Метод и путь | Назначение |
|---|---|
| `POST /api/chat` | диалог |
| `POST /api/generate` | дополнение по промпту |
| `POST /api/embed` | эмбеддинги |
| `GET /api/tags` | локальные модели |
| `GET /api/ps` | загруженные |
| `POST /api/show` | сведения о модели |
| `POST /api/pull`, `DELETE /api/delete` | загрузка и удаление |
| `POST /api/create` | своя модель |
| `/v1/...` | OpenAI-совместимые пути |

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
`FROM` может указывать на локальный файл GGUF.

> ⚠️ Проверить: Modelfile и `ollama create` не запускались.

## Настройки сервера

| Переменная | Смысл |
|---|---|
| `OLLAMA_HOST` | адрес и порт сервера |
| `OLLAMA_MODELS` | каталог моделей |
| `OLLAMA_KEEP_ALIVE` | время удержания по умолчанию |
| `OLLAMA_NUM_PARALLEL` | одновременные запросы к модели |
| `OLLAMA_MAX_LOADED_MODELS` | сколько моделей в памяти |
| `OLLAMA_CONTEXT_LENGTH` | контекст по умолчанию |

> ⚠️ Проверить: значения по умолчанию этих переменных зависят от версии и объёма видеопамяти — смотрите FAQ.

## Ошибки и подвохи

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

- Первый запрос после простоя долгий: модель загружается в память.
- Не поместившиеся в видеопамять слои считаются на CPU — скорость резко падает (`ollama ps` показывает долю).
- `OLLAMA_HOST=0.0.0.0` открывает API без пароля всей сети.
- OpenAI-совместимость неполная.
- Тег без указания (`latest`) со временем может означать другие веса: фиксируйте тег.

## Вопросы с собеседований

<details><summary>1. Чем `list` отличается от `ps`?</summary>

`list` — скачанные, `ps` — в памяти.

→ [основы](basics.ru.md#команды)

</details>

<details><summary>2. В каких единицах длительности в ответе?</summary>

В наносекундах.

→ [основы](basics.ru.md#первый-запрос-из-python)

</details>

<details><summary>3. Что задаёт `num_ctx`?</summary>

Размер контекстного окна.

→ [продвинутая](advanced.ru.md#параметры-генерации)

</details>

<details><summary>4. Гарантирует ли `format` верные значения?</summary>

Нет, только форму.

→ [продвинутая](advanced.ru.md#структурированный-вывод)

</details>

<details><summary>5. Кто выполняет инструмент?</summary>

Ваш код.

→ [продвинутая](advanced.ru.md#инструменты)

</details>

<details><summary>6. Почему нельзя менять модель эмбеддингов без переиндексации?</summary>

Векторы разных моделей несравнимы.

→ [продвинутая](advanced.ru.md#эмбеддинги)

</details>

<details><summary>7. Какой путь для эмбеддингов?</summary>

`/api/embed`.

→ [эксперт](expert.ru.md#rest-api)

</details>

<details><summary>8. Зачем Modelfile?</summary>

Зафиксировать базовую модель, параметры и системный промпт.

→ [эксперт](expert.ru.md#modelfile)

</details>

<details><summary>9. Почему первый запрос медленный?</summary>

Загрузка модели в память.

→ [эксперт](expert.ru.md#ошибки-и-подвохи)

</details>

<details><summary>10. Чем опасен `OLLAMA_HOST=0.0.0.0`?</summary>

API без аутентификации доступен сети.

→ [эксперт](expert.ru.md#ошибки-и-подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
