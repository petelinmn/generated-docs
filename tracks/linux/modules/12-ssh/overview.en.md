---
title: "SSH"
lang: en
track: linux
kind: module
doc: overview
slug: 12-ssh
part: 2
levels: [1, 2, 3, 4]
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-28
---

# SSH

🌐 [Русский](overview.ru.md) · **English**

> SSH is the standard way to log in to a remote server, run a command there, copy files and forward a port, all over an encrypted channel.

## In short

The `ssh` client connects to the `sshd` server (port 22). The server proves its identity with a **host key** (the client remembers it in `~/.ssh/known_hosts`), and the user — with a **key** (the public part in `~/.ssh/authorized_keys` on the server) or a password. `scp`, `rsync` and **tunnels** (`-L`, `-R`, `-D`) run on top of the connection.

## Key ideas

- **A key pair:** the private key stays on the client (mode `600`), the public one is copied to the server (`ssh-copy-id`).
- **The host key** protects against a spoofed server; the `REMOTE HOST IDENTIFICATION HAS CHANGED` warning must not be ignored.
- **`~/.ssh/config`** gives short names and settings (`ssh web`).
- **An `-L` tunnel** opens a local port leading to a port only the server can reach.
- **`rsync`** copies only changes and supports `--delete`; `scp` is plain copying.
- **The server is configured** through `/etc/ssh/sshd_config.d/`, checked with `sshd -t`, and password login is disabled.

## Minimal example

```console
$ ssh-keygen -t ed25519 -N "" -f ~/.ssh/id_ed25519 -q
$ ssh-copy-id ann@server
$ ssh ann@server hostname
server
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | Tool |
|---|---|
| Working on a server | `ssh` |
| Copy a file | `scp` |
| Sync a directory, a backup | `rsync` |
| Reach a service listening only on the server's `127.0.0.1` | `ssh -L` |
| Many servers and repeatable setup | Ansible and similar — also on top of SSH |

- ❌ Do not keep an unprotected private key on shared machines or copy it between computers without need.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | keys, the first connection, `~/.ssh/config` |
| [2. Advanced theory](advanced.en.md) | tunnels, `scp`, `rsync`, the agent, server settings |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 12-ssh level 5` |
| 6. Tests | not created yet — `/learn linux 12-ssh level 6` |

## Related materials

- Before: [08 · Users and groups](../08-users-and-groups/overview.en.md), [10 · Networking](../10-networking/overview.en.md), [11 · systemd](../11-systemd/overview.en.md)
- Next: [13 · Storage and disks](../13-storage-and-disks/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [Tool: tmux](../../tools/tmux/overview.en.md)
- [Recipe: SSH hardening](../../recipes/ssh-hardening/overview.en.md)
- [Tool: Ansible](../../tools/ansible/overview.en.md)
- [Git: remote repositories](../../../git/modules/03-remotes/overview.en.md)
