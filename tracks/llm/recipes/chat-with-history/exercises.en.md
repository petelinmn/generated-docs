---
title: "Exercises: A chatbot with history"
lang: en
track: llm
kind: recipe
doc: exercises
slug: chat-with-history
part: 1
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# Exercises: A chatbot with history

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A window by turn count

**Task:** keep the last two pairs and the new question.

**Expected result:** 5 messages.

<details><summary>Hint</summary>

slice from the end.

</details>

<details><summary>Solution</summary>

```python
history = [f"{r}{i}" for i in range(4) for r in ("q", "a")] + ["new"]
print(history[-5:])
```

```text
['q2', 'a2', 'q3', 'a3', 'new']
```

</details>

## 2. An idempotent write

**Task:** prevent storing the same request_id twice.

**Expected result:** one row.

<details><summary>Hint</summary>

`UNIQUE` with `INSERT OR IGNORE`.

</details>

<details><summary>Solution</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE m(request_id TEXT UNIQUE, content TEXT)")
for _ in range(2):
    db.execute("INSERT OR IGNORE INTO m VALUES (?, ?)", ("r1", "hello"))
print(db.execute("SELECT count(*) FROM m").fetchone()[0])
```

```text
1
```

</details>

## 3. Rate limiting

**Task:** allow at most 3 requests per 10 seconds (time is passed in).

**Expected result:** `[True, True, True, False, True]`.

<details><summary>Hint</summary>

keep timestamps.

</details>

<details><summary>Solution</summary>

```python
log = []

def allow(now):
    log[:] = [t for t in log if now - t < 10]
    if len(log) >= 3:
        return False
    log.append(now)
    return True

print([allow(t) for t in (0, 1, 2, 3, 11)])
```

```text
[True, True, True, False, True]
```

</details>
