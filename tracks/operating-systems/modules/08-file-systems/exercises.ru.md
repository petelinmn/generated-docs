---
title: "Упражнения: файловые системы"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: файловые системы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Нормализация пути

**Задача:** убери `.`, `..` и пустые компоненты.

**Ожидаемый результат:**

```text
/a/c/d /etc
```

<details><summary>Подсказка</summary>

Стек имён.

</details>

<details><summary>Решение</summary>

```python
def normalize(path):
    parts = []
    for p in path.split("/"):
        if p == "..":
            if parts:
                parts.pop()
        elif p not in ("", "."):
            parts.append(p)
    return "/" + "/".join(parts)

print(normalize("/a/b/../c/./d//"), normalize("/../../etc"))
```

```text
/a/c/d /etc
```

Строковая нормализация не учитывает символические ссылки.

</details>

## 2. 🟡 Не выйти из папки

**Задача:** проверь, что пользовательский путь остаётся внутри базовой папки.

**Ожидаемый результат:**

```text
True False False
```

<details><summary>Подсказка</summary>

`resolve` и `is_relative_to`.

</details>

<details><summary>Решение</summary>

```python
from pathlib import Path
import tempfile

def inside(base, user_path):
    base = Path(base).resolve()
    target = (base / user_path).resolve()
    return target.is_relative_to(base)

with tempfile.TemporaryDirectory() as d:
    print(inside(d, "reports/q1.txt"), inside(d, "../secret"), inside(d, "a/../../secret"))
```

```text
True False False
```

Проверять нужно разрешённый путь, а не строку запроса.

</details>

## 3. 🔴 Восстановление по журналу

**Задача:** примени только зафиксированные транзакции.

**Ожидаемый результат:**

```text
{'x': 1}
```

<details><summary>Подсказка</summary>

Копи изменения до `commit`.

</details>

<details><summary>Решение</summary>

```python
def replay(log):
    data, pending = {}, {}
    for record in log:
        if record[0] == "set":
            _, txn, key, value = record
            pending.setdefault(txn, []).append((key, value))
        elif record[0] == "commit":
            data.update(pending.pop(record[1], []))
    return data

log = [("set", 1, "x", 1), ("set", 2, "y", 2), ("commit", 1), ("set", 2, "x", 9)]
print(replay(log))
```

```text
{'x': 1}
```

Незавершённая транзакция 2 не оставляет следов.

</details>
