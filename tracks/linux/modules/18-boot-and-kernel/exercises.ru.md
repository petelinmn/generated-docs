---
title: "Упражнения: Загрузка и ядро"
lang: ru
track: linux
kind: module
doc: exercises
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Упражнения: Загрузка и ядро

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Прочитать параметр

**Задача:** выведите `kernel.hostname` двумя способами.

**Ожидаемый результат:** две одинаковые строки.

<details><summary>Подсказка</summary>

`sysctl -n` и `/proc/sys`.

</details>

<details><summary>Решение</summary>

```console
$ sysctl -n kernel.hostname | wc -l
1
$ cmp <(sysctl -n kernel.hostname) /proc/sys/kernel/hostname && echo same
same
```

</details>

## 2. Постоянная настройка

**Задача:** создайте файл, включающий пересылку IPv4 после перезагрузки.

**Ожидаемый результат:** одна строка в `/etc/sysctl.d`.

<details><summary>Подсказка</summary>

`net.ipv4.ip_forward`.

</details>

<details><summary>Решение</summary>

```console
$ echo 'net.ipv4.ip_forward = 1' > /etc/sysctl.d/99-forward.conf
$ cat /etc/sysctl.d/99-forward.conf
net.ipv4.ip_forward = 1
```

</details>

## 3. Что в initramfs

**Задача:** убедитесь, что в архиве из примера есть файл `init`.

**Ожидаемый результат:** строка `init`.

<details><summary>Подсказка</summary>

`cpio -t`.

</details>

<details><summary>Решение</summary>

```console
$ zcat /lab/initrd.img | cpio -t --quiet | grep -x init
init
```

</details>
