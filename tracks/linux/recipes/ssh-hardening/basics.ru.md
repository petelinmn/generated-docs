---
title: "Hardening SSH: базовая теория"
lang: ru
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

# Hardening SSH: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено в контейнере Ubuntu 26.04: `sshd` и клиент на одной машине. **На удалённом сервере не закрывайте рабочую сессию, пока не откроется новая.**

## Исходное состояние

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

## Сначала ключ

```console
$ mkdir -p ~/.ssh
$ ssh-keygen -q -t ed25519 -N '' -C admin@laptop -f ~/.ssh/id_ed25519
$ install -d -m 700 -o admin -g admin /home/admin/.ssh
$ install -m 600 -o admin -g admin ~/.ssh/id_ed25519.pub /home/admin/.ssh/authorized_keys
$ ssh -o StrictHostKeyChecking=accept-new -o BatchMode=yes admin@127.0.0.1 'whoami' 2>/dev/null
admin
```

На рабочей машине то же делает `ssh-copy-id`. Ключ в реальной жизни защищают парольной фразой.

## Конфигурация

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

На сервере с systemd: `systemctl reload ssh` (на некоторых системах — `sshd`).

## Проверка

Ключ работает, root и вход без ключа отклонены:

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)

## Источники

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [sshd(8): authorized_keys format](https://man.openbsd.org/sshd.8)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen.1)
- [OpenSSH in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
