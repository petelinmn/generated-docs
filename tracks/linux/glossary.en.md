---
title: "Glossary: Linux"
lang: en
track: linux
kind: track
doc: glossary
slug: linux
tags: [linux, glossary]
versions: "Ubuntu LTS (WSL2)"
status: draft
updated: 2026-12-09
---

# Glossary: Linux

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Kernel

<!-- match: kernel -->

The core of the system: it manages processes, memory and devices and serves system calls. [More](modules/18-boot-and-kernel/basics.en.md)

## Distribution

<!-- match: distribution, distributions, distro -->

The Linux kernel with a set of programs and a package manager: Ubuntu, Debian, Fedora. [More](modules/01-setup/basics.en.md)

## WSL

<!-- match: WSL, WSL2 -->

Windows Subsystem for Linux. [More](modules/01-setup/basics.en.md)

## Shell

<!-- match: shell, shells -->

The program that reads commands and runs other programs: bash, zsh. [More](modules/03-shell-basics/basics.en.md)

## Environment variable

<!-- match: environment variable, environment variables -->

A named string a process inherits from its parent. [More](modules/03-shell-basics/basics.en.md)

## PATH

<!-- match: =PATH -->

The list of directories where the shell looks for commands. [More](modules/03-shell-basics/basics.en.md)

## Pipe

<!-- match: pipe, pipes, pipeline -->

`a | b`: the output of the first command becomes the input of the second. [More](modules/03-shell-basics/basics.en.md)

## stdin, stdout, stderr

<!-- match: stdin, stdout, stderr -->

A process's standard streams: input, output and error output. [More](modules/03-shell-basics/basics.en.md)

## Redirection

<!-- match: redirection, redirect -->

Sending a stream to a file or another stream: `>`, `>>`, `<`, `2>&1`. [More](modules/03-shell-basics/basics.en.md)

## Exit code

<!-- match: exit code, exit codes, exit status -->

The number a program ends with: 0 is success, anything else a failure. [More](modules/09-bash-scripting/basics.en.md)

## inode

<!-- match: inode, inodes, айнод -->

The file system record with a file's metadata; a directory entry only points to it. [More](modules/02-filesystem/basics.en.md)

## Symbolic and hard link

<!-- match: symlink, symlinks, symbolic link, hard link, hard links -->

A hard link is another name for the same inode; a symbolic link is a file holding a path. [More](modules/02-filesystem/basics.en.md)

## Mount point

<!-- match: mount point, mount points, mounting -->

The directory where another file system appears. [More](modules/13-storage-and-disks/basics.en.md)

## Permissions

<!-- match: permissions -->

Read, write and execute for the owner, the group and others. [More](modules/04-files-and-permissions/basics.en.md)

## root

<!-- match: `root` -->

The superuser with UID 0, allowed almost anything. [More](modules/08-users-and-groups/basics.en.md)

## sudo

<!-- match: sudo -->

Running a command as another user, usually root, according to `sudoers`. [More](modules/08-users-and-groups/basics.en.md)

## setuid

<!-- match: setuid, SUID -->

A file bit: the program runs with the owner's rights, not the caller's. [More](modules/16-security/basics.en.md)

## umask

<!-- match: umask -->

The mask of permissions removed from newly created files. [More](modules/04-files-and-permissions/basics.en.md)

## Regular expression

<!-- match: regular expression, regular expressions, regex -->

A pattern for searching and parsing text. [More](modules/05-text-processing/basics.en.md)

## awk and sed

<!-- match: `awk`, `sed`, awk, sed -->

`sed` transforms a stream line by line, `awk` processes lines by fields. [More](modules/05-text-processing/basics.en.md)

## Process

<!-- match: process, processes -->

A running program with its own PID, memory and open files. [More](modules/06-processes/basics.en.md)

## PID

<!-- match: =PID -->

The numeric process identifier. [More](modules/06-processes/basics.en.md)

## Signal

<!-- match: signal, signals -->

A notification to a process from the kernel or another process: `SIGTERM`, `SIGKILL`, `SIGHUP`. [More](modules/06-processes/basics.en.md)

## Zombie

<!-- match: zombie, zombies -->

A finished process whose exit status the parent has not collected yet. [More](modules/06-processes/basics.en.md)

## Daemon

<!-- match: daemon, daemons -->

A background service process without a terminal. [More](modules/11-systemd/basics.en.md)

## File descriptor

<!-- match: file descriptor, file descriptors -->

The number of a file, socket or pipe opened by a process. [More](modules/06-processes/basics.en.md)

## Package repository

