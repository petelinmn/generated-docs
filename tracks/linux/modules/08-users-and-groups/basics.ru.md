---
title: "Пользователи и группы: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Пользователи и группы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [файлы и права](../04-files-and-permissions/basics.ru.md). Вывод получен в контейнере `ubuntu:26.04` под root (пакеты `sudo` и `passwd`). В этом выпуске `sudo` — это **sudo-rs** 0.2.13 (реализация на Rust), поэтому часть сообщений отличается от классического sudo.

> ⚠️ Примеры создают пользователей и правят `sudoers`. Запускайте их только в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash`.

## Кто я

```console
$ id; whoami; groups
uid=0(root) gid=0(root) groups=0(root)
root
root
$ useradd -m -s /bin/bash ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann)
```

`id` показывает UID, основную группу и дополнительные. `-m` создаёт домашний каталог, `-s` задаёт оболочку. Без `-s` в этом образе у пользователя оболочка `/bin/sh`.

## /etc/passwd, /etc/group, /etc/shadow

```console
$ getent passwd ann
ann:x:1001:1001::/home/ann:/bin/bash
$ getent group ann
ann:x:1001:
$ ls -l /etc/passwd /etc/shadow | cut -c1-30
-rw-r--r-- 1 root root   925 D
-rw-r----- 1 root shadow 527 D
$ passwd -S ann
ann L 2026-12-03 0 99999 7 -1
```

Поля `/etc/passwd` через двоеточие: `имя:x:UID:GID:комментарий:домашний каталог:оболочка`. `x` значит «пароль в `/etc/shadow`». `getent` читает базы через настроенные источники (файлы, LDAP и т. д.), поэтому надёжнее, чем `grep /etc/passwd`. В `passwd -S` статус `L` — пароль заблокирован (у только что созданного пользователя пароля нет), `P` — пароль задан.

## Пароль и блокировка

```console
$ echo "ann:s3cret" | chpasswd; passwd -S ann
ann P 2026-12-03 0 99999 7 -1
$ passwd -l ann; passwd -S ann; passwd -u ann >/dev/null; passwd -S ann
passwd: password changed.
ann L 2026-12-03 0 99999 7 -1
ann P 2026-12-03 0 99999 7 -1
```

`chpasswd` задаёт пароль из `имя:пароль` на stdin (удобно в скриптах, но пароль виден в истории команд — не делайте так с реальными паролями). `passwd -l` блокирует пароль, `-u` разблокирует.

## Группы

```console
$ groupadd devs; usermod -aG devs ann; id ann; getent group devs
uid=1001(ann) gid=1001(ann) groups=1001(ann),1002(devs)
devs:x:1002:ann
$ useradd -m bob; usermod -aG devs bob; getent group devs; gpasswd -d bob devs; getent group devs
devs:x:1002:ann,bob
Removing user bob from group devs
devs:x:1002:ann
```

- `groupadd` создаёт группу, `usermod -aG` добавляет пользователя (**с `-a`!**), `gpasswd -d` убирает.
- Изменение групп вступает в силу для **новых** сеансов: уже открытая оболочка пользователя не увидит новую группу.

## Удаление

```console
$ userdel ann; ls -d /home/ann; getent passwd ann; echo exit=$?
/home/ann
exit=2
$ userdel -r bob; ls -d /home/bob 2>&1
userdel: bob mail spool (/var/mail/bob) not found
ls: cannot access '/home/bob': No such file or directory
```

`userdel` убирает запись, но оставляет домашний каталог; `-r` удаляет и его. `getent` для несуществующего имени возвращает код 2.

## Типичные ошибки новичков

- ❌ `usermod -G группа пользователь` без `-a` → ✅ `usermod -aG`.
- ❌ Править `/etc/passwd` и `/etc/shadow` вручную → ✅ `useradd`, `usermod`, `vipw`.
- ❌ Ждать, что новая группа сразу появится в открытом сеансе → ✅ перезайти.
- ❌ Работать под root без нужды → ✅ обычный пользователь и `sudo`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Файлы и права](../04-files-and-permissions/basics.ru.md)

## Источники

- [useradd(8) — man7](https://man7.org/linux/man-pages/man8/useradd.8.html)
- [passwd(5) — man7](https://man7.org/linux/man-pages/man5/passwd.5.html)
- [shadow(5) — man7](https://man7.org/linux/man-pages/man5/shadow.5.html)
- [usermod(8) — man7](https://man7.org/linux/man-pages/man8/usermod.8.html)
