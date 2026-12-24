---
title: "Batch, evals и надёжность: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 14-evals
part: 3
tags: [claude, evals, batch-api, retries, reliability]
versions: "Claude 5.5 family; anthropic 2.14.0; Message Batches API"
status: draft
updated: 2026-12-24
---

# Batch, evals и надёжность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md), [03 · Prompt engineering](../03-prompt-engineering/overview.ru.md)

## О чём этот модуль

Изменение промпта или модели либо улучшает результат, либо нет, и без измерения это остаётся догадкой. Оценка качества (eval) задаёт примеры входов, способ проверки ответа и порог. Модуль объясняет, как сформулировать измеримый критерий, написать минимальный eval, выбрать способ оценки и не обмануть себя; сквозной сценарий на Python сравнивает два варианта промпта и показывает разброс ответов между запусками. Опирается на [модуль 03](../03-prompt-engineering/basics.ru.md) (что именно меняют в промпте) и [модуль 04](../04-structured-output/basics.ru.md): структурированный ответ проверять кодом проще всего.

К концу модуля читатель умеет:

- сформулировать критерий успеха числом;
- написать минимальный eval с набором случаев и оценщиком;
- выбрать между оценкой кодом, моделью и человеком;
- сравнить два промпта и учесть разброс между запусками.

## Как проверялся материал

Ключа API нет. Код запускался с SDK `anthropic` 2.14.0 против локального сервера, имитирующего ответы и ошибки API. Повторы, классы исключений и разбор batch-результатов проверены на настоящем SDK; поведение сервиса, цены и пределы взяты из документации.

## Зачем evals

Изменили промпт или модель — стало лучше? Без набора проверок это угадывание. **Eval** — это примеры входов, способ оценить ответ и порог.

Критерий успеха делают конкретным и измеримым: не «хорошо классифицирует», а «не меньше 90% верных меток на отложенном наборе».

## Минимальный eval

```python
# evals.py
CASES = [
    {"id": "refund", "input": "I want my money back", "expected": "refund"},
    {"id": "delivery", "input": "Where is my parcel?", "expected": "delivery"},
    {"id": "other", "input": "Do you sell gift cards?", "expected": "other"},
]


def grade(output, expected):
    return output.strip().lower() == expected


def run_eval(classify, cases=CASES):
    """classify(text) -> label. Returns (accuracy, failed case ids)."""
    failed = [c["id"] for c in cases if not grade(classify(c["input"]), c["expected"])]
    return (len(cases) - len(failed)) / len(cases), failed
```

```python
from evals import run_eval


def keyword_baseline(text):            # a stand-in for a model call
    if "money" in text:
        return "refund"
    if "parcel" in text:
        return "Delivery"
    return "unknown"


print(run_eval(keyword_baseline))
```

```text
(0.6666666666666666, ['other'])
```

`grade` приводит ответ к нижнему регистру, поэтому `Delivery` засчитан; метка `unknown` — ошибка. Список проваленных случаев важнее среднего: по нему видно, что чинить.

## Три способа оценки

| Способ | Когда |
|---|---|
| кодом | точное совпадение, формат, наличие фактов: быстро и дёшево |
| моделью | тон, полнота, соответствие критериям: сначала проверить самого судью |
| человеком | эталон и спорные случаи: дорого и медленно |

Много автоматически оцениваемых примеров полезнее нескольких разобранных вручную.

## Частые ошибки новичков

- Проверять на тех же примерах, по которым подбирали промпт.
- Только «счастливые» входы: нужны пустые, длинные, враждебные, двусмысленные.
- Один запуск как доказательство: ответы модели различаются между запусками.

## Аналогия: экзамен с ключом

Чтобы понять, лучше ли учится группа после новой методики, нужен экзамен с ключом ответов и проходным баллом. Билеты нельзя выдавать заранее, иначе проверяется заучивание. Один экзамен у одного студента ничего не доказывает, если он отвечает по-разному в разные дни.

```mermaid
flowchart TD
  C[cases: input and expected] --> R[run the model or prompt]
  R --> G[grader: code, model or human]
  G --> S[accuracy and the list of failed cases]
  S --> T{above the threshold?}
  T -->|yes| SHIP[keep the change]
  T -->|no| FIX[fix the prompt using the failed list]
  FIX --> R
```

## Сценарий: сравнение двух промптов и разброс запусков

`CASES` — четыре обращения с ожидаемыми метками. `grade` сравнивает ответ с ожидаемым без учёта регистра, `run_eval` возвращает долю верных ответов и список провалов. `variant_a` и `variant_b` — функции вместо вызова модели: два варианта промпта. `flaky` ошибается в 30% случаев и показывает, что один запуск ничего не доказывает. Скрипт `evals.py` использует только стандартную библиотеку (Python 3.13):

