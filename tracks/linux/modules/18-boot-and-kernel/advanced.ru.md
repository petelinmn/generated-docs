---
title: "Загрузка и ядро: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Загрузка и ядро: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md).

## Постоянные настройки

```console
$ printf '%s\n' 'vm.swappiness = 10' 'net.core.somaxconn = 4096' > /etc/sysctl.d/90-app.conf
$ mkdir -p /etc/modules-load.d && echo 'br_netfilter' > /etc/modules-load.d/k8s.conf
$ echo 'blacklist pcspkr' > /etc/modprobe.d/blacklist-pcspkr.conf
$ ls /etc/sysctl.d/ /usr/lib/sysctl.d/ 2>/dev/null
/etc/sysctl.d/:
90-app.conf
README.sysctl

/usr/lib/sysctl.d/:
55-bufferbloat.conf
55-console-messages.conf
55-ipv6-privacy.conf
55-kernel-hardening.conf
55-magic-sysrq.conf
55-map-count.conf
55-network-security.conf
55-ptrace.conf
55-zeropage.conf
```

| Файл | Действие |
|---|---|
| `/etc/sysctl.d/*.conf` | параметры при загрузке; применить сразу — `sysctl --system` |
| `/etc/modules-load.d/*.conf` | модули для загрузки при старте |
| `/etc/modprobe.d/*.conf` | параметры модулей и blacklist |

Файлы читаются в порядке имён: более поздний переопределяет.

## GRUB

Настройки — в `/etc/default/grub` и `/etc/default/grub.d/`:

```bash
GRUB_TIMEOUT=5
GRUB_CMDLINE_LINUX_DEFAULT="quiet splash"
GRUB_CMDLINE_LINUX="console=ttyS0,115200"
```

После изменения — `sudo update-grub` (на RHEL — `grub2-mkconfig -o /boot/grub2/grub.cfg`). Файл `grub.cfg` генерируется: не правьте его руками. Разово параметры меняют в меню клавишей `e`.

Полезные параметры: `systemd.unit=rescue.target`, `systemd.unit=emergency.target`, `nomodeset`, `init=/bin/bash` (крайний случай).

> ⚠️ Проверить: настройки GRUB приведены по руководству GRUB и не проверялись запуском. Ошибка в них может сделать машину незагружаемой: имейте доступ к консоли.

## initramfs изнутри

initramfs — это сжатый cpio-архив с программой `/init`. Соберём игрушечный и посмотрим содержимое:

```console
$ mkdir -p /lab/ir/bin /lab/ir/etc && cd /lab/ir
$ printf '%s\n' '#!/bin/sh' 'echo "mount the real root here"' > init && chmod +x init
$ find . | cpio -o -H newc --quiet | gzip > /lab/initrd.img
$ zcat /lab/initrd.img | cpio -t --quiet
.
bin
etc
init
$ cd /lab
```

Настоящий образ пересобирают `update-initramfs -u` (Debian/Ubuntu) или `dracut -f` (RHEL, Fedora), а смотрят `lsinitramfs` или `lsinitrd`. Ubuntu в новых версиях переходит на генератор dracut.

> ⚠️ Проверить: какой генератор используется в конкретной версии Ubuntu, проверьте на самой системе.

## Диагностика загрузки

| Симптом | Где искать |
|---|---|
| Нет меню загрузчика | прошивка, порядок загрузки, раздел EFI |
| `grub rescue>` | GRUB не нашёл свои файлы |
| `Kernel panic: unable to mount root` | параметр `root=`, initramfs без нужного драйвера |
| Оболочка `(initramfs)` | корень не найден или повреждён |
| `emergency mode` | ошибка в `/etc/fstab` или `fsck` |
| Долгая загрузка | `systemd-analyze blame`, `critical-chain` |

Логи прошлой загрузки: `journalctl -b -1 -p err` (если журнал постоянный).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
