---
title: "Practicum: permissions"
lang: en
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

# Practicum: permissions

🌐 [Русский](practice.ru.md) · **English**

umask, chmod, chown, directory permissions and a shared team folder with setgid. The users are created inside the container. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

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

## Part 1. Users for the experiments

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

## Part 2. umask and chmod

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

## Part 3. Changing the owner

```bash
chown ann f;   stat -c %U:%G f
chown :devs f; stat -c %U:%G f
```

```text
ann:root
ann:devs
```

## Part 4. Directory permissions: r and x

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

## Part 5. A shared team folder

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

**Check:** after setgid new files belong to the group `devs` and Bob can edit them.

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
