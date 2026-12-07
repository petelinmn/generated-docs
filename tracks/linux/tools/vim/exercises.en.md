---
title: "Exercises: Vim"
lang: en
track: linux
kind: library
doc: exercises
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Exercises: Vim

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Replace a value

**Task:** change `debug=true` to `debug=false` with a Vim command.

**Expected result:** the line `debug=false`.

<details><summary>Hint</summary>

`%s`.

</details>

<details><summary>Solution</summary>

```console
$ echo 'debug=true' > e1.ini
$ vi-run e1.ini '%s/true/false/'
$ cat e1.ini
debug=false
```

</details>

## 2. Delete empty lines

**Task:** delete all empty lines of a file.

**Expected result:** two lines with no gap.

<details><summary>Hint</summary>

`:g` and the pattern `^$`.

</details>

<details><summary>Solution</summary>

```console
$ printf '%s\n' a '' '' b > e2.txt
$ vi-run e2.txt 'g/^$/d'
$ cat e2.txt
a
b
```

</details>

## 3. Quote each word

**Task:** put quotes around every line with one substitution.

**Expected result:** `"one"` and `"two"`.

<details><summary>Hint</summary>

`&` in the replacement is the whole match.

</details>

<details><summary>Solution</summary>

```console
$ printf '%s\n' one two > e3.txt
$ vi-run e3.txt '%s/.*/"&"/'
$ cat e3.txt
"one"
"two"
```

</details>
