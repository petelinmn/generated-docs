---
title: "Exploring history: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Exploring history: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Content search: the pickaxe

```console
$ git log -S"b - a" --oneline       # the number of occurrences of the string changed
d0307ba Fix sub order
17b143d Refactor sub
$ git log -G"return a - b" --oneline # a changed line matches the regex
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
```

- `-S"string"` finds commits where the **number of occurrences** of the string changed (appeared, disappeared). A move of the string within a file does not count.
- `-G"regex"` finds commits where a line matching the regular expression changed, even if the number of occurrences stayed the same. That is why the "Add sub" commit was found too.
- `--pickaxe-regex` turns on regex for `-S`.

## History of a file and of a function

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

```console
$ git log -L:sub:math_ops.py --oneline
d0307ba Fix sub order

diff --git a/calc.py b/calc.py
--- a/calc.py
+++ b/calc.py
@@ -4,2 +4,2 @@
 def sub(a, b):
-    return b - a
+    return a - b
17b143d Refactor sub

diff --git a/calc.py b/calc.py
--- a/calc.py
+++ b/calc.py
@@ -4,2 +4,2 @@
 def sub(a, b):
-    return a - b
+    return b - a
c3ddf89 Add sub

diff --git a/calc.py b/calc.py
--- a/calc.py
+++ b/calc.py
@@ -3,0 +4,2 @@
+def sub(a, b):
+    return a - b
```

`-L:function:file` (or `-L start,end:file`) shows the history of just that piece of code. Git finds the function boundaries from the file's language; for your own languages `.gitattributes` (`diff=…`) helps.

## blame: who and when

```console
$ git blame math_ops.py
^f25ee94 calc.py (Ann 2026-12-11 11:00:00 +0000 1) def add(a, b):
^f25ee94 calc.py (Ann 2026-12-11 11:00:00 +0000 2)     return a + b
c3ddf895 calc.py (Bob 2026-12-11 12:00:00 +0000 3)
c3ddf895 calc.py (Bob 2026-12-11 12:00:00 +0000 4) def sub(a, b):
d0307ba0 calc.py (Ann 2026-12-11 15:00:00 +0000 5)     return a - b
```

The file-name column shows where a line came from: `blame` follows renames on its own. A `^` before the hash means the commit where the history starts.

### Reformatting hides the source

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

For a whole team, put the "noisy" commits in a `.git-blame-ignore-revs` file and enable it with `git config blame.ignoreRevsFile .git-blame-ignore-revs`; GitHub uses a file with this name automatically.

### Moved code

```console
$ git blame -s new.py                # new.py was created in "Move helpers"
3dd7f423 1) def compute_total(items):
3dd7f423 2)     return sum(i.price for i in items)
3dd7f423 3) # moved
$ git blame -s -C new.py             # look for copies in files changed in the same commit
^14f6227 old.py 1) def compute_total(items):
^14f6227 old.py 2)     return sum(i.price for i in items)
3dd7f423 new.py 3) # moved
```

`-C` looks for copies in files changed in the same commit; `-C -C` in the commit that created the file; `-C -C -C` in any commit. `-M` detects moves inside a file. The match threshold defaults to 20 alphanumeric characters for `-M` and 40 for `-C`; short lines are not recognized, and the threshold takes a number (`-C20`).

## Searching files: grep

```console
$ git grep -n return                 # in the working tree
math_ops.py:2:    return a + b
math_ops.py:5:    return a - b
$ git grep -n return HEAD~3 -- '*.py'   # in an older commit
HEAD~3:math_ops.py:2:    return a + b
HEAD~3:math_ops.py:5:    return a - b
```

`git grep` is faster than `grep -r`, searches only tracked files and can search any commit.

## Deleted files

```console
$ git log --diff-filter=D --name-only --format=%s
Rm

README.md
$ git log --oneline -- README.md      # also shows the deletion
136eebb Rm
caa5c1f Add readme
```

`--diff-filter=D` keeps commits that deleted files (`A` added, `M` modified, `R` renamed).

## Statistics

```console
$ git shortlog -sn HEAD
     5	Ann
     2	Bob
     1	Cid
$ git shortlog -sn                    # no tty and no revision: it waits on stdin
```

## Best practices

- Start with `git log --oneline --graph --all`, then dig into details.
- To review a branch: `git diff main...feature` and `git log main..feature`.
- Meaningful commit subjects make `--grep` and `--oneline` useful.
- Create `.git-blame-ignore-revs` after a mass reformat.

## Related materials

- [Expert](expert.en.md)
- [04 · Undoing changes](../04-undoing-changes/advanced.en.md)

## Sources

- [git-log: -S, -G, -L](https://git-scm.com/docs/git-log)
- [git-blame](https://git-scm.com/docs/git-blame)
- [git-grep](https://git-scm.com/docs/git-grep)
- [git-shortlog](https://git-scm.com/docs/git-shortlog)
