---
title: "SSH: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 12-ssh
part: 2
tags: [linux,ssh,ssh-keys,ssh-config,ssh-tunnel,scp,rsync,sshd]
versions: "Ubuntu 26.04 LTS, OpenSSH 10.2p1, rsync"
status: draft
updated: 2026-12-03
---

# SSH: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [users](../08-users-and-groups/basics.en.md) and [networking](../10-networking/basics.en.md). The output was obtained on two Ubuntu 26.04 containers with OpenSSH 10.2p1: a server `server` (user `ann`) and a client `client` (user `me`) on a shared network:

```dockerfile
FROM ubuntu:26.04
ENV DEBIAN_FRONTEND=noninteractive
RUN apt-get update && apt-get install -y --no-install-recommends openssh-server openssh-client rsync netcat-openbsd curl procps && rm -rf /var/lib/apt/lists/* && mkdir -p /run/sshd
CMD ["/usr/sbin/sshd","-D","-e"]
```

```bash
docker build -t learn/ssh:1 .
docker network create learn-ssh
docker run -d --name learn-sshd --hostname server --network learn-ssh learn/ssh:1
docker run -d --name learn-sshc --hostname client --network learn-ssh learn/ssh:1 sleep infinity
docker exec learn-sshd bash -c 'useradd -m -s /bin/bash ann; echo ann:pass123 | chpasswd'
docker exec learn-sshc bash -c 'apt-get update && apt-get install -y sshpass; useradd -m -s /bin/bash me'
docker exec -it -u me learn-sshc bash
```

Cleanup: `docker rm -f learn-sshd learn-sshc; docker network rm learn-ssh`.

> ⚠️ The password `pass123` and `sshpass` are only for a disposable lab. On real servers password login is disabled.

## The first connection and the host key

```console
$ ssh -o BatchMode=yes ann@server true; echo exit=$?
Host key verification failed.
exit=255
$ ssh-keyscan -t ed25519 server 2>/dev/null | cut -c1-40
# server:22 SSH-2.0-OpenSSH_10.2p1 Ubunt
server ssh-ed25519 AAAAC3NzaC1lZDI1NTE5A
```

The client does not know the host key of `server`. Interactively `ssh` would ask whether to trust the fingerprint; in `BatchMode` there is nobody to ask, so the connection is refused (code 255 is an error of `ssh` itself). Compare the fingerprint with what the administrator told you.

## User keys

```console
$ ssh-keygen -t ed25519 -N "" -C "me@client" -f ~/.ssh/id_ed25519 -q
$ ls -l ~/.ssh | tail -n +2 | awk '{print $1, $NF}'
-rw------- id_ed25519
-rw-r--r-- id_ed25519.pub
$ sshpass -p pass123 ssh-copy-id -o StrictHostKeyChecking=accept-new ann@server 2>&1 | grep '^Number'
Number of key(s) added: 1
$ ssh ann@server "hostname; id -un; stat -c %a ~/.ssh ~/.ssh/authorized_keys"
server
ann
700
600
```

- `ed25519` is a modern key type, short and fast. `-N ""` means no passphrase (only for the lab); in practice set a passphrase and use the agent.
- `ssh-copy-id` appends the public key to `~/.ssh/authorized_keys` on the server and sets permissions. `sshpass` is needed here only to type the password non-interactively.
- `accept-new` accepts a new host's key but refuses if a known key has changed.

## Commands on the server

```console
$ ssh ann@server "exit 5"; echo exit=$?
exit=5
```

`ssh host command` runs the command and returns its exit code, so `ssh` is handy in scripts.

## ~/.ssh/config

```text
Host web
    HostName server
    User ann
    IdentityFile ~/.ssh/id_ed25519
    ServerAliveInterval 30
```

```console
$ ssh web hostname
server
$ ssh -G web | grep -E "^(hostname|user|port|serveraliveinterval) "
user ann
hostname server
port 22
serveraliveinterval 30
```

`ssh -G` shows the resulting settings for a host — handy for debugging configuration. The mode of `~/.ssh/config` is `600`.

## Common beginner mistakes

- ❌ Answering `yes` to a fingerprint without looking → ✅ compare it with the source.
- ❌ Copying the private key to the server → ✅ only the `.pub` goes to the server.
- ❌ Mode `644` on a private key → ✅ `600` (see the [advanced theory](advanced.en.md#permissions-and-debugging)).
- ❌ Long `ssh -i … -p … user@host` commands → ✅ `~/.ssh/config`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [08 · Users and groups](../08-users-and-groups/basics.en.md)

## Sources

- [ssh(1) — OpenBSD manual](https://man.openbsd.org/ssh)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen)
- [ssh_config(5)](https://man.openbsd.org/ssh_config)
- [ssh-copy-id(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/ssh-copy-id.1.html)
