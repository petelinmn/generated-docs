---
title: "Загрузка и ядро: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Загрузка и ядро: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

У контейнера нет своего ядра, и он не проходит загрузку: команды ниже выполнялись в контейнере Ubuntu 26.04 под Docker Desktop и показывают ядро его виртуальной машины. Этапы GRUB и UEFI описаны по документации.

## Цепочка загрузки

```mermaid
flowchart LR
    A[UEFI firmware] --> B[GRUB]
    B --> C[kernel + initramfs]
    C --> D[real root filesystem]
    D --> E[systemd, PID 1]
    E --> F[default.target]
```

1. **UEFI** проверяет оборудование и запускает загрузчик с системного раздела EFI.
2. **GRUB** показывает меню, загружает ядро и initramfs, передаёт параметры.
3. **Ядро** инициализирует железо и распаковывает initramfs в память.
4. **/init** из initramfs загружает драйверы, находит корень (LVM, RAID, шифрование) и переключается на него.
5. **systemd** запускает юниты до целевого `default.target`.

> ⚠️ Проверить: этапы 1–4 здесь не воспроизводились.

## Ядро и параметры

```console
$ uname -r
6.6.87.2-microsoft-standard-WSL2
$ uname -m
x86_64
$ cat /proc/cmdline
initrd=\initrd.img WSL_ROOT_INIT=1 panic=-1 nr_cpus=12 hv_utils.timesync_implicit=1 console=hvc0 debug pty.legacy_count=0 WSL_ENABLE_CRASH_DUMP=1
```

Первая команда — версия ядра, `/proc/cmdline` — строка параметров, переданных загрузчиком.

## sysctl

Параметры ядра доступны как файлы в `/proc/sys`; точки в имени соответствуют каталогам.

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

`sysctl -w имя=значение` меняет значение до перезагрузки. В непривилегированном контейнере `/proc/sys` смонтирован только для чтения. Обратите внимание на подвох: эта версия `sysctl` печатает ошибку и «новое» значение, а код возврата 0 — проверяйте результат чтением.

```console
$ sysctl -w vm.swappiness=10; echo "exit=$?"
sysctl: setting key "vm.swappiness", ignoring: Read-only file system
vm.swappiness = 10
exit=0
```

## Модули ядра

```console
$ wc -l < /proc/modules
40
$ lsmod | head -4
Module                  Size  Used by
intel_rapl_msr         16384  0
intel_rapl_common      32768  1 intel_rapl_msr
kvm_intel             356352  0
```

`modinfo <модуль>` — сведения и параметры, `modprobe <модуль>` — загрузить, `modprobe -r` — выгрузить. Файлы модулей лежат в `/lib/modules/$(uname -r)/`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
