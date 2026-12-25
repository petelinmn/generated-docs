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
updated: 2026-12-24
---

# OS protection and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## What this module is about

The kernel from [module 01](../01-os-structure/basics.en.md) separates programs from each other and the containers from [module 10](../10-virtualization/basics.en.md) separate whole systems. What remains is the question of who is allowed what inside one system. By the end of the module the reader can:

- read Unix rights and explain which class of users applies;
- build a role-based check with deny by default;
- not mix data and commands and drop privileges.

## The model: a pass with access levels

**OS security** rests on the questions: *who* (a user identifier, UID), *what* they want to do (read, write, execute) and *whether it is allowed*. In Unix each file has an owner, a group and three sets of rights for the owner, the group and others; **only one** suitable class applies: the owner, even with fewer rights than others, does not get theirs. The analogy is a pass: first it is determined who you are and then, from the table of permissions, what you may do. The **role** model (role-based access control, RBAC) gives rights not to people but to roles. The principle of **least privilege**: a process gets exactly as much as it needs and everything is forbidden by default. A privileged process (`root`, UID 0) bypasses the checks so after the start the rights are **dropped**.

```mermaid
flowchart LR
  P["process: uid, gids"] --> K["kernel permission check"]
  F["file: owner, group, mode"] --> K
  K -->|"allow"| A["access"]
  K -->|"deny: EACCES"| D["error"]
```

## Preparation

The scenario runs in a Linux container as `root`: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. The other examples run with ordinary Python.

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

## A scenario: access rights and dropping privileges

The process runs as `root` inside a container. It creates a file, restricts the rights and spawns a child that gives up its privileges and becomes the user `nobody`. The child tries to read the file and to get root back.

`app.py`:

```python
import os
import stat

SECRET = "/tmp/secret.txt"
fd = os.open(SECRET, os.O_CREAT | os.O_WRONLY, 0o666)    # requested mode: rw for everybody
os.close(fd)
print("created with umask 022 ->", stat.filemode(os.stat(SECRET).st_mode))
os.umask(0o077)
os.chmod(SECRET, 0o600)
with open(SECRET, "w") as f:
    f.write("top secret")
print("after chmod 600       ->", stat.filemode(os.stat(SECRET).st_mode), "| owner uid:", os.stat(SECRET).st_uid)
print("running as uid:", os.getuid(), flush=True)

pid = os.fork()
if pid == 0:
    os.setgid(65534)
    os.setuid(65534)                       # drop privileges: become the user "nobody"
    print("child uid after drop:", os.getuid(), flush=True)
    try:
        open(SECRET).read()
    except PermissionError as e:
        print("child cannot read the file:", e.errno, e.strerror, flush=True)
    try:
        os.setuid(0)                       # an unprivileged process cannot get root back
    except PermissionError as e:
        print("child cannot return to root:", e.errno, e.strerror, flush=True)
    os._exit(0)
os.waitpid(pid, 0)
print("parent (root) reads:", open(SECRET).read())
```

```text
created with umask 022 -> -rw-r--r--
after chmod 600       -> -rw------- | owner uid: 0
running as uid: 0
child uid after drop: 65534
child cannot read the file: 13 Permission denied
child cannot return to root: 1 Operation not permitted
parent (root) reads: top secret
```

### Walkthrough

- The file was created with the requested mode `666` but got `rw-r--r--`: the creation mask `umask` (022) subtracted write rights for the group and others from the requested ones. After `chmod 600` the rights are `rw-------` and the owner is the user number 0 (root).
- After `setuid(65534)` the child became `nobody` and got the refusal `EACCES` (13) reading the file: it is not the owner and “others” have no rights. The order matters: `setgid` first and `setuid` after, otherwise after the user change there is no right to change the group.
- Getting root back with `setuid(0)` is impossible: `EPERM` (1). Dropping privileges is one-way; that is why a server opens a privileged port or reads keys as `root` and then lowers its rights and handles requests as an ordinary user.
- The parent that stayed `root` reads the file freely: rights are checked against the user identifier of the process.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a file for one user | `chmod 600` | `chmod 777` |
| a shared file of a group | the owning group + `chmod 660` | rights for all |
| different rights for people in an application | roles with deny by default | a list of allowed names in code |
| running an external command | an argument list without a shell | `shell=True` with a user string |
| a server that needs a privileged port | open the port and then drop privileges | working as `root` permanently |

Comparison with analogues: Classic Unix rights are simple but coarse: three classes. ACLs and capabilities in [Linux](../../../linux/overview.en.md) refine them; in applications the role and attribute model is described in the [application security](../../../application-security/overview.en.md) and [identity](../../../identity/overview.en.md) tracks. Containers ([module 10](../10-virtualization/basics.en.md)) add isolation but a process inside often works as `root`: run it as an ordinary user. Command injection is covered in detail in [application security](../../../application-security/overview.en.md).

## Try it yourself

1. The owner of a file with rights `0o640` tries to read it. Which set of rights applies?
2. What does a process get that calls `setuid(0)` after dropping privileges?
3. How does a safe command launch differ from `shell=True`?

<details>
<summary>Answers</summary>

1. Only the owner's set (`rw-`) applies, the sets of the group and others are not considered (section “Unix file permissions”).
2. The error `EPERM`: dropping privileges is one-way (scenario).
3. An argument list is passed to the program as is with no parsing by a shell; in a string with `shell=True` characters like `&&` run as commands (section “Do not mix data and commands”).

</details>

## Summary

- The kernel checks rights by the UID of the process and the mode of the file; one class applies.
- `umask` subtracts rights from the requested ones when a file is created.
- Roles and deny by default are the base of application authorization.
- Dropping privileges is one-way: lower the rights right after privileged actions.
- Do not mix data and commands: pass arguments as a list.

**Next:** the basic course on operating systems ends here: the next step is the [advanced theory](advanced.en.md) of these same topics.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Linux](../../../linux/overview.en.md)

## Sources

- [Linux man-pages: chmod(2)](https://man7.org/linux/man-pages/man2/chmod.2.html)
- [Python: subprocess — Security Considerations](https://docs.python.org/3/library/subprocess.html#security-considerations)