```python
"""A minimal eval: cases, a grader, two prompt variants compared, repeated runs."""
import random

CASES = [
    {"id": "refund", "input": "I want my money back", "expected": "refund"},
    {"id": "delivery", "input": "Where is my parcel?", "expected": "delivery"},
    {"id": "other", "input": "Do you sell gift cards?", "expected": "other"},
    {"id": "refund2", "input": "Please refund my order", "expected": "refund"},
]

def grade(output, expected):
    return output.strip().lower() == expected

def run_eval(classify, cases=CASES):
    failed = [c["id"] for c in cases if not grade(classify(c["input"]), c["expected"])]
    return (len(cases) - len(failed)) / len(cases), failed

def variant_a(text):                      # stand-in for prompt A
    if "money" in text:
        return "refund"
    if "parcel" in text:
        return "Delivery"
    return "unknown"

def variant_b(text):                      # stand-in for prompt B
    if "money" in text or "refund" in text:
        return "refund"
    if "parcel" in text:
        return "delivery"
    return "other"

def flaky(text, rng):
    """A model that answers like variant_b but slips 30% of the time."""
    return variant_b(text) if rng.random() > 0.3 else "other"

for name, fn in [("A", variant_a), ("B", variant_b)]:
    print(name, run_eval(fn))

rng = random.Random(7)
scores = [run_eval(lambda t: flaky(t, rng))[0] for _ in range(5)]
print("flaky runs:", scores)
print("worst:", min(scores), "mean:", sum(scores) / len(scores))
print("passes threshold 0.9 on every run:", all(s >= 0.9 for s in scores))
```

```text
A (0.5, ['other', 'refund2'])
B (1.0, [])
flaky runs: [0.5, 1.0, 0.5, 0.75, 1.0]
worst: 0.5 mean: 0.75
passes threshold 0.9 on every run: False
```

### Разбор

- Вариант A получил 0.5 и провалил `other` и `refund2`: он не знает слова «refund» и отвечает `unknown` вместо `other`. `Delivery` с заглавной буквой прошёл благодаря `lower()` в `grade`. Список провалов сразу показывает, что чинить; вариант B набрал 1.0.
- Пять запусков нестабильной модели дали `[0.5, 1.0, 0.5, 0.75, 1.0]`: среднее 0.75, худший 0.5. Порог 0.9 нарушается на каждом запуске, где был сбой, поэтому для настоящей модели прогоняют набор несколько раз и смотрят и среднее, и худший случай.

## Когда что использовать

| Оценщик | Подходит | Не подходит, лучше |
|---|---|---|
| код (точное совпадение, формат) | метки, JSON, наличие фактов | тон и полнота: модель-оценщик |
| модель-оценщик | тон, полнота, соответствие рубрике | без проверки оценщика: сначала сверить с людьми |
| человек | эталон и спорные случаи | тысячи примеров: слишком дорого |

Сравнение: юнит-тест проверяет детерминированный код, а eval — вероятностный ответ, поэтому у него есть порог и повторные запуски. Идея близка к тестам в [pytest](../../../python/modules/12-testing-pytest/basics.ru.md), но результат — доля, а не «зелёный/красный».

## Попробуйте сами

1. Добавьте случай `{"id": "empty", "input": "", "expected": "other"}`. Что даст вариант B?
2. Уберите `lower()` из `grade`. Что случится с вариантом A?
3. Поменяйте начальное значение `random.Random(7)` на 8. Изменится ли вывод?

<details>
<summary>Ответы</summary>

1. `(1.0, [])`: пустая строка не содержит ключевых слов, B отвечает `other`, как и ожидалось.
2. Результат упадёт до 0.25, провалы: `delivery`, `other`, `refund2`: ответ `Delivery` с заглавной больше не совпадает. Оценщик определяет, что считать ошибкой, и его нужно выбирать осознанно.
3. Да: при начальном значении 8 получится `[0.75, 0.25, 1.0, 0.5, 0.5]`. Разброс между запусками — свойство нестабильной модели, и один запуск ничего не доказывает.

</details>

## Итоги

- Eval — примеры входов, способ оценки и порог; критерий задают числом.
- Список провалов полезнее среднего: он показывает, что исправлять.
- Оценивают кодом, моделью или человеком; модель-оценщика сначала проверяют.
- Нельзя проверять на примерах, под которые настраивали промпт; один запуск не доказательство.

**Дальше:** как увидеть, что происходит с запросами в работающем приложении, — в модуле [«Наблюдаемость»](../15-observability/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Structured outputs](../04-structured-output/overview.ru.md)

## Источники

- [Define success criteria and build evaluations](https://platform.claude.com/docs/en/test-and-evaluate/develop-tests)
