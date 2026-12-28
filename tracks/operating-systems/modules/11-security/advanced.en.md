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
updated: 2026-12-28
---

# OS protection and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Access models

DAC: the owner hands out rights. MAC: the system sets rules the owner cannot override. A Bell–LaPadula style label example:

Levels: `public` < `internal` < `secret`. The rules are "no read up" and "no write down":

| Subject | Object | Read | Write |
|---|---|---|---|
| `secret` | `public` | yes | no |
| `public` | `secret` | no | yes |

## Privileges

Do the privileged step first, then drop rights.

```mermaid
flowchart LR
    S["start with privileges: port below 1024, read everything, change user"] --> B["bind port 80"] --> D["drop all privileges"] --> W["serve requests without rights"]
```

The set of privileges can only shrink: after dropping they cannot be regained, while the open socket keeps working.

## Sandboxing

A process is allowed only the system calls it needs.

`read`, `write`, `exit` are allowed:

| Calls of the process | Result |
|---|---|
| `read`, `write`, `exit` | normal exit |
| `read`, `execve`, … | the process is killed on `execve` |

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
