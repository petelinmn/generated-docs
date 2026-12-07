---
title: "SSH hardening"
lang: en
track: linux
kind: recipe
doc: overview
slug: ssh-hardening
part: 2
levels: [1, 2, 3, 4]
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# SSH hardening

🌐 [Русский](overview.ru.md) · **English**

> Recipe: close the typical holes of an SSH server without locking yourself out.

## In short

SSH is the main door to a server and the main target of password guessers. The basic protection: **keys only**, **no direct root login**, an **explicit list** of who may enter, and unneeded features off. Changes go into a file in `sshd_config.d`, are checked with `sshd -t`, applied by reloading and **verified with a new connection while keeping the current session open**.

## Key ideas

- First a key and a tested login, then disable passwords.
- `sshd -t` checks syntax, `sshd -T` shows effective values.
- In `sshd_config` the **first** value found wins.
- `AllowGroups` is a login allow list.
- A key in `authorized_keys` can be restricted with options.
- Keep a spare way in: the provider's console.

## Minimal example

`/etc/ssh/sshd_config.d/00-hardening.conf`:

```ini
# /etc/ssh/sshd_config.d/00-hardening.conf
PermitRootLogin no
PasswordAuthentication no
KbdInteractiveAuthentication no
PubkeyAuthentication yes
AllowGroups ssh-users
MaxAuthTries 3
LoginGraceTime 30
X11Forwarding no
AllowAgentForwarding no
AllowTcpForwarding no
ClientAliveInterval 300
ClientAliveCountMax 2
```

## When to use and when not

| Task | Solution |
|---|---|
| Any server with SSH facing the internet | this setup |
| Many people and servers | SSH certificates or a bastion with SSO |
| No outside access needed at all | VPN, cloud session access |
| File transfer only | SFTP with `ForceCommand internal-sftp` and chroot |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | key login, no passwords or root, safe rollout |
| [2. Advanced theory](advanced.en.md) | limits by user and address, Match, restricted keys, auditing |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux ssh-hardening level 5` |
| 6. Tests | not created yet — `/learn linux ssh-hardening level 6` |

## Related materials

- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
