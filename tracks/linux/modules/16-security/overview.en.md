---
title: "Security"
lang: en
track: linux
kind: module
doc: overview
slug: 16-security
part: 3
levels: [1, 2, 3, 4]
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-28
---

# Security

🌐 [Русский](overview.ru.md) · **English**

> Module: basic server protection — privileges, sudo, SSH, mandatory access control and brute-force protection.

## In short

Protection is layered: **a minimum of services**, **least privilege**, timely **updates**, **key-based** login, a **firewall**, and on top of ordinary permissions mandatory access control (**AppArmor** or **SELinux**) and **auditing**. `sudo` grants specific commands to specific people and leaves a trace in the log. **fail2ban** blocks addresses that guess passwords. No single tool replaces the others.

## Key ideas

- Every process and person gets only what is needed.
- Work as an ordinary user, use `sudo` selectively.
- Edit sudoers files only through `visudo`.
- SUID programs and capabilities are privilege escalation points.
- MAC (AppArmor/SELinux) restricts even a root process by policy.
- Updates and closed ports matter more than exotic settings.

## Minimal example

```console
$ echo 'deploy ALL=(root) NOPASSWD: /usr/bin/ls /root' > /etc/sudoers.d/deploy
$ chmod 440 /etc/sudoers.d/deploy
$ visudo -cf /etc/sudoers.d/deploy
/etc/sudoers.d/deploy: parsed OK
$ su deploy -c 'sudo -n /usr/bin/ls /root && echo allowed'
allowed
$ su deploy -c 'sudo -n /usr/bin/cat /etc/shadow' 2>&1 | tail -1
sudo: I'm sorry deploy. I'm afraid I can't do that
$ sudo -l -U deploy | tail -2
User deploy may run the following commands on c6761c18b661:
    (root) NOPASSWD: /usr/bin/ls /root
```

## When to use and when not

| Task | Means |
|---|---|
| Grant one command | a rule in `/etc/sudoers.d` |
| Contain a compromised service | AppArmor/SELinux, systemd options |
| Stop password guessing | keys + fail2ban |
| Find out who did what | auditd, the journal |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | least privilege, sudo, updates, a firewall |
| [2. Advanced theory](advanced.en.md) | sudoers, SUID, AppArmor and SELinux, auditing, fail2ban |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 16-security level 5` |
| 6. Tests | not created yet — `/learn linux 16-security level 6` |

## Related materials

- [04 · Files and permissions](../../modules/04-files-and-permissions/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [10 · Networking](../../modules/10-networking/overview.en.md)
- [Recipe: a systemd service for an application](../../recipes/systemd-service-for-app/overview.en.md)
- [Recipe: SSH hardening](../../recipes/ssh-hardening/overview.en.md)
- Theory: [cryptography basics](../../../cryptography/modules/01-crypto-basics/overview.en.md)
- What is behind SSH keys: [public-key cryptography](../../../cryptography/modules/05-asymmetric-encryption/overview.en.md)
- Certificates: [PKI and certificates](../../../cryptography/modules/08-pki-and-certificates/overview.en.md)
