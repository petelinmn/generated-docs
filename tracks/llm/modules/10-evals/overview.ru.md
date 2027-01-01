---
title: "Оценка качества (evals)"
lang: ru
track: llm
kind: module
doc: overview
slug: 10-evals
part: 2
levels: [1, 2, 3, 4]
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-07
---

# Оценка качества (evals)

🌐 **Русский** · [English](overview.en.md)

> Eval превращает «кажется, стало лучше» в число: набор случаев, метрика и порог, по которому можно принимать решения.

## Коротко

**Eval** — повторяемая проверка качества системы на LLM: набор случаев с ожидаемым результатом, способ оценки (строгое сравнение, правила, **LLM-судья**) и сводная метрика. Evals позволяют сравнивать версии промптов и моделей и ловить регрессии до выкладки.

## Ключевые идеи

- **Датасет** — репрезентативные и сложные случаи, включая найденные ошибки.
- **Метрика подбирается под задачу:** точное совпадение, содержание, формат, оценка судьёй.
- **LLM-судья** масштабируется, но имеет смещения и сам требует проверки.
- **Регрессионный порог** блокирует ухудшения.
- **Недетерминизм:** повторяйте прогоны и смотрите разброс.
- **Оценка по компонентам:** поиск, ответ, инструменты — отдельно.
- **Живые данные** пополняют датасет.

## Минимальный пример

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

Строгое совпадение даёт 0.33, проверка вхождения — 0.67: выбор метрики меняет картину. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Меняете промпт или модель | прогнать eval |
| Прототип на один вечер | достаточно нескольких ручных проверок |
| Система в production | регрессионные evals и мониторинг |

- ❌ Не оценивайте систему «на глаз» по паре примеров.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | датасет, метрики, прогон |
| [2. Продвинутая теория](advanced.ru.md) | LLM-судья, регрессии, статистика |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 10-evals level 5` |
| 6. Тесты | пока не созданы — `/learn llm 10-evals level 6` |

## Связанные материалы

- Раньше: [02 · Промпт-инжиниринг](../02-prompt-engineering/overview.ru.md), [07 · RAG](../07-rag/overview.ru.md), [08 · Агенты](../08-agents/overview.ru.md)
- В треке Claude: [Оценка качества](../../../claude/modules/14-evals/overview.ru.md)
- [Рецепт: пайплайн оценки](../../recipes/llm-eval-pipeline/overview.ru.md)
- [Рецепт: извлечение данных](../../recipes/data-extraction/overview.ru.md)
- [10 · Оценка и тесты (.NET AI)](../../../dotnet-ai/modules/10-evaluation-and-testing/overview.ru.md)
