---
title: "Files and permissions: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 04-files-and-permissions
part: 1
tags: [linux, file-permissions, chmod, umask, acl, setuid]
versions: "Ubuntu 26.04 LTS, Bash 5.3, uutils coreutils 0.10"
status: draft
updated: 2026-12-28
---

# Files and permissions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [filesystem](../02-filesystem/basics.en.md), [shell](../03-shell-basics/basics.en.md) · **Time:** ~2 h

Output was produced in an `ubuntu:26.04` container. This release ships `uutils coreutils` (`ls`, `chmod`, `stat` and others), so some error texts differ from GNU coreutils.

> ⚠️ The examples create users and change owners. Run them only in a disposable environment, as root: `docker run --rm -it ubuntu:26.04 bash`, then `apt-get update && apt-get install -y acl`.

Setup used by the examples:

```bash
useradd -m ann && useradd -m bob && groupadd devs
usermod -aG devs ann && usermod -aG devs bob
mkdir /lab && chmod 755 /lab && cd /lab
```

## What this module is about

The commands from [module 03](../03-shell-basics/basics.en.md) read and write files, and the system must decide who is allowed to. Access permissions protect users' files from each other and from mistakes, and on a server with several people they determine who may deploy, read logs and change settings.

By the end of the module the reader can:

- read a permission string like `-rw-r--r--` and the numeric form `644`;
- change the mode (`chmod`), the owner and the group (`chown`, `chgrp`);
- explain how directory permissions differ from file permissions;
- set up a shared directory for a group using `umask` and the setgid bit.

## Reading permissions

```bash
umask 022
touch f && mkdir d
stat -c '%A %a %U:%G %n' f d
```

```text
-rw-r--r-- 644 root:root f
drwxr-xr-x 755 root:root d
```

The first character is the type (`-` file, `d` directory, `l` link). Then three groups of `rwx`: owner, group, others. In numbers r=4, w=2, x=1, so `rw-r--r--` is `644`.

## Changing the mode

```bash
touch m
chmod 640 m;            stat -c '%A %a' m
chmod u+x,g-r,o=r m;    stat -c '%A %a' m
chmod a=rw m;           stat -c '%A %a' m
```

```text
-rw-r----- 640
-rwx---r-- 704
-rw-rw-rw- 666
```

Numeric form sets all bits at once. Symbolic form is `who` (`u g o a`), an operation (`+ - =`) and rights.

## Changing the owner and group

```bash
touch ch
chown ann ch;   stat -c %U:%G ch
chown :devs ch; stat -c %U:%G ch
```

```text
ann:root
ann:devs
```

Giving a file to another user needs root. An ordinary owner can change the group only to one they belong to.

## Directories

| Bit | File | Directory |
|---|---|---|
| `r` | read the content | list the names |
| `w` | change the content | create, rename, delete entries (together with `x`) |
| `x` | run | enter and access entries by name |

```bash
mkdir dd && echo data > dd/a && chmod 644 dd/a

chmod 744 dd                      # others: r, no x
su ann -c 'ls /lab/dd; cat /lab/dd/a'

chmod 711 dd                      # others: x, no r
su ann -c 'ls /lab/dd; cat /lab/dd/a'
```

```text
a
cat: /lab/dd/a: Permission denied
ls: cannot open directory '/lab/dd': Permission denied
data
```

## An analogy: an office with passes

A file is a room in an office and permissions are a pass on the door. Each room has three access lists: the owner, their department (group) and everyone else. For each list the pass allows reading (`r`), writing (`w`) or executing (`x`). A directory is a corridor: to get to a door the right `x` is needed on every corridor along the way, while `r` only lets one see the list of doors.

```mermaid
flowchart TD
    A["A request: a user opens a file"] --> B{"Is the user the owner?"}
    B -->|"yes"| U["u permissions (the first three characters)"]
    B -->|"no"| C{"Is the user in the file's group?"}
    C -->|"yes"| G["g permissions (the middle three)"]
    C -->|"no"| O["o permissions (the last three)"]
```

