---
title: "Практикум: загрузка и ядро"
lang: ru
track: linux
kind: module
doc: practice
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Практикум: загрузка и ядро

🌐 **Русский** · [English](practice.en.md)

Версия ядра, параметры загрузки, sysctl и модули. Контейнер читает настройки общего ядра, а менять их не может. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq procps kmod > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Часть 1. Ядро и параметры загрузки

```bash
uname -r
uname -m
tr ' ' '\n' < /proc/cmdline | head -4
ls /sys/firmware/efi > /dev/null 2>&1 && echo "booted via UEFI" || echo "no /sys/firmware/efi"
ls /boot | wc -l                        # a container has no kernel image of its own
awk '{printf "up %.0f minutes\n", $1/60}' /proc/uptime
```

```text
6.6.87.2-microsoft-standard-WSL2
x86_64
initrd=\initrd.img
WSL_ROOT_INIT=1
panic=-1
nr_cpus=20
no /sys/firmware/efi
0
up 39 minutes
```

## Часть 2. sysctl: чтение

```bash
cat /proc/sys/kernel/ostype
sysctl net.ipv4.ip_forward vm.swappiness
cat /proc/sys/vm/swappiness
sysctl -a 2>/dev/null | wc -l
sysctl vm.swapiness; echo "exit=$?"     # a typo in a key
```

```text
Linux
net.ipv4.ip_forward = 1
vm.swappiness = 60
60
956
sysctl: cannot stat /proc/sys/vm/swapiness: No such file or directory
exit=1
```

## Часть 3. Изменение из контейнера невозможно

```bash
sysctl -w vm.swappiness=10; echo "exit=$?"
cat /proc/sys/vm/swappiness
```

```text
sysctl: setting key "vm.swappiness", ignoring: Read-only file system
vm.swappiness = 10
exit=0
60
```

**Проверка:** значение не изменилось, хотя код возврата может быть нулевым — проверяйте результат чтением.

## Часть 4. Модули

```bash
wc -l < /proc/modules
lsmod | head -4
```

```text
41
Module                  Size  Used by
nfnetlink_queue        24576  1
nft_queue              12288  8
nft_ct                 20480  1
```

## Часть 5. Изменение на своей машине

⚠️ Проверить: эти команды меняют настройку настоящего ядра и нужны на виртуальной машине или сервере с правами root; при составлении практикума они не выполнялись. Последняя строка возвращает прежнее значение.

```bash
old=$(sysctl -n vm.swappiness)
echo 'vm.swappiness = 10' | sudo tee /etc/sysctl.d/99-shop.conf     # DANGEROUS: affects the whole machine
sudo sysctl --system | grep -A1 99-shop
sudo rm /etc/sysctl.d/99-shop.conf; sudo sysctl -w vm.swappiness=$old
```

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
