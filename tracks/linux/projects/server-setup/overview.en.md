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

1. Create a clean environment.
2. A user and an SSH key.
3. Harden SSH and check login.
4. The firewall.
5. The service and its unit file.
6. A backup and a timer, a restore check.
7. The health script.
8. Extra: fail2ban, updates.

## Definition of done

- Password and root login are impossible.
- Only the needed ports are reachable from outside.
- The service comes up after a reboot and after a crash.
- Data was restored from a backup.

## Hints

<details><summary>Stuck on SSH</summary>

Before restarting sshd, check the configuration with `sshd -t` and keep a second session open: a mistake then will not lock you out ([12 · SSH](../../modules/12-ssh/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
