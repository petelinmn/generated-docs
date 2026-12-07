---
title: "Упражнения: Агент с инструментами"
lang: ru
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

# Упражнения: Агент с инструментами

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Тайм-аут инструмента

**Задача:** прервите инструмент, работающий дольше 0.1 с.

**Ожидаемый результат:** `timeout`.

<details><summary>Подсказка</summary>

`asyncio.wait_for`.

</details>

<details><summary>Решение</summary>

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

## 2. Белый список расширений

**Задача:** разрешите писать только `.txt` и `.md`.

**Ожидаемый результат:** `[True, False]`.

<details><summary>Подсказка</summary>

`Path.suffix`.

</details>

<details><summary>Решение</summary>

```python
from pathlib import Path

print([Path(n).suffix in {".txt", ".md"} for n in ("a.md", "run.sh")])
```

```text
[True, False]
```

</details>

## 3. Маскирование в журнале

**Задача:** скройте значения ключей `token` и `password`.

**Ожидаемый результат:** `***`.

<details><summary>Подсказка</summary>

перебор словаря.

</details>

<details><summary>Решение</summary>

```python
args = {"user": "ann", "password": "secret"}
print({k: "***" if k in {"token", "password"} else v for k, v in args.items()})
```

```text
{'user': 'ann', 'password': '***'}
```

</details>
