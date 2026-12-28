---
title: "Практикум: окружение"
lang: ru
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

# Практикум: окружение

🌐 **Русский** · [English](practice.en.md)

Терминал с Linux, первые команды для знакомства с системой и одноразовый контейнер для рискованных опытов. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

В Windows Linux ставится через WSL. Эти четыре команды набираются в PowerShell; если Linux уже есть, они не нужны.

```bash
wsl --list --online              # distributions available to install
wsl --install -d Ubuntu-26.04    # install a specific one
wsl --list --verbose             # installed distributions, state and WSL version
wsl -d Ubuntu-26.04              # start a shell in it
```

Дальше нужен Docker.

```bash
docker --version
```

```text
Docker version 29.1.2, build 890dcca
```

## Часть 1. Знакомство с системой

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

`uname` показывает ядро хоста (или виртуальной машины Docker): у контейнера своего ядра нет.

## Часть 2. Одноразовый контейнер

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

## Часть 3. Сломать и начать заново

Удаление системной программы безопасно только потому, что происходит внутри контейнера с `--rm`. Никогда не повторяйте это в своей системе.

```bash
docker run --rm ubuntu:26.04 bash -c 'rm /usr/bin/ls; ls'
docker run --rm ubuntu:26.04 bash -c 'ls /etc/hostname'
```

```text
bash: line 1: ls: command not found
/etc/hostname
```

**Проверка:** в новом контейнере `ls` на месте.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
