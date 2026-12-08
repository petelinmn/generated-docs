---
title: "OS protection and security: basics"
lang: en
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

# OS protection and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## Why it matters

A bug in one program must not open up the whole machine.

## Unix file permissions

Three classes — owner, group, others — and three rights: read, write, execute. Only one class applies.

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

## Roles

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

## Do not mix data and commands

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

## Beginner mistakes

- ❌ `chmod 777` → ✅ grant the needed rights to the right group.
- ❌ `shell=True` with user input → ✅ an argument list.
- ❌ Allowing whatever is not forbidden → ✅ the opposite.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Linux](../../../linux/overview.en.md)

## Sources

- [Linux man-pages: chmod(2)](https://man7.org/linux/man-pages/man2/chmod.2.html)
- [Python: subprocess — Security Considerations](https://docs.python.org/3/library/subprocess.html#security-considerations)
