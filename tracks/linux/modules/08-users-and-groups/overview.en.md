---
title: "Users and groups"
lang: en
track: linux
kind: module
doc: overview
slug: 08-users-and-groups
part: 1
levels: [1, 2, 3, 4]
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-28
---

# Users and groups

🌐 [Русский](overview.ru.md) · **English**

> Every process and file in Linux belongs to a user and a group — permissions and security rest on this.

## In short

The system tells users apart by numbers: **UID** (user) and **GID** (group). Names are a convenient layer over them. Accounts live in `/etc/passwd`, groups in `/etc/group`, password hashes in `/etc/shadow`. They are created and changed with `useradd`, `usermod`, `groupadd`, `passwd`. Administrative actions are run through `sudo`, not by logging in as root.

## Key ideas

- **UID 0 is root**, it bypasses permission checks. Regular users start at 1000.
- **The primary group** is set at creation, **supplementary** ones with `usermod -aG`.
- **The `-a` flag is mandatory:** `usermod -G` without it replaces the whole group list.
- **`/etc/passwd` is readable by everyone, `/etc/shadow` only by root and the `shadow` group.**
- **System users** (`useradd -r`) are for services and usually cannot log in (`nologin`).
- **`sudo`** runs commands as another user by the rules in `/etc/sudoers` and `/etc/sudoers.d/`; check them with `visudo`.
- **Locking:** `passwd -l`, `usermod -s /usr/sbin/nologin`.

## Minimal example

```console
$ useradd -m -s /bin/bash ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann)
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | What to do |
|---|---|
| Give a person access | a separate account + an SSH key |
| Run a service | a system user without login |
| Shared access to a directory | a group and a setgid directory ([module 04](../04-files-and-permissions/overview.en.md)) |
| Administrative commands | `sudo`, not a shared root password |

- ❌ Do not work as root all the time and do not hand out `NOPASSWD: ALL` without need.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | UID and GID, `/etc/passwd`, `useradd`, groups |
| [2. Advanced theory](advanced.en.md) | `sudo`, `sudoers`, `su`, locking, system users |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 08-users-and-groups level 5` |
| 6. Tests | not created yet — `/learn linux 08-users-and-groups level 6` |

## Related materials

- Before: [04 · Files and permissions](../04-files-and-permissions/overview.en.md), [07 · Packages](../07-packages/overview.en.md)
- Next: [09 · Bash scripting](../09-bash-scripting/overview.en.md)
- Containers: [Docker: security](../../../docker/modules/13-security-deep-dive/overview.en.md) (running as non-root)
- Remote login: [12 · SSH](../12-ssh/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [Recipe: a systemd service for an application](../../recipes/systemd-service-for-app/overview.en.md)
