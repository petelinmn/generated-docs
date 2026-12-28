---
title: "Практикум: файловая система"
lang: ru
track: linux
kind: module
doc: practice
slug: 02-filesystem
part: 1
tags: [linux, filesystem, fhs, inode, hard-link, symlink, path]
versions: "Ubuntu 26.04 LTS, Bash 5.3, WSL 2"
status: draft
updated: 2026-12-28
---

# Практикум: файловая система

🌐 **Русский** · [English](practice.en.md)

Перемещение по каталогам, операции с файлами, скрытые имена, типы файлов и ссылки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq file > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Часть 1. Где я и куда идти

```bash
pwd
mkdir -p project/src project/docs
cd project/src; pwd
cd ../docs; pwd
cd -                      # back to the previous directory
cd ~; pwd
cd /lab
```

```text
/lab
/lab/project/src
/lab/project/docs
/lab/project/src
/root
```

## Часть 2. Создать, скопировать, переместить, удалить

`rm` удаляет без корзины и без подтверждения.

```bash
mkdir notes
echo 'first line' > notes/a.txt
cp notes/a.txt notes/b.txt
mv notes/b.txt notes/c.txt
ls notes
cat notes/c.txt
rm notes/c.txt
cp -r notes backup
ls -R .
```

```text
a.txt
c.txt
first line
.:
backup
notes
project

./backup:
a.txt

./notes:
...
./project/docs:

./project/src:
```

## Часть 3. Имена: скрытые и с пробелами

```bash
mkdir names && cd names
touch visible .hidden 'two words.txt'
ls
ls -A                     # shows names that start with a dot
ls 'two words.txt'        # quotes keep the name one argument
ls two words.txt          # without quotes: two different names
cd /lab
```

```text
two words.txt
visible
.hidden
two words.txt
visible
two words.txt
ls: cannot access 'two': No such file or directory
ls: cannot access 'words.txt': No such file or directory
```

## Часть 4. Всё есть файл

```bash
file /etc /bin /etc/hostname /dev/null
ls -l /dev/null           # the first letter: c = character device
mkfifo pipe; ls -l pipe | cut -c1-10
```

```text
/etc:          directory
/bin:          symbolic link to usr/bin
/etc/hostname: ASCII text
/dev/null:     character special (1/3)
crw-rw-rw- 1 root root 1, 3 Dec 28 16:40 /dev/null
prw-r--r--
```

## Часть 5. Жёсткие и символические ссылки

```bash
echo hello > a.txt
ln a.txt hard.txt
ln -s a.txt soft.txt
ls -li a.txt hard.txt soft.txt          # the same inode number for a.txt and hard.txt
rm a.txt
cat hard.txt                            # the data is still there
cat soft.txt                            # the symbolic link now points nowhere
```

```text
786474 -rw-r--r-- 2 root root 6 Dec 28 16:41 a.txt
786474 -rw-r--r-- 2 root root 6 Dec 28 16:41 hard.txt
786475 lrwxrwxrwx 1 root root 5 Dec 28 16:41 soft.txt -> a.txt
hello
cat: soft.txt: No such file or directory
```

**Проверка:** жёсткая ссылка переживает удаление исходного имени, символическая — нет.

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
