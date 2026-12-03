---
title: "Users and groups: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 08-users-and-groups
part: 1
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-03
---

# Users and groups: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Ubuntu 26.04, shadow-utils, sudo-rs 0.2.13.

## Reference

### Files

| File | Contents |
|---|---|
| `/etc/passwd` | `name:x:UID:GID:comment:home:shell` |
| `/etc/shadow` | password hash and aging (`chage`) |
| `/etc/group`, `/etc/gshadow` | groups and their members |
| `/etc/login.defs` | defaults (`UID_MIN`, `UID_MAX`, `PASS_MAX_DAYS`, `UMASK`) |
| `/etc/sudoers`, `/etc/sudoers.d/` | `sudo` rules |
| `/etc/nsswitch.conf` | database sources (`files`, `dns`, `ldap`…) |
| `/etc/skel/` | the home directory template for `useradd -m` |
| `/etc/shells` | valid shells |

### Commands

| Command | Purpose |
|---|---|
| `useradd -m -s SHELL -u UID -g GROUP -G EXTRA -c COMMENT -r` | create a user |
| `usermod -aG`, `-G`, `-s`, `-l`, `-L`, `-U`, `-e` | change: groups, shell, name, lock, expiry |
| `userdel [-r]` | delete (with the home directory) |
| `groupadd`, `groupmod`, `groupdel`, `gpasswd -d/-a` | groups |
| `passwd [-l -u -S -e]` | password: lock, status, forced change |
| `chpasswd` | passwords in bulk from stdin |
| `chage -l`, `-M`, `-E` | password and account aging |
| `id`, `groups`, `getent`, `whoami` | information |
| `su [-] [-s] [-c]`, `sudo [-u] [-l] [-n] [-i]` | switch user |
| `visudo [-c] [-f]` | edit and check `sudoers` |

### A sudoers rule format

| Part | Example |
|---|---|
| Who | `ann`, `%group` |
| Where | `ALL` (hosts) |
| As whom | `(ALL)`, `(bob)`, `(ALL : ALL)` |
| What | `ALL`, `/usr/bin/systemctl restart app` |
| Tags | `NOPASSWD:` |

## Internals

- **Process identity:** a process has real and effective UID/GID and a list of supplementary groups; permissions are checked against the effective ones.
- **`getent` and NSS:** the C library resolves names through the modules listed in `/etc/nsswitch.conf`; `/etc/passwd` is only one source.
- **`sudo`** is a program with the setuid bit (see [files and permissions](../04-files-and-permissions/expert.en.md)); it checks the rules and runs the command with another identity.
- **Hashes in `shadow`:** the format `$id$salt$hash`; the algorithm is set by system settings.
- **Groups in a session** are fixed at login, so changes apply after a new login.

## Gotchas

### `usermod -G` wipes groups

```console
$ usermod -aG sudo ann; usermod -aG devs ann; id ann; usermod -G devs ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann),27(sudo),1002(devs)
uid=1001(ann) gid=1001(ann) groups=1001(ann),1002(devs)
```

The `sudo` group is gone — along with the right to administer.

### A user without a shell by default

`useradd` without `-s` gives `/bin/sh` in this image (the default is set by `/etc/default/useradd` and the distribution), not `bash`. Check the result with `getent passwd`.

### A system user and the home directory

```console
$ useradd -r -s /usr/sbin/nologin svc; getent passwd svc
svc:x:999:999::/home/svc:/usr/sbin/nologin
```

The entry has `/home/svc`, but the directory does not exist: `-r` does not create it.

### `nologin` does not forbid everything

`su -s /bin/sh svc -c id` works: `nologin` is just a shell. Real protection is file permissions, password locking and SSH rules.

### sudo-rs messages

On Ubuntu 26.04 `sudo` is sudo-rs: `sudo --version` prints `sudo-rs 0.2.13`, the executable is `/usr/lib/cargo/bin/sudo`. For typical rules the behavior matches, but the error text (`I'm sorry ann. I'm afraid I can't do that`) and rare features may differ from classic sudo.

### Permissions of `/etc/sudoers.d/`

A rules file should have mode `0440` and belong to root; otherwise `sudo` may refuse to read it. Check with `visudo -c`.

### `getent` and exit codes

`getent passwd nonexistent` returns code 2 and prints nothing — handy for checks in scripts.

