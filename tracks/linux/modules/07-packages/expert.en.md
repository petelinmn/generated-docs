---
title: "Packages: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-03
---

# Packages: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Ubuntu 26.04 (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0).

## Reference

### apt and dpkg

| Command | What it does |
|---|---|
| `apt-get update` | refresh indexes |
| `apt-get install [-y] [--no-install-recommends] package[=version]` | install |
| `apt-get install --reinstall` | reinstall |
| `apt-get remove`, `purge`, `autoremove` | remove; remove with configuration; drop unneeded dependencies |
| `apt-get upgrade`, `dist-upgrade`/`full-upgrade` | upgrade; upgrade with a changed package set |
| `apt-get -s …` | simulate |
| `apt-get download`, `apt-get clean` | fetch a `.deb`; clean the cache |
| `apt-cache policy`, `show`, `search`, `depends`, `rdepends` | index queries |
| `apt-mark hold`, `unhold`, `showhold`, `showmanual`, `auto` | marks |
| `apt-file search` | find a file across packages |
| `dpkg -i`, `-r`, `-P` | install a `.deb`, remove, remove with configuration (no dependencies) |
| `dpkg -l`, `-s`, `-L`, `-S` | list, status, files, owner |
| `dpkg-deb -I`, `-c` | metadata and contents of a `.deb` |

### dnf and rpm

| Command | What it does |
|---|---|
| `dnf install`, `remove`, `upgrade` | install, remove, upgrade |
| `dnf info`, `search`, `repoquery` | queries |
| `dnf history` | the transaction log |
| `dnf repolist` | the list of repositories |
| `rpm -q`, `-ql`, `-qf`, `-qi` | version, files, owner, details |
| `rpm -ivh`, `-e` | install an `.rpm`, remove (no dependencies) |

### Files and directories

| Path | Purpose |
|---|---|
| `/etc/apt/sources.list.d/*.sources` | sources in deb822 format |
| `/etc/apt/apt.conf.d/` | apt settings |
| `/var/lib/dpkg/info/` | file lists and scripts of installed packages |
| `/var/log/dpkg.log` | the installation log |
| `/var/cache/apt/archives/` | the `.deb` cache |
| `/etc/yum.repos.d/` | Red Hat family repositories |

## Internals

- **A `.deb`** is an `ar` archive with `control` (metadata) and `data` (files); the `preinst`, `postinst`, `prerm`, `postrm` scripts run on install and removal.
- **The dpkg database** — `/var/lib/dpkg/`: the status of each package and file lists (`info/*.list`).
- **Dependency resolution** is the job of apt/dnf: they read the index metadata, build a plan and call `dpkg`/`rpm` to install.
- **Signing:** repository indexes are signed with a key; the client verifies the signature before downloading.
- **Package states in dpkg:** desired + actual (`ii` installed, `rc` removed with configuration left, `un` not installed).

## Gotchas

### `update` and `install` in different Dockerfile layers

The layer with `RUN apt-get update` is cached; a later `RUN apt-get install …` uses a stale index and may not find a package. Write `RUN apt-get update && apt-get install -y …` as one command (see [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.en.md)).

### `apt` in scripts

```console
$ apt install -y tree 2>&1 | head -2

WARNING: apt does not have a stable CLI interface. Use with caution in scripts.
```

### The `_apt` warning

```console
W: Download is performed unsandboxed as root as file '//tree_2.3.1-1_amd64.deb' couldn't be accessed by user '_apt'. - pkgAcquire::Run (13: Permission denied)
```

Harmless: apt downloads without a sandbox because the `_apt` user cannot write to the current directory. Download into `/tmp` or a directory with the right permissions.

### The number of dependencies depends on the system

`--no-install-recommends` gave 24 new packages for `curl` in this image. In another system the numbers differ: only what is not yet present is counted.

### `dpkg -i` does not resolve dependencies

`dpkg -i package.deb` installs the file as is; if dependencies are missing the installation stops half-way. Use `apt-get install ./package.deb` so that apt pulls in the dependencies.

### `remove` does not clean configuration

