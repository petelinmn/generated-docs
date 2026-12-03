---
title: "Агенты: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-03
---

# Агенты: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 05](../05-tool-use/overview.ru.md). Модель в примерах — сценарная заглушка; код запускался на Python 3.15.

## Цикл агента

1. Модель получает цель и накопленные наблюдения.
2. Выбирает действие: вызвать инструмент или завершить.
3. Код выполняет действие и добавляет результат в наблюдения.
4. Повтор до завершения или предела.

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

Трассировка (`trace`) показывает каждый шаг: её сохраняют в логах, это главный инструмент отладки.

## Планирование

Два приёма: сначала составить план и выполнять его (с пересмотром при неудаче) или решать по шагу, глядя на результат. План проще проверять, пошаговый подход гибче.

## Память

Рабочая память — это контекст ([модуль 01](../01-how-llms-work/basics.ru.md#окно-контекста)). Когда он растёт, старые ходы заменяют сводкой:

```python
def compact(messages, keep_last, summarize):
    # long-term memory by summarizing old turns; recent turns stay verbatim
    if len(messages) <= keep_last:
        return messages
    old, recent = messages[:-keep_last], messages[-keep_last:]
    return [{"role": "system", "content": "Summary: " + summarize(old)}] + recent

history = [{"role": "user", "content": f"msg {i}"} for i in range(1, 7)]
short = compact(history, 2, lambda old: f"{len(old)} earlier messages")
for m in short:
    print(m["role"], "|", m["content"])
print(len(history), "->", len(short))
```

```text
system | Summary: 4 earlier messages
user | msg 5
user | msg 6
6 -> 3
```

Шесть сообщений стали тремя: сводка и два последних. Что сводка потеряла, то потеряно для модели.

## Типичные ошибки новичков

- ❌ Агент там, где хватило бы цепочки → ✅ простое решение.
- ❌ Нет предела шагов → ✅ лимит.
- ❌ Нет трассировки → ✅ логировать шаги.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [07 · RAG](../07-rag/overview.ru.md)

## Источники

- [Building effective agents — Anthropic](https://www.anthropic.com/engineering/building-effective-agents)
- [ReAct: Synergizing Reasoning and Acting in Language Models (Yao et al., 2022)](https://arxiv.org/abs/2210.03629)