<!-- match: package repository, repositories, apt -->

A server of packages with an index that the package manager installs from. [More](modules/07-packages/basics.en.md)

## systemd

<!-- match: systemd -->

The init and service management system of most distributions. [More](modules/11-systemd/basics.en.md)

## Unit

<!-- match: unit, units, unit file -->
<!-- in: modules/11-systemd, modules/14-scheduling-tasks, recipes/systemd-service-for-app -->

A description of a systemd object: a service, timer, socket or mount. [More](modules/11-systemd/basics.en.md)

## journald

<!-- match: journald, journalctl, journal -->

The systemd log; read it with `journalctl`. [More](modules/11-systemd/basics.en.md)

## cron

<!-- match: cron, crontab -->

The scheduler that runs commands on the timetable in a crontab. [More](modules/14-scheduling-tasks/basics.en.md)

## SSH key

<!-- match: SSH key, SSH keys, key pair, `authorized_keys`, authorized_keys -->

A key pair: the public one goes to the server, the private one stays with you. [More](modules/12-ssh/basics.en.md)

## Port

<!-- match: port, ports -->

The number by which the system picks the program that receives network data. [More](modules/10-networking/basics.en.md)

## DNS

<!-- match: DNS -->

The system that turns names into IP addresses. [More](modules/10-networking/basics.en.md)

## Firewall

<!-- match: firewall, ufw, nftables, iptables -->

A rule-based filter of network traffic. [More](modules/16-security/basics.en.md)

## Partition

<!-- match: partition, partitions -->

A part of a disk set aside for a file system or swap. [More](modules/13-storage-and-disks/basics.en.md)

## LVM

<!-- match: LVM -->

The Logical Volume Manager: it pools disks and lets volumes be resized. [More](modules/13-storage-and-disks/basics.en.md)

## Swap

<!-- match: swap, своп, свопа -->

Disk space where the kernel moves rarely used memory pages. [More](modules/15-performance-troubleshooting/basics.en.md)

## Load average

<!-- match: load average, средняя нагрузка, средней нагрузки -->

The average number of processes running or waiting (on Linux including uninterruptible wait) over 1, 5 and 15 minutes. [More](modules/15-performance-troubleshooting/basics.en.md)

## OOM killer

<!-- match: OOM killer, OOM -->

The kernel mechanism that kills a process when memory runs out. [More](modules/15-performance-troubleshooting/basics.en.md)

## System call

<!-- match: system call, system calls, syscall, syscalls, strace -->

A program's request to the kernel: open a file, create a process. [More](modules/15-performance-troubleshooting/basics.en.md)

## Namespaces

<!-- match: namespaces, namespace -->

Isolation of what a process sees: PIDs, network, mounts, users. The basis of containers. [More](modules/17-namespaces-and-cgroups/basics.en.md)

## cgroups

<!-- match: cgroups, cgroup -->

Limiting and accounting the resources of a group of processes. [More](modules/17-namespaces-and-cgroups/basics.en.md)

## Bootloader

<!-- match: bootloader, boot loader, GRUB -->

The program that loads the kernel when the machine starts. [More](modules/18-boot-and-kernel/basics.en.md)

## initramfs

<!-- match: initramfs, initrd -->

A temporary in-memory file system with the drivers needed before the root is mounted. [More](modules/18-boot-and-kernel/basics.en.md)

## Kernel module

<!-- match: kernel module, kernel modules -->

Code loaded into the running kernel, such as a driver. [More](modules/18-boot-and-kernel/basics.en.md)

## Reverse proxy

<!-- match: reverse proxy, обратный прокси, обратного прокси -->

A server that accepts client requests and forwards them to the applications behind it. [More](recipes/nginx-reverse-proxy/basics.en.md)

## Upstream

<!-- match: upstream -->
<!-- in: tools/nginx, recipes/nginx-reverse-proxy -->

A group of application servers that nginx passes requests to. [More](tools/nginx/advanced.en.md)

## Idempotency

<!-- match: idempotency, idempotent -->

A property of an operation: repeating it does not change the result. [More](tools/ansible/basics.en.md)

## Playbook

<!-- match: playbook, playbooks -->

An Ansible YAML file with tasks for groups of hosts. [More](tools/ansible/basics.en.md)

## Inventory

<!-- match: inventory -->
<!-- in: tools/ansible -->

The list of managed hosts and their groups. [More](tools/ansible/basics.en.md)

## Handler

<!-- match: handler, handlers -->
<!-- in: tools/ansible -->

An Ansible task that runs at the end of a play and only after a change. [More](tools/ansible/basics.en.md)
