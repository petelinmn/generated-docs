---
title: "Environment setup: fundamentals"
lang: en
track: linux
kind: module
doc: basics
slug: 01-setup
part: 1
tags: [linux, wsl, distribution, terminal, shell, setup]
versions: "Ubuntu 26.04 LTS, Bash 5.3, WSL 2"
status: draft
updated: 2026-12-28
---

# Environment setup: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** Windows 10 (version 2004+) or Windows 11, administrator rights for the installation · **Time:** ~1 h

## What this module is about

This is the first module of the track: it prepares the environment in which all the others run. Learning Linux needs a real Linux, not a description of commands, and a place where mistakes break nothing. The module shows how to get such an environment on Windows and how to tell a "live" environment from a disposable one.

By the end of the module the reader can:

- install WSL 2 with Ubuntu and start a shell in it;
- explain how a kernel differs from a distribution and a terminal from a shell;
- determine from `/etc/os-release` and `uname` which system a command runs in;
- choose where it is safe to run risky experiments.

## Why it matters

You learn Linux by using it. You need a place to type commands, make mistakes and start over without losing anything. On Windows the shortest path is WSL 2 (Windows Subsystem for Linux): a real Linux kernel in a lightweight virtual machine managed by Windows.

## Vocabulary

| Term | What it is |
|---|---|
| Kernel | manages processes, memory, devices and filesystems; strictly speaking this is "Linux" |
| Distribution | the kernel plus utilities, a package manager and defaults: Ubuntu, Debian, Fedora |
| Terminal | the window program that shows text and passes input along |
| Shell | the program inside the terminal that parses and runs commands: bash |

## Installing WSL

The commands in this section run in PowerShell on Windows. Install from an administrator prompt, then reboot.

```powershell
wsl --list --online              # distributions available to install
wsl --install -d Ubuntu-26.04    # install a specific one
wsl --list --verbose             # installed distributions, state and WSL version
wsl -d Ubuntu-26.04              # start a shell in it
```

`wsl --install` without `-d` enables the required Windows features and installs the Ubuntu distribution; it only works if WSL is not installed yet. New distributions get WSL 2. On first start you are asked for a user name and a password: this is a Linux user, unrelated to your Windows account.

If you already have Ubuntu, run `wsl -l -v` and check its version with the commands in the next section: this track was verified on Ubuntu 26.04 LTS.

## First commands: where am I

From here on, commands run inside Linux. The output below comes from an Ubuntu 26.04 container on a WSL 2 kernel; your user name will differ.

```bash
grep -E '^(PRETTY_NAME|ID|ID_LIKE|VERSION_CODENAME)=' /etc/os-release
uname -s -r -m
whoami
echo "$SHELL"
bash --version | head -n 1
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
VERSION_CODENAME=resolute
ID=ubuntu
ID_LIKE=debian
Linux 6.6.87.2-microsoft-standard-WSL2 x86_64
ubuntu
/bin/bash
GNU bash, version 5.3.9(1)-release (x86_64-pc-linux-gnu)
```

- `/etc/os-release` describes the distribution; `uname` describes the kernel. They are different versions of different things.
- A prompt like `ubuntu@lab:~$` reads as "user@host:directory". `$` means a regular user, `#` means root.
- `sudo command` runs a single command as root and asks for your Linux password.

## Updating packages

Right after installing, refresh the package index and upgrade:

```bash
sudo apt update          # refresh the package index
sudo apt upgrade         # install newer versions
sudo apt install man-db manpages tree shellcheck bats
```

Packages are covered in [module 07 of the roadmap](../07-packages/overview.en.md).

## Where to experiment

| What you are doing | Where |
|---|---|
| Ordinary exercises | your WSL home directory (`~`) |
| Anything that can break the system (`rm -rf`, permissions on `/etc`, firewall) | a disposable container or a spare distribution |
| You want the clean distribution again | `wsl --export` before experimenting, then `wsl --import` under another name |

A disposable container (needs Docker):

```bash
docker run --rm -it ubuntu:26.04 bash    # everything inside is deleted on exit
```

The container image is minimised: no man pages, many tools are missing, and you are root.

## An analogy: a workshop and test pieces

A home directory in WSL is a workshop: it holds tools and working materials, and order must be kept. A disposable container is a test piece: it can be sawn and broken, then thrown away and a new one taken. The habit of choosing where to try matters more than knowing individual commands: the most instructive commands (`rm -rf`, changing permissions on `/etc`, firewall rules) are exactly the most dangerous.

```mermaid
flowchart LR
    W["Windows"] --> WSL["WSL 2: Linux kernel"]
    WSL --> U["Ubuntu distribution"]
    U --> H["Home directory ~: ordinary exercises"]
    U --> D["Docker"]
    D --> C["Disposable container: risky experiments"]
```

Three concepts that are confused from day one. A **terminal** is a window that shows text and passes key presses. A **shell** (bash) is a program inside the window that parses typed lines and runs commands. The **kernel** is the part of the system that manages processes, memory, devices and file systems. A distribution is a kernel plus a set of utilities and a package manager. So `uname` (about the kernel) and `/etc/os-release` (about the distribution) answer different questions.

## A scenario: "broke it and started over"

The next experiment shows what a "disposable environment" means. The container `learn-lab` is created from the Ubuntu 26.04 image and runs in the background; a file is written in it, then the container is stopped and started again, then deleted, and a new one is created. At the end there is a harmless imitation of a breakage: removing the `ls` command in a disposable container.

