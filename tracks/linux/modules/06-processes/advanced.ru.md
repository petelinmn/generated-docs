---
title: "Процессы и сигналы: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-28
---

# Процессы и сигналы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков (см. условия в базовой теории).

## trap: обработать сигнал в скрипте

```bash
#!/usr/bin/env bash
trap 'echo "got TERM, cleaning up"; exit 0' TERM
trap 'echo "exit trap"' EXIT
echo started
while true; do sleep 0.2; done
```

```console
$ ./t.sh & p=$!; sleep 1; kill -TERM $p; wait $p; echo "exit=$?"
started
got TERM, cleaning up
exit trap
exit=0
```

Обработчик `TERM` прибрал за собой и вышел с кодом 0; ловушка `EXIT` сработала при выходе. Если скрипт **игнорирует** `TERM` (`trap '' TERM`), он продолжает жить:

```console
$ ./ign.sh & p=$!; sleep 1; kill -TERM $p; sleep 0.5; kill -0 $p && echo "still alive"; kill -9 $p; wait $p 2>/dev/null; echo "exit=$?"
still alive
exit=137
```

`KILL` и `STOP` перехватить или игнорировать нельзя.

## Приостановка и возобновление

```console
$ sleep 300 & p=$!; sleep 0.3; kill -STOP $p; sleep 0.2; ps -o stat,comm -p $p; kill -CONT $p; sleep 0.2; ps -o stat,comm -p $p; kill $p
STAT COMMAND
T    sleep
STAT COMMAND
S    sleep
```

`STOP` переводит процесс в состояние `T`, `CONT` возвращает его в работу. Так работают `Ctrl+Z` и `fg`.

## Зомби и сироты

```console
$ bash z.sh & sleep 0.5; ps -eo pid,ppid,stat,comm | grep -E "STAT|Z|sleep"; wait
    PID    PPID STAT COMMAND
     69       1 S    sleep
     71      69 Z    bash
```

Скрипт `z.sh` запускает в фоне короткий подпроцесс и заменяет себя на `sleep` (`exec`), который не вызывает `wait`. Завершившийся потомок остаётся записью в таблице процессов в состоянии `Z` (зомби), пока родитель не заберёт код выхода или сам не завершится. Убить зомби нельзя: он уже мёртв, нужно разобраться с родителем. Если родитель умирает раньше потомков, их усыновляет PID 1.

## Приоритет: nice и renice

```console
$ nice -n 10 bash -c "ps -o ni= -p \$\$"
 10
$ sleep 300 & p=$!; renice -n 15 -p $p; ps -o pid,ni -p $p; kill $p
116 (process ID) old priority 0, new priority 15
    PID  NI
    116  15
```

Значение `nice` от −20 (самый высокий приоритет) до 19 (самый низкий). Повышать приоритет (уменьшать значение) может только root; в контейнере без нужной возможности `nice -n -5` печатает предупреждение `setpriority: Permission denied`.

## Фоновая работа после выхода

```console
$ nohup sleep 300 >/dev/null 2>&1 & p=$!; sleep 0.3; ps -o stat,comm -p $p; kill $p
STAT COMMAND
S    sleep
$ setsid sleep 300 & sleep 0.3; ps -o pid,ppid,sid,comm -C sleep; pkill sleep
    PID    PPID     SID COMMAND
     92       1      92 sleep
```

- `nohup` игнорирует `HUP`, поэтому процесс переживает закрытие терминала.
- `setsid` запускает процесс в новой сессии: у него новый `SID` и нет управляющего терминала.
- Для длительных задач на сервере лучше `tmux` или сервис systemd.

## /proc: что творится внутри

```console
$ sleep 300 & p=$!; sleep 0.3; cat /proc/$p/cmdline | tr "\0" " "; echo; grep -E "^(Name|State|PPid)" /proc/$p/status; kill $p
sleep 300
Name:	sleep
State:	S (sleeping)
PPid:	1
```

В `/proc/PID` лежат `cmdline` (аргументы, разделённые нулевыми байтами), `status`, `cwd` и `exe` (символические ссылки на рабочий каталог и исполняемый файл), `fd/` (открытые дескрипторы), `limits`. `/proc/loadavg` содержит средние нагрузки за 1, 5 и 15 минут и ещё два поля.

## Лучшие практики

- Завершайте процессы так: `TERM`, пауза, затем `KILL`.
- В скриптах очищайте за собой через `trap … EXIT`.
- Не используйте `kill -9` по привычке: он не даёт процессу прибраться.
- Для служб — systemd, а не самодельные `&` и `nohup`.
- Проверяйте цель через `pgrep -a`, прежде чем `pkill`.

## Частые ошибки

- ❌ Пытаться убить зомби → ✅ разбираться с родителем.
- ❌ Ловить `KILL` в `trap` → ✅ это невозможно, используйте `TERM`.
- ❌ Ждать, что `nice -n -5` сработает без прав → ✅ нужен root или `CAP_SYS_NICE`.
- ❌ Забыть `wait` для фоновых процессов в скрипте → ✅ `wait` перед выходом.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [signal(7) — Linux man pages](https://man7.org/linux/man-pages/man7/signal.7.html)
- [proc(5) — Linux man pages](https://man7.org/linux/man-pages/man5/proc.5.html)
- [nice(1) — Linux man pages](https://man7.org/linux/man-pages/man1/nice.1.html)
- [credentials(7): sessions and process groups](https://man7.org/linux/man-pages/man7/credentials.7.html)
- [Bash Reference Manual: trap](https://www.gnu.org/software/bash/manual/html_node/Bourne-Shell-Builtins.html)
