---
title: "Практикум: основы shell"
lang: ru
track: linux
kind: module
doc: practice
slug: 03-shell-basics
part: 1
tags: [linux, bash, shell, redirection, pipeline, quoting, exit-status]
versions: "Ubuntu 26.04 LTS, Bash 5.3, WSL 2"
status: draft
updated: 2026-12-28
---

# Практикум: основы shell

🌐 **Русский** · [English](practice.en.md)

Встроенные команды и программы, справка, перенаправление, конвейеры, коды возврата и кавычки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Что именно запускается

```bash
type cd ls
type -a echo
help cd | head -n 3
ls --help | head -n 1
```

```text
cd is a shell builtin
ls is /usr/bin/ls
echo is a shell builtin
echo is /usr/bin/echo
echo is /bin/echo
cd: cd [-L|[-P [-e]]] [-@] [dir]
    Change the shell working directory.

List directory contents.
```

В минимальном образе нет страниц `man`; в обычной установке Ubuntu команды `man passwd` и `apropos password` работают сразу.

## Часть 2. Перенаправление

```bash
ls /etc/hostname nope > out.txt 2> err.txt      # stdout and stderr go to different files
cat out.txt
cat err.txt
echo again >> out.txt                           # >> appends, > overwrites
wc -l < out.txt
ls nope > all.txt 2>&1; cat all.txt
```

```text
/etc/hostname
ls: cannot access 'nope': No such file or directory
2
ls: cannot access 'nope': No such file or directory
```

## Часть 3. Конвейеры

```bash
printf 'pear\napple\npear\nfig\n' > fruit
sort fruit | uniq -c | sort -rn | head -n 2
```

```text
      2 pear
      1 fig
```

## Часть 4. Коды возврата

```bash
ls /etc/hostname > /dev/null; echo $?
ls nope 2> /dev/null; echo $?
no-such-command 2> /dev/null; echo $?           # 127 = command not found
mkdir demo && cd demo && echo inside
cd /nope 2> /dev/null || echo 'cannot enter'
cd /lab
```

```text
0
2
127
inside
cannot enter
```

## Часть 5. Кавычки и подстановки

```bash
name=world
echo "hi $name"
echo 'hi $name'
touch 1.log 2.log
echo *.log                # the shell expands the pattern before echo runs
echo "*.log"
echo "today: $(basename /usr/bin)"
```

```text
hi world
hi $name
1.log 2.log
*.log
today: bin
```

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
