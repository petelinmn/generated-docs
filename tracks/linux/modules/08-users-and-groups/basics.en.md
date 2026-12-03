---
title: "Users and groups: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Users and groups: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [files and permissions](../04-files-and-permissions/basics.en.md). The output was obtained in a `ubuntu:26.04` container as root (packages `sudo` and `passwd`). In this release `sudo` is **sudo-rs** 0.2.13 (a Rust implementation), so some messages differ from classic sudo.

> ⚠️ The examples create users and edit `sudoers`. Run them only in a disposable environment: `docker run --rm -it ubuntu:26.04 bash`.

## Who am I

```console
$ id; whoami; groups
uid=0(root) gid=0(root) groups=0(root)
root
root
$ useradd -m -s /bin/bash ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann)
```

`id` shows the UID, the primary group and supplementary groups. `-m` creates a home directory, `-s` sets the shell. Without `-s` the user gets the shell `/bin/sh` in this image.

## /etc/passwd, /etc/group, /etc/shadow

```console
$ getent passwd ann
ann:x:1001:1001::/home/ann:/bin/bash
$ getent group ann
ann:x:1001:
$ ls -l /etc/passwd /etc/shadow | cut -c1-30
-rw-r--r-- 1 root root   925 D
-rw-r----- 1 root shadow 527 D
$ passwd -S ann
ann L 2026-12-03 0 99999 7 -1
```

The `/etc/passwd` fields, colon-separated: `name:x:UID:GID:comment:home:shell`. `x` means "the password is in `/etc/shadow`". `getent` reads databases through the configured sources (files, LDAP and so on), so it is more reliable than `grep /etc/passwd`. In `passwd -S` the status `L` means the password is locked (a freshly created user has no password), `P` — a password is set.

## Password and locking

```console
$ echo "ann:s3cret" | chpasswd; passwd -S ann
ann P 2026-12-03 0 99999 7 -1
$ passwd -l ann; passwd -S ann; passwd -u ann >/dev/null; passwd -S ann
passwd: password changed.
ann L 2026-12-03 0 99999 7 -1
ann P 2026-12-03 0 99999 7 -1
```

`chpasswd` sets a password from `name:password` on stdin (handy in scripts, but the password lands in shell history — do not do this with real passwords). `passwd -l` locks the password, `-u` unlocks.

## Groups

```console
$ groupadd devs; usermod -aG devs ann; id ann; getent group devs
uid=1001(ann) gid=1001(ann) groups=1001(ann),1002(devs)
devs:x:1002:ann
$ useradd -m bob; usermod -aG devs bob; getent group devs; gpasswd -d bob devs; getent group devs
devs:x:1002:ann,bob
Removing user bob from group devs
devs:x:1002:ann
```

- `groupadd` creates a group, `usermod -aG` adds a user (**with `-a`!**), `gpasswd -d` removes.
- A group change takes effect for **new** sessions: a shell the user already has open will not see the new group.

## Removal

```console
$ userdel ann; ls -d /home/ann; getent passwd ann; echo exit=$?
/home/ann
exit=2
$ userdel -r bob; ls -d /home/bob 2>&1
userdel: bob mail spool (/var/mail/bob) not found
ls: cannot access '/home/bob': No such file or directory
```

`userdel` removes the entry but keeps the home directory; `-r` removes it too. `getent` for a non-existent name returns code 2.

## Common beginner mistakes

- ❌ `usermod -G group user` without `-a` → ✅ `usermod -aG`.
- ❌ Editing `/etc/passwd` and `/etc/shadow` by hand → ✅ `useradd`, `usermod`, `vipw`.
- ❌ Expecting a new group to appear in an open session at once → ✅ log in again.
- ❌ Working as root without need → ✅ a regular user and `sudo`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Files and permissions](../04-files-and-permissions/basics.en.md)

## Sources

- [useradd(8) — man7](https://man7.org/linux/man-pages/man8/useradd.8.html)
- [passwd(5) — man7](https://man7.org/linux/man-pages/man5/passwd.5.html)
- [shadow(5) — man7](https://man7.org/linux/man-pages/man5/shadow.5.html)
- [usermod(8) — man7](https://man7.org/linux/man-pages/man8/usermod.8.html)
