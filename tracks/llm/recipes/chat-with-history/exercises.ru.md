---
title: "Упражнения: Чат-бот с историей"
lang: ru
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

# Упражнения: Чат-бот с историей

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Окно по числу ходов

**Задача:** оставьте последние две пары и новый вопрос.

**Ожидаемый результат:** 5 сообщений.

<details><summary>Подсказка</summary>

срез с конца.

</details>

<details><summary>Решение</summary>

```python
history = [f"{r}{i}" for i in range(4) for r in ("q", "a")] + ["new"]
print(history[-5:])
```

```text
['q2', 'a2', 'q3', 'a3', 'new']
```

</details>

## 2. Идемпотентная запись

**Задача:** не дайте записать реплику с тем же request_id дважды.

**Ожидаемый результат:** одна строка.

<details><summary>Подсказка</summary>

`UNIQUE` и `INSERT OR IGNORE`.

</details>

<details><summary>Решение</summary>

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

## 3. Ограничение частоты

**Задача:** пропустите не более 3 запросов в окне 10 секунд (время передаётся числом).

**Ожидаемый результат:** `[True, True, True, False, True]`.

<details><summary>Подсказка</summary>

храните отметки времени.

</details>

<details><summary>Решение</summary>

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
