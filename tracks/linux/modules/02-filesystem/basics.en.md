---
title: "Linux filesystem: fundamentals"
lang: en
track: linux
kind: module
doc: basics
slug: 02-filesystem
part: 1
tags: [linux, filesystem, fhs, inode, hard-link, symlink, path]
versions: "Ubuntu 26.04 LTS, Bash 5.3, WSL 2"
status: draft
updated: 2026-12-28
---

# Linux filesystem: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [environment setup](../01-setup/basics.en.md) · **Time:** ~2 h

## What this module is about

After the [environment setup](../01-setup/basics.en.md) there is a working shell. Any work in Linux starts with files: configuration, logs, programs and even information about processes lie in one directory tree. The module explains how it is arranged and how to move around it.

By the end of the module the reader can:

- read absolute and relative paths and perform basic file operations;
- explain the purpose of the main directories (`/etc`, `/var`, `/usr`, `/tmp`);
- tell a hard link from a symbolic link and know what an inode is;
- apply symbolic links for switchable application releases.

## Why it matters

Settings, logs, programs, devices and process information are all exposed as files in a single tree. If you know where things live and how paths work, you find the cause of a problem instead of wandering through directories.

## One tree

There are no drive letters: everything starts at the root `/`, and other disks and filesystems are mounted onto directories of that tree.

| Directory | Contents |
|---|---|
| `/etc` | configuration of this machine |
| `/home`, `/root` | home directories of users and of root |
| `/usr` | programs and libraries from packages; `/usr/local` is what you install by hand |
| `/opt` | third-party add-on packages, one directory each |
| `/var` | changing data: `/var/log` for logs, `/var/lib` for service state |
| `/tmp`, `/var/tmp` | temporary files; may be deleted without notice |
| `/run` | information about the running system since boot |
| `/dev` | device files |
| `/proc`, `/sys` | virtual filesystems: processes and the kernel |
| `/mnt`, `/media` | temporary mounts and removable media |
| `/srv` | data served by this server |
| `/boot` | boot loader and kernel files |

On Ubuntu `/bin`, `/sbin` and `/lib` are symbolic links into `/usr`. The reference is built in: `man hier`.

## Paths

- An **absolute** path starts with `/`; a **relative** one is resolved from the current directory.
- `.` is the current directory, `..` the parent, `~` your home (expanded by the shell), `cd -` the previous directory.

```bash
pwd
mkdir -p project/src project/docs
cd project/src; pwd
cd ../docs; pwd
cd -
cd ~; pwd
```

```text
/home/ubuntu/lab
/home/ubuntu/lab/project/src
/home/ubuntu/lab/project/docs
/home/ubuntu/lab/project/src
/home/ubuntu
```

## Basic operations

```bash
mkdir notes
echo 'first line' > notes/a.txt
cp notes/a.txt notes/b.txt
mv notes/b.txt notes/c.txt
ls notes
cat notes/c.txt
rm notes/c.txt
cp -r notes backup
ls -R .
```

```text
a.txt
c.txt
first line
.:
backup
notes

./backup:
a.txt

./notes:
a.txt
```

`rm` deletes with no recycle bin. `cp -r` and `rm -r` handle a directory with its contents; `mkdir -p` creates missing parents.

## File names

Case matters. An extension is just part of the name and does not define the type. A name starting with a dot is hidden from `ls`. Quote names that contain spaces.

```bash
touch visible .hidden 'two words.txt'
ls
ls -A
ls 'two words.txt'
```

```text
two words.txt
visible
.hidden
two words.txt
visible
two words.txt
```

## File types

The first character in `ls -l`: `-` regular file, `d` directory, `l` symbolic link, `c` and `b` character and block device, `p` named pipe, `s` socket. `file` determines the type from the content.

```bash
file /etc /bin /etc/hostname /dev/null
ls -l /dev/null
mkfifo pipe; ls -l pipe | cut -c1-10
```

```text
/etc:          directory
/bin:          symbolic link to usr/bin
/etc/hostname: ASCII text
/dev/null:     character special (1/3)
crw-rw-rw- 1 root root 1, 3 Nov 25 18:10 /dev/null
prw-r--r--
```

## inodes and links

A file has an **inode**: a record with type, permissions, owner, size, timestamps and data location. The name is not in the inode: a directory maps names to inode numbers.

- A **hard link** is another name for the same inode.
- A **symbolic link** is a separate file that stores a path.

```bash
echo hello > a.txt
ln a.txt hard.txt
ln -s a.txt soft.txt
ls -li
```

