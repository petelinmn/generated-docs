---
title: "Загрузка и ядро: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Загрузка и ядро: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

| Команда или файл | Назначение |
|---|---|
| `uname -a`, `/proc/version` | версия ядра |
| `/proc/cmdline` | параметры загрузки |
| `dmesg -T`, `journalctl -k` | сообщения ядра |
| `lsmod`, `modinfo`, `modprobe`, `depmod` | модули |
| `sysctl -a`, `-w`, `-p файл`, `--system` | параметры |
| `lspci -k`, `lsusb` | устройства и их драйверы |
| `udevadm monitor`, `udevadm info` | события и свойства устройств |
| `efibootmgr` | записи загрузки UEFI |
| `systemd-analyze` | время и порядок загрузки |
| `mokutil --sb-state` | состояние Secure Boot |

Часто настраиваемые параметры: `net.ipv4.ip_forward`, `net.core.somaxconn`, `vm.swappiness`, `vm.max_map_count`, `vm.overcommit_memory`, `fs.file-max`, `fs.inotify.max_user_watches`, `kernel.pid_max`.

## Внутреннее устройство

Ядро монолитно, но модульно: модуль загружается прямо в адресное пространство ядра, поэтому ошибка в нём может уронить всю систему. Пространство пользователя общается с ядром системными вызовами и псевдофайловыми системами `/proc` и `/sys`. Обнаружив устройство, ядро посылает событие, а `udev` загружает подходящий модуль и создаёт узел в `/dev`.

Доступ к сообщениям ядра может быть ограничен (`kernel.dmesg_restrict`) и в контейнере:

```console
$ dmesg 2>&1 | head -2
dmesg: read kernel buffer failed: Operation not permitted
```

## Подвохи

- **`sysctl -w` не переживает перезагрузку.**
- **Параметр модуля, не загруженного в момент `sysctl --system`,** не применится: загрузите модуль раньше.
- **`blacklist` не запрещает загрузку модуля вручную** или по зависимости.
- **Заполненный `/boot`** ломает установку нового ядра.
- **Новое ядро работает только после перезагрузки**; обновлённый пакет ещё не значит исправленную уязвимость в памяти.
- **Secure Boot** не даст загрузить неподписанный модуль.
- **Контейнер использует ядро хоста:** `uname -r` внутри показывает его.

## Компромиссы

- **Тюнинг sysctl** без измерений часто вредит; меняйте по одному параметру.
- **Свежее ядро** даёт возможности и риск регрессий.
- **Live patching** закрывает уязвимости без перезагрузки, но не заменяет обновление.
- **GRUB** универсален; `systemd-boot` проще, но только для UEFI.

## Вопросы с собеседований

<details><summary>1. Назовите этапы загрузки.</summary>

UEFI, GRUB, ядро с initramfs, настоящий корень, systemd.

→ [основы](basics.ru.md#цепочка-загрузки)

</details>

<details><summary>2. Зачем нужен initramfs?</summary>

Чтобы загрузить драйверы, нужные для монтирования корня.

→ [основы](basics.ru.md#цепочка-загрузки)

</details>

<details><summary>3. Где посмотреть параметры загрузки ядра?</summary>

В `/proc/cmdline`.

→ [основы](basics.ru.md#ядро-и-параметры)

</details>

<details><summary>4. Как сделать sysctl постоянным?</summary>

Файл в `/etc/sysctl.d/`.

→ [основы](basics.ru.md#sysctl)

</details>

<details><summary>5. Чем `modprobe` отличается от `insmod`?</summary>

`modprobe` разрешает зависимости и ищет модуль по имени.

→ [основы](basics.ru.md#модули-ядра)

</details>

<details><summary>6. Что делать после правки `/etc/default/grub`?</summary>

`update-grub`.

→ [продвинутая](advanced.ru.md#grub)

</details>

<details><summary>7. Сервер ушёл в emergency mode. Частая причина?</summary>

Ошибка в `/etc/fstab`.

→ [продвинутая](advanced.ru.md#диагностика-загрузки)

</details>

<details><summary>8. Почему ошибка модуля опасна?</summary>

Он работает в адресном пространстве ядра.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>9. Обновили пакет ядра — уязвимость закрыта?</summary>

Только после перезагрузки (или live patch).

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Какое ядро видит контейнер?</summary>

Ядро хоста.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [13 · Диски и хранение](../../modules/13-storage-and-disks/overview.ru.md)
- [17 · Namespaces и cgroups](../../modules/17-namespaces-and-cgroups/overview.ru.md)

## Источники

- [bootup(7)](https://www.freedesktop.org/software/systemd/man/latest/bootup.html)
- [GRUB manual: configuration](https://www.gnu.org/software/grub/manual/grub/html_node/Simple-configuration.html)
- [Kernel command-line parameters](https://docs.kernel.org/admin-guide/kernel-parameters.html)
- [sysctl(8)](https://man7.org/linux/man-pages/man8/sysctl.8.html)
- [modprobe(8)](https://man7.org/linux/man-pages/man8/modprobe.8.html)
- [initramfs](https://docs.kernel.org/filesystems/ramfs-rootfs-initramfs.html)
