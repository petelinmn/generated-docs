---
title: "Дообучение: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Дообучение: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/advanced.ru.md#как-модель-обучают). Обучение не запускалось: примеры показывают расчёты и подготовку данных на Python 3.15.

## Когда дообучение оправдано

| Цель | Подходит ли |
|---|---|
| Единый стиль, тон, формат ответа | да |
| Узкая классификация или извлечение на маленькой модели | да |
| Добавить знания о ваших документах | нет, RAG |
| Исправить редкую ошибку | сначала промпт и примеры |

Порядок: промпт → few-shot → RAG и структурированный вывод → дообучение.

## LoRA

Вместо обновления матрицы весов `W` размера `d_out × d_in` обучают две малые матрицы `B` (`d_out × r`) и `A` (`r × d_in`) и используют `W + B·A`. Ранг `r` мал, поэтому параметров гораздо меньше:

```python
def full_params(d_out, d_in):
    return d_out * d_in

def lora_params(d_out, d_in, rank):
    # W + B @ A, with B: d_out x rank and A: rank x d_in; only A and B are trained
    return rank * (d_out + d_in)

d = 4096
for r in (8, 16):
    full, lora = full_params(d, d), lora_params(d, d, r)
    print(f"rank {r}: {lora:,} vs {full:,} ({lora / full:.2%})")
```

```text
rank 8: 65,536 vs 16,777,216 (0.39%)
rank 16: 131,072 vs 16,777,216 (0.78%)
```

QLoRA сочетает LoRA с квантизованной базовой моделью ([модуль 11](../11-local-models/advanced.ru.md#квантизация)), снижая требования к памяти. Конкретные библиотеки и параметры сверяйте с их документацией.

## Формат данных

Для чат-моделей пример — список сообщений, последнее — ответ ассистента. Проверка формата до обучения экономит время:

```python
import json

def to_example(user, assistant, system=None):
    msgs = ([{"role": "system", "content": system}] if system else [])
    msgs += [{"role": "user", "content": user}, {"role": "assistant", "content": assistant}]
    return {"messages": msgs}

def validate(line):
    errors = []
    try:
        ex = json.loads(line)
    except json.JSONDecodeError:
        return ["not JSON"]
    msgs = ex.get("messages")
    if not isinstance(msgs, list) or not msgs:
        return ["messages missing"]
    if msgs[-1].get("role") != "assistant":
        errors.append("last message must be assistant")
    if any(not str(m.get("content", "")).strip() for m in msgs):
        errors.append("empty content")
    return errors

good = json.dumps(to_example("Hi", "Hello", system="Be brief."))
print(good)
for line in [good, json.dumps(to_example("Hi", " ")), "oops", json.dumps({"messages": [{"role": "user", "content": "x"}]})]:
    print(validate(line))
```

```text
{"messages": [{"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}, {"role": "assistant", "content": "Hello"}]}
[]
['empty content']
['not JSON']
['last message must be assistant']
```

Валидатор поймал пустое содержимое, неJSON и пример без ответа ассистента. Точный формат файла зависит от провайдера или библиотеки.

## Типичные ошибки новичков

- ❌ Дообучать для добавления знаний → ✅ RAG.
- ❌ Мало разнообразия в данных → ✅ покрыть реальные случаи.
- ❌ Не оценить до обучения → ✅ базовая линия на eval.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [13 · Трансформер изнутри](../13-transformer-internals/overview.ru.md)

## Источники

- [LoRA: Low-Rank Adaptation of Large Language Models (Hu et al., 2021)](https://arxiv.org/abs/2106.09685)
- [QLoRA: Efficient Finetuning of Quantized LLMs (Dettmers et al., 2023)](https://arxiv.org/abs/2305.14314)
