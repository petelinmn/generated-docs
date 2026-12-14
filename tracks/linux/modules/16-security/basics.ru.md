---
title: "Безопасность: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-07
---

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Команды выполнялись от root в одноразовом контейнере Ubuntu 26.04. Не меняйте настройки входа на удалённом сервере, не держа открытой вторую сессию.

## Наименьшие привилегии

```console
$ useradd -m -s /bin/bash deploy
$ id deploy
uid=1001(deploy) gid=1001(deploy) groups=1001(deploy)
$ passwd -S deploy | awk '{print $1, $2}'
deploy L
$ su deploy -c 'cat /etc/shadow' ; echo "exit=$?"
cat: /etc/shadow: Permission denied
exit=1
```

Новый пользователь без пароля (`L` — заблокирован) и без доступа к чужим секретам. Для сервисов создавайте отдельных системных пользователей без оболочки.

## sudo

Правило разрешает ровно одну команду с конкретным аргументом:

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

Синтаксис: `кто где=(от_кого) что`. Файл проверяется до установки:

```console
$ echo 'deploy ALL=(root NOPASSWD ALL' > /tmp/bad
$ visudo -cf /tmp/bad 2>&1 | head -1
/tmp/bad:1:18: syntax error: expecting ')' but found 'N'
```

Ошибка в sudoers может лишить вас `sudo`, поэтому только `visudo`.

В Ubuntu 26.04 команда `sudo` по умолчанию — это `sudo-rs` (переписанная на Rust реализация; здесь версия 0.2.13), отсюда необычный текст отказа. Часть редких возможностей классического sudo в ней может отсутствовать.

## SSH и порты

Запретить root и пароли; `sshd -T` показывает действующие значения:

```console
$ mkdir -p /run/sshd && ssh-keygen -A > /dev/null
$ printf '%s\n' 'PermitRootLogin no' 'PasswordAuthentication no' 'X11Forwarding no' > /etc/ssh/sshd_config.d/10-hardening.conf
$ sshd -t && echo config-ok
config-ok
$ sshd -T | grep -E '^(permitrootlogin|passwordauthentication|x11forwarding|maxauthtries)'
maxauthtries 6
permitrootlogin no
passwordauthentication no
x11forwarding no
```

Проверьте, что реально слушает сеть: `ss -tulnp`. Всё лишнее отключите, остальное закройте файрволом (`ufw`, `nftables`).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Файлы и права](../../modules/04-files-and-permissions/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [10 · Сеть](../../modules/10-networking/overview.ru.md)

## Источники

- [sudoers manual](https://www.sudo.ws/docs/man/sudoers.man/)
- [sshd_config(5)](https://man.openbsd.org/sshd_config)
- [capabilities(7)](https://man7.org/linux/man-pages/man7/capabilities.7.html)
- [AppArmor in Ubuntu Server](https://documentation.ubuntu.com/server/how-to/security/apparmor/)
- [SELinux notebook](https://github.com/SELinuxProject/selinux-notebook)
- [fail2ban](https://github.com/fail2ban/fail2ban)
