---
title: "Linux host hardening"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 02-host-hardening
part: 1
levels: [1, 2, 3, 4]
tags: [hardening, linux, ssh, sshd, auditd, sysctl, cis-benchmark, file-permissions, unattended-upgrades, sudo]
versions: "Ubuntu 24.04 (WSL2, kernel 6.6), OpenSSH 10.3, Python 3.14"
status: draft
updated: 2026-12-15
---

# Linux host hardening

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Host hardening is reducing a host's attack surface and bringing its configuration to a secure baseline: current updates, SSH sign-in with keys without root and passwords, a minimum of users and services, strict file permissions, safe kernel parameters, action logging (`auditd`). The reference is the CIS Benchmarks. Hardening is verified automatically and repeated on every change, not done once.

## Key ideas

- Updates: automatic installation of security fixes and reboots by plan.
- SSH: keys only, no root login, limited attempts and users.
- Users and `sudo`: personal accounts, a minimum of administrative ones, a `sudo` log.
- File permissions: private keys `600`, directories `700`, extra setuid programs under control.
- Kernel parameters (`sysctl`): ASLR, restrictions on pointers and the kernel log, SYN-flood protection.
- A minimum of services and open ports; a firewall that denies by default.
- Audit (`auditd`) and CIS baselines: checking configuration automatically and regularly.

## Minimal example

```bash
umask 077; touch private; stat -c '%a %n' private
```

```text
600 private
```

## When to use and when not to

- ✅ Any Linux server or virtual machine, especially network-reachable ones.
- ✅ Images and templates: hardening is done once in the image and verified automatically.
- ❌ Copying "security tweaks" from the internet without understanding and checking.
- ❌ Hardening by hand without a record and repeatability.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | updates, SSH, users, permissions, `sysctl` |
| [2. Advanced](advanced.en.md) | `auditd`, the firewall, CIS baselines, configuration checking |
| [3. Expert](expert.en.md) | gotchas, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: infrastructure security fundamentals](../01-fundamentals/overview.en.md)
- [Next module: network security](../03-network-security/overview.en.md)
- [Linux: permissions and users](../../../linux/overview.en.md)
- [Linux: SSH](../../../linux/overview.en.md)
- [Cryptography: SSH keys](../../../cryptography/modules/05-asymmetric-encryption/overview.en.md)
- [Track glossary](../../glossary.en.md)
