---
title: "An agent with tools: basics"
lang: en
track: llm
kind: recipe
doc: basics
slug: agent-with-tools
part: 2
tags: [agents, tool-use, sandbox, path-traversal, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# An agent with tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Tools first: each must be safe on its own.

## A calculator without eval

```python
# calc.py
import ast
import operator

OPS = {ast.Add: operator.add, ast.Sub: operator.sub, ast.Mult: operator.mul, ast.Div: operator.truediv,
       ast.USub: operator.neg}


def calculate(expression: str) -> float:
    """Arithmetic only: never eval() a string written by a model."""
    if len(expression) > 100:
        raise ValueError("expression too long")

    def walk(node):
        if isinstance(node, ast.Constant) and type(node.value) in (int, float):
            return node.value
        if isinstance(node, ast.BinOp) and type(node.op) in OPS:
            return OPS[type(node.op)](walk(node.left), walk(node.right))
        if isinstance(node, ast.UnaryOp) and type(node.op) in OPS:
            return OPS[type(node.op)](walk(node.operand))
        raise ValueError(f"not allowed: {type(node).__name__}")

    return walk(ast.parse(expression, mode="eval").body)
```

```python
from calc import calculate

print(calculate("3 * (2 + 4) / 2"))
for bad in ("__import__('os').system('id')", "2 ** 100000000", "x + 1"):
    try:
        calculate(bad)
    except ValueError as e:
        print(bad, "->", e)
```

```text
9.0
__import__('os').system('id') -> not allowed: Call
2 ** 100000000 -> not allowed: BinOp
x + 1 -> not allowed: Name
```

Only the listed node types are allowed. Power is deliberately absent: `2 ** 100000000` would hog the CPU and memory.

## Files in a sandbox

```python
# files.py
from pathlib import Path

ROOT = Path("workspace").resolve()


def safe_path(name: str) -> Path:
    path = (ROOT / name).resolve()
    if not path.is_relative_to(ROOT):
        raise PermissionError(f"{name} is outside the workspace")
    return path


def read_file(name: str) -> str:
    return safe_path(name).read_text(encoding="utf-8")[:2000]


def write_file(name: str, content: str) -> str:
    safe_path(name).write_text(content, encoding="utf-8")
    return f"wrote {len(content)} characters"


def search(word: str) -> list[str]:
    return sorted(p.name for p in ROOT.glob("*.txt") if word.lower() in p.read_text(encoding="utf-8").lower())
```

```python
import prep
from files import read_file, search

print(search("pen"))
print(read_file("prices.txt").splitlines())
for bad in ("../secret.txt", "/etc/passwd"):
    try:
        read_file(bad)
    except PermissionError as e:
        print("PermissionError:", e)
```

```text
['notes.txt', 'prices.txt']
['pen 2', 'book 15']
PermissionError: ../secret.txt is outside the workspace
PermissionError: /etc/passwd is outside the workspace
```

`resolve()` expands `..` and symbolic links before the check. A string check (`startswith`) would let through a sibling directory with a similar name.

## The loop

```python
# agent.py
import json

from calc import calculate
from files import read_file, search, write_file

TOOLS = {"calculate": calculate, "read_file": read_file, "write_file": write_file, "search": search}
NEEDS_APPROVAL = {"write_file"}


def call(name, args, approve, log):
    try:
        if name not in TOOLS:
            raise KeyError(f"unknown tool {name}")
        if name in NEEDS_APPROVAL and not approve(name, args):
            raise PermissionError("rejected by the user")
        result, ok = TOOLS[name](**args), True
    except Exception as e:
        result, ok = f"{type(e).__name__}: {e}", False
    log.append({"tool": name, "ok": ok})
    return {"role": "tool", "name": name, "content": json.dumps(result), "error": not ok}


def run(model, task, approve=lambda n, a: False, max_steps=6):
    messages, log = [{"role": "user", "content": task}], []
    for _ in range(max_steps):
        reply = model(messages)
        if "answer" in reply:
            return reply["answer"], log
        messages.append({"role": "assistant", "call": reply})
        messages.append(call(reply["tool"], reply["args"], approve, log))
    return "stopped: step limit", log
```

```python
# script.py
def scripted(*replies):
    """A model that follows a script: the loop is tested without any API."""
    queue = list(replies)
    return lambda messages: queue.pop(0)
```

```python
import prep
from agent import run
from script import scripted

model = scripted({"tool": "search", "args": {"word": "book"}},
                 {"tool": "read_file", "args": {"name": "prices.txt"}},
                 {"tool": "calculate", "args": {"expression": "15 * 3"}},
                 {"answer": "Three books cost 45."})
answer, log = run(model, "How much are three books?")
print(answer)
for entry in log:
    print(entry)
```

```text
Three books cost 45.
{'tool': 'search', 'ok': True}
{'tool': 'read_file', 'ok': True}
{'tool': 'calculate', 'ok': True}
```

## Related materials

- [Advanced theory](advanced.en.md)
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
