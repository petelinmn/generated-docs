---
title: "OS protection and security: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# OS protection and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Reference monitor.** Every access passes through a kernel check that cannot be bypassed or tampered with and is small enough to analyse.

**Memory protection:** non-executable data (NX/DEP), address randomization (ASLR), stack canaries, shadow stacks and control-flow target checks.

**setuid:** a program runs with the file owner's rights — a powerful and dangerous mechanism.

## Reference

| Model | Who decides | Example |
|---|---|---|
| DAC | object owner | Unix permissions, ACLs |
| MAC | system policy | SELinux, AppArmor |
| RBAC | roles | Kubernetes, databases |
| ABAC | attributes and conditions | cloud policies |
| capabilities | holder of a reference | descriptors, tokens |

| Protection | Against |
|---|---|
| NX | executing injected data |
| ASLR | guessing addresses |
| canary | overwriting the return address |
| CFI, shadow stack | hijacking control flow |
| seccomp | unnecessary system calls |

## Gotchas

### The owner does not inherit others' rights

```python
def mode_check(mode, is_owner):
    bits = mode >> 6 if is_owner else mode
    return bool(bits & 4)

print(mode_check(0o044, is_owner=True), mode_check(0o044, is_owner=False))
```

```text
False True
```

### Environment variables are inherited

```python
import os, subprocess, sys

os.environ["API_KEY"] = "s3cret"
show = "import os; print(os.environ.get('API_KEY'))"
inherited = subprocess.run([sys.executable, "-c", show], capture_output=True, text=True).stdout.strip()
clean = {k: v for k, v in os.environ.items() if k != "API_KEY"}
filtered = subprocess.run([sys.executable, "-c", show], capture_output=True, text=True, env=clean).stdout.strip()
print(inherited, filtered)
```

```text
s3cret None
```

### The confused deputy

```python
FILES = {"/home/ann/report": "ann", "/etc/passwd": "root"}

def backup_service(requester, path, check_requester):
    if check_requester and FILES[path] != requester:
        return "denied"
    return f"copied {path}"                 # the service itself may read everything

print(backup_service("ann", "/etc/passwd", False))
print(backup_service("ann", "/etc/passwd", True))
```

```text
copied /etc/passwd
denied
```

A privileged service must check the requester's rights, not its own.

### Create without clobbering

```python
import os, tempfile

fd, path = tempfile.mkstemp()               # unique name, created atomically
try:
    try:
        os.open(path, os.O_CREAT | os.O_EXCL)       # refuses to reuse an existing file
    except FileExistsError:
        print("exists, not overwritten")
finally:
    os.close(fd)
    os.remove(path)
```

```text
exists, not overwritten
```

## Trade-offs and alternatives

- **Strictness or convenience:** narrower rights mean more configuration.
- **Roles or attributes:** roles are easier to audit, attributes more flexible.
- **Protections or performance:** most are cheap and should stay on.

## Interview questions

**1. Authentication vs authorization?**

<details><summary>Answer</summary>

Verifying identity versus verifying rights.

</details>

**2. What is least privilege?**

<details><summary>Answer</summary>

Only the rights needed, only for as long as needed.

</details>

**3. What does `750` mean?**

<details><summary>Answer</summary>

Owner everything, group read and execute, others nothing.

</details>

**4. What does `x` on a directory mean?**

<details><summary>Answer</summary>

The right to traverse it and access entries by name.

</details>

**5. What is setuid?**

<details><summary>Answer</summary>

Running with the file owner as effective user.

</details>

**6. DAC vs MAC?**

<details><summary>Answer</summary>

Under MAC the owner cannot weaken the policy.

</details>

**7. What is a confused deputy?**

<details><summary>Answer</summary>

A privileged program is tricked into acting for a less privileged party.

</details>

**8. Why salt passwords?**

<details><summary>Answer</summary>

Equal passwords get different hashes, rainbow tables are useless.

</details>

**9. What does ASLR give?**

<details><summary>Answer</summary>

Addresses are unpredictable between runs.

</details>

**10. How do you handle input going into a command?**

<details><summary>Answer</summary>

Pass it as a separate argument without a shell and validate against an allow list.

</details>

## Cheat sheet

| Task | Technique |
|---|---|
| run a program | argument list |
| token | `secrets` |
| password | `scrypt`, argon2 |
| temp file | `mkstemp` |
| service | its own non-root user |

## Related materials

- [Common cryptographic attacks](../../../cryptography/modules/11-attacks-and-pitfalls/overview.en.md)
- [Stack overflow](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux man-pages: credentials(7)](https://man7.org/linux/man-pages/man7/credentials.7.html)
- [Linux kernel: Linux Security Modules](https://docs.kernel.org/admin-guide/LSM/index.html)
- [OWASP: OS Command Injection Defense Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/OS_Command_Injection_Defense_Cheat_Sheet.html)
