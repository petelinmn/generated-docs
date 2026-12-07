---
title: "Hugging Face Transformers"
lang: ru
track: llm
kind: library
doc: overview
slug: hf-transformers
part: 2
levels: [1, 2, 3, 4]
tags: [transformers, tokenizer, generation, open-weight-models]
versions: "transformers 5.26.0, torch 2.15.0, SmolLM2-135M-Instruct"
status: draft
updated: 2026-12-07
---

# Hugging Face Transformers

🌐 **Русский** · [English](overview.en.md)

> Библиотека для загрузки и запуска открытых моделей: токенизаторы, модели и генерация текста в коде Python.

## Коротко

Transformers даёт прямой доступ к модели: что за токены, какие вероятности у следующего, как устроена генерация. Два уровня: `pipeline` для готовой задачи и пара «токенизатор + модель» для контроля. Примеры выполнены на CPU с очень маленькой моделью `SmolLM2-135M-Instruct`: механику она показывает честно, а качество ответов у неё низкое.

## Ключевые идеи

- Токенизатор и модель берутся из одного репозитория.
- Chat-модель ждёт свой шаблон сообщений.
- `generate` возвращает промпт вместе с новыми токенами.
- `do_sample=False` — жадный выбор.
- Память определяется числом параметров и типом чисел.

## Минимальный пример

```python
from transformers import pipeline

generate = pipeline("text-generation", model="HuggingFaceTB/SmolLM2-135M-Instruct")
print(generate("The capital of France is", max_new_tokens=5)[0]["generated_text"])
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Изучить модель, исследовать, дообучать | Transformers |
| Просто локальный чат | Ollama |
| Высоконагруженный инференс | vLLM и подобные серверы |
| Нет подходящего железа | API провайдера |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | pipeline, токенизатор, первая генерация |
| [2. Продвинутая теория](advanced.ru.md) | шаблон чата, параметры генерации, батчи, память |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm hf-transformers level 5` |
| 6. Тесты | пока не создан — `/learn llm hf-transformers level 6` |

## Связанные материалы

- [01 · Как работают LLM](../../modules/01-how-llms-work/overview.ru.md)
- [13 · Трансформер изнутри](../../modules/13-transformer-internals/overview.ru.md)
- [14 · Дообучение](../../modules/14-fine-tuning/overview.ru.md)
- [11 · Локальные модели](../../modules/11-local-models/overview.ru.md)
- [Ollama](../../libraries/ollama/overview.ru.md)