See the `rc` state in the [advanced theory](advanced.en.md#remove-and-purge): configuration stays until `purge` is run.

## Trade-offs and alternatives

- **A package manager or a container:** a container isolates and pins versions, a manager is simpler for a host.
- **A distribution repository or a third-party one:** the distribution is more stable and safer, a third-party one is newer.
- **`apt` or Nix/Homebrew/snap/flatpak:** alternative systems give fresh versions and isolation at the cost of complexity.
- **`upgrade` or `dist-upgrade`:** the second may add and remove packages — read the plan.

## Interview questions

<details><summary>1. Why `apt-get update` before `install`?</summary>

`update` refreshes the local package index; without it you can get "Unable to locate package" or an outdated version.

→ [Basics](basics.en.md#the-index-and-search)

</details>

<details><summary>2. How does `apt` differ from `apt-get`?</summary>

`apt` is a friendly interface for humans (progress, colour) with no stable format; for scripts use `apt-get`, which `apt` warns about.

→ [Basics](basics.en.md#installing-and-removing)

</details>

<details><summary>3. How to find which package owns a file?</summary>

`dpkg -S path` (Debian) or `rpm -qf path` (Red Hat); for uninstalled ones — `apt-file search`.

→ [Basics](basics.en.md#whose-files-are-these)

</details>

<details><summary>4. What does `ii` mean in `dpkg -l`?</summary>

Desired state — installed, actual state — installed.

→ [Basics](basics.en.md#whose-files-are-these)

</details>

<details><summary>5. How does `remove` differ from `purge`?</summary>

`remove` keeps configuration (state `rc`), `purge` deletes it too.

→ [Advanced](advanced.en.md#remove-and-purge)

</details>

<details><summary>6. What does `apt-get -s install` do?</summary>

It simulates the installation and prints `Inst` lines without changing anything.

→ [Advanced](advanced.en.md#simulation-and-dependencies)

</details>

<details><summary>7. Why `--no-install-recommends`?</summary>

It does not install recommended packages — the image or system is smaller.

→ [Advanced](advanced.en.md#simulation-and-dependencies)

</details>

<details><summary>8. How to forbid upgrading a package?</summary>

`apt-mark hold package`; release with `apt-mark unhold`.

→ [Advanced](advanced.en.md#holding-reinstalling-versions)

</details>

<details><summary>9. How to install a specific version?</summary>

`apt-get install package=version`; versions appear in `apt-cache policy`.

→ [Advanced](advanced.en.md#holding-reinstalling-versions)

</details>

<details><summary>10. What does `apt-get install` return for a non-existent package?</summary>

`E: Unable to locate package`, exit code 100.

→ [Basics](basics.en.md#installing-and-removing)

</details>

<details><summary>11. How to find which package contains `/usr/bin/jq` if it is not installed?</summary>

`apt-file search bin/jq` after `apt-file update`.

→ [Advanced](advanced.en.md#repositories-and-downloading)

</details>

<details><summary>12. How to roll back a transaction in dnf?</summary>

`dnf history` lists transactions; dnf5 has `dnf history undo`.

→ [Advanced](advanced.en.md#history-in-dnf)

</details>

<details><summary>13. Why are `update` and `install` written as one command in a Dockerfile?</summary>

Otherwise the layer with `update` is cached while `install` uses a stale index.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>14. What are a package dependency and a conflict?</summary>

A dependency is what is needed to work (`Depends`), a conflict is what cannot be installed together; `apt` resolves them, `dpkg -i` does not.

→ [Expert](expert.en.md#reference)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Containers: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/expert.en.md), [Docker: security](../../../docker/modules/13-security-deep-dive/overview.en.md)

## Sources

- [Debian Policy Manual: binary packages](https://www.debian.org/doc/debian-policy/ch-binary.html)
- [apt-get(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-get.8.html)
- [dpkg(1) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man1/dpkg.1.html)
- [DNF5 documentation](https://dnf5.readthedocs.io/en/latest/)
- [RPM documentation](https://rpm.org/documentation.html)
