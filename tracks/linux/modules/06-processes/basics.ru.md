---
title: "Процессы и сигналы: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-03
---

# Процессы и сигналы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы shell](../03-shell-basics/basics.ru.md). Вывод получен в контейнере `ubuntu:26.04` (bash 5.3, procps-ng 4.0.4: `apt-get install -y procps psmisc`). В контейнере PID 1 — сам bash, поэтому номера процессов в ваших запусках будут другими.

> ⚠️ Запускайте примеры в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash`. Команды `kill` и `pkill` действуют на процессы по имени — на личной машине сначала проверьте цель через `pgrep`.

## Процесс, PID и родитель

```console
$ sleep 300 & sleep 1; ps -o pid,ppid,stat,comm -p $!; kill $!
    PID    PPID STAT COMMAND
     63       1 S    sleep
$ echo $$; echo $PPID
1
0
```

- `$$` — PID текущей оболочки, `$PPID` — её родителя, `$!` — PID последнего фонового процесса.
- `STAT` — состояние: `S` спит (ждёт события — это нормально для `sleep`).
- Здесь PID оболочки равен 1, потому что это контейнер; на обычной системе PID 1 — `init`/systemd.

## ps: посмотреть процессы

```console
$ ps -eo pid,ppid,stat,comm | head -4
    PID    PPID STAT COMMAND
      1       0 Ss   bash
     66       1 R    ps
     67       1 R    head
```

| Команда | Что показывает |
|---|---|
| `ps -ef` | все процессы, стиль System V (UID, PID, PPID, CMD) |
| `ps aux` | все процессы, стиль BSD (USER, %CPU, %MEM, STAT) |
| `ps -eo поля` | выбранные поля (`pid,ppid,stat,comm`) |
| `ps -p PID` | один процесс |
| `top` | живой список, сортировка по CPU |
| `pgrep -a имя` | PID по имени |

## Сигналы и kill

```console
$ kill -l 15; kill -l 9; kill -l 2; kill -l 1
TERM
KILL
INT
HUP
$ sleep 300 & p=$!; kill -TERM $p; wait $p; echo "exit=$?"
exit=143
$ sleep 300 & p=$!; kill -9 $p; wait $p; echo "exit=$?"
exit=137
$ sleep 300 & p=$!; kill -INT $p; wait $p; echo "exit=$?"
exit=130
```

| Сигнал | Номер | Смысл |
|---|---|---|
| `HUP` | 1 | «повесили трубку»; демоны часто перечитывают конфигурацию |
| `INT` | 2 | прерывание, то же, что `Ctrl+C` |
| `KILL` | 9 | убить немедленно, перехватить нельзя |
| `TERM` | 15 | вежливая просьба завершиться (по умолчанию для `kill`) |
| `STOP`/`CONT` | — | приостановить и продолжить (`STOP` перехватить нельзя) |

`kill -0 PID` ничего не посылает и только проверяет, что процесс существует и ему можно послать сигнал: код выхода 0, иначе 1.

## Задания: фон, jobs, wait

```console
$ sleep 5 & echo "pid=$!"; wait; echo done
pid=93
done
```

`команда &` запускает в фоне, `wait` ждёт все фоновые процессы (`wait PID` — один и возвращает его код выхода). В интерактивной оболочке `jobs` показывает задания, `Ctrl+Z` приостанавливает текущее, `fg` и `bg` возвращают его на передний план или в фон, `kill %1` посылает сигнал заданию 1.

## Поиск и завершение по имени

```console
$ sleep 301 & sleep 301 & pgrep -c -f "sleep 301"; pkill -f "sleep 301"; sleep 0.3; pgrep -c -f "sleep 301"
2
0
```

`pgrep` печатает PID (код 1, если ничего нет), `pkill` посылает сигнал. Флаг `-f` ищет по всей командной строке, а не по имени.

## Типичные ошибки новичков

- ❌ `kill -9` как первый шаг → ✅ сначала `TERM`, подождать, потом `KILL`.
- ❌ `pkill python`, не глядя, что подходит → ✅ `pgrep -a python` сначала.
- ❌ Считать, что `&` переживёт закрытие терминала → ✅ `nohup`, `tmux` или сервис.
- ❌ Путать `kill` с «убить»: это отправка сигнала → ✅ процесс может его обработать или проигнорировать.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [03 · Основы shell](../03-shell-basics/basics.ru.md)

## Источники

- [signal(7) — Linux man pages](https://man7.org/linux/man-pages/man7/signal.7.html)
- [kill(1) — Linux man pages](https://man7.org/linux/man-pages/man1/kill.1.html)
- [ps(1) — Linux man pages](https://man7.org/linux/man-pages/man1/ps.1.html)
- [Bash Reference Manual: Job Control](https://www.gnu.org/software/bash/manual/html_node/Job-Control.html)
