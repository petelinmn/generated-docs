---
title: "Упражнения: защита и безопасность ОС"
lang: ru
track: operating-systems
kind: module
doc: exercises
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: защита и безопасность ОС

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Права в восьмеричной форме

**Задача:** преобразуй `rwxr-xr-x` в число.

**Ожидаемый результат:**

```text
0o755 0o600
```

<details><summary>Подсказка</summary>

Каждый символ — один бит.

</details>

<details><summary>Решение</summary>

```python
def to_octal(symbolic):
    value = 0
    for i, ch in enumerate(symbolic):
        value = value << 1 | (ch != "-")
    return oct(value)

print(to_octal("rwxr-xr-x"), to_octal("rw-------"))
```

```text
0o755 0o600
```

Группы по три бита и дают восьмеричные цифры.

</details>

## 2. 🟡 Список доступа

**Задача:** реализуй проверку с приоритетом запрета.

**Ожидаемый результат:**

```text
True False False
```

<details><summary>Подсказка</summary>

Нет совпадений — тоже отказ.

</details>

<details><summary>Решение</summary>

```python
def check(acl, user, groups, action):
    matches = [effect for who, act, effect in acl if act == action and who in {user, *groups}]
    return "deny" not in matches and "allow" in matches          # explicit deny wins

acl = [("devs", "read", "allow"), ("devs", "write", "allow"), ("intern", "write", "deny")]
print(check(acl, "intern", ["devs"], "read"), check(acl, "intern", ["devs"], "write"),
      check(acl, "guest", [], "read"))
```

```text
True False False
```

Реальные системы имеют более тонкие правила порядка записей.

</details>

## 3. 🔴 Безопасное открытие

**Задача:** разреши только файлы внутри базовой папки.

**Ожидаемый результат:**

```text
fine
outside the allowed directory
```

<details><summary>Подсказка</summary>

Сравнивай разрешённые пути.

</details>

<details><summary>Решение</summary>

```python
from pathlib import Path
import tempfile

def open_user_file(base, name):
    base = Path(base).resolve()
    target = (base / name).resolve()
    if not target.is_relative_to(base):
        raise PermissionError("outside the allowed directory")
    return target.read_text()

with tempfile.TemporaryDirectory() as d:
    Path(d, "ok.txt").write_text("fine")
    print(open_user_file(d, "ok.txt"))
    try:
        open_user_file(d, "../ok.txt")
    except PermissionError as e:
        print(e)
```

```text
fine
outside the allowed directory
```

Если атакующий может менять сами каталоги, нужна ещё защита от подмены между проверкой и открытием.

</details>
