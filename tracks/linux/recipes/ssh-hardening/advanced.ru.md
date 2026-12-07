---
title: "Hardening SSH: продвинутая теория"
lang: ru
track: linux
kind: recipe
doc: advanced
slug: ssh-hardening
part: 2
tags: [ssh, sshd, hardening, keys, security]
versions: "Ubuntu 26.04, OpenSSH"
status: draft
updated: 2026-12-07
---

# Hardening SSH: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Опечатки и порядок

Ошибка в директиве останавливает проверку — и не даст сервису перезапуститься:

```console
$ printf 'PermitRootLogn no\n' > /tmp/bad.conf
$ sshd -t -f /tmp/bad.conf; echo "exit=$?"
/tmp/bad.conf: line 1: Bad configuration option: PermitRootLogn
/tmp/bad.conf: terminating, 1 bad configuration options
exit=255
```

Первое значение побеждает, поэтому файл `99-…` не перекроет `00-…`:

```console
$ echo 'MaxAuthTries 6' > /etc/ssh/sshd_config.d/99-late.conf
$ sshd -T | grep '^maxauthtries'
maxauthtries 3
$ rm /etc/ssh/sshd_config.d/99-late.conf
$ grep -n '^Include' /etc/ssh/sshd_config
24:Include /etc/ssh/sshd_config.d/*.conf
```

`Include` стоит в начале основного файла, так что фрагменты читаются раньше его настроек.

## Match

Отдельные правила для пользователя, группы или адреса; проверяются `sshd -T -C`:

```console
$ printf '%s\n' 'Match User deploy' '    AllowTcpForwarding yes' '    X11Forwarding no' '    ForceCommand /usr/bin/uptime -s' > /etc/ssh/sshd_config.d/90-deploy.conf
$ sshd -t && sshd -T -C user=deploy,host=x,addr=203.0.113.5 | grep -E '^(allowtcpforwarding|forcecommand) '
allowtcpforwarding yes
forcecommand /usr/bin/uptime -s
$ sshd -T -C user=admin,host=x,addr=203.0.113.5 | grep -E '^(allowtcpforwarding|forcecommand) '
allowtcpforwarding no
forcecommand none
```

Всё после `Match` действует только внутри блока — размещайте такие блоки в конце.

## Ограниченные ключи

Опции в `authorized_keys`: `restrict` выключает всё лишнее, `command=` разрешает одну команду, `from=` ограничивает адреса.

```console
$ echo "restrict,command=\"date +%Y\" $(cat ~/.ssh/id_ed25519.pub)" > /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 'cat /etc/passwd'
2026
$ echo "from=\"10.0.0.0/8\" $(cat ~/.ssh/id_ed25519.pub)" > /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 true
admin@127.0.0.1: Permission denied (publickey).
$ install -m 600 -o admin -g admin ~/.ssh/id_ed25519.pub /home/admin/.ssh/authorized_keys
```

Запрошенная `cat` не выполнилась — вместо неё отработала заданная команда; с `from=` ключ с чужого адреса отклонён.

## Права на файлы

```console
$ chmod 666 /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 true
admin@127.0.0.1: Permission denied (publickey).
$ grep 'bad ownership' /var/log/sshd.log | tail -1 | sed -E 's/^.*(Authentication refused)/\1/'
Authentication refused: bad ownership or modes for file /home/admin/.ssh/authorized_keys
$ chmod 600 /home/admin/.ssh/authorized_keys
$ ssh -o BatchMode=yes admin@127.0.0.1 'echo ok again'
ok again
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)

## Источники

- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [sshd(8): authorized_keys format](https://man.openbsd.org/sshd.8)
- [ssh-keygen(1)](https://man.openbsd.org/ssh-keygen.1)
- [OpenSSH in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/openssh-server/)
