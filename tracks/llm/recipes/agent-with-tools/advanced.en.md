---
title: "An agent with tools: advanced"
lang: en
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

# An agent with tools: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Rights, limits and tests.

## Approving changes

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

By default `approve` refuses: a forgotten argument does not open writing.

## Limits and unknown tools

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

## Tests without a model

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

You test your code: that errors reach the model and forbidden things do not run. The quality of the model's decisions is checked separately (evals).

## Related materials

- [Expert theory](expert.en.md)
- [08 · Agents](../../modules/08-agents/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [Agent frameworks](../../libraries/agent-frameworks/overview.en.md)
- [A tool agent with Claude](../../../claude/recipes/tool-agent/overview.en.md)

## Sources

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents)
- [Writing tools for agents](https://www.anthropic.com/engineering/writing-tools-for-agents)
- [OWASP Top 10 for LLM applications](https://genai.owasp.org/llm-top-10/)
- [Python ast](https://docs.python.org/3/library/ast.html)
- [pathlib.is_relative_to](https://docs.python.org/3/library/pathlib.html#pathlib.PurePath.is_relative_to)
