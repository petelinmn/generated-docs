---
title: "Evals: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Evals: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## LLM-судья

Для свободного текста модель-судья оценивает ответ по рубрике (шкала, критерии). Это дёшево и масштабируемо, но у судей есть смещения: предпочтение длинных ответов, первой позиции, собственного стиля. Проверка позиционного смещения — запустить сравнение дважды с обменом местами:

```python
def judge_longer(question, a, b):
    # stand-in judge that prefers the longer text (a known bias of real judges)
    return "A" if len(a) >= len(b) else "B"

def judge_first(question, a, b):
    # stand-in judge with position bias: always picks the first answer
    return "A"

def compare(judge, question, a, b):
    # run twice with swapped positions; disagreement exposes position bias
    w1 = a if judge(question, a, b) == "A" else b
    w2 = b if judge(question, b, a) == "A" else a
    return w1 if w1 == w2 else "inconsistent"

print(compare(judge_longer, "q", "short", "a much longer answer"))
print(compare(judge_first, "q", "short", "a much longer answer"))
```

```text
a much longer answer
inconsistent
```

Судья-«длиннее» согласован, но предвзят к длине; судья «всегда первый» даёт `inconsistent`. Это заглушки, а не реальные судьи; суть — приём проверки. Рубрику делайте конкретной, откалибруйте судью на примерах, оценённых людьми, и сверяйте согласие.

## Регрессионные пороги

Сохраняйте метрики базовой версии и блокируйте изменения, ухудшающие их больше допуска:

```python
def regression_gate(baseline, candidate, max_drop=0.02):
    # fail the build if any metric drops by more than max_drop
    problems = []
    for metric, base in baseline.items():
        drop = base - candidate.get(metric, 0.0)
        if drop > max_drop:
            problems.append(f"{metric}: {base:.2f} -> {candidate.get(metric, 0.0):.2f}")
    return problems

base = {"exact": 0.80, "format_ok": 0.95}
print(regression_gate(base, {"exact": 0.79, "format_ok": 0.96}))
print(regression_gate(base, {"exact": 0.70, "format_ok": 0.96}))
print(regression_gate(base, {"exact": 0.80}))
```

```text
[]
['exact: 0.80 -> 0.70']
['format_ok: 0.95 -> 0.00']
```

Падение `exact` с 0.80 до 0.70 пойман; отсутствующая метрика посчитана как 0 и тоже ловится, что намеренно строго.

## Статистика

Маленький набор даёт шумную оценку: разница в 1–2 случая может быть случайной. Повторяйте прогоны с недетерминированной моделью ([модуль 01](../01-how-llms-work/advanced.ru.md#недетерминизм)), смотрите разброс, не принимайте решения по различию меньше шума.

## Оценка по компонентам

Для RAG отдельно recall поиска и верность ответа ([модуль 07](../07-rag/advanced.ru.md#оценка-поиска)); для агентов — траектория ([модуль 08](../08-agents/advanced.ru.md#оценка)). Так видно, какой узел сломан.

## Лучшие практики

- Версионировать датасет вместе с промптами.
- Каждую найденную ошибку превращать в случай.
- Держать отложенный набор.
- Запускать evals в CI.

## Частые ошибки

- ❌ Доверять судье без калибровки → ✅ сверка с людьми.
- ❌ Решения по разнице в один случай → ✅ учитывать шум.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Judging LLM-as-a-Judge with MT-Bench and Chatbot Arena (Zheng et al., 2023)](https://arxiv.org/abs/2306.05685)
- [Create strong empirical evaluations — Anthropic](https://docs.anthropic.com/en/docs/test-and-evaluate/develop-tests)
