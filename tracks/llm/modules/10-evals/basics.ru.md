---
title: "Evals: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Evals: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 02](../02-prompt-engineering/advanced.ru.md#итерации-и-оценка). Код запускался на Python 3.15; предсказания в примерах заданы вручную.

## Датасет

Каждый случай — вход и ожидаемый результат (или критерий). Берите реальные запросы, пограничные случаи и ранее найденные ошибки. Для старта хватит 20–50 случаев; растите по мере находок.

## Метрики

| Метрика | Когда подходит |
|---|---|
| Точное совпадение | короткие ответы, классы |
| Вхождение | ответ может быть в предложении |
| Проверка формата | JSON, схема ([модуль 04](../04-structured-output/overview.ru.md)) |
| Правила и код | числа, ссылки, запрещённые слова |
| LLM-судья | свободный текст ([продвинутая теория](advanced.ru.md)) |

```python
import re

def normalize(s):
    return re.sub(r"\s+", " ", s.strip().lower())

def exact(pred, gold):
    return normalize(pred) == normalize(gold)

def contains(pred, gold):
    return normalize(gold) in normalize(pred)

DATASET = [
    {"q": "capital of France", "gold": "Paris"},
    {"q": "2+2", "gold": "4"},
    {"q": "largest planet", "gold": "Jupiter"},
]
PREDS = ["paris", "The answer is 4.", "Saturn"]

for name, fn in (("exact", exact), ("contains", contains)):
    hits = [fn(p, d["gold"]) for p, d in zip(PREDS, DATASET)]
    print(name, hits, round(sum(hits) / len(hits), 2))
```

```text
exact [True, False, False] 0.33
contains [True, True, False] 0.67
```

Ответ «The answer is 4.» верен по смыслу, но строгое совпадение его отвергло; `Saturn` неверен при любой метрике. Нормализация (регистр, пробелы) убирает ложные провалы.

## Прогон

1. Для каждого случая получить ответ системы.
2. Оценить метрикой.
3. Свести в число и список провалов.
4. Просмотреть провалы глазами: ошибка в системе или в датасете?

## Типичные ошибки новичков

- ❌ Одна метрика на всё → ✅ метрика под задачу.
- ❌ Не смотреть провалы → ✅ разбирать вручную.
- ❌ Тот же набор для подбора и для финальной оценки → ✅ отдельный отложенный набор.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- В треке Claude: [Оценка качества](../../../claude/modules/14-evals/overview.ru.md)

## Источники

- [Create strong empirical evaluations — Anthropic](https://docs.anthropic.com/en/docs/test-and-evaluate/develop-tests)
- [re — Python documentation](https://docs.python.org/3/library/re.html)
