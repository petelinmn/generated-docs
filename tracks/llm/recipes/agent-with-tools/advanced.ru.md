---
title: "Агент с инструментами: продвинутая теория"
lang: ru
track: llm
kind: recipe
doc: advanced
slug: agent-with-tools
part: 2
tags: [agents, tool-use, sandbox, path-traversal, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Агент с инструментами: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Подтверждение изменений

```python
import prep
from agent import run
from script import scripted
from pathlib import Path

steps = ({"tool": "write_file", "args": {"name": "order.txt", "content": "3 books"}}, {"answer": "done"})
for decision in (False, True):
    answer, log = run(scripted(*steps), "Order books", approve=lambda n, a: decision)
    print(decision, log, Path("workspace/order.txt").exists())
```

```text
False [{'tool': 'write_file', 'ok': False}] False
True [{'tool': 'write_file', 'ok': True}] True
```

По умолчанию `approve` отказывает: забытый параметр не открывает запись.

## Лимиты и неизвестные инструменты

```python
import prep
from agent import run

answer, log = run(lambda messages: {"tool": "search", "args": {"word": "pen"}}, "loop", max_steps=3)
print(answer, len(log))
answer, log = run(lambda m: {"answer": "ok"} if len(m) > 2 else {"tool": "delete_all", "args": {}}, "x")
print(answer, log)
```

```text
stopped: step limit 3
ok [{'tool': 'delete_all', 'ok': False}]
```

## Тесты без модели

```python
import prep
from agent import run
from script import scripted


def test_error_reaches_the_model():
    seen = []

    def model(messages):
        seen.append(messages[-1])
        return {"answer": "x"} if len(seen) > 1 else {"tool": "read_file", "args": {"name": "missing.txt"}}

    run(model, "read it")
    assert seen[1]["error"] and "FileNotFoundError" in seen[1]["content"]


def test_write_is_rejected_by_default():
    _, log = run(scripted({"tool": "write_file", "args": {"name": "a", "content": "b"}}, {"answer": "x"}), "t")
    assert log == [{"tool": "write_file", "ok": False}]


for test in (test_error_reaches_the_model, test_write_is_rejected_by_default):
    test()
    print(test.__name__, "passed")
```

```text
test_error_reaches_the_model passed
test_write_is_rejected_by_default passed
```

Тестируется ваш код: что ошибки доходят до модели и что запрещённое не выполняется. Качество решений модели проверяют отдельно (evals).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [08 · Агенты](../../modules/08-agents/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [Агентные фреймворки](../../libraries/agent-frameworks/overview.ru.md)
- [Агент с инструментами на Claude](../../../claude/recipes/tool-agent/overview.ru.md)

## Источники

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents)
- [Writing tools for agents](https://www.anthropic.com/engineering/writing-tools-for-agents)
- [OWASP Top 10 for LLM applications](https://genai.owasp.org/llm-top-10/)
- [Python ast](https://docs.python.org/3/library/ast.html)
- [pathlib.is_relative_to](https://docs.python.org/3/library/pathlib.html#pathlib.PurePath.is_relative_to)
