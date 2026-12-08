---
title: "OS protection and security"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 11-security
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# OS protection and security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The OS decides who may do what. Users and permissions, roles and labels, privileges, process isolation and memory protection form several layers. The main principle is least privilege: each program gets only what it cannot work without.

## Key ideas

- Authentication is who you are, authorization what you may do.
- DAC, MAC and RBAC are different access models.
- Least privilege and default deny.
- Granted privileges should be droppable.
- Memory protection makes exploiting bugs harder.
- Input must never become commands.

## Minimal example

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

## When to use and when not

- ✅ Deploying services and configuring permissions.
- ✅ Running external programs and handling user files.
- ❌ OS permissions do not replace checks inside the application.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | users, permissions, default deny |
| [2. Advanced](advanced.en.md) | access models, privileges, isolation |
| [3. Expert](expert.en.md) | memory protection, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 11-security level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 11-security level 6` |

## Related materials

- Prerequisites: [01 · What an OS does](../01-os-structure/overview.en.md), [08 · File systems](../08-file-systems/overview.en.md)
- Next: [the track roadmap](../../overview.en.md)
- Nearby: [cryptography](../../../cryptography/overview.en.md), [password storage](../../../cryptography/modules/04-password-storage/overview.en.md)
