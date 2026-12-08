---
title: "OS protection and security: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# OS protection and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Access models

DAC: the owner hands out rights. MAC: the system sets rules the owner cannot override. A Bell–LaPadula style label example:

```python
LEVELS = {"public": 0, "internal": 1, "secret": 2}

def read_ok(subject, obj):
    return LEVELS[subject] >= LEVELS[obj]          # no read up

def write_ok(subject, obj):
    return LEVELS[subject] <= LEVELS[obj]          # no write down

print(read_ok("secret", "public"), write_ok("secret", "public"), write_ok("public", "secret"))
```

```text
True False True
```

## Privileges

Do the privileged step first, then drop rights.

```python
class Process:
    def __init__(self):
        self.privileges = {"bind_low_port", "read_all", "change_user"}

    def drop(self, *keep):
        self.privileges &= set(keep)           # privileges can only shrink

p = Process()
socket = "bound :80" if "bind_low_port" in p.privileges else None
p.drop()                                        # do the privileged step first, then give it all up
print(socket, p.privileges)
```

```text
bound :80 set()
```

## Sandboxing

A process is allowed only the system calls it needs.

```python
ALLOWED = {"read", "write", "exit"}

def run(syscalls):
    for call in syscalls:
        if call not in ALLOWED:
            return f"killed on {call}"
    return "exited normally"

print(run(["read", "write", "exit"]))
print(run(["read", "execve", "exit"]))
```

```text
exited normally
killed on execve
```

## Secrets

```python
import hashlib, hmac, secrets, os

token = secrets.token_urlsafe(32)
print(len(token) >= 40, token != secrets.token_urlsafe(32))

salt = os.urandom(16)
stored = hashlib.scrypt(b"correct horse", salt=salt, n=2**14, r=8, p=1)
attempt = hashlib.scrypt(b"correct horse", salt=salt, n=2**14, r=8, p=1)
print(hmac.compare_digest(stored, attempt))
```

```text
True True
True
```

## Best practices

- A separate unprivileged user per service.
- Audit privileged actions.
- Timely kernel and package updates.

## Common mistakes

- ❌ Secrets in code or images → ✅ a secret manager.
- ❌ A predictable temp file name → ✅ `mkstemp`.

## Comparison with other tracks

Windows uses ACLs with allow and deny entries; [Kubernetes](../../../kubernetes/overview.en.md) uses RBAC.

## Related materials

- Next: [expert theory](expert.en.md)
- [Containers and isolation](../10-virtualization/overview.en.md)

## Sources

- [Linux man-pages: capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [Python: secrets](https://docs.python.org/3/library/secrets.html)
- [Microsoft: Access Control Lists](https://learn.microsoft.com/en-us/windows/win32/secauthz/access-control-lists)
