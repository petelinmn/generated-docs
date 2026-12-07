---
title: "Quiz: Boot and kernel"
lang: en
track: linux
kind: module
doc: quiz
slug: 18-boot-and-kernel
part: 3
tags: [boot, grub, initramfs, kernel-modules, sysctl]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Quiz: Boot and kernel

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who gets PID 1 after boot?

- A) bash
- B) systemd
- C) GRUB
- D) UEFI

<details><summary>Answer</summary>

**B.** It is the first user space process.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What loads the kernel into memory?

- A) udev
- B) cron
- C) The boot loader (GRUB)
- D) systemd

<details><summary>Answer</summary>

**C.** systemd starts after the kernel.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Kernel parameter files are in:

- A) `/etc/kernel`
- B) `/boot/sys`
- C) `/var/sys`
- D) `/proc/sys`

<details><summary>Answer</summary>

**D.** It is a pseudo file system.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How to list loaded modules?

- A) `lsmod`
- B) `lsblk`
- C) `lsof`
- D) `lscpu`

<details><summary>Answer</summary>

**A.** The data comes from `/proc/modules`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `sysctl --system` do?

- A) Resets to defaults
- B) Applies the files from the system configuration directories
- C) Saves current values
- D) Reboots

<details><summary>Answer</summary>

**B.** Including `/etc/sysctl.d`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why not edit `grub.cfg`?

- A) It is on another host
- B) GRUB does not read it
- C) It is regenerated
- D) It is binary

<details><summary>Answer</summary>

**C.** Change `/etc/default/grub`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 By format an initramfs is:

- A) An ext4 image
- B) A kernel binary
- C) A disk partition
- D) A compressed cpio archive

<details><summary>Answer</summary>

**D.** The kernel unpacks it into memory.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Where to look for the cause of slow boot?

- A) `systemd-analyze blame`
- B) `df -h`
- C) `modinfo`
- D) `uname -r`

<details><summary>Answer</summary>

**A.** Also `critical-chain`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Does `blacklist foo` guarantee a module is not loaded?

- A) Only until reboot
- B) No: it may load as a dependency or manually
- C) Yes, always
- D) Only on UEFI

<details><summary>Answer</summary>

**B.** A blacklist disables loading by alias.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 In a container `sysctl -w vm.swappiness=10` fails because:

- A) The value is invalid
- B) systemd is required
- C) The parameter is global to the kernel and `/proc/sys` is read-only
- D) procps is missing

<details><summary>Answer</summary>

**C.** Change it on the host.
→ [Expert theory](expert.en.md)

</details>
