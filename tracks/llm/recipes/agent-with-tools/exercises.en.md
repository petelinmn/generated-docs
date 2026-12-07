---
title: "Exercises: An agent with tools"
lang: en
track: llm
kind: recipe
doc: exercises
slug: agent-with-tools
part: 2
tags: [agents, tool-use, sandbox, path-traversal, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Exercises: An agent with tools

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A tool timeout

**Task:** abort a tool running longer than 0.1 s.

**Expected result:** `timeout`.

<details><summary>Hint</summary>

`asyncio.wait_for`.

</details>

<details><summary>Solution</summary>

```python
import asyncio

async def main():
    try:
        await asyncio.wait_for(asyncio.sleep(1), 0.1)
    except TimeoutError:
        print("timeout")

asyncio.run(main())
```

```text
timeout
```

</details>

## 2. An extension allow list

**Task:** allow writing only `.txt` and `.md`.

**Expected result:** `[True, False]`.

<details><summary>Hint</summary>

`Path.suffix`.

</details>

<details><summary>Solution</summary>

```python
from pathlib import Path

print([Path(n).suffix in {".txt", ".md"} for n in ("a.md", "run.sh")])
```

```text
[True, False]
```

</details>

## 3. Masking in the log

**Task:** hide the values of `token` and `password` keys.

**Expected result:** `***`.

<details><summary>Hint</summary>

iterate the dict.

</details>

<details><summary>Solution</summary>

```python
args = {"user": "ann", "password": "secret"}
print({k: "***" if k in {"token", "password"} else v for k, v in args.items()})
```

```text
{'user': 'ann', 'password': '***'}
```

</details>
