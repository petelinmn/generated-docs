---
title: "Производительность и диагностика: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 15-performance-troubleshooting
part: 3
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-07
---

# Производительность и диагностика: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник инструментов

| Область | Инструменты |
|---|---|
| CPU | `uptime`, `top`, `mpstat -P ALL`, `pidstat -u`, `perf` |
| Память | `free`, `vmstat`, `pidstat -r`, `slabtop`, `/proc/<pid>/status` |
| Диск | `df`, `du`, `iostat -x`, `iotop`, `pidstat -d` |
| Сеть | `ss -s`, `ss -tlnp`, `sar -n DEV`, `tcpdump` |
| Процесс | `strace`, `ltrace`, `lsof`, `/proc/<pid>/{fd,limits,stack}` |
| История | `sar` (если включён сбор sysstat), журнал |
| Давление ресурсов | `/proc/pressure/{cpu,memory,io}` (PSI) |

Состояния процессов: `R` выполняется, `S` спит, `D` непрерываемое ожидание, `T` остановлен, `Z` зомби, `I` простаивающий поток ядра.

> ⚠️ Проверить: `perf`, `iotop`, `slabtop`, `sar`, `tcpdump` и PSI здесь не запускались; назначение — по документации.

## Внутреннее устройство

Эти утилиты читают `/proc` и `/sys`: счётчики копятся с загрузки, а инструменты вычисляют разности между двумя замерами — отсюда «первая строка — среднее с загрузки». Load average — экспоненциально сглаженное среднее, поэтому реагирует с запаздыванием. При нехватке памяти ядро сначала освобождает кеш и вытесняет страницы в swap, а если этого мало — OOM killer выбирает процесс и убивает его `SIGKILL`.

## Подвохи

**Зомби** нельзя убить: он уже завершён и ждёт, пока родитель заберёт статус.

```console
$ (sleep 1 & exec sleep 20) &
$ sleep 3
$ ps -o stat,comm --ppid $!
STAT COMMAND
Z    sleep
```

- **Мало `free`** — норма: память занята кешем.
- **Load 8** на 16 ядрах и на 2 ядрах — разные ситуации.
- **Процесс в `D`** не реагирует даже на `SIGKILL`, пока не вернётся из ожидания.
- **`%CPU` в `ps`** — среднее за всю жизнь процесса, в `top` — за интервал.
- **Измерения внутри контейнера** показывают ресурсы хоста; лимиты — в cgroup.

## Компромиссы

- **`strace`** прост и подробен, но дорог; **eBPF** (`bpftrace`, BCC) дешевле, но требует прав и свежего ядра.
- **Разовая диагностика** не заменяет мониторинг с историей (Prometheus + node_exporter).
- **Добавить ресурсы** быстрее, чем искать причину, но утечку это только отложит.

## Вопросы с собеседований

<details><summary>1. Что такое load average?</summary>

Среднее число задач, выполняющихся, готовых или в непрерываемом ожидании, за 1/5/15 минут.

→ [основы](basics.ru.md#нагрузка-и-cpu)

</details>

<details><summary>2. Нагрузка высокая, CPU простаивает. Куда смотреть?</summary>

На ввод-вывод: задачи в состоянии `D`.

→ [основы](basics.ru.md#нагрузка-и-cpu)

</details>

<details><summary>3. Почему `free` показывает мало свободной памяти?</summary>

Память занята кешем; важна колонка `available`.

→ [основы](basics.ru.md#память)

</details>

<details><summary>4. «No space left», а `df -h` показывает свободное место. Почему?</summary>

Могли кончиться inode — `df -i`.

→ [основы](basics.ru.md#диск)

</details>

<details><summary>5. Что значат `si` и `so` в vmstat?</summary>

Подкачку из swap и в swap.

→ [продвинутая](advanced.ru.md#vmstat)

</details>

<details><summary>6. Для чего `strace -f`?</summary>

Следить и за дочерними процессами.

→ [продвинутая](advanced.ru.md#strace)

</details>

<details><summary>7. Файл удалён, а место не освободилось. Почему?</summary>

Его держит открытым процесс; `lsof +L1`.

→ [продвинутая](advanced.ru.md#lsof)

</details>

<details><summary>8. Что означает состояние `D`?</summary>

Непрерываемое ожидание, обычно ввод-вывод.

→ [эксперт](expert.ru.md#справочник-инструментов)

</details>

<details><summary>9. Как убрать зомби?</summary>

Родитель должен вызвать `wait`; либо завершить родителя.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Кто убивает процессы при нехватке памяти?</summary>

OOM killer ядра, сигналом `SIGKILL`.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>11. Чем eBPF лучше strace в production?</summary>

Намного меньшие накладные расходы.

→ [эксперт](expert.ru.md#компромиссы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Процессы](../../modules/06-processes/overview.ru.md)
- модуль 17 дорожной карты (Namespaces и cgroups)
- [Kubernetes: troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.ru.md)

## Источники

- [proc_loadavg(5)](https://man7.org/linux/man-pages/man5/proc_loadavg.5.html)
- [free(1)](https://man7.org/linux/man-pages/man1/free.1.html)
- [vmstat(8)](https://man7.org/linux/man-pages/man8/vmstat.8.html)
- [iostat(1)](https://man7.org/linux/man-pages/man1/iostat.1.html)
- [strace(1)](https://man7.org/linux/man-pages/man1/strace.1.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [The USE method](https://www.brendangregg.com/usemethod.html)
