---
title: "Практикум: пакеты"
lang: ru
track: linux
kind: module
doc: practice
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-28
---

# Практикум: пакеты

🌐 **Русский** · [English](practice.en.md)

apt и dpkg: индекс, поиск, установка, что принёс пакет, удаление и симуляция установки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Индекс и сведения о пакете

```bash
apt-get update 2>&1 | tail -2
apt-cache policy tree | head -5
apt-cache search --names-only '^tree$'
apt-cache show tree | grep -E '^(Package|Version|Depends|Section|Installed-Size)'
```

```text
Fetched 29.2 MB in 7s (4161 kB/s)
Reading package lists...
tree:
  Installed: (none)
  Candidate: 2.3.1-1
  Version table:
     2.3.1-1 500
tree - displays an indented directory tree, in color
Package: tree
Section: universe/utils
Installed-Size: 122
Version: 2.3.1-1
Depends: libc6 (>= 2.38)
```

## Часть 2. Установка и проверка

```bash
which tree; echo "exit=$?"
apt-get install -y tree 2>&1 | grep -E '^(The following|Setting up|Unpacking)|newly installed'
which tree
dpkg -s tree | grep -E '^(Status|Version)'
dpkg -L tree | head -6              # which files the package brought
dpkg -S /usr/bin/tree               # which package owns a file
dpkg -l tree | tail -1 | cut -c1-40
```

```text
exit=1
The following NEW packages will be installed:
0 upgraded, 1 newly installed, 0 to remove and 26 not upgraded.
Unpacking tree (2.3.1-1) ...
Setting up tree (2.3.1-1) ...
/usr/bin/tree
Status: install ok installed
Version: 2.3.1-1
/.
/usr
/usr/bin
/usr/bin/tree
/usr/share
/usr/share/doc
tree: /usr/bin/tree
ii  tree           2.3.1-1      amd64
```

## Часть 3. Удаление

```bash
apt-get remove -y tree 2>&1 | grep -E '^(The following|Removing)'
which tree; echo "exit=$?"
apt-get install -y nosuchpkg 2>&1 | tail -2; echo "exit=${PIPESTATUS[0]}"
```

```text
The following packages will be REMOVED:
Removing tree (2.3.1-1) ...
exit=1
Reading state information...
E: Unable to locate package nosuchpkg
exit=100
```

## Часть 4. Что потянет за собой пакет

```bash
apt-get install -s nginx | grep '^Inst' | cut -d' ' -f1-3     # -s = simulate, nothing is installed
apt-cache depends nginx | head -7
apt-get install -y -qq nginx > /dev/null 2>&1; echo "install exit=$?"
nginx -v
dpkg -S /usr/sbin/nginx
apt-mark hold nginx                 # keep the current version during upgrades
apt-mark showhold
apt-mark unhold nginx
apt-get purge -y -qq nginx > /dev/null 2>&1; apt-get autoremove -y -qq > /dev/null 2>&1; which nginx; echo "exit=$?"
```

```text
Inst nginx-common (1.28.3-2ubuntu1.16
Inst nginx (1.28.3-2ubuntu1.16
nginx
  Depends: libc6
  Depends: libcrypt1
  Depends: libpcre2-8-0
  Depends: libssl3t64
  Depends: zlib1g
  Depends: nginx-common
install exit=0
nginx version: nginx/1.28.3 (Ubuntu)
nginx: /usr/sbin/nginx
nginx set on hold.
nginx
Canceled hold on nginx.
exit=1
```

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
