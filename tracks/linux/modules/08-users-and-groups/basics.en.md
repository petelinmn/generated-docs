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
updated: 2026-12-28
---

# Users and groups: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [files and permissions](../04-files-and-permissions/basics.en.md). The output was obtained in a `ubuntu:26.04` container as root (packages `sudo` and `passwd`). In this release `sudo` is **sudo-rs** 0.2.13 (a Rust implementation), so some messages differ from classic sudo.

> ⚠️ The examples create users and edit `sudoers`. Run them only in a disposable environment: `docker run --rm -it ubuntu:26.04 bash`.

## What this module is about

In [module 04](../04-files-and-permissions/basics.en.md) permissions depended on an owner and a group, but where do users come from and who decides that an ordinary employee may restart a service? The module explains Linux accounts, the files where they are stored, groups and the `sudo` mechanism that grants limited administrator rights.

By the end of the module the reader can:

- create, lock and delete users and groups;
- read `/etc/passwd`, `/etc/group` and understand how `shadow` differs from them;
- add a user to a group (`usermod -aG`) and know when it takes effect;
- give a group the right to run only one command as root through `sudoers.d`.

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

## An analogy: a company's pass system

A user is an employee with a personal pass (a UID), a group is a department and root is a bunch of universal keys to all doors. Giving the bunch to everyone is dangerous, so `sudo` is used for rare operations: an employee gets no keys but asks the guard to open a specific door, and the guard looks at the list of permissions. If the employee is not in the list, they are refused, and every such attempt is written to the log.

```mermaid
flowchart LR
    U["user ann"] -->|"sudo id"| S["sudo"]
    S --> R{"a rule in sudoers.d?"}
    R -->|"yes"| X["the command runs as root"]
    R -->|"no"| N["a refusal and a log entry"]
```

## A scenario: give a team one privilege

The employee `ann` must restart the shop's service but not be a full administrator. The scenario creates the group `shopops`, adds `ann` to it and writes a rule into a separate file `/etc/sudoers.d/shopops`. For brevity a harmless `/usr/bin/id` is chosen as the allowed command; on a real system a command like `systemctl restart shop` stands in its place (an Ubuntu 26.04 container as root; the machine name in the `sudo -l` output will be the reader's own):

```bash
apt-get update && apt-get install -y sudo        # the image has no sudo
useradd -m -s /bin/bash deploy; useradd -m -s /bin/bash ann
groupadd shopops; usermod -aG shopops ann
echo "--- ann has no sudo yet"
su ann -c 'sudo -n whoami' 2>&1 | head -1
echo "--- drop-in: group shopops may only run one command as root"
cat > /etc/sudoers.d/shopops <<'S'
%shopops ALL=(root) NOPASSWD: /usr/bin/id
S
chmod 440 /etc/sudoers.d/shopops
visudo -c -f /etc/sudoers.d/shopops
echo "--- ann (new session picks up the group)"
su - ann -c 'sudo -l | tail -2'
su - ann -c 'sudo -n id -un'
su - ann -c 'sudo -n whoami' 2>&1 | head -2
echo "--- a broken file is caught before it locks everyone out"
echo '%shopops ALL=(root) NOPASSWD /usr/bin/id' > /tmp/bad
visudo -c -f /tmp/bad 2>&1 | head -2
echo "--- the account databases"
getent passwd deploy
getent group shopops
passwd -S deploy
```

```text
sudo: I'm sorry ann. I'm afraid I can't do that
/etc/sudoers.d/shopops: parsed OK
User ann may run the following commands on <host>:
    (root) NOPASSWD: /usr/bin/id
root
sudo: I'm sorry ann. I'm afraid I can't do that
/tmp/bad:1:30: syntax error: expecting ':' but found '/'
%shopops ALL=(root) NOPASSWD /usr/bin/id
deploy:x:1001:1001::/home/deploy:/bin/bash
shopops:x:1003:ann
deploy L 2026-12-24 0 99999 7 -1
```

(the `---` heading lines are omitted from the output, the other lines go in the same order.)

### Walkthrough

- Without the rule `ann` gets a refusal: the permission list is empty and `sudo` explains it in words. The `-n` key forbids a password prompt, so the command does not hang in the scenario.
- The rule `%shopops ALL=(root) NOPASSWD: /usr/bin/id` reads like this: members of the group (`%` means a group) on any machine (`ALL`) may run as root (`(root)`) without a password (`NOPASSWD`) the command `/usr/bin/id`. The command is given with a full path so that it cannot be replaced by one's own program through `PATH`.
- `sudo -l` prints what is allowed, and `sudo -n id -un` prints `root`: the command ran with administrator rights. Any other command (`whoami`) is refused although `whoami` is harmless: the principle "only what is listed is allowed" works.
- The file in `sudoers.d` has the mode `440` and is checked with `visudo -c` before installation. A broken file blocks `sudo` for everyone, so a typo in line 1 (a missing colon after `NOPASSWD`) is caught by the check with a clear message about the error position.
- `su - ann` (with a dash) starts a new session in which the group membership is already counted; in an already open session the new group does not appear. This is also why one has to log in again after `usermod -aG`.
- The account database shows that `deploy` is an ordinary record `name:x:UID:GID:description:home directory:shell`, and `passwd -S` shows `L`: the record has no password and is locked for password login. This is exactly what technical accounts need.