## Trade-offs and alternatives

- **`sudo` or `su`:** `sudo` gives auditing and targeted rights, `su` requires knowing the target user's password.
- **Local users or centralized (LDAP, SSSD, FreeIPA):** centralization simplifies management but adds a dependency on a server.
- **Passwords or SSH keys and MFA:** keys are safer.
- **Separate service users or containers:** containers isolate even more strongly (see [Docker: security](../../../docker/modules/13-security-deep-dive/overview.en.md)).

## Interview questions

<details><summary>1. How does a UID differ from a user name?</summary>

The kernel works with numbers; the name is a convenient mapping in `/etc/passwd`. Two names with one UID are the same identity to the kernel.

→ [Basics](basics.en.md#etcpasswd-etcgroup-etcshadow)

</details>

<details><summary>2. Why is `/etc/shadow` separate from `/etc/passwd`?</summary>

`/etc/passwd` is read by all programs, while password hashes must be protected: `shadow` is readable by root and the `shadow` group.

→ [Basics](basics.en.md#etcpasswd-etcgroup-etcshadow)

</details>

<details><summary>3. How does `usermod -aG` differ from `usermod -G`?</summary>

With `-a` the group is added to existing ones, without it the supplementary list is replaced.

→ [Advanced](advanced.en.md#best-practices)

</details>

<details><summary>4. When does adding to a group take effect?</summary>

For new sessions: an open shell keeps the old group list until the next login.

→ [Basics](basics.en.md#groups)

</details>

<details><summary>5. How to block a user from logging in?</summary>

`passwd -l`, change the shell to `nologin` (`usermod -s`), an account expiry through `usermod -e`/`chage`.

→ [Basics](basics.en.md#password-and-locking)

</details>

<details><summary>6. How does `userdel` differ from `userdel -r`?</summary>

Without `-r` the home directory stays, with `-r` it is removed along with the mail spool.

→ [Basics](basics.en.md#removal)

</details>

<details><summary>7. Why `visudo`?</summary>

It locks the file and checks the syntax before saving: a mistake in `sudoers` can leave you without `sudo`.

→ [Advanced](advanced.en.md#visudo-check-before-applying)

</details>

<details><summary>8. Why rules in `/etc/sudoers.d/`?</summary>

Separate files are easier to add and remove by automation, and the main file stays untouched.

→ [Advanced](advanced.en.md#sudo-and-sudoers)

</details>

<details><summary>9. What does `NOPASSWD:` do?</summary>

It allows a command without a password; safe only for narrow rules, not for `ALL`.

→ [Advanced](advanced.en.md#sudo-and-sudoers)

</details>

<details><summary>10. What is a system user?</summary>

An account for a service: a UID below `UID_MIN`, usually `nologin` and without a home directory (`useradd -r`).

→ [Advanced](advanced.en.md#system-users-and-uid-ranges)

</details>

<details><summary>11. How does `su` differ from `su -`?</summary>

`su -` starts a login shell: a clean environment and the home directory.

→ [Advanced](advanced.en.md#su-and-the-login-shell)

</details>

<details><summary>12. Why is `getent` better than `grep /etc/passwd`?</summary>

It asks all sources from `nsswitch.conf` (files, LDAP and others), not just the local file.

→ [Expert](expert.en.md#internals)

</details>

<details><summary>13. What is sudo-rs and how does it differ?</summary>

A Rust implementation of `sudo`, the default on Ubuntu 26.04: the same interface for typical tasks, but not every rare feature and message text matches classic sudo.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>14. What does UID 0 mean?</summary>

root: the kernel does not apply ordinary permission checks to it. The name `root` is not required — the UID is what matters.

→ [Expert](expert.en.md#gotchas)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Containers: [Docker: security](../../../docker/modules/13-security-deep-dive/overview.en.md)

## Sources

- [nsswitch.conf(5) — man7](https://man7.org/linux/man-pages/man5/nsswitch.conf.5.html)
- [credentials(7) — man7](https://man7.org/linux/man-pages/man7/credentials.7.html)
- [sudo-rs: documentation](https://github.com/trifectatechfoundation/sudo-rs)
- [shadow(5) — man7](https://man7.org/linux/man-pages/man5/shadow.5.html)
- [getent(1) — man7](https://man7.org/linux/man-pages/man1/getent.1.html)
