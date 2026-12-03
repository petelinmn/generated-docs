---
title: "Packages: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-03
---

# Packages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [filesystem](../02-filesystem/basics.en.md). The output was obtained in `ubuntu:26.04` (apt 3.2.1) and `fedora:latest` (Fedora 45, dnf5 5.4.6.0, rpm) containers. As root; `apt-get update` was run beforehand.

> ⚠️ Installing and removing packages changes the system. Run the examples in a disposable environment: `docker run --rm -it ubuntu:26.04 bash` (or `fedora:latest`).

## The index and search

```console
$ apt-get update 2>&1 | tail -2
Fetched 27.7 MB in 28s (989 kB/s)
Reading package lists...
$ apt-cache policy tree | head -5
tree:
  Installed: (none)
  Candidate: 2.3.1-1
  Version table:
     2.3.1-1 500
$ apt-cache search --names-only "^tree$"
tree - displays an indented directory tree, in color
$ apt-cache show tree | grep -E "^(Package|Version|Depends|Section|Installed-Size)"
Package: tree
Section: universe/utils
Installed-Size: 122
Version: 2.3.1-1
Depends: libc6 (>= 2.38)
```

- `update` downloads package indexes from the repositories.
- `policy` shows the installed version (`Installed`) and the one that would be installed (`Candidate`).
- `show` — metadata: dependencies (`Depends`), section, size.

## Installing and removing

```console
$ which tree; echo "exit=$?"
exit=1
$ apt-get install -y tree 2>&1 | grep -E "^(The following|Setting up|Unpacking)|newly installed"
The following NEW packages will be installed:
0 upgraded, 1 newly installed, 0 to remove and 14 not upgraded.
Unpacking tree (2.3.1-1) ...
Setting up tree (2.3.1-1) ...
$ which tree; dpkg -s tree | grep -E "^(Status|Version)"
/usr/bin/tree
Status: install ok installed
Version: 2.3.1-1
$ apt-get remove -y tree 2>&1 | grep -E "^(The following|Removing)"
The following packages will be REMOVED:
Removing tree (2.3.1-1) ...
$ apt-get install -y nosuchpkg 2>&1 | tail -2; echo "exit=${PIPESTATUS[0]}"
Reading state information...
E: Unable to locate package nosuchpkg
exit=100
```

`-y` answers "yes" to questions, which matters in scripts. An unknown package is an error with code 100.

## Whose files are these

```console
$ dpkg -L tree | head -6
/.
/usr
/usr/bin
/usr/bin/tree
/usr/share
/usr/share/doc
$ dpkg -S /usr/bin/tree
tree: /usr/bin/tree
$ dpkg -l tree | tail -1 | cut -c1-40
ii  tree           2.3.1-1      amd64
```

- `dpkg -L package` lists a package's files, `dpkg -S path` shows which package owns a file.
- In `dpkg -l` the first column `ii` means "desired and actual state — installed".

## The Red Hat family: dnf and rpm

```console
$ dnf -q info tree | grep -E "^(Name|Version|Repository)"
Name           : tree
Version        : 2.3.1
Repository     : fedora
$ dnf -q install -y tree
$ rpm -q tree
tree-2.3.1-2.fc45.x86_64
$ rpm -ql tree | head -3
/usr/bin/tree
/usr/lib/.build-id
/usr/lib/.build-id/ee
$ rpm -qf /usr/bin/tree
tree-2.3.1-2.fc45.x86_64
$ dnf -q remove -y tree; rpm -q tree
package tree is not installed
```

| Task | apt / dpkg | dnf / rpm |
|---|---|---|
| Refresh the index | `apt-get update` | done automatically |
| Install | `apt-get install` | `dnf install` |
| Remove | `apt-get remove`, `purge` | `dnf remove` |
| Package files | `dpkg -L` | `rpm -ql` |
| Owner of a file | `dpkg -S` | `rpm -qf` |
| Installed version | `dpkg -s`, `dpkg -l` | `rpm -q` |

## Common beginner mistakes

- ❌ `apt-get install` without a preceding `update` → ✅ `apt-get update` first.
- ❌ Installing with `sudo pip`/`curl | bash` instead of the manager → ✅ the manager, and for the rest virtual environments and containers.
- ❌ Mixing repositories of different releases → ✅ stick to one.
- ❌ Forgetting `-y` in a script and hanging on a question → ✅ `-y`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Filesystem](../02-filesystem/basics.en.md)

## Sources

- [apt-get(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-get.8.html)
- [dpkg(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/dpkg.1.html)
- [DNF5 documentation](https://dnf5.readthedocs.io/en/latest/)
- [rpm(8) — man7](https://man7.org/linux/man-pages/man8/rpm.8.html)
