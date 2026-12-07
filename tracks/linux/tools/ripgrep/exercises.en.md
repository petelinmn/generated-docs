---
title: "Exercises: ripgrep"
lang: en
track: linux
kind: library
doc: exercises
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Exercises: ripgrep

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Find TODOs in code

**Task:** find all TODOs case-insensitively in `src` only.

**Expected result:** two lines.

<details><summary>Hint</summary>

`-i` and a path.

</details>

<details><summary>Solution</summary>

```console
$ cd /lab/p && rg --sort path -n -i todo src
src/app.js:1:const url = process.env.DB_URL; // todo
src/db.py:5:    return url  # TODO: retry
```

</details>

## 2. Environment variables

**Task:** print only the names of variables like `DB_*` read in the code.

**Expected result:** `DB_URL` without duplicates.

<details><summary>Hint</summary>

`-o`, `-I` and `sort -u`.

</details>

<details><summary>Solution</summary>

```console
$ cd /lab/p && rg -o -I -N 'DB_\w+' src | sort -u
DB_URL
```

</details>

## 3. Search everywhere

**Task:** count files containing TODO, including ignored ones.

**Expected result:** the number of files.

<details><summary>Hint</summary>

`-uu -l`.

</details>

<details><summary>Solution</summary>

```console
$ cd /lab/p && rg -uu -g '!.git' -l TODO | wc -l
3
```

</details>
