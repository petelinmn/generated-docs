---
title: "Безопасность: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 16-security
part: 3
tags: [security, hardening, sudo, apparmor, selinux, fail2ban]
versions: "Ubuntu 26.04, sudo, fail2ban"
status: draft
updated: 2026-12-28
---

# Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md).

## SUID и capabilities

Программы с битом SUID выполняются с правами владельца файла:

```console
$ find / -xdev -perm -4000 -type f 2>/dev/null | sort | head -8
/usr/bin/chfn
/usr/bin/chsh
/usr/bin/gpasswd
/usr/bin/mount
/usr/bin/passwd
/usr/bin/su
/usr/bin/sudo.ws
/usr/bin/umount
```

Capabilities дробят права root на части: вместо SUID можно выдать, например, только право слушать порты ниже 1024.

```console
$ cp /usr/bin/sleep /lab/mysleep
$ setcap cap_net_bind_service=+ep /lab/mysleep
$ getcap /lab/mysleep
/lab/mysleep cap_net_bind_service=ep
$ grep -E '^Cap(Prm|Eff|Bnd)' /proc/self/status
CapPrm:	00000000a80425fb
CapEff:	00000000a80425fb
CapBnd:	00000000a80425fb
$ capsh --decode=$(awk '/^CapEff/ {print $2}' /proc/self/status) | cut -c1-90
0x00000000a80425fb=cap_chown,cap_dac_override,cap_fowner,cap_fsetid,cap_kill,cap_setgid,ca
```

## Права на файлы

```console
$ umask
0022
$ touch /lab/a; (umask 077; touch /lab/b)
$ stat -c '%a %n' /lab/a /lab/b
644 /lab/a
600 /lab/b
$ mkdir /lab/pub && chmod 777 /lab/pub
$ find /lab -type d -perm -0002 ! -perm -1000
/lab/pub
```

`umask` задаёт права новых файлов; каталог, доступный на запись всем, без sticky-бита позволяет удалять чужие файлы.

## AppArmor и SELinux

Обычные права решает владелец файла (DAC). Мандатный контроль (MAC) — это политика администратора, действующая поверх прав.

| | AppArmor | SELinux |
|---|---|---|
| Где по умолчанию | Ubuntu, Debian, SUSE | RHEL, Fedora |
| К чему привязана политика | к пути программы | к меткам объектов |
| Состояние | `aa-status` | `getenforce`, `sestatus` |
| Мягкий режим | complain | permissive |
| Отладка | `journalctl -k`, `apparmor="DENIED"` | `ausearch -m avc`, `audit2why` |

Не отключайте MAC из-за ошибки доступа: прочитайте отказ и поправьте профиль или метку.

> ⚠️ Проверить: команды AppArmor и SELinux здесь не выполнялись (нужна поддержка ядра); таблица — по документации.

## fail2ban

fail2ban читает логи и после нескольких неудач блокирует адрес. Фильтр можно проверить на образце лога без запуска демона:

```console
$ printf '%s\n' '2026-12-07T10:00:01 host sshd[101]: Failed password for root from 203.0.113.9 port 4222 ssh2' '2026-12-07T10:00:02 host sshd[101]: Failed password for invalid user admin from 203.0.113.9 port 4223 ssh2' '2026-12-07T10:00:03 host sshd[102]: Accepted publickey for deploy from 198.51.100.7 port 5000 ssh2' > /lab/auth.log
$ fail2ban-regex /lab/auth.log sshd 2>/dev/null | grep -E '^Lines:|Failregex:'
Failregex: 3 total
Lines: 3 lines, 1 ignored, 2 matched, 0 missed
```

Настройки — в `/etc/fail2ban/jail.local`: `maxretry`, `findtime`, `bantime`. Добавьте свой адрес в `ignoreip`.

> ⚠️ Проверить: сама блокировка (правила файрвола) здесь не проверялась.

## Аудит и обновления

- `auditd`: `auditctl -w /etc/passwd -p wa -k passwd` — следить за изменениями, `ausearch -k passwd` — читать.
- `journalctl _COMM=sudo`, `last`, `lastb` — кто входил и что запускал.
- `unattended-upgrades` — автоматические обновления безопасности.
- Перезагрузка после обновления ядра: файл `/run/reboot-required`.

> ⚠️ Проверить: команды auditd и поведение unattended-upgrades здесь не проверялись.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
