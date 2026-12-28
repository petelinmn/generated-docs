---
title: "Packages: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-28
---

# Packages: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output is from real runs.

## remove and purge

```console
$ apt-get install -y nano 2>&1 | grep -E "newly installed"; ls /etc/nanorc
0 upgraded, 1 newly installed, 0 to remove and 14 not upgraded.
/etc/nanorc
$ apt-get remove -y nano 2>&1 | grep -E "^Removing"; dpkg -l nano | tail -1 | cut -c1-40; ls /etc/nanorc
Removing nano (8.7.1-1ubuntu0.1) ...
rc  nano           8.7.1-1ubuntu0.1 amd6
/etc/nanorc
$ apt-get purge -y nano 2>&1 | grep -E "^(Removing|Purging)"; dpkg -l nano 2>&1 | tail -1; ls /etc/nanorc 2>&1
Purging configuration files for nano (8.7.1-1ubuntu0.1) ...
dpkg-query: no packages found matching nano
ls: cannot access '/etc/nanorc': No such file or directory
```

After `remove` the configuration (`/etc/nanorc`) and the state `rc` (removed, configuration left) remain. `purge` deletes them too. For a package without configuration files (like `tree`) there is no difference.

## Simulation and dependencies

```console
$ apt-get -s install jq | grep -E "^Inst" | head -3
Inst libonig5 (6.9.10-1build1 Ubuntu:26.04/resolute [amd64])
Inst libjq1 (1.8.1-4ubuntu2.1 Ubuntu:26.04/resolute-updates, Ubuntu:26.04/resolute-security [amd64])
Inst jq (1.8.1-4ubuntu2.1 Ubuntu:26.04/resolute-updates, Ubuntu:26.04/resolute-security [amd64])
$ apt-cache depends tree | head -4
tree
  Depends: libc6
$ apt-cache rdepends --installed libc6 | head -3
libc6
Reverse Depends:
  util-linux
$ apt-get install -y --no-install-recommends curl 2>&1 | grep -E "newly installed"
0 upgraded, 24 newly installed, 0 to remove and 14 not upgraded.
```

- `-s` (or `--dry-run`) shows what would be installed without changing anything: `jq` pulls in `libjq1` and `libonig5`.
- `depends` and `rdepends` — direct and reverse dependencies.
- `--no-install-recommends` skips recommended packages — this makes smaller images. The numbers in the output depend on what is already installed.

## Holding, reinstalling, versions

```console
$ apt-mark hold tree; apt-mark showhold; apt-mark unhold tree
tree set on hold.
tree
Canceled hold on tree.
$ apt-get install -y --reinstall tree 2>&1 | grep -E "reinstalled|Unpacking"
0 upgraded, 0 newly installed, 1 reinstalled, 0 to remove and 14 not upgraded.
Unpacking tree (2.3.1-1) over (2.3.1-1) ...
$ apt-get install -y tree=0.0 2>&1 | tail -1
E: Version '0.0' for 'tree' was not found
```

- `apt-mark hold` forbids upgrading a package.
- `install package=version` installs a specific version; the list is in `apt-cache policy`.
- `--reinstall` installs the same version again — repairs damaged files.

## Repositories and downloading

```console
$ ls /etc/apt/sources.list.d/
ubuntu.sources
$ apt-get download tree 2>&1 | tail -1; ls tree*.deb; dpkg-deb -I tree*.deb | grep -E "Package|Version|Depends"
W: Download is performed unsandboxed as root as file '//tree_2.3.1-1_amd64.deb' couldn't be accessed by user '_apt'. - pkgAcquire::Run (13: Permission denied)
tree_2.3.1-1_amd64.deb
 Package: tree
 Version: 2.3.1-1
 Depends: libc6 (>= 2.38)
$ apt-get install -y apt-file >/dev/null 2>&1; apt-file update >/dev/null 2>&1; apt-file search bin/jq | head -2
jq: /usr/bin/jq
jqp: /usr/bin/jqp
```

- Sources live in `/etc/apt/sources.list.d/` (in Ubuntu 26.04 — the file `ubuntu.sources` in deb822 format).
- `apt-get download` fetches a `.deb` without installing. The `_apt` warning appears when you download into a directory the `_apt` user cannot access.
- `apt-file search` finds which package contains a file, even an uninstalled one (`dpkg -S` searches only installed ones).

## History in dnf

```console
$ dnf -q history list | head -4
ID Command line                            Date and time       Action(s) Altered
 3 dnf -q install -y tree                  2026-12-03 17:03:38                 1
 2 dnf5 --config /kiwi_dnf5.config -y --di 2026-11-01 06:47:42                 1
 1 dnf5 --config /builddir/result/image/bu 2026-11-01 06:47:33               149
$ dnf -q install -y nosuchpkg 2>&1 | tail -2; echo "exit=${PIPESTATUS[0]}"
You can try to add to command line:
  --skip-unavailable to skip unavailable packages
exit=1
```

`dnf history` is a transaction log; dnf5 can also roll transactions back (`dnf history undo`).

## Best practices

- In scripts and Dockerfiles — `apt-get`, `-y`, `--no-install-recommends`, `update` and `install` in one command.
- Before installing look at `apt-cache policy` and `apt-get -s install`.
- For security: only signed repositories, install security updates regularly.
- Clean the cache in images (`apt-get clean`, remove `/var/lib/apt/lists`) — see [Docker: image optimization](../../../docker/modules/08-image-optimization-and-security/overview.en.md).

## Common mistakes

- ❌ `remove` and expecting configuration to vanish → ✅ `purge`.
- ❌ Installing from PPAs and third-party repositories unchecked → ✅ understand whom you trust.
- ❌ Upgrading "everything" on production without a window → ✅ `apt-get -s upgrade`, then a plan.
- ❌ Editing package files by hand → ✅ configuration lives in `/etc`, the rest goes through the package.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [apt-mark(8) — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man8/apt-mark.8.html)
- [sources.list(5) / deb822 — Ubuntu manpages](https://manpages.ubuntu.com/manpages/noble/man5/sources.list.5.html)
- [apt-file(1) — Debian manpages](https://manpages.debian.org/apt-file)
- [DNF5: history command](https://dnf5.readthedocs.io/en/latest/dnf5.8.html)
