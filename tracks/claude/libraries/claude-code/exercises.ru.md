---
title: "Упражнения: Claude Code как инструмент"
lang: ru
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

# Упражнения: Claude Code как инструмент

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Сколько стоил запуск

**Задача:** из JSON-результата выведите число ходов и стоимость.

**Ожидаемый результат:** `4 turns, $0.0210`.

<details><summary>Подсказка</summary>

поля `num_turns`, `total_cost_usd`.

</details>

<details><summary>Решение</summary>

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

## 2. Запрет опасных флагов

**Задача:** напишите проверку, что команда CI не отключает разрешения.

**Ожидаемый результат:** `True False`.

<details><summary>Подсказка</summary>

ищите оба варианта записи.

</details>

<details><summary>Решение</summary>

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

## 3. События stream-json

**Задача:** подсчитайте типы событий в построчном JSON.

**Ожидаемый результат:** `assistant` — 2.

<details><summary>Подсказка</summary>

`collections.Counter`.

</details>

<details><summary>Решение</summary>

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
