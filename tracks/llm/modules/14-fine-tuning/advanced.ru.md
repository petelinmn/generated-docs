---
title: "Дообучение: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-03
---

# Дообучение: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## Подготовка данных

- Берите реальные запросы, а не только синтетические.
- Ответы должны быть именно такими, какие вы хотите видеть: модель повторит и ошибки.
- Дедупликация и нормализация.
- Разнообразие: редкие случаи, пограничные, отказы.
- Количество: качество важнее объёма; начните с сотен хороших примеров и растите.

## Разбиение и утечки

Валидационный набор должен быть независим от обучающего. Почти одинаковые примеры по обе стороны завышают оценку. Разбиение по хэшу нормализованного входа удерживает дубли на одной стороне:

```python
import hashlib

def bucket(text):
    # hash of the input decides the split, so near-copies stay on one side
    return int(hashlib.sha256(text.encode()).hexdigest(), 16) % 10

def split(examples, val_buckets=(0,)):
    train, val = [], []
    for ex in examples:
        (val if bucket(ex["input"].strip().lower()) in val_buckets else train).append(ex)
    return train, val

data = [{"input": f"question {i}", "output": "a"} for i in range(20)]
data.append({"input": " QUESTION 3 ", "output": "a"})   # a near-duplicate of an earlier input
train, val = split(data)
print(len(train), len(val))
leak = {e["input"].strip().lower() for e in train} & {e["input"].strip().lower() for e in val}
print("leak:", leak)
```

```text
19 2
leak: set()
```

Почти-дубль `" QUESTION 3 "` ушёл туда же, куда и `question 3`, поэтому пересечения нет. Разбиение детерминировано: повторный запуск даёт тот же результат.

## Оценка

Сравнивайте до и после на отложенном eval ([модуль 10](../10-evals/advanced.ru.md#регрессионные-пороги)): метрика задачи, а также проверка, что общие навыки не деградировали. Смотрите на ошибки вручную.

## Риски

| Риск | Признак | Мера |
|---|---|---|
| Переобучение | на обучении отлично, на валидации хуже | меньше эпох, больше данных |
| Потеря общих навыков | падает качество вне задачи | смешивать общие данные, малый ранг |
| Закрепление ошибок | модель повторяет ошибки данных | чистка данных |
| Утечка | завышенная оценка | независимое разбиение |

## Лучшие практики

- Сначала базовая линия на eval.
- Версионировать данные и конфигурацию.
- Малые эксперименты до больших.
- Сохранять возможность откатиться на базовую модель.

## Частые ошибки

- ❌ Случайное разбиение с дублями → ✅ разбиение по ключу.
- ❌ Оценивать только на обучающих примерах → ✅ отложенный набор.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [LoRA: Low-Rank Adaptation of Large Language Models (Hu et al., 2021)](https://arxiv.org/abs/2106.09685)
- [Hugging Face PEFT documentation](https://huggingface.co/docs/peft)
