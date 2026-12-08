---
title: "Защита и безопасность ОС: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Защита и безопасность ОС: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Ошибка в одной программе не должна открывать всю машину.

## Права файлов Unix

Три класса — владелец, группа, остальные — и три права: чтение, запись, исполнение. Применяется только один класс.

```python
import stat

def allowed(mode, file_uid, file_gid, uid, gids, want):
    if uid == file_uid:
        bits = mode >> 6            # owner class only, even if others have more
    elif file_gid in gids:
        bits = mode >> 3
    else:
        bits = mode
    return bool(bits & {"r": 4, "w": 2, "x": 1}[want])

print(stat.filemode(0o100640))
print(allowed(0o640, 1000, 50, 1000, [], "w"), allowed(0o640, 1000, 50, 2000, [50], "r"),
      allowed(0o640, 1000, 50, 3000, [], "r"))
```

```text
-rw-r-----
True True False
```

## Роли

```python
roles = {"viewer": {"read"}, "editor": {"read", "write"}, "admin": {"read", "write", "delete"}}
users = {"ann": ["editor"], "bob": ["viewer"]}

def can(user, action):
    return any(action in roles[r] for r in users.get(user, []))      # default deny

print(can("ann", "write"), can("bob", "write"), can("eve", "read"))
```

```text
True False False
```

## Не смешивать данные и команды

```python
import subprocess, sys

user_input = "report.txt && echo INJECTED"
code = "import sys; print(len(sys.argv[1:]), sys.argv[1])"

safe = subprocess.run([sys.executable, "-c", code, user_input], capture_output=True, text=True)
print(safe.stdout.strip())          # one argument, nothing is interpreted

unsafe = subprocess.run(f"echo {user_input}", shell=True, capture_output=True, text=True)
print("INJECTED" in unsafe.stdout.split())
```

```text
1 report.txt && echo INJECTED
True
```

## Ошибки новичка

- ❌ `chmod 777` → ✅ выдать нужные права нужной группе.
- ❌ `shell=True` с вводом пользователя → ✅ список аргументов.
- ❌ Разрешать всё, что не запрещено → ✅ наоборот.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Linux](../../../linux/overview.ru.md)

## Источники

- [Linux man-pages: chmod(2)](https://man7.org/linux/man-pages/man2/chmod.2.html)
- [Python: subprocess — Security Considerations](https://docs.python.org/3/library/subprocess.html#security-considerations)
