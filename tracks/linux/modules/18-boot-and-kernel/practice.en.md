---
title: "Practicum: boot and the kernel"
lang: en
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

# Practicum: boot and the kernel

🌐 [Русский](practice.ru.md) · **English**

The kernel version, boot parameters, sysctl and modules. A container reads the settings of the shared kernel but cannot change them. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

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

## Part 1. The kernel and its boot parameters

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

## Part 2. sysctl: reading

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

## Part 3. A container cannot change them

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

**Check:** the value has not changed even though the exit code may be zero: verify by reading.

## Part 4. Modules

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

## Part 5. Changing on your own machine

⚠️ Check: these commands change a setting of a real kernel and need a virtual machine or a server with root; they were not run while the practicum was written. The last line restores the previous value.

```bash
old=$(sysctl -n vm.swappiness)
echo 'vm.swappiness = 10' | sudo tee /etc/sysctl.d/99-shop.conf     # DANGEROUS: affects the whole machine
sudo sysctl --system | grep -A1 99-shop
sudo rm /etc/sysctl.d/99-shop.conf; sudo sysctl -w vm.swappiness=$old
```

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
