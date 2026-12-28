---
title: "Производительность и диагностика"
lang: ru
track: linux
kind: module
doc: overview
slug: 15-performance-troubleshooting
part: 3
levels: [1, 2, 3, 4]
tags: [performance, load-average, strace, lsof, troubleshooting]
versions: "Ubuntu 26.04, procps, sysstat"
status: draft
updated: 2026-12-28
---

# Производительность и диагностика

🌐 **Русский** · [English](overview.en.md)

> Модуль: как понять, почему сервер тормозит — нагрузка, память, диск, системные вызовы и открытые файлы.

## Коротко

Диагностика начинается с четырёх ресурсов: **CPU, память, диск, сеть**. Для первого взгляда — `uptime` (load average), `top`, `free`, `df`. Чтобы увидеть динамику — `vmstat`, `iostat`, `pidstat` из пакета sysstat. Чтобы понять, что делает конкретный процесс, — `strace` (системные вызовы) и `lsof` (открытые файлы и сокеты). Полезная схема — метод USE: для каждого ресурса проверить загрузку, насыщение (очереди) и ошибки.

## Ключевые идеи

- Load average — среднее число задач, выполняющихся или ждущих (включая непрерываемое ожидание), за 1, 5 и 15 минут.
- Свободная память — это `available`, а не `free`: кеш можно освободить.
- Диск может кончиться по байтам и по inode.
- `vmstat`: колонки `r`, `b`, `si`, `so`, `wa` говорят о насыщении.
- `strace` показывает, что программа просит у ядра и что получает в ответ.
- Удалённый, но открытый файл продолжает занимать место.

## Минимальный пример

```console
$ sleep 300 > /lab/held.log &
$ lsof /lab/held.log | awk '{print $1, $4, $9}'
COMMAND FD NAME
sleep 1w /lab/held.log
$ rm /lab/held.log
$ lsof +L1 | awk '{print $1, $4, $8, $10, $11}'
COMMAND FD NLINK NAME 
sleep 1w 0 /lab/held.log (deleted)
$ ls -l /proc/$(pgrep -n sleep)/fd | awk '/held/ {print $9, $10, $11, $12}'
1 -> /lab/held.log (deleted)
$ kill $(pgrep -n sleep); echo stopped
stopped
```

## Когда использовать и когда нет

| Симптом | С чего начать |
|---|---|
| Всё медленно | `uptime`, `vmstat 1`, `top` |
| Процесс убит | `journalctl -k` (OOM) |
| «No space left» | `df -h`, `df -i`, `lsof +L1` |
| Программа молча падает | `strace -f` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | load average, CPU, память, диск |
| [2. Продвинутая теория](advanced.ru.md) | vmstat, iostat, strace, lsof, метод поиска причины |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 15-performance-troubleshooting level 5` |
| 6. Тесты | пока не создан — `/learn linux 15-performance-troubleshooting level 6` |

## Связанные материалы

- [06 · Процессы](../../modules/06-processes/overview.ru.md)
- модуль 17 дорожной карты (Namespaces и cgroups)
- [Kubernetes: troubleshooting](../../../kubernetes/modules/21-troubleshooting/overview.ru.md)
- [Рецепт: анализ логов](../../recipes/log-analysis/overview.ru.md)
- [Рецепт: закончилось место на диске](../../recipes/disk-full-troubleshooting/overview.ru.md)
