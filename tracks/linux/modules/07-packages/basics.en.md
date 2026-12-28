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
updated: 2026-12-28
---

# Packages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [filesystem](../02-filesystem/basics.en.md). The output was obtained in `ubuntu:26.04` (apt 3.2.1) and `fedora:latest` (Fedora 45, dnf5 5.4.6.0, rpm) containers. As root; `apt-get update` was run beforehand.

> ⚠️ Installing and removing packages changes the system. Run the examples in a disposable environment: `docker run --rm -it ubuntu:26.04 bash` (or `fedora:latest`).

## What this module is about

After [module 06](../06-processes/basics.en.md) it is clear how programs work; now a program has to be brought to the machine. In Linux almost everything is installed as packages from repositories: a package manager downloads the program, pulls in the libraries it needs and tracks the files. The module explains how this works on Ubuntu and Debian (`apt`, `dpkg`) and how the Red Hat family (`dnf`, `rpm`) differs.

By the end of the module the reader can:

- update indexes, search packages and look at their dependencies;
- install and remove packages and tell `remove` from `purge`;
- find out which package a file belongs to and which files a package has;
- check an installation beforehand with a simulation.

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

## An analogy: a shop with a catalogue and an invoice

A repository is a warehouse with a catalogue: the catalogue says which packages exist, their versions and what each needs to work (dependencies). `apt update` downloads a fresh catalogue but brings nothing. `apt install` places an order: the manager itself adds everything needed to it and records in the `dpkg` journal which files belong to whom. Thanks to the journal a package can be removed entirely and any file on disk can be traced to its package.

```mermaid
flowchart LR
    R["Repository (network)"] -->|"apt update"| I["Local package index"]
    I -->|"apt install nginx"| D["Dependency resolution"]
    D --> P["dpkg: unpack and configure"]
    P --> F["Files on the system and an owner record"]
```

## A scenario: install a web server and see what it brought

An nginx has to be installed for the shop. First a simulation shows the plan: `nginx` drags in the package `nginx-common`. After installation it is found out which package owns the binary and the configuration, then `remove` is compared with `purge` (an Ubuntu 26.04 container as root):

```bash
apt-get update -qq >/dev/null 2>&1
echo "--- dry run: what would nginx pull in?"
apt-get install -s nginx | grep '^Inst' | cut -d' ' -f1-3
echo "--- dependencies of nginx"
apt-cache depends nginx | head -7
echo "--- install and inspect"
apt-get install -y -qq nginx >/dev/null 2>&1; echo "install exit=$?"
nginx -v 2>&1
dpkg -S /usr/sbin/nginx
dpkg -S /etc/nginx/nginx.conf
dpkg -l nginx nginx-common | tail -2 | cut -c1-40
echo "--- remove keeps the configuration"
apt-get remove -y -qq nginx nginx-common >/dev/null 2>&1
dpkg -l nginx nginx-common | tail -2 | cut -c1-40
ls /etc/nginx/nginx.conf
echo "--- purge deletes it"
apt-get purge -y -qq nginx nginx-common >/dev/null 2>&1
dpkg -l nginx nginx-common 2>&1 | tail -2 | cut -c1-40
ls /etc/nginx/nginx.conf 2>&1
```

```text
--- dry run: what would nginx pull in?
Inst nginx-common (1.28.3-2ubuntu1.16
Inst nginx (1.28.3-2ubuntu1.16
--- dependencies of nginx
nginx
  Depends: libc6
  Depends: libcrypt1
  Depends: libpcre2-8-0
  Depends: libssl3t64
  Depends: zlib1g
  Depends: nginx-common
--- install and inspect
install exit=0
nginx version: nginx/1.28.3 (Ubuntu)
nginx: /usr/sbin/nginx
nginx-common: /etc/nginx/nginx.conf
ii  nginx          1.28.3-2ubuntu1.16 am
ii  nginx-common   1.28.3-2ubuntu1.16 al
--- remove keeps the configuration
un  nginx          <none>             <n
rc  nginx-common   1.28.3-2ubuntu1.16 al
/etc/nginx/nginx.conf
--- purge deletes it
dpkg-query: no packages found matching n
dpkg-query: no packages found matching n
ls: cannot access '/etc/nginx/nginx.conf': No such file or directory
```

### Walkthrough

- The `-s` option installs nothing: the `Inst` lines are a plan. The manager knows beforehand that `nginx` needs `nginx-common` and installs it first. The other dependencies (`libc6`, `libssl3t64` and others) are already in this container, so they did not get into the plan.
- `apt-cache depends` shows direct dependencies: libraries and `nginx-common`. The package does not work without them, and the manager will not let them be removed while `nginx` is needed.
- `dpkg -S` answers "whose file is this": the binary belongs to the package `nginx`, and `/etc/nginx/nginx.conf` to the package `nginx-common`. So when a configuration breaks, look in the package with the common files.
- The status `ii` means "installed as intended". After `remove` the status of `nginx-common` is `rc`: the package is removed but the configuration stayed (`ls` finds `nginx.conf`), because an administrator's edits are not erased without permission. `nginx` has the status `un` (not installed): it has no configuration files.
- `purge` deletes together with the configuration: the file is gone and `dpkg` knows no packages. A clean repeated experiment needs `purge`, and an upgrade without losing settings needs an ordinary `remove`.
- A note: nothing is found for `dpkg -S /bin/ls` because `/bin` is a link to `/usr/bin` and the database stores the real path ([file system](../02-filesystem/basics.en.md)).

