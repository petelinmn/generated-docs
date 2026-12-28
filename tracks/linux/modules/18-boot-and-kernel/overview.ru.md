---
title: "Загрузка и ядро"
lang: ru
track: linux
kind: module
doc: overview
slug: 18-boot-and-kernel
part: 3
levels: [1, 2, 3, 4]
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Загрузка и ядро

🌐 **Русский** · [English](overview.en.md)

> Модуль: что происходит от включения машины до приглашения входа и как настраивать ядро.

## Коротко

Загрузка идёт по цепочке: **прошивка (UEFI)** → **загрузчик (GRUB)** → **ядро** и **initramfs** → **настоящий корень** → **systemd** (PID 1). Загрузчик передаёт ядру параметры (виден результат в `/proc/cmdline`). Ядро расширяется **модулями**, а настраивается на лету через **sysctl** (`/proc/sys`). Понимать цепочку нужно, чтобы чинить незагружающийся сервер: по тому, на каком этапе всё остановилось, ясно, где искать.

## Ключевые идеи

- initramfs — маленькая временная файловая система с драйверами, нужными для монтирования настоящего корня.
- Параметры загрузки видны в `/proc/cmdline`.
- `modprobe` загружает модуль вместе с зависимостями.
- `sysctl` читает и меняет параметры ядра; постоянные — в `/etc/sysctl.d/`.
- `journalctl -b` и `dmesg` — главные источники при сбоях загрузки.
- Старые ядра в меню GRUB — путь отката.

## Минимальный пример

```console
$ cat /proc/sys/kernel/ostype
Linux
$ sysctl net.ipv4.ip_forward vm.swappiness
net.ipv4.ip_forward = 1
vm.swappiness = 60
$ cat /proc/sys/vm/swappiness
60
$ sysctl -a 2>/dev/null | wc -l
956
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Включить пересылку пакетов | `sysctl` + файл в `/etc/sysctl.d` |
| Подгрузить драйвер при старте | `/etc/modules-load.d` |
| Изменить параметр загрузки | `/etc/default/grub` + `update-grub` |
| Сервер не грузится | меню GRUB, `journalctl -b -1`, rescue-режим |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | этапы загрузки, параметры ядра, модули |
| [2. Продвинутая теория](advanced.ru.md) | GRUB, initramfs, sysctl, диагностика загрузки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 18-boot-and-kernel level 5` |
| 6. Тесты | пока не создан — `/learn linux 18-boot-and-kernel level 6` |

## Связанные материалы

- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [13 · Диски и хранение](../../modules/13-storage-and-disks/overview.ru.md)
- [17 · Namespaces и cgroups](../../modules/17-namespaces-and-cgroups/overview.ru.md)
