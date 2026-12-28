---
title: "Practicum: the environment"
lang: en
track: linux
kind: module
doc: practice
slug: 01-setup
part: 1
tags: [linux, wsl, distribution, terminal, shell, setup]
versions: "Ubuntu 26.04 LTS, Bash 5.3, WSL 2"
status: draft
updated: 2026-12-28
---

# Practicum: the environment

🌐 [Русский](practice.ru.md) · **English**

A terminal with Linux, the first commands for getting to know the system and a disposable container for risky experiments. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

On Windows Linux is installed through WSL. These four commands are typed in PowerShell; skip them if you already have Linux.

```bash
wsl --list --online              # distributions available to install
wsl --install -d Ubuntu-26.04    # install a specific one
wsl --list --verbose             # installed distributions, state and WSL version
wsl -d Ubuntu-26.04              # start a shell in it
```

Docker is needed from here on.

```bash
docker --version
```

```text
Docker version 29.1.2, build 890dcca
```

## Part 1. Getting to know the system

```bash
docker run --rm ubuntu:26.04 bash -c 'grep -E "^(PRETTY_NAME|ID|ID_LIKE|VERSION_CODENAME)=" /etc/os-release'
docker run --rm ubuntu:26.04 bash -c 'uname -s -r -m; whoami; bash --version | head -n 1'
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
VERSION_CODENAME=resolute
ID=ubuntu
ID_LIKE=debian
Linux 6.6.87.2-microsoft-standard-WSL2 x86_64
root
GNU bash, version 5.3.9(1)-release (x86_64-pc-linux-gnu)
```

`uname` shows the kernel of the host (or of the Docker virtual machine): a container has no kernel of its own.

## Part 2. A disposable container

```bash
docker run -d --name learn-linux01 ubuntu:26.04 sleep 600
docker exec learn-linux01 bash -c 'echo "draft" > /root/note.txt; whoami; ls /root'
docker stop -t 1 learn-linux01; docker start learn-linux01
docker exec learn-linux01 bash -c 'cat /root/note.txt'          # stop and start keep the files
docker rm -f learn-linux01
docker run --rm ubuntu:26.04 bash -c 'ls /root | wc -l; cat /root/note.txt'    # a new container is clean
```

```text
<id>
root
note.txt
learn-linux01
learn-linux01
draft
learn-linux01
0
cat: /root/note.txt: No such file or directory
```

## Part 3. Break it and start over

Removing a system program is safe only because it happens inside a `--rm` container. Never repeat it on your own system.

```bash
docker run --rm ubuntu:26.04 bash -c 'rm /usr/bin/ls; ls'
docker run --rm ubuntu:26.04 bash -c 'ls /etc/hostname'
```

```text
bash: line 1: ls: command not found
/etc/hostname
```

**Check:** a new container has `ls` again.

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
