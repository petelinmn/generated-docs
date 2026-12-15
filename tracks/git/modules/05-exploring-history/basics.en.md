---
title: "Exploring history: basics"
lang: en
track: git
kind: module
doc: basics
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exploring history: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Hashes and dates will differ for you. `log` output goes to a pager by default; it is disabled in the examples.

## log: list commits

```console
$ git log --oneline
536a68b Rename calc
d0307ba Fix sub order
caa5c1f Add readme
17b143d Refactor sub
c3ddf89 Add sub
f25ee94 Add calc
$ git log --author=Bob --oneline
17b143d Refactor sub
c3ddf89 Add sub
$ git log --grep=sub -i --oneline
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
$ git log --format="%h %an %ad %s" --date=short -3
536a68b Ann 2026-12-11 Rename calc
d0307ba Ann 2026-12-11 Fix sub order
caa5c1f Ann 2026-12-11 Add readme
$ git log --stat -1
    Rename calc

 calc.py => math_ops.py | 0
 1 file changed, 0 insertions(+), 0 deletions(-)
```

| Option | What it does |
|---|---|
| `--oneline` | hash and subject on one line |
| `-n 3` or `-3` | only three commits |
| `--author=Bob`, `--grep=text` | filter by author and by message (`-i` ignores case) |
| `--stat` | how many lines changed in which files |
| `--format=…` | custom format: `%h` hash, `%an` author, `%ad` date, `%s` subject |
| `-- path` | only commits that touched the path |

## The graph

```console
$ git log --oneline --decorate --graph
*   94eda24 (HEAD -> main) Merge branch 'topic'
|\
| * 0d2fadf (topic) T
* | 4635ff0 MM
|/
* 9c0491a Move to dst
$ git log --no-merges --oneline | head -3
4635ff0 MM
0d2fadf T
9c0491a Move to dst
$ git log --oneline --first-parent | head -3
94eda24 Merge branch 'topic'
4635ff0 MM
9c0491a Move to dst
```

`--graph` draws branching, `--decorate` shows branches and tags, `--first-parent` follows only the main line, `--no-merges` hides merge commits.

## diff: compare

```console
$ git diff HEAD~2 HEAD --stat
 calc.py => math_ops.py | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
$ git diff --name-status HEAD~1
R100	calc.py	math_ops.py
$ git diff --numstat
1	0	a.txt
$ git diff --staged --stat
 b.txt | 1 +
 1 file changed, 1 insertion(+)
$ git diff --word-diff
@@ -1 +1 @@
x [-y-]{+Y+} z
$ git diff --check
a.txt:5: trailing whitespace.
+trailing
```

- No arguments: working tree against the index.
- `--staged` (`--cached`): index against the last commit.
- `A B` or `A..B`: two commits; `--stat`, `--name-status`, `--numstat` shorten the output.
- `--check` finds whitespace errors, `--word-diff` shows changes by word.

## show: one commit

```console
$ git show HEAD~1 --stat --format=%s
Fix sub order

 calc.py | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
$ git show HEAD:README.md          # a file as it was in a commit
readme
```

`commit:path` prints a file as it was in that commit.

## Ranges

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

To review a pull request use `diff main...feature`: it shows only the branch's changes, not the "reverse" changes that appeared in `main` after the branch point.

## Beginner mistakes

- ❌ Reading `git diff` after `git add` and being surprised it is empty → ✅ `git diff --staged`.
- ❌ Mixing up `..` and `...` in `diff` → ✅ for branch review use three dots.
- ❌ Looking for a file's author with `log` only → ✅ `blame` shows lines.

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Viewing the Commit History](https://git-scm.com/book/en/v2/Git-Basics-Viewing-the-Commit-History)
- [git-log](https://git-scm.com/docs/git-log)
- [git-diff](https://git-scm.com/docs/git-diff)
- [git-show](https://git-scm.com/docs/git-show)
