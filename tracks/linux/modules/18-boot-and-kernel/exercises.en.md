---
title: "Exercises: Boot and kernel"
lang: en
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

# Exercises: Boot and kernel

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Read a parameter

**Task:** print `kernel.hostname` in two ways.

**Expected result:** two identical lines.

<details><summary>Hint</summary>

`sysctl -n` and `/proc/sys`.

</details>

<details><summary>Solution</summary>

```console
$ sysctl -n kernel.hostname | wc -l
1
$ cmp <(sysctl -n kernel.hostname) /proc/sys/kernel/hostname && echo same
same
```

</details>

## 2. A persistent setting

**Task:** create a file enabling IPv4 forwarding after reboot.

**Expected result:** one line in `/etc/sysctl.d`.

<details><summary>Hint</summary>

`net.ipv4.ip_forward`.

</details>

<details><summary>Solution</summary>

```console
$ echo 'net.ipv4.ip_forward = 1' > /etc/sysctl.d/99-forward.conf
$ cat /etc/sysctl.d/99-forward.conf
net.ipv4.ip_forward = 1
```

</details>

## 3. What is in the initramfs

**Task:** make sure the archive from the example contains `init`.

**Expected result:** the line `init`.

<details><summary>Hint</summary>

`cpio -t`.

</details>

<details><summary>Solution</summary>

```console
$ zcat /lab/initrd.img | cpio -t --quiet | grep -x init
init
```

</details>
