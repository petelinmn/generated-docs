---
title: "Пайплайн оценки промптов: экспертная теория"
lang: ru
track: llm
kind: recipe
doc: expert
slug: llm-eval-pipeline
part: 2
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Пайплайн оценки промптов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## LLM-судья

```python
import json

RUBRIC = """Grade the answer. Reply with JSON {"pass": bool, "reason": str}.
Pass only if it states the refund period (5 working days) and promises nothing else."""


def judge(question, answer, model):
    raw = model(f"{RUBRIC}\n<question>{question}</question>\n<answer>{answer}</answer>")
    try:
        verdict = json.loads(raw)
        return bool(verdict["pass"]), verdict["reason"]
    except (json.JSONDecodeError, KeyError, TypeError):
        return False, "unreadable verdict"


def stub_judge(prompt):
    answer = prompt.split("<answer>")[1]
    ok = "5 working days" in answer and "free" not in answer
    return json.dumps({"pass": ok, "reason": "period stated" if ok else "period missing or extra promise"})


calibration = [("Refunds take 5 working days.", True), ("Soon.", False),
               ("5 working days, plus a free month.", False), ("It takes five business days.", True)]
agree = 0
for answer, human in calibration:
    verdict, reason = judge("When is my refund?", answer, stub_judge)
    agree += verdict == human
    print(verdict, human, answer)
print(f"agreement with humans: {agree}/{len(calibration)}")
print(judge("q", "a", lambda p: "Looks good!"))
```

```text
True True Refunds take 5 working days.
False False Soon.
False False 5 working days, plus a free month.
False True It takes five business days.
agreement with humans: 3/4
(False, 'unreadable verdict')
```

Судья сверяется с разметкой людей: здесь он не принял правильный ответ в другой формулировке (заглушка проверяет текст буквально — настоящая модель ошибается иначе, но тоже ошибается). Нечитаемый вердикт считается провалом.

## Порог в CI

```python
from evals import accuracy, diff, run
from models import v1, v2

baseline, candidate = run(v1), run(v2)
changes = diff(baseline, candidate)
critical = {"delete", "refund"}
reasons = []
if accuracy(candidate) < accuracy(baseline):
    reasons.append("accuracy dropped")
if critical & set(changes["broken"]):
    reasons.append(f"critical cases broke: {sorted(critical & set(changes['broken']))}")
print("BLOCK" if reasons else "PASS", reasons)
raise SystemExit(0)
```

```text
BLOCK ["critical cases broke: ['delete']"]
```

Блокируйте по регрессиям на критичных примерах, а не только по среднему.

## Правила набора и судьи

- Пополняйте набор каждым найденным в production сбоем.
- Держите отложенную часть, на которой не настраивают промпт.
- Версионируйте набор, промпт, модель и параметры вместе с результатами.
- Рубрика судьи — конкретные критерии, по одному за вызов.
- Для сравнения двух ответов меняйте их порядок: у судей есть позиционное смещение.
- Не включайте в набор персональные данные без обезличивания.

## Подвохи

- Оптимизация под набор — не то же самое, что улучшение.
- Алиас модели может начать указывать на новую версию между прогонами.
- Кэш ответов экономит деньги, но скрывает нестабильность.
- Ошибки API нельзя молча считать неверными ответами модели — отмечайте отдельно.
- Метрика без стоимости и задержки неполна.

## Вопросы с собеседований

<details><summary>1. Из чего состоит eval?</summary>

Набор, прогон, проверка, метрика, сравнение.

→ [основы](basics.ru.md#набор-и-прогон)

</details>

<details><summary>2. Почему мало средней точности?</summary>

Исправления и поломки могут компенсироваться.

→ [основы](basics.ru.md#сравнение-версий)

</details>

<details><summary>3. Что проверить в самой проверке?</summary>

Не отвергает ли она верные ответы по форме.

→ [основы](basics.ru.md#проверка-тоже-решает)

</details>

<details><summary>4. Зачем срезы?</summary>

Увидеть, где именно хуже.

→ [продвинутая](advanced.ru.md#срезы)

</details>

<details><summary>5. Как быть с сэмплирующей моделью?</summary>

Повторять и учитывать разброс.

→ [продвинутая](advanced.ru.md#нестабильные-ответы)

</details>

<details><summary>6. Что показывает широкий интервал?</summary>

Примеров мало для вывода.

→ [продвинутая](advanced.ru.md#сколько-примеров-нужно)

</details>

<details><summary>7. Как проверить судью?</summary>

Сравнить с разметкой людей.

→ [эксперт](expert.ru.md#llm-судья)

</details>

<details><summary>8. Что такое отложенный набор?</summary>

Примеры, на которых не настраивали.

→ [эксперт](expert.ru.md#правила-набора-и-судьи)

</details>

<details><summary>9. Что такое позиционное смещение судьи?</summary>

Предпочтение ответа по месту.

→ [эксперт](expert.ru.md#правила-набора-и-судьи)

</details>

<details><summary>10. Как учитывать ошибки API?</summary>

Отдельно от качества.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [10 · Оценка качества](../../modules/10-evals/overview.ru.md)
- [02 · Промпт-инжиниринг](../../modules/02-prompt-engineering/overview.ru.md)
- [15 · LLM в production](../../modules/15-production/overview.ru.md)
- [14 · Evals для Claude](../../../claude/modules/14-evals/overview.ru.md)

## Источники

- [Anthropic: define success and build evaluations](https://platform.claude.com/docs/en/test-and-evaluate/develop-tests)
- [OpenAI evals guide](https://platform.openai.com/docs/guides/evals)
- [Judging LLM-as-a-Judge paper](https://arxiv.org/abs/2306.05685)
- [Binomial proportion confidence interval](https://www.itl.nist.gov/div898/handbook/prc/section2/prc241.htm)
