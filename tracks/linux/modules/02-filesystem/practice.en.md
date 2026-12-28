---
title: "Practicum: the file system"
lang: en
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

# Practicum: the file system

🌐 [Русский](practice.ru.md) · **English**

Moving between directories, file operations, hidden names, file types and links. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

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

## Part 1. Where am I and where to go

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

## Part 2. Create, copy, move, remove

`rm` removes without a trash bin and without asking.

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

## Part 3. Names: hidden and with spaces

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

## Part 4. Everything is a file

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

## Part 5. Hard and symbolic links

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

**Check:** the hard link survives the removal of the original name, the symbolic one does not.

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