The system checks only one group of permissions: if the user is the owner, the group and "others" are not considered. So an owner with `---` cannot read their own file, while group members with read permission can even though the owner has no access. The system does not check root's permissions.

## A scenario: a shared uploads directory for a team

Two employees, `ann` and `bob`, belong to the group `devs` and must edit files together in `/srv/uploads`; an outsider `eve` must not have access. The scenario (in an Ubuntu 26.04 container as root, `su` commands perform actions on behalf of users) shows a typical trap and two remedies: the setgid bit on the directory and `umask 002`:

```bash
groupadd devs
useradd -m ann; useradd -m bob; useradd -m eve
usermod -aG devs ann; usermod -aG devs bob
mkdir /srv/uploads; chown root:devs /srv/uploads; chmod 770 /srv/uploads
stat -c '%A %U:%G %n' /srv/uploads
echo "--- ann creates a file"
su ann -c 'umask 022; echo "price list" > /srv/uploads/prices.txt'
stat -c '%A %U:%G %n' /srv/uploads/prices.txt
echo "--- bob tries to edit it"
su bob -c 'echo "-10%" >> /srv/uploads/prices.txt' 2>&1
echo "--- eve (not in devs)"
su eve -c 'ls /srv/uploads' 2>&1
echo "--- fix: setgid on the directory, umask 002"
chmod g+s /srv/uploads; stat -c '%A %a %n' /srv/uploads
su ann -c 'umask 002; echo "stock" > /srv/uploads/stock.txt'
stat -c '%A %U:%G %n' /srv/uploads/stock.txt
su bob -c 'echo "+5" >> /srv/uploads/stock.txt' && cat /srv/uploads/stock.txt
echo "--- repair the old file"
chgrp devs /srv/uploads/prices.txt; chmod g+w /srv/uploads/prices.txt
su bob -c 'echo "-10%" >> /srv/uploads/prices.txt' && cat /srv/uploads/prices.txt
id ann bob | sed 's/ context.*//'
```

```text
drwxrwx--- root:devs /srv/uploads
--- ann creates a file
-rw-r--r-- ann:ann /srv/uploads/prices.txt
--- bob tries to edit it
sh: 1: cannot create /srv/uploads/prices.txt: Permission denied
--- eve (not in devs)
ls: cannot open directory '/srv/uploads': Permission denied
--- fix: setgid on the directory, umask 002
drwxrws--- 2770 /srv/uploads
-rw-rw-r-- ann:devs /srv/uploads/stock.txt
stock
+5
--- repair the old file
price list
-10%
uid=1001(ann) gid=1002(ann) groups=1002(ann),1001(devs)
uid=1002(bob) gid=1003(bob) groups=1003(bob),1001(devs)
```

### Walkthrough

- The directory `drwxrwx---` with the group `devs`: the owner (root) and group members can enter; `eve` has no rights, so `ls` reports `Permission denied`. Mode 770 solves the task "ours are allowed, strangers are not".
- The file `prices.txt` created by `ann` belongs to the group `ann` (her primary group), not `devs`, and the permissions `rw-r--r--` give the group no write. For `bob` the file belongs to "others", so the write is rejected. This is the main trap of shared directories: a new file's default group equals the creator's primary group.
- `chmod g+s` on the directory (an `s` appeared in the mode: `drwxrws---`, numerically 2770) turns on inheritance: new files get the directory's group, i.e. `devs`. The file `stock.txt` was created with the group `devs`.
- Setgid alone is not enough: with `umask 022` the file has no group write. The value `umask 002` removes write only from "others" and the file gets `rw-rw-r--` (in the output `-rw-rw-r--`). After that `bob` appended a line to `ann`'s file.
- The old file is fixed by hand: `chgrp devs` and `chmod g+w`. Neither setgid nor `umask` changes the permissions of existing files retroactively.
- Group membership is visible with `id`: `ann` and `bob` belong to `devs` (`groups=...,1001(devs)`). Adding a user to a group takes effect at the next login.

## How to find the cause of Permission denied

