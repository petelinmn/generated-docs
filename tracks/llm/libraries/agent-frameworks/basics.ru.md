---
title: "Агентные фреймворки: базовая теория"
lang: ru
track: llm
kind: library
doc: basics
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Агентные фреймворки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Прежде чем выбирать фреймворк, один раз напишите цикл сами.

## Цикл целиком

```python
# loop.py
def run(model, tools, task, max_steps=5):
    messages = [{"role": "user", "content": task}]
    for _ in range(max_steps):
        reply = model(messages)
        if "answer" in reply:
            return reply["answer"], messages
        result = tools[reply["tool"]](**reply["args"])
        messages.append({"role": "tool", "name": reply["tool"], "content": result})
    raise RuntimeError("step limit")
```

```python
# stub.py
def model(messages):
    """Stands for an LLM: looks up the price, then multiplies it, then answers."""
    done = [m for m in messages if m["role"] == "tool"]
    if not done:
        return {"tool": "price", "args": {"item": "pen"}}
    if len(done) == 1:
        return {"tool": "multiply", "args": {"a": done[0]["content"], "b": 3}}
    return {"answer": f"3 pens cost {done[1]['content']}"}


TOOLS = {"price": lambda item: {"pen": 2}[item], "multiply": lambda a, b: a * b}
```

```python
from loop import run
from stub import TOOLS, model

answer, messages = run(model, TOOLS, "How much are 3 pens?")
print(answer)
print([m.get("name", m["role"]) for m in messages])
```

```text
3 pens cost 6
['user', 'price', 'multiply']
```

## Что добавляет фреймворк

| Возможность | Зачем |
|---|---|
| Описание инструментов из типов | меньше ручных схем |
| Checkpoint состояния | возобновление после сбоя или паузы |
| Human-in-the-loop | подтверждение действий |
| Граф или workflow | предсказуемые переходы |
| Трассировка | видеть каждый шаг и его цену |
| Несколько агентов | разделение ролей и контекста |

## Основные фреймворки

| Фреймворк | Акцент |
|---|---|
| LangGraph | графы с состоянием и паузами |
| Pydantic AI | типизированные агенты на Python |
| OpenAI Agents SDK | лёгкий цикл, передача управления между агентами |
| Claude Agent SDK | цикл и инструменты Claude Code |
| Microsoft Agent Framework | .NET и Python, преемник AutoGen и Semantic Kernel |
| LlamaIndex | агенты вокруг поиска по данным |

> ⚠️ Проверить: фреймворки не устанавливались и не запускались; их возможности и названия быстро меняются — сверяйтесь с документацией перед выбором.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
