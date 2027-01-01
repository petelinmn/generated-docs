---
title: "Агенты"
lang: ru
track: llm
kind: module
doc: overview
slug: 08-agents
part: 2
levels: [1, 2, 3, 4]
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-28
---

# Агенты

🌐 **Русский** · [English](overview.en.md)

> Агент — это цикл, в котором модель сама выбирает следующий шаг, вызывает инструменты и смотрит на результат, пока цель не достигнута или не сработал предел.

## Коротко

**Агент** (agent) — система, где модель управляет ходом выполнения: планирует, выбирает действия ([tool use](../05-tool-use/overview.ru.md)), наблюдает результат и решает, что дальше. В отличие от фиксированной цепочки шагов, путь определяет модель. Это гибко, но менее предсказуемо и дороже, поэтому агент нужен только там, где число шагов заранее неизвестно.

## Ключевые идеи

- **Цикл:** решить → действовать → наблюдать → повторить.
- **Предел шагов, времени и денег** обязателен.
- **Планирование:** явный план или пошаговое решение.
- **Память:** рабочий контекст плюс краткие сводки старого.
- **Простое лучше сложного:** фиксированная цепочка надёжнее агента.
- **Защитные механизмы:** права, подтверждения, логи.
- **Мультиагентность** добавляет сложность: нужна, когда роли действительно различаются.

## Минимальный пример

```python
def scripted_planner(goal, observations):
    # stand-in for a model: plan is fixed, next step depends on observations so far
    plan = ["search", "calculate", "finish"]
    return plan[len(observations)] if len(observations) < len(plan) else "finish"

ACTIONS = {
    "search": lambda: "price=40, qty=3",
    "calculate": lambda: str(40 * 3),
    "finish": lambda: "done",
}

def run_agent(goal, max_steps=5):
    observations, trace = [], []
    for step in range(1, max_steps + 1):
        action = scripted_planner(goal, observations)
        result = ACTIONS[action]()
        trace.append((step, action, result))
        if action == "finish":
            return observations, trace
        observations.append(result)
    raise RuntimeError("step limit reached")

obs, trace = run_agent("total cost")
for t in trace:
    print(t)
print("observations:", obs)
```

```text
(1, 'search', 'price=40, qty=3')
(2, 'calculate', '120')
(3, 'finish', 'done')
observations: ['price=40, qty=3', '120']
```

Планировщик-заглушка выбирает шаги по накопленным наблюдениям; цикл завершается действием `finish`. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Шаги известны заранее | фиксированная цепочка |
| Число шагов и их порядок зависят от результатов | агент |
| Критичные необратимые действия | человек в цикле |

- ❌ Не начинайте с агента, если хватит одного вызова модели.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | цикл, планирование, память |
| [2. Продвинутая теория](advanced.ru.md) | паттерны, ограничения, оценка |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 08-agents level 5` |
| 6. Тесты | пока не созданы — `/learn llm 08-agents level 6` |

## Связанные материалы

- Раньше: [05 · Tool use](../05-tool-use/overview.ru.md), [07 · RAG](../07-rag/overview.ru.md)
- В треке Claude: [Агенты](../../../claude/modules/12-agents/overview.ru.md)
- Безопасность: [16 · Безопасность LLM](../16-security/overview.ru.md)
- [Агентные фреймворки](../../libraries/agent-frameworks/overview.ru.md)
- [Рецепт: агент с инструментами](../../recipes/agent-with-tools/overview.ru.md)
- Дальше: [08a · Agentic RAG](../08a-agentic-rag/overview.ru.md), [12a · Harness engineering](../12a-harness-engineering/overview.ru.md)
- [08 · Агенты (.NET AI)](../../../dotnet-ai/modules/08-agents/overview.ru.md)
- [09 · Сценарии из нескольких агентов (.NET AI)](../../../dotnet-ai/modules/09-workflows/overview.ru.md)