A `Permission denied` error when opening a file is not always related to the file's own permissions: the system checks every directory on the path. To reach `/srv/a/b/f` the right `x` is needed on `/`, `/srv`, `/srv/a` and `/srv/a/b`, and then the needed right on the file itself. The `namei -l` command prints the permissions of all path components, and the problem is found at once:

```text
$ namei -l /srv/a/b/f
f: /srv/a/b/f
drwxr-xr-x root root /
drwxr-xr-x root root srv
drwx------ root root a
drwxr-xr-x root root b
-rw-r--r-- root root f
$ su eve -c 'cat /srv/a/b/f'
cat: /srv/a/b/f: Permission denied
```

The file `f` itself is open to everyone for reading (`-rw-r--r--`), but the directory `a` has the mode `drwx------` and the user `eve` cannot pass through it. So on an access denial the whole path is looked at first (`namei -l`), then the owner and group (`ls -l`), then the user's group membership (`id`). This order is faster than trying `chmod` at random.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a personal file | `600`, `700` for a directory | access only for the owner |
| a team's shared directory | a group, mode `2770`, `umask 002` | all group members work, outsiders do not |
| an executable script | `755` (`chmod +x`) | the owner edits, others run |
| a file with a secret (key, password) | `600` | other users cannot read it |
| open a file to all for reading | `644` | typical for public data |
| "it doesn't work, I'll set 777" | find out who needs what | `777` opens write to everyone |
| permissions for individual people outside a group | ACL ([advanced theory](advanced.en.md)) | the basic three classes are coarse |

Comparison: in Windows permissions are described by access lists (ACLs) with separate entries for each user and group, while the classic Linux model has exactly three classes. That is enough for most server tasks, and when more is needed there are ACLs ([advanced theory](advanced.en.md)). In containers and Kubernetes the same permissions work on volume files ([Kubernetes: security](../../../kubernetes/modules/17-security/basics.en.md)).

## Try it yourself

1. What permissions will `ls -ld /srv/uploads` show before setgid is enabled if `chmod 770` is run?
2. Will `chmod g+s` change the group of the already existing file `prices.txt`?
3. What will a new file get with `umask 022` in a directory with setgid and the group `devs`?

<details>
<summary>Answers</summary>

1. `drwxrwx---`: only the owner and the group `devs` have access, others have no rights at all.
2. No: the file was created before setgid was enabled and stays in the group `ann`. The group of existing files is changed by hand (`chgrp`), as in the last step of the scenario.
3. The file gets the group `devs` (set by setgid) and the permissions `rw-r--r--` (644): the group will be able to read but not change it, that is why `umask 002` was chosen for the shared directory in the scenario.

</details>

## Beginner mistakes

- ❌ `chmod 777` → ✅ find out which user needs which right.
- ❌ `chmod -R 644 dir` removes `x` from directories → ✅ separate files and directories, or use `X`.
- ❌ Protecting a file from deletion with its own mode → ✅ the directory decides.

## Summary

- Permissions are divided into three classes (owner, group, others) and three bits (`r`, `w`, `x`); the system applies only the first matching class.
- `chmod` changes the mode (by number or symbols), `chown` and `chgrp` change the owner and group.
- For a directory `r` allows listing names, `w` creating and deleting entries, `x` entering; deleting a file depends on the directory's permissions.
- A shared directory needs a group, the setgid bit (inherits the group) and `umask 002` (gives the group write).
- `chmod 777` almost always masks a misunderstood problem; the right way is to find out who needs which right.

**Next:** files, permissions and groups are covered, while working with file contents needs tools for searching and transforming. [Module 05](../05-text-processing/basics.en.md) shows `grep`, `sed`, `awk` and their chains.

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [chmod(1)](https://man7.org/linux/man-pages/man1/chmod.1.html)
- [chown(1)](https://man7.org/linux/man-pages/man1/chown.1.html)
- [path_resolution(7)](https://man7.org/linux/man-pages/man7/path_resolution.7.html)
- [inode(7)](https://man7.org/linux/man-pages/man7/inode.7.html)