## Where packages come from

The list of sources is set in the directory `/etc/apt/sources.list.d/`. In Ubuntu 26.04 it is the file `ubuntu.sources`, where each block describes one repository:

```text
Types: deb
URIs: http://archive.ubuntu.com/ubuntu/
Suites: resolute resolute-updates resolute-backports
Components: main universe restricted multiverse
```

The `URIs` field names the server, `Suites` the distribution release (`resolute` is the codename of 26.04) and its update streams (`-updates`, `-security`), `Components` the sections: `main` holds packages supported by the distribution's developers, `universe` those supported by the community. The `apt update` command reads these blocks and stores the indexes in `/var/lib/apt/lists`. A package that is not in the index will not be found by `apt`: hence the frequent error `Unable to locate package` on a fresh system where `apt update` has not been run yet. Repository signatures are checked with keys, so a third-party repository is connected together with its key and the check is not disabled.

## Upgrading the system

An upgrade is done in two steps: `apt update` refreshes the index, `apt upgrade` installs newer versions of already installed packages. The `upgrade` command neither removes packages nor installs new dependencies, while `full-upgrade` may do so if a new version requires changing the set of packages. Security updates come out constantly, so on a server `update` and `upgrade` are run regularly or automatic updates are enabled. Before upgrading a production server it is useful to run the simulation `apt-get upgrade -s`: it shows which packages and services will be affected, and after the upgrade the services that use updated libraries must be restarted.

## When to use what

| Task | Solution | Why |
|---|---|---|
| install a typical program | a repository package (`apt`, `dnf`) | dependencies and security updates |
| check what will happen | `apt-get install -s` | a simulation without changes |
| find a file's owner | `dpkg -S`, `rpm -qf` | the package database journal |
| remove a program and settings | `apt purge` | `remove` leaves the configuration |
| a fresh version missing from the repository is needed | the developer's repository or a snap | the distribution package is outdated |
| one program for one project | a language package manager (`pip`, `npm`) or a container | does not clutter the system |
| a reproducible environment | a container image | packages are fixed in the image |

Comparison: on Windows programs are installed with installers, each bringing its own copies of libraries, and updates have to be done separately (`winget` and `choco` bring this scheme closer to Linux). In Linux shared libraries are shared, and the package manager updates the whole system with one command. The price is the tie to distribution versions: a fresh version of a program has to be taken not from the repository. In containers packages are fixed at the image build stage ([Docker](../../../docker/overview.en.md)).

## Try it yourself

1. Run `apt-get install -s nginx` on a clean system. Will anything in the system change?
2. Run `dpkg -S /etc/hostname` and `dpkg -S /bin/ls`. Why do both commands find nothing?
3. What is the exit code of `apt-get install nosuchpkg`?

<details>
<summary>Answers</summary>

1. No: `-s` ("simulate") prints `Inst` lines, i.e. the installation plan, and changes nothing. This is how to check what a package drags in before installing it.
2. `dpkg-query: no path found matching pattern /etc/hostname`: the file was not created by a package. The same for `/bin/ls`: `/bin` is a link to `/usr/bin`, and ownership is searched by the real path `/usr/bin/ls`.
3. `100`: `apt-get` ends with this code on the error `E: Unable to locate package`; in scripts it is checked like any exit code.

</details>

## Common beginner mistakes

- ❌ `apt-get install` without a preceding `update` → ✅ `apt-get update` first.
- ❌ Installing with `sudo pip`/`curl | bash` instead of the manager → ✅ the manager, and for the rest virtual environments and containers.
- ❌ Mixing repositories of different releases → ✅ stick to one.
- ❌ Forgetting `-y` in a script and hanging on a question → ✅ `-y`.

## Summary

- A package manager installs a program with dependencies from repositories and keeps track of files: `apt update` refreshes the index, `apt install` installs, `dpkg -S` and `dpkg -L` answer whose files and which.
- The simulation `-s` shows the plan without changes.
- `remove` keeps the configuration (status `rc`), `purge` deletes it.
- The Red Hat family (`dnf`, `rpm`) does the same with other commands.
- For project dependencies language package managers and containers are better than system packages.

**Next:** packages create files, services and users in the system. [Module 08](../08-users-and-groups/basics.en.md) explains accounts, groups and `sudo`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Filesystem](../02-filesystem/basics.en.md)

## Sources

- [apt-get(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-get.8.html)
- [dpkg(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/dpkg.1.html)
- [DNF5 documentation](https://dnf5.readthedocs.io/en/latest/)
- [rpm(8) — man7](https://man7.org/linux/man-pages/man8/rpm.8.html)
