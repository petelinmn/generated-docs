---
title: "Exercises: Exploring history"
lang: en
track: git
kind: module
doc: exercises
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Exploring history

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 What Bob did

**Task:** print each of Bob's commits on one line.

**Expected result:** two commits: `Refactor sub` and `Add sub`.

<details><summary>Hint</summary>

Filter by author and a compact format.

</details>

<details><summary>Solution</summary>

```console
$ git log --author=Bob --oneline
17b143d Refactor sub
c3ddf89 Add sub
```

</details>

## 2. 🟢 What the branch brings

**Task:** show the commits and changes of branch `f`, excluding what exists only in `main`.

**Expected result:** one commit `F` and a diff with one added file.

<details><summary>Hint</summary>

Two dots in `log`, three in `diff`.

</details>

<details><summary>Solution</summary>

```console
$ git log --oneline main..f          # in f, not in main
94599d2 F
$ git log --oneline --left-right main...f   # in either, not in both
< d9724f4 M
> 94599d2 F
$ git diff main...f --stat           # changes of f since the common ancestor
 f | 1 +
 1 file changed, 1 insertion(+)
$ git diff main..f --stat            # the difference between the two tips
 f | 1 +
 m | 1 -
 2 files changed, 1 insertion(+), 1 deletion(-)
```

</details>

## 3. 🟡 When the line appeared

**Task:** find the commit where the line `return b - a` appeared and the commit where it disappeared.

**Expected result:** both commits in the output.

<details><summary>Hint</summary>

The pickaxe on the text of the line.

</details>

<details><summary>Solution</summary>

```console
$ git log -S"b - a" --oneline       # the number of occurrences of the string changed
d0307ba Fix sub order
17b143d Refactor sub
$ git log -G"return a - b" --oneline # a changed line matches the regex
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
```

</details>

## 4. 🟡 History of a renamed file

**Task:** print the full history of `math_ops.py`, including the time before the rename.

**Expected result:** five commits, the last one `Add calc`.

<details><summary>Hint</summary>

`log` has an option that follows renames.

</details>

<details><summary>Solution</summary>

```console
$ git log --oneline -- math_ops.py          # stops at the rename
536a68b Rename calc
$ git log --follow --oneline -- math_ops.py # follows it
536a68b Rename calc
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
f25ee94 Add calc
```

</details>

## 5. 🔴 Get around reformatting

**Task:** `git blame` attributes every line to the "Reindent" commit. Show the real source and make the command skip that commit permanently.

**Expected result:** blame points at "Add a".

<details><summary>Hint</summary>

`--ignore-rev` once, `blame.ignoreRevsFile` permanently.

</details>

<details><summary>Solution</summary>

```console
$ git blame -s a.txt | head -2       # the "Reindent" commit owns every line
919b9d8d 1)     one
919b9d8d 2)     two
$ git blame -ws a.txt | head -2      # -w ignores whitespace changes
^2970de7 1)     one
^2970de7 2)     two
$ git blame -s --ignore-rev 919b9d8 a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
$ echo 919b9d8… > .git-blame-ignore-revs
$ git -c blame.ignoreRevsFile=.git-blame-ignore-revs blame -s a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
```

</details>
