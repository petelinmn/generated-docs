---
title: "Exercises: fzf"
lang: en
track: linux
kind: library
doc: exercises
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Exercises: fzf

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Search by parts

**Task:** filter the Python services from the file list.

**Expected result:** two `*_service.py` files.

<details><summary>Hint</summary>

two conditions separated by a space.

</details>

<details><summary>Solution</summary>

```console
$ cd /lab/p && find . -name '*.py' | fzf -f "service py$" | sort
./src/order_service.py
./src/user_service.py
```

</details>

## 2. Exclude a directory

**Task:** remove `node_modules` from all project files.

**Expected result:** a list without that directory.

<details><summary>Hint</summary>

`!`.

</details>

<details><summary>Solution</summary>

```console
$ cd /lab/p && find . -type f | fzf -f '!node_modules' | sort
./README.md
./docs/users.md
./src/order_service.py
./src/user_model.py
./src/user_service.py
```

</details>

## 3. A default value

**Task:** write a command printing `none` when nothing matches.

**Expected result:** the line `none`.

<details><summary>Hint</summary>

exit code 1 and `||`.

</details>

<details><summary>Solution</summary>

```console
$ echo apple | fzf -f zzz || echo none
none
```

</details>
