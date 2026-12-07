---
title: "Агентные фреймворки: продвинутая теория"
lang: ru
track: llm
kind: library
doc: advanced
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Агентные фреймворки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Пауза и возобновление

```python
import json
from pathlib import Path
from stub import TOOLS, model

NEEDS_APPROVAL = {"multiply"}


def advance(path, approved=False):
    """One run: continue from the saved state until the answer or a pause."""
    state = json.loads(path.read_text()) if path.exists() else {"messages": [{"role": "user", "content": "3 pens?"}]}
    for _ in range(10):
        reply = state.pop("pending", None) or model(state["messages"])
        if "answer" in reply:
            return reply["answer"]
        if reply["tool"] in NEEDS_APPROVAL and not approved:
            state["pending"] = reply
            path.write_text(json.dumps(state))
            return f"paused: approve {reply['tool']}{reply['args']}"
        approved = False
        result = TOOLS[reply["tool"]](**reply["args"])
        state["messages"].append({"role": "tool", "name": reply["tool"], "content": result})
        path.write_text(json.dumps(state))


path = Path("state.json")
print(advance(path))
print(advance(path, approved=True))     # could be another process, hours later
```

```text
paused: approve multiply{'a': 2, 'b': 3}
3 pens cost 6
```

Состояние в файле позволяет остановиться перед опасным действием и продолжить позже. Фреймворки делают это с БД и версиями состояния.

## Граф вместо свободного выбора

```python
def classify(state):
    state["kind"] = "refund" if "money" in state["text"] else "other"
    return "refund" if state["kind"] == "refund" else "fallback"


def refund(state):
    state["answer"] = "Refund request created."
    return None


def fallback(state):
    state["answer"] = "A person will reply."
    return None


NODES = {"classify": classify, "refund": refund, "fallback": fallback}


def run(text):
    state, node, trace = {"text": text}, "classify", []
    while node:
        trace.append(node)
        node = NODES[node](state)
    return trace, state["answer"]


print(run("I want my money back"))
print(run("hello"))
```

```text
(['classify', 'refund'], 'Refund request created.')
(['classify', 'fallback'], 'A person will reply.')
```

Переходы заданы кодом: модель (здесь — правило) решает только внутри узла. Такой путь легко тестировать.

## Несколько агентов

```python
def billing(task):
    return f"billing agent handles: {task}"


def support(task):
    return f"support agent handles: {task}"


def route(task):          # a real router would ask a model for the agent name
    agent = billing if "invoice" in task else support
    return agent(task)


print(route("invoice is wrong"))
print(route("app crashes"))
```

```text
billing agent handles: invoice is wrong
support agent handles: app crashes
```

Паттерны: маршрутизатор, оркестратор с исполнителями, цепочка, передача управления. Каждый агент добавляет вызовы модели и точки отказа.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [08 · Агенты](../../modules/08-agents/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)
- [Агент с инструментами](../../recipes/agent-with-tools/overview.ru.md)
- [Claude Agent SDK](../../../claude/libraries/agent-sdk/overview.ru.md)

## Источники

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents)
- [LangGraph](https://docs.langchain.com/oss/python/langgraph/overview)
- [Pydantic AI](https://ai.pydantic.dev/)
- [OpenAI Agents SDK](https://openai.github.io/openai-agents-python/)
- [Claude Agent SDK](https://platform.claude.com/docs/en/agent-sdk/overview)
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview)
