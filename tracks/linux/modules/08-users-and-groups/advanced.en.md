---
title: "Users and groups: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-28
---

# Users and groups: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output is from real runs (sudo-rs 0.2.13).

## sudo and sudoers

```console
$ su ann -c "id -un; sudo -n true"; echo exit=$?
ann
sudo: I'm sorry ann. I'm afraid I can't do that
exit=1
$ usermod -aG sudo ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann),27(sudo),1002(devs)
$ echo "ann ALL=(ALL) NOPASSWD: ALL" > /etc/sudoers.d/ann; chmod 440 /etc/sudoers.d/ann; visudo -c 2>&1 | tail -2
/etc/sudoers: parsed OK
$ su ann -c "sudo -n id -un"
root
$ sudo -l -U ann | tail -2
    (ALL : ALL) ALL
    (ALL) NOPASSWD: ALL
$ su ann -c "sudo -u bob id -un"
bob
```

- Without permission `sudo` refuses. On Ubuntu members of the `sudo` group may do everything (a rule in `/etc/sudoers`).
- A rule is `user hosts=(as_whom) commands`; `NOPASSWD:` turns off the password prompt — use only where necessary.
- Put your rules in `/etc/sudoers.d/` (mode `440`) instead of editing the main file.
- `sudo -u bob command` runs as another user, `sudo -l -U ann` shows rights.
- `-n` (do not ask for a password) is useful in scripts: an error instead of hanging.

## visudo: check before applying

```console
$ echo "ann BAD LINE" > /etc/sudoers.d/bad; visudo -cf /etc/sudoers.d/bad 2>&1 | head -2; rm /etc/sudoers.d/bad
/etc/sudoers.d/bad:1:9: syntax error: expecting '=' but found 'L'
ann BAD LINE
```

A mistake in `sudoers` can leave you without `sudo` altogether, so edit through `visudo` and check with `visudo -c` (for one file — `-cf`).

## su and the login shell

```console
$ su ann -c "umask; echo \$HOME; echo \$SHELL"
0002
/home/ann
/bin/sh
$ su - ann -c "pwd"
/home/ann
$ su svc -c id; echo exit=$?
This account is currently not available.
exit=1
$ su -s /bin/sh svc -c id
uid=999(svc) gid=999(svc) groups=999(svc)
```

`su - name` starts a login shell with a clean environment and moves to the home directory. For an account with the `nologin` shell, login is rejected; an explicit `-s` bypasses it, which is handy when debugging a service.

## System users and UID ranges

```console
$ useradd -r -s /usr/sbin/nologin svc; getent passwd svc; id svc
svc:x:999:999::/home/svc:/usr/sbin/nologin
uid=999(svc) gid=999(svc) groups=999(svc)
$ grep -E "^(UID_MIN|UID_MAX|PASS_MAX_DAYS)" /etc/login.defs
PASS_MAX_DAYS	99999
UID_MIN			 1000
UID_MAX			60000
```

`-r` creates a system user with a UID below `UID_MIN` and no home directory (the path is in the entry, but the directory is not created). Defaults live in `/etc/login.defs`.

## Password aging and useradd options

```console
$ chage -l ann | head -3
Last password change					: Dec 03, 2026
Password expires					: never
Password inactive					: never
$ useradd -m -u 1500 -g devs -c "Carl Test" carl; id carl; getent passwd carl
uid=1500(carl) gid=1002(devs) groups=1002(devs)
carl:x:1500:1002:Carl Test:/home/carl:/bin/sh
$ usermod -s /usr/sbin/nologin carl; getent passwd carl | cut -d: -f7
/usr/sbin/nologin
```

`chage` manages password aging. `useradd` takes `-u` (UID), `-g` (primary group), `-c` (comment), `-s`, `-m`; `usermod` changes them later.

## Best practices

- One person — one account; access by SSH keys, passwords only if needed.
- Run services as separate system users with `nologin`.
- Give `sudo` rights minimal, for specific commands where possible.
- Keep `sudoers` rules in `/etc/sudoers.d/`, check through `visudo`.
- Remove and lock accounts of departed employees.

## Common mistakes

- ❌ `usermod -G` without `-a` → ✅ `-aG`: otherwise the user loses, for example, the `sudo` group.
- ❌ Editing `sudoers` with a plain editor → ✅ `visudo`.
- ❌ `NOPASSWD: ALL` for everyone → ✅ narrow rules.
- ❌ A shared root password → ✅ `sudo` with auditing.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [sudoers(5) — sudo-rs](https://github.com/trifectatechfoundation/sudo-rs/blob/main/docs/sudoers.5.md)
- [visudo(8) — man7](https://man7.org/linux/man-pages/man8/visudo.8.html)
- [su(1) — man7](https://man7.org/linux/man-pages/man1/su.1.html)
- [login.defs(5) — man7](https://man7.org/linux/man-pages/man5/login.defs.5.html)
- [chage(1) — man7](https://man7.org/linux/man-pages/man1/chage.1.html)