```text
total 8
336077 -rw-r--r-- 2 ubuntu ubuntu 6 Nov 25 18:24 a.txt
336077 -rw-r--r-- 2 ubuntu ubuntu 6 Nov 25 18:24 hard.txt
336084 lrwxrwxrwx 1 ubuntu ubuntu 5 Nov 25 18:24 soft.txt -> a.txt
```

The first column is the inode number (yours will differ). `a.txt` and `hard.txt` share it, and the `2` after the permissions is the number of names. Now remove the original name:

```bash
echo hello > a.txt
ln a.txt hard.txt
ln -s a.txt soft.txt
rm a.txt
cat hard.txt
cat soft.txt
```

```text
hello
cat: soft.txt: No such file or directory
```

The data lives while at least one name exists. The symbolic link now points to nothing.

## An analogy: a card index and shortcuts

A file system resembles a library card index. A directory is a drawer with cards, a card (a name) points to a book (data) on a shelf. A hard link is a second card for the same book: removing one card does not lose the book while at least one remains. A symbolic link is a note "see drawer 5, card 3": if the card is removed, the note points into the void.

```mermaid
flowchart LR
    N1["Name: a.txt"] --> I["inode 336077: permissions, owner, size, data blocks"]
    N2["Name: hard.txt"] --> I
    S["soft.txt (symbolic link)"] -.->|"path a.txt"| N1
```

## A scenario: application releases with a switch

A typical use of symbolic links on servers: each application version lies in its own directory `releases/vN`, and the link `current` points to the active one. Switching a version means changing one link, i.e. instant and reversible. Configuration shared by the versions lies in `shared`, and each release refers to it. The scenario was run in an Ubuntu 26.04 container as root:

```bash
mkdir -p /srv/shop/releases/v1 /srv/shop/releases/v2 /srv/shop/shared
echo "version 1" > /srv/shop/releases/v1/index.html
echo "version 2" > /srv/shop/releases/v2/index.html
echo "db=prod" > /srv/shop/shared/app.conf
cd /srv/shop
ln -s releases/v1 current
ln -s ../../shared/app.conf releases/v1/app.conf
ln -s ../../shared/app.conf releases/v2/app.conf
ls -l
echo "--- served:"; cat current/index.html; cat current/app.conf
echo "--- switch to v2"
ln -sfn releases/v2 current
readlink current; cat current/index.html
echo "--- rollback"
ln -sfn releases/v1 current; readlink current; cat current/index.html
echo "--- broken link"
rm -r releases/v1; ls -l current; cat current/index.html || true
find /srv/shop -xtype l
echo "--- hard links"
dd if=/dev/zero of=big.bin bs=1M count=5 status=none
ln big.bin big2.bin
stat -c '%n inode=%i links=%h size=%s' big.bin big2.bin
```

```text
total 8
lrwxrwxrwx 1 root root   11 Dec 24 13:30 current -> releases/v1
drwxr-xr-x 4 root root 4096 Dec 24 13:30 releases
drwxr-xr-x 2 root root 4096 Dec 24 13:30 shared
--- served:
version 1
db=prod
--- switch to v2
releases/v2
version 2
--- rollback
releases/v1
version 1
--- broken link
lrwxrwxrwx 1 root root   11 Dec 24 13:30 current -> releases/v1
cat: current/index.html: No such file or directory
/srv/shop/current
--- hard links
big.bin inode=538408 links=2 size=5242880
big2.bin inode=538408 links=2 size=5242880
```

### Walkthrough

- `ls -l` shows the link as `current -> releases/v1`: the first letter `l` means a symbolic link, and after the arrow is the path it stores. The path is relative, so the directory `/srv/shop` can be moved as a whole and the link will not break.
- `current/index.html` and `current/app.conf` are read "through" the link: the system substitutes the path and opens `releases/v1/index.html`. In `app.conf` the link leads to `../../shared/app.conf`. A relative path in a link is counted from the directory where the link itself lies (`releases/v1`), not from the current directory.
- `ln -sfn releases/v2 current` replaces the link: the `-f` key overwrites the existing one, and `-n` prevents entering the old link to a directory and creating a link inside `releases/v1`. Without `-n` the result is wrong.
- A rollback is the same command with another target. The application does not need to copy files, the switch is instant, which is why sites and services are deployed this way.
- After `rm -r releases/v1` the link `current` stayed but points to a non-existent directory: `cat` reports `No such file or directory` and `find -xtype l` finds "broken" links. A symbolic link knows nothing about the fate of its target.
- A hard link works differently: `big.bin` and `big2.bin` have one inode (`538408`) and a name counter `links=2`; the size `5242880` bytes (5 MiB) is stored once. Hard links do not cross file system boundaries and do not apply to directories, so only symbolic ones suit switchable releases.

