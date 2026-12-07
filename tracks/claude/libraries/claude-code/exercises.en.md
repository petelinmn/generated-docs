---
title: "Exercises: Claude Code as a tool"
lang: en
track: claude
kind: library
doc: exercises
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Exercises: Claude Code as a tool

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. What a run cost

**Task:** print the number of turns and the cost from a JSON result.

**Expected result:** `4 turns, $0.0210`.

<details><summary>Hint</summary>

the `num_turns` and `total_cost_usd` fields.

</details>

<details><summary>Solution</summary>

```python
import json

stdout = '{"subtype": "success", "num_turns": 4, "total_cost_usd": 0.021, "result": "done"}'
r = json.loads(stdout)
print(f"{r['num_turns']} turns, ${r['total_cost_usd']:.4f}")
```

```text
4 turns, $0.0210
```

</details>

## 2. Refuse dangerous flags

**Task:** write a check that a CI command does not disable permissions.

**Expected result:** `True False`.

<details><summary>Hint</summary>

look for both spellings.

</details>

<details><summary>Solution</summary>

```python
def safe(argv):
    return not ({"--dangerously-skip-permissions", "bypassPermissions"} & set(argv))

print(safe(["claude", "-p", "x", "--permission-mode", "dontAsk"]),
      safe(["claude", "-p", "x", "--permission-mode", "bypassPermissions"]))
```

```text
True False
```

</details>

## 3. stream-json events

**Task:** count event types in line-delimited JSON.

**Expected result:** `assistant` is 2.

<details><summary>Hint</summary>

`collections.Counter`.

</details>

<details><summary>Solution</summary>

```python
import json
from collections import Counter

lines = ['{"type": "system"}', '{"type": "assistant"}', '{"type": "user"}', '{"type": "assistant"}', '{"type": "result"}']
print(Counter(json.loads(line)["type"] for line in lines)["assistant"])
```

```text
2
```

</details>
