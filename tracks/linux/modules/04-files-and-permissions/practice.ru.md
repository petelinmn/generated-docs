---
title: "Практикум: права доступа"
lang: ru
track: linux
kind: module
doc: practice
slug: 04-files-and-permissions
part: 1
tags: [linux, file-permissions, chmod, umask, acl, setuid]
versions: "Ubuntu 26.04 LTS, Bash 5.3, uutils coreutils 0.10"
status: draft
updated: 2026-12-28
---

# Практикум: права доступа

🌐 **Русский** · [English](practice.en.md)

umask, chmod, chown, права на каталог и общая папка команды с setgid. Пользователи создаются внутри контейнера. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Часть 1. Пользователи для опытов

```bash
groupadd devs
useradd -m ann; useradd -m bob; useradd -m eve
usermod -aG devs ann; usermod -aG devs bob
chmod 755 /lab
id ann; id eve
```

```text
uid=1001(ann) gid=1002(ann) groups=1002(ann),1001(devs)
uid=1003(eve) gid=1004(eve) groups=1004(eve)
```

## Часть 2. umask и chmod

```bash
umask 022
touch f && mkdir d
stat -c '%A %a %U:%G %n' f d
chmod 640 f;            stat -c '%A %a' f
chmod u+x,g-r,o=r f;    stat -c '%A %a' f
chmod a=rw f;           stat -c '%A %a' f
```

```text
-rw-r--r-- 644 root:root f
drwxr-xr-x 755 root:root d
-rw-r----- 640
-rwx---r-- 704
-rw-rw-rw- 666
```

## Часть 3. Смена владельца

```bash
chown ann f;   stat -c %U:%G f
chown :devs f; stat -c %U:%G f
```

```text
ann:root
ann:devs
```

## Часть 4. Права на каталог: r и x

```bash
mkdir dd && echo data > dd/a && chmod 644 dd/a
chmod 744 dd                      # others: r, no x — names are visible, files are not
su ann -c 'ls /lab/dd; cat /lab/dd/a'
chmod 711 dd                      # others: x, no r — a known name opens, the list does not
su ann -c 'ls /lab/dd; cat /lab/dd/a'
```

```text
a
cat: /lab/dd/a: Permission denied
ls: cannot open directory '/lab/dd': Permission denied
data
```

## Часть 5. Общая папка команды

```bash
mkdir /srv/uploads; chown root:devs /srv/uploads; chmod 770 /srv/uploads
su ann -c 'umask 022; echo "price list" > /srv/uploads/prices.txt'
stat -c '%A %U:%G %n' /srv/uploads/prices.txt
su bob -c 'echo "-10%" >> /srv/uploads/prices.txt'    # bob cannot: the group is ann
su eve -c 'ls /srv/uploads'                           # eve is not in devs
chmod g+s /srv/uploads; stat -c '%A %a %n' /srv/uploads    # setgid: new files get the group devs
su ann -c 'umask 002; echo "stock" > /srv/uploads/stock.txt'
stat -c '%A %U:%G %n' /srv/uploads/stock.txt
su bob -c 'echo "+5" >> /srv/uploads/stock.txt' && cat /srv/uploads/stock.txt
chgrp devs /srv/uploads/prices.txt; chmod g+w /srv/uploads/prices.txt    # repair the old file
su bob -c 'echo "-10%" >> /srv/uploads/prices.txt' && cat /srv/uploads/prices.txt
```

```text
-rw-r--r-- ann:ann /srv/uploads/prices.txt
sh: 1: cannot create /srv/uploads/prices.txt: Permission denied
ls: cannot open directory '/srv/uploads': Permission denied
drwxrws--- 2770 /srv/uploads
-rw-rw-r-- ann:devs /srv/uploads/stock.txt
stock
+5
price list
-10%
```

**Проверка:** после setgid новые файлы принадлежат группе `devs`, и Bob может их изменять.

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