## How the system finds a file

When a program opens the path `/srv/shop/current/index.html`, the system walks it component by component: it finds the entry `srv` in the root directory, `shop` in it, then `current`. Each directory entry maps a name to an inode number, and the inode stores the object's type and points to the data. If a symbolic link is met on the path, the system reads the path stored in it and continues the search by that; hard links need no separate step because the name already points straight at the inode. This explains why deleting a name (`rm`) does not erase data at once: the system decrements the name counter and frees the data blocks only when the counter reaches zero and nobody holds the file open any more.

## When to use what

| Task | Solution | Why |
|---|---|---|
| switchable application versions | a symbolic link `current` | changes atomically and reversibly |
| a second access point to a file on one partition | a hard link | data is stored once, the original name is not critical |
| a link to a directory or another partition | a symbolic link | hard ones cannot |
| temporary data that may be lost | `/tmp` | cleaned by the system |
| machine settings | `/etc` | a single place, under version control |
| logs and service state | `/var/log`, `/var/lib` | changing data apart from programs |
| data the server serves | `/srv` | an FHS convention |

Comparison: in Windows the familiar "shortcuts" (`.lnk`) are files understood by the Explorer, not by the file system, and drives have separate letters. In Linux links work at the system level, and any program opens a file through a link without noticing the substitution. Windows analogues are junctions and symbolic links in NTFS (`mklink`). Containers use the same directory hierarchy ([Kubernetes: storage](../../../kubernetes/modules/08-storage/basics.en.md)).

## Try it yourself

1. Run `ln -sf releases/v2 current` instead of `ln -sfn` with an existing link to a directory. Where will the new link end up?
2. Delete `big.bin` and read `big2.bin`. What happens and what is the `links` counter?
3. Create a symbolic link with an absolute path and move the directory. What happens to the link?

<details>
<summary>Answers</summary>

1. The link `current` stays at `releases/v1`, and the new link `v2 -> releases/v2` appears inside `releases/v1`: without `-n` the command treats `current` as a directory and creates a link in it.
2. `big2.bin` is readable (`x`) and the `links` counter becomes 1: data lives while at least one name remains.
3. The link breaks: it stores the absolute path `/tmp/a/d/f`, which does not exist after the move (`No such file or directory`). A relative link inside the moved directory would have kept working.

</details>

## Beginner mistakes

- ❌ `rm -r $dir/*` with an empty variable → ✅ `echo` it first to see the expansion; use `"${dir:?}"` in scripts.
- ❌ Treating the extension as the file type → ✅ `file`.
- ❌ Keeping anything important in `/tmp` → ✅ use your home directory.

## Summary

- A file system is one tree from `/`; disks and partitions are attached (mounted) to directories, and `/etc`, `/var`, `/usr`, `/tmp` have agreed purposes.
- A path is absolute (from `/`) or relative (from the current directory); `..`, `.` and `~` are shortcuts.
- Data is stored in an inode and a name is a directory entry; a hard link is another name of the same inode, a symbolic link is a separate file with a path.
- Symbolic links suit switchable releases but point into the void if the target is deleted.
- Before `rm -r` with a variable, check that it is not empty.

**Next:** it is now known where things lie, and what remains is to learn to work with the command line conveniently. [Module 03](../03-shell-basics/basics.en.md) shows help, history, redirections and pipelines.

## Related materials

- Prerequisites: [01 · Environment setup](../01-setup/overview.en.md)
- Next: [03 · Shell basics](../03-shell-basics/overview.en.md)
- Files and streams from a program: [Node.js: files, streams, processes](../../../javascript/modules/16-nodejs-files-streams-processes/overview.en.md)
- Storage in a cluster: [Kubernetes 08 · Storage](../../../kubernetes/modules/08-storage/overview.en.md)

## Sources

- [hier(7)](https://man7.org/linux/man-pages/man7/hier.7.html)
- [inode(7)](https://man7.org/linux/man-pages/man7/inode.7.html)
- [symlink(7)](https://man7.org/linux/man-pages/man7/symlink.7.html)
- [path_resolution(7)](https://man7.org/linux/man-pages/man7/path_resolution.7.html)
- [proc_sys_fs(5)](https://man7.org/linux/man-pages/man5/proc_sys_fs.5.html)
- [ln(1)](https://man7.org/linux/man-pages/man1/ln.1.html)
