---
title: "Ansible"
lang: en
track: linux
kind: library
doc: overview
slug: ansible
part: 2
levels: [1, 2, 3, 4, 5]
tags: [ansible, configuration-management, idempotency, ssh, automation, yaml]
versions: "ansible-core 2.20.1 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Ansible

🌐 [Русский](overview.ru.md) · **English**

> Tool: Ansible configures servers and rolls out applications from a YAML description.

## In a nutshell

**Ansible** brings machines to a described state: packages installed, files in place, services running. It works from a control machine over SSH; managed nodes need no agent, only Python. The description is a **playbook** in YAML, the list of hosts is an **inventory**.

## Key ideas

- A task describes the desired state, not a command: “the directory exists”, not `mkdir`.
- **Idempotency:** a second run changes nothing and reports `changed=0`.
- Modules (`file`, `template`, `apt`, `user`) know how to compare the current state with the wanted one.
- A **handler** runs at the end of the play and only if a task changed something.
- `--check --diff` shows upcoming changes without making them.
- Variables are set at many levels and have a strict precedence.

## Minimal example

`inventory.ini`:

```ini
[web]
web1
web2

[web:vars]
http_port=8080
```

```console
$ ansible web -a "uname -n"
web2 | CHANGED | rc=0 >>
web2
web1 | CHANGED | rc=0 >>
web1
```

## When to use and when not

| Task | Tool |
|---|---|
| Configure several servers identically | Ansible |
| Roll out an application to VMs one by one | Ansible |
| Create virtual machines, networks, disks | Terraform, Bicep |
| Manage containers in a cluster | Kubernetes |
| One command on one server | SSH and shell |

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | inventory, ad-hoc commands, playbook, idempotency, handlers |
| [2. Advanced](advanced.en.md) | variables, loops, conditions, errors, roles, vault, rolling updates |
| [3. Expert](expert.en.md) | execution model, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | a two-node "cluster" on `ansible_connection=local`: idempotency and `--check --diff`, ad-hoc and variable precedence, loops and `register`, the lost handler, YAML types, a rolling update; [exercise solutions](code/solutions/) |
| 6. Tests | not generated yet — `/learn linux ansible level 6` |

## Related materials

- Transport: [12 · SSH](../../modules/12-ssh/overview.en.md)
- What usually gets configured: [11 · systemd](../../modules/11-systemd/overview.en.md), [nginx](../nginx/overview.en.md)
- Infrastructure as code: [the cloud module on IaC](../../../cloud/modules/10-infrastructure-as-code/overview.en.md)