```bash
docker run -d --name learn-lab ubuntu:26.04 sleep 600
docker exec learn-lab bash -c 'echo "draft" > /root/note.txt; whoami; ls /root'
docker stop learn-lab; docker start learn-lab
docker exec learn-lab cat /root/note.txt
docker rm -f learn-lab
docker run --rm ubuntu:26.04 bash -c 'ls /root | wc -l; cat /root/note.txt'
docker run --rm ubuntu:26.04 bash -c 'rm /usr/bin/ls; ls'
```

```text
root
note.txt
draft
0
cat: /root/note.txt: No such file or directory
bash: line 1: ls: command not found
```

### Walkthrough

- A `root` user works in the container (the first line `root`): this is normal for a disposable image, but the habit of working as root carries over to real machines and is dangerous ([module 08](../08-users-and-groups/basics.en.md)).
- The file `note.txt` survived stopping and starting the container (`draft`): data is kept in the container layer while it exists. This behaviour explains why a "restart" does not clean the environment.
- After `docker rm -f` the file disappeared: the new container was created from a clean image, and `/root` in it is empty (`0`), while `cat` reports that the file is missing. This very line is the essence of disposability: a return to the initial state with one command.
- Deleting `/usr/bin/ls` in a container with the `--rm` flag is irreversible only for that run: the next run gets a clean image again and `ls` is in place. On an ordinary machine such an error would require restoring from a copy.
- The container runs the same Ubuntu version as the track materials, so the command output matches the text. In WSL experiments in the home directory suit harmless exercises, and everything that changes the system is done in a container.

## When to use what

| Task | Environment | Why |
|---|---|---|
| ordinary exercises with files and commands | the WSL home directory | fast and familiar |
| dangerous commands (`rm -rf`, permissions, firewall) | a disposable container | reset with one command |
| experiments with systemd, boot, the kernel | a virtual machine or a separate distribution | a container lacks init and the kernel |
| checking a script on a clean system | a container of the needed version | repeatability |
| working with Windows files | a directory in WSL, not `/mnt/c` | permissions and speed as in Linux |
| no Windows (macOS, Linux) | the native system or a virtual machine | WSL is not needed |

Comparison: a virtual machine (VirtualBox, Hyper-V) gives a full system with its own kernel but is heavier and slower to start. WSL 2 is also a virtual machine, but a light one integrated with Windows: shared files, fast start. A container has no kernel of its own and uses the host's, so it starts in a second but does not suit experiments with the kernel and boot itself ([Docker](../../../docker/overview.en.md)).

## Try it yourself

1. Run `uname -r` in WSL and in an `ubuntu:26.04` container. Will the results match and why?
2. Create a file in a container with `docker run --name learn-t ubuntu:26.04 bash -c 'touch /root/x'`, then run `docker start -a learn-t` again. Will the file be kept?
3. Can the distribution be determined from the output of `uname -r`?

<details>
<summary>Answers</summary>

1. They match: `6.6.87.2-microsoft-standard-WSL2` both in WSL and in the container. A container has no kernel of its own and uses the host's.
2. Yes: the container `learn-t` was not deleted, so its layer with the file `/root/x` is kept between runs.
3. No: `uname -r` describes only the kernel. The distribution is named by `/etc/os-release`.

</details>

## Beginner mistakes

- ❌ Keeping study files in `/mnt/c/...` → ✅ use `~`: permissions behave like Linux and file operations are faster.
- ❌ Working as root all the time → ✅ a regular user plus `sudo` for single commands.
- ❌ Running `wsl --unregister` to "restart" → ✅ `wsl --terminate` restarts; `--unregister` permanently deletes the distribution and all its data.

## Summary

- Linux is a kernel, and a distribution (Ubuntu) adds utilities and a package manager to it; a terminal shows text and a shell runs commands.
- On Windows WSL 2 suits learning: a real Linux kernel in a light virtual machine.
- The distribution version is shown by `/etc/os-release`, the kernel version by `uname -r`.
- Ordinary exercises are done in the WSL home directory, risky ones in a disposable container or a virtual machine.
- Working as root and learning files in `/mnt/c` are two habits better dropped at once.

**Next:** the environment is ready and the first question is where things lie. [Module 02](../02-filesystem/basics.en.md) explains the file system: the directory tree, paths and links.

## Related materials

- Next: [02 · Filesystem](../02-filesystem/overview.en.md), [03 · Shell basics](../03-shell-basics/overview.en.md)
- Containers as a disposable environment: [Kubernetes 01 · Containers](../../../kubernetes/modules/01-containers/overview.en.md)

## Sources

- [Install WSL](https://learn.microsoft.com/en-us/windows/wsl/install)
- [Basic commands for WSL](https://learn.microsoft.com/en-us/windows/wsl/basic-commands)
- [Working across file systems](https://learn.microsoft.com/en-us/windows/wsl/filesystems)
- [Advanced settings configuration in WSL](https://learn.microsoft.com/en-us/windows/wsl/wsl-config)
- [Comparing WSL versions](https://learn.microsoft.com/en-us/windows/wsl/compare-versions)
- [File permissions for WSL](https://learn.microsoft.com/en-us/windows/wsl/file-permissions)
- [Case sensitivity](https://learn.microsoft.com/en-us/windows/wsl/case-sensitivity)
- [Ubuntu 26.04 LTS release notes: summary for LTS users](https://documentation.ubuntu.com/release-notes/26.04/summary-for-lts-users/)
