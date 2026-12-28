---
title: "Packages"
lang: en
track: linux
kind: module
doc: overview
slug: 07-packages
part: 1
levels: [1, 2, 3, 4]
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-28
---

# Packages

🌐 [Русский](overview.ru.md) · **English**

> A package manager installs programs with their dependencies, knows which package a file belongs to and updates everything with one command.

## In short

A **package** is an archive with a program's files and metadata (version, dependencies). A **repository** is a server with packages and their index. In the Debian and Ubuntu family these are `.deb` files, `dpkg` at the low level and `apt` on top; in Fedora, RHEL and relatives — `.rpm`, `rpm` below and `dnf` above.

## Key ideas

- **The index first:** `apt-get update` refreshes the package list; without it `install` may not find a package or take an old version.
- **`apt`/`dnf` resolve dependencies**, `dpkg`/`rpm` install a single file without resolving them.
- **Find the owner of a file:** `dpkg -S path`, `rpm -qf path`.
- **`remove` keeps configuration, `purge` deletes it** (in apt).
- **Repositories define the source of trust** — their list is in `/etc/apt/sources.list.d/` and `/etc/yum.repos.d/`.
- **`-s`/`--dry-run`** shows what would happen without changing anything.
- **In scripts** use `apt-get`, not `apt`: `apt` has no stable interface.

## Minimal example

```console
$ apt-get install -y tree
$ dpkg -S /usr/bin/tree
tree: /usr/bin/tree
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| Standard system programs | the package manager |
| A newer version than the repository has | your own repository, a container or a binary release, not "just download and drop in" |
| A reproducible environment | a container ([Docker](../../../docker/modules/03-dockerfile/overview.en.md)) with pinned versions |
| Installing in a Dockerfile | `apt-get update && apt-get install -y --no-install-recommends …` in one layer |

- ❌ Do not install packages from unverified repositories or run `curl … | sudo bash` blindly.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | apt, dpkg, install and remove |
| [2. Advanced theory](advanced.en.md) | dnf and rpm, versions, repositories |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 07-packages level 5` |
| 6. Tests | not created yet — `/learn linux 07-packages level 6` |

## Related materials

- Before: [06 · Processes](../06-processes/overview.en.md), [04 · Files and permissions](../04-files-and-permissions/overview.en.md)
- Next: 08 · Users and groups
- Containers: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.en.md), [Docker: image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)
- Then: [08 · Users and groups](../08-users-and-groups/overview.en.md)
