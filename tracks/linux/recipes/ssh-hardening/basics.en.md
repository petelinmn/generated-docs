---
title: "SSH hardening: basics"
lang: en
track: linux
kind: recipe
doc: basics
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# SSH hardening: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified in an Ubuntu 26.04 container with `sshd` and the client on one machine. **On a remote server do not close the working session until a new one opens.**

## The starting point

```console
$ sshd -V 2>&1 | head -1
OpenSSH_10.2p1 Ubuntu-2ubuntu3.8, OpenSSL 3.5.5 27 Jan 2026
$ sshd -T | grep -E '^(permitrootlogin|passwordauthentication|pubkeyauthentication|maxauthtries|x11forwarding) '
maxauthtries 6
permitrootlogin prohibit-password
pubkeyauthentication yes
passwordauthentication yes
x11forwarding yes
```

## A key first

```console
$ mkdir -p ~/.ssh
$ ssh-keygen -q -t ed25519 -N '' -C admin@laptop -f ~/.ssh/id_ed25519
$ install -d -m 700 -o admin -g admin /home/admin/.ssh
$ install -m 600 -o admin -g admin ~/.ssh/id_ed25519.pub /home/admin/.ssh/authorized_keys
$ ssh -o StrictHostKeyChecking=accept-new -o BatchMode=yes admin@127.0.0.1 'whoami' 2>/dev/null
admin
```

On a workstation `ssh-copy-id` does the same. In real life protect the key with a passphrase.

## The configuration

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

```console
$ groupadd ssh-users && usermod -aG ssh-users admin
$ sshd -t && echo config-ok
config-ok
$ kill -HUP $(cat /run/sshd.pid) && sleep 1 && echo reloaded
reloaded
$ sshd -T | grep -E '^(permitrootlogin|passwordauthentication|maxauthtries|allowgroups) '
maxauthtries 3
permitrootlogin no
passwordauthentication no
allowgroups ssh-users
```

On a server with systemd use `systemctl reload ssh` (`sshd` on some systems).

## Verification

The key works while root and keyless login are refused:

```console
$ S='-o BatchMode=yes'
$ ssh $S admin@127.0.0.1 'echo key login works'
key login works
$ ssh $S root@127.0.0.1 true
root@127.0.0.1: Permission denied (publickey).
$ ssh $S -o PubkeyAuthentication=no admin@127.0.0.1 true
admin@127.0.0.1: Permission denied (publickey).
```

```console
$ grep -E 'not allowed|Accepted' /var/log/sshd.log | sed -E 's/port [0-9]+/port N/; s/SHA256:.*/SHA256:…/' | tail -3
Accepted publickey for admin from 127.0.0.1 port N ssh2: ED25519 SHA256:…
Accepted publickey for admin from 127.0.0.1 port N ssh2: ED25519 SHA256:…
User root from 127.0.0.1 not allowed because none of user's groups are listed in AllowGroups
```

## Related materials

- [Advanced theory](advanced.en.md)
- [12 · SSH](../../modules/12-ssh/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)

## Sources

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [sshd(8): authorized_keys format](https://man.openbsd.org/sshd.8)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen.1)
- [OpenSSH in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
