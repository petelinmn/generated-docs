---
title: "Project: setting up a server from scratch"
lang: en
track: linux
kind: project
doc: overview
slug: server-setup
part: 2
tags: [linux, ssh, firewall, systemd, backup]
status: draft
updated: 2026-12-04
---

# Project: setting up a server from scratch

🌐 [Русский](overview.ru.md) · **English**

> We prepare a clean virtual machine or a systemd-enabled container for operation: users, SSH, a firewall, our own service, backups and monitoring. It reinforces users, networking, systemd, SSH and disks.

**Uses modules:** [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md), [10 · Networking](../../modules/10-networking/overview.en.md), [11 · systemd](../../modules/11-systemd/overview.en.md), [12 · SSH](../../modules/12-ssh/overview.en.md), [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)  
**Time:** ~5–7 h

## Requirements

### Mandatory

- Work only in a disposable environment (a VM or a container); do not apply this to your own working system.
- A user with `sudo`, login by an SSH key, root and password login disabled.
- Firewall: everything closed by default, only SSH and the service port open.
- Your own service — a systemd unit with autostart, restart on failure and restricted privileges.
- A backup script with a systemd timer and a restore check; a health-check script (disk space, service status).

### Extra

- Brute-force protection (fail2ban or similar).
- Automatic security updates.
- A separate partition or volume for data.

## Architecture

```mermaid
flowchart LR
    A[Admin] -->|SSH key| S[Server]
    S --> F[Firewall]
    F --> SVC[systemd service]
    T[systemd timer] --> BK[Backup script]
    BK --> ST[(Backup storage)]
    MON[Health-check] --> SVC
```

Verify each security change from a second window: do not close the current SSH session until you are sure the new login works.

## Stages

1. П
2. о
3. л
4. ь
5. з
6. о
7. в
8. а
9. т
10. е
11. л
12. ь
13.  
14. и
15.  
16. S
17. S
18. H
19. -
20. к
21. л
22. ю
23. ч
24. .

## Definition of done

- И
- з
- в
- н
- е
-  
- д
- о
- с
- т
- у
- п
- н
- ы
-  
- т
- о
- л
- ь
- к
- о
-  
- н
- у
- ж
- н
- ы
- е
-  
- п
- о
- р
- т
- ы
- .

## Hints

<details><summary>Stuck on SSH</summary>

Before restarting sshd, check the configuration with `sshd -t` and keep a second session open: a mistake then will not lock you out ([12 · SSH](../../modules/12-ssh/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
