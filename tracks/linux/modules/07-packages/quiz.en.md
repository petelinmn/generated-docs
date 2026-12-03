---
title: "Quiz: Packages"
lang: en
track: linux
kind: module
doc: quiz
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-03
---

# Quiz: Packages

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `apt-get update` for?

- A) Reboots the system
- B) Refreshes the package index
- C) Upgrades all programs
- D) Deletes the cache

<details><summary>Answer</summary>

**B.** Upgrading programs is `upgrade`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to find which package owns `/usr/bin/tree` on Ubuntu?

- A) `apt-cache show tree`
- B) `rpm -qf …`
- C) `dpkg -S /usr/bin/tree`
- D) `dpkg -L tree`

<details><summary>Answer</summary>

**C.** `dpkg -L` shows a package's files, not the owner.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What exit code does `apt-get install nosuchpkg` give?

- A) 0
- B) 1
- C) 127
- D) 100

<details><summary>Answer</summary>

**D.** The message: `E: Unable to locate package`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `ii` mean in `dpkg -l`?

- A) The package is installed
- B) The package is removed
- C) Installation in progress
- D) The package is damaged

<details><summary>Answer</summary>

**A.** `rc` — removed, configuration left.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What remains after `apt-get remove nano`?

- A) The source code
- B) The configuration `/etc/nanorc`
- C) Nothing
- D) The binary

<details><summary>Answer</summary>

**B.** The `rc` state; `purge` removes it too.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `apt-get -s install jq` do?

- A) Downloads sources
- B) Refreshes the index
- C) Simulates the installation without changing anything
- D) Installs without questions

<details><summary>Answer</summary>

**C.** `Inst` lines are printed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is `apt-mark hold` for?

- A) To remove a package
- B) To download a package
- C) To mark as manual
- D) To forbid upgrading a package

<details><summary>Answer</summary>

**D.** Release with `unhold`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to find a package by file when it is not installed?

- A) `apt-file search`
- B) `dpkg -S`
- C) `apt-cache policy`
- D) `ls /var/lib/dpkg`

<details><summary>Answer</summary>

**A.** `dpkg -S` searches only installed packages.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `--no-install-recommends` do?

- A) Skips signature checking
- B) Does not install recommended packages
- C) Does not install dependencies
- D) Uses no network

<details><summary>Answer</summary>

**B.** Dependencies are still installed.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why are `update` and `install` in one `RUN` in a Dockerfile?

- A) The network is faster
- B) `docker build` requires it
- C) The cached `update` layer goes stale
- D) `install` does not work without `update` in the same shell

<details><summary>Answer</summary>

**C.** Otherwise `install` uses an old index.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 How does `dpkg -i` differ from `apt-get install ./x.deb`?

- A) `dpkg` downloads faster
- B) They are the same
- C) `dpkg` checks the repository signature
- D) apt resolves dependencies

<details><summary>Answer</summary>

**D.** `dpkg` installs the file as is.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does the warning `apt does not have a stable CLI interface` mean?

- A) Use `apt-get` in scripts
- B) apt is broken
- C) Root is required
- D) The repository is unreachable

<details><summary>Answer</summary>

**A.** The `apt` output format may change.
→ [Expert theory](expert.en.md)

</details>