## Accounts for people and for services

UID numbers are divided into ranges: ordinary users are given numbers starting from `UID_MIN` (1000 in Ubuntu), and service ones get smaller ones. A record for a service is created with the `-r` flag and given the `nologin` shell, which does not allow an interactive login:

```text
$ useradd -r -s /usr/sbin/nologin shopsvc; id shopsvc
uid=999(shopsvc) gid=999(shopsvc) groups=999(shopsvc)
$ useradd -m human; id human | cut -d' ' -f1
uid=1001(human)
```

A service that runs as a separate user is limited by its rights: if the application is compromised the attacker gets only that user's access, not root. So every application gets its own record and is given access only to its own directories ([file permissions](../04-files-and-permissions/basics.en.md)).

## When to use what

| Task | Solution | Why |
|---|---|---|
| a person needs access to a server | a separate account | audit: it is visible who did what |
| an application needs its own rights | a system user (`useradd -r`) | no shell and no password |
| several people work with shared files | a group ([module 04](../04-files-and-permissions/basics.en.md)) | permissions for a group, not for people |
| a rare admin operation | `sudo` and a rule for one command | no root login needed |
| full access for an administrator | the `sudo` group | a typical Ubuntu setup |
| root login over SSH | forbid, use keys and `sudo` | a smaller attack surface ([SSH](../12-ssh/basics.en.md)) |
| accounts for many servers | a central directory (LDAP, SSO) | a single point of management |

Comparison: in Windows an administrator runs a program "as administrator" as a whole, and UAC asks for confirmation. `sudo` is more selective: permission is granted for a specific command and user, and all calls go into the log. For people with access to many systems central account directories are used, but local users and `sudoers` remain the basis on every server. Containers run a process as root by default, and that is a separate security topic ([Kubernetes: security](../../../kubernetes/modules/17-security/basics.en.md)).

## Try it yourself

1. What does the letter `L` in the output of `passwd -S deploy` mean and how to work as this user anyway?
2. Why check the file with `visudo -c` instead of just saving it?
3. The rule allows `/usr/bin/id` without arguments. Why did `sudo id -un` work?

<details>
<summary>Answers</summary>

1. The letter `L` means the account is locked: there is no password and password login is impossible. That is normal for a technical account: root can switch into it with `su`, and access by an SSH key, if configured, does not depend on a password.
2. `visudo -c` parses the file and reports a syntax error (`expecting ':'`) without applying it. A broken `sudoers` without a check can deprive all administrators of the right to use `sudo`.
3. A rule without arguments allows the command with any arguments: `sudo id -un` ran. To forbid arguments, an empty string `""` is written after the command in the rule.

</details>

## Common beginner mistakes

- ❌ `usermod -G group user` without `-a` → ✅ `usermod -aG`.
- ❌ Editing `/etc/passwd` and `/etc/shadow` by hand → ✅ `useradd`, `usermod`, `vipw`.
- ❌ Expecting a new group to appear in an open session at once → ✅ log in again.
- ❌ Working as root without need → ✅ a regular user and `sudo`.

## Summary

- Users are stored in `/etc/passwd` (name, UID, GID, home directory, shell), groups in `/etc/group`, password hashes in `/etc/shadow`, readable only by root.
- `useradd`, `usermod`, `userdel` and `groupadd` manage the records; `usermod -aG` adds to a group, and the change takes effect in new sessions.
- `passwd -S` shows the password state, `L` means the record is locked.
- `sudo` gives limited administrator rights by the rules in `/etc/sudoers.d/`; the file is checked with `visudo -c` and given the mode `440`.
- A rule is written for a specific command with a full path, and working as root without need is not needed.

**Next:** commands and permissions are mastered and it is time to assemble them into programs. [Module 09](../09-bash-scripting/basics.en.md) shows bash scripts.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Files and permissions](../04-files-and-permissions/basics.en.md)

## Sources

- [useradd(8) — man7](https://man7.org/linux/man-pages/man8/useradd.8.html)
- [passwd(5) — man7](https://man7.org/linux/man-pages/man5/passwd.5.html)
- [shadow(5) — man7](https://man7.org/linux/man-pages/man5/shadow.5.html)
- [usermod(8) — man7](https://man7.org/linux/man-pages/man8/usermod.8.html)
