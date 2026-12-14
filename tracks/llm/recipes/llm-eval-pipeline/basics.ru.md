---
title: "Пайплайн оценки промптов: базовая теория"
lang: ru
track: llm
kind: recipe
doc: basics
slug: llm-eval-pipeline
part: 2
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Пайплайн оценки промптов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Классификатор обращений: шесть случаев и две «версии промпта».

## Набор и прогон

```python
# data.py
CASES = [
    {"id": "refund", "input": "I want my money back", "label": "billing", "tags": ["billing"]},
    {"id": "invoice", "input": "The invoice is wrong", "label": "billing", "tags": ["billing"]},
    {"id": "crash", "input": "The app crashes on start", "label": "bug", "tags": ["bug"]},
    {"id": "login", "input": "I cannot log in", "label": "account", "tags": ["account"]},
    {"id": "delete", "input": "Delete my account please", "label": "account", "tags": ["account"]},
    {"id": "praise", "input": "Great product, thanks", "label": "other", "tags": ["other"]},
]
```

```python
# evals.py
import re

from data import CASES


def normalise(answer):
    return re.sub(r"[^a-z]", "", answer.lower())


def run(model, cases=CASES, check=lambda answer, case: normalise(answer) == case["label"]):
    results = {}
    for case in cases:
        try:
            answer = model(case["input"])
            results[case["id"]] = {"ok": check(answer, case), "answer": answer}
        except Exception as e:
            results[case["id"]] = {"ok": False, "answer": f"{type(e).__name__}: {e}"}
    return results


def accuracy(results):
    return sum(r["ok"] for r in results.values()) / len(results)


def diff(old, new):
    return {"fixed": [k for k in old if not old[k]["ok"] and new[k]["ok"]],
            "broken": [k for k in old if old[k]["ok"] and not new[k]["ok"]]}
```

```python
# models.py
def v1(text):
    """Stands for "prompt version 1" sent to a model."""
    t = text.lower()
    if "money" in t:
        return "billing"
    if "crash" in t:
        return "bug"
    if "log in" in t or "account" in t:
        return "account"
    return "other"


def v2(text):
    """Version 2: better on billing, worse on one account case."""
    t = text.lower()
    if "money" in t or "invoice" in t:
        return "Billing."
    if "crash" in t:
        return "bug"
    if "log in" in t:
        return "account"
    return "other"
```

## Сравнение версий

```python
from evals import accuracy, diff, run
from models import v1, v2

a, b = run(v1), run(v2)
print(f"v1 {accuracy(a):.2f}  v2 {accuracy(b):.2f}")
print(diff(a, b))
for case, r in b.items():
    if not r["ok"]:
        print(case, "->", repr(r["answer"]))
```

```text
v1 0.83  v2 0.83
{'fixed': ['invoice'], 'broken': ['delete']}
delete -> 'other'
```

Средняя точность не изменилась, но одно исправлено и одно сломано — среднее это скрыло бы.

## Проверка тоже решает

```python
from evals import accuracy, run
from models import v2

print(accuracy(run(v2)))
print(accuracy(run(v2, check=lambda answer, case: answer == case["label"])))
```

```text
0.8333333333333334
0.5
```

Строгое сравнение строк наказывает за «Billing.» с точкой. Определите, что считать верным, и проверьте саму проверку.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Оценка качества](../../modules/10-evals/overview.ru.md)
- [02 · Промпт-инжиниринг](../../modules/02-prompt-engineering/overview.ru.md)
- [15 · LLM в production](../../modules/15-production/overview.ru.md)
- [14 · Evals для Claude](../../../claude/modules/14-evals/overview.ru.md)

## Источники

- [Anthropic: define success and build evaluations](https://platform.claude.com/docs/en/test-and-evaluate/develop-tests)
- [OpenAI evals guide](https://platform.openai.com/docs/guides/evals)
- [Judging LLM-as-a-Judge paper](https://arxiv.org/abs/2306.05685)
- [Binomial proportion confidence interval](https://www.itl.nist.gov/div898/handbook/prc/section2/prc241.htm)
