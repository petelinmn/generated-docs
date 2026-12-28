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
updated: 2026-12-28
---

# Exploring history: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

The repository from [module 01](../01-basics/basics.en.md) quickly accumulates hundreds of commits. History is useful only if an answer can be found in it fast: when a line changed, how two versions differ, what went into a branch. By the end of the module the reader can:

- filter and format `git log` (author, text, path);
- read the branching graph;
- compare versions through `git diff` and understand the difference between `..` and `...`;
- find the author and the moment of a line's appearance: `blame`, `log -S`, `log --follow`.

## The model: history as a graph and four questions to it

History is a graph of commits: each has a parent (a merge has two). Four typical questions are asked of it. **What happened?** `git log` (a list of commits). **What changed?** `git diff` (the difference between two states) and `git show` (one commit). **Who and when?** `git blame` (the author of each line) and `git log -S` (when a text appeared). **What is only on this branch?** the ranges `A..B` and `A...B`. An analogy: investigative questions to an archive.

```mermaid
flowchart TD
  Q["question"] --> A["what happened? log"]
  Q --> B["what changed? diff / show"]
  Q --> C["who and when? blame / log -S"]
  Q --> D["what is only on a branch? A..B / A...B"]
```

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

## A scenario: who added the VAT and when

A multiplier `1.2` appeared in a calculation and it must be found who added it, when and why. For this `blame` (the author of every line), `log -S` (when a text appeared or vanished) and `log --follow` (a file's history through a rename) are combined.

```bash
git init -q shop && cd shop
cat > price.py <<'EOF'
def total(items):
    return sum(items)
EOF
git add . && GIT_AUTHOR_DATE="2026-12-01T10:00:00" GIT_COMMITTER_DATE="2026-12-01T10:00:00" git commit -qm "Add total"
cat > price.py <<'EOF'
def total(items):
    return sum(items) * 1.2
EOF
git commit -qam "Add VAT 20%" --author="Bob Dev <bob@example.com>" --date="2026-12-05T10:00:00"
git mv price.py pricing.py && git commit -qm "Rename price.py to pricing.py"
echo "--- who wrote each line (blame)"
git blame --date=short pricing.py
echo "--- when did the text '1.2' appear? (pickaxe)"
git log -S"1.2" --oneline --format="%h %an %s"
echo "--- history of a file across the rename"
git log --follow --oneline -- pricing.py
echo "--- what exactly changed in that commit"
git show --format="%h %an: %s" -s HEAD~1
git show HEAD~1 --format= | tail -4
```

```text
--- who wrote each line (blame)
^af861c0 price.py (Ann Dev 2026-12-01 1) def total(items):
b56f22fc price.py (Bob Dev 2026-12-05 2)     return sum(items) * 1.2
--- when did the text '1.2' appear? (pickaxe)
b56f22f Bob Dev Add VAT 20%
--- history of a file across the rename
9cf05c6 Rename price.py to pricing.py
b56f22f Add VAT 20%
af861c0 Add total
--- what exactly changed in that commit
b56f22f Bob Dev: Add VAT 20%
@@ -1,2 +1,2 @@
 def total(items):
-    return sum(items)
+    return sum(items) * 1.2
```

### Walkthrough

- `git blame` shows the commit, the author and the date for every line: the line `return sum(items) * 1.2` was written by Bob in the commit "Add VAT 20%" and not by the last commit with the rename. `blame` follows lines through the rename: the column holds the former path `price.py` and `^` marks a line from the very first commit.
- `git log -S"1.2"` ("pickaxe") finds commits where the number of occurrences of the string changed. Here it is the only commit with the VAT: this is how the moment code appeared or was removed is found.
- Without `--follow` a file's history breaks at the rename; with `--follow` all three commits are visible.
- `git show` for the found commit shows the patch itself while the commit message explains "why"; that is why in [module 01](../01-basics/basics.en.md) the message must say what changed and why.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| find commits by author, text, path | `git log --author`, `--grep`, `-- path` | scrolling by hand |
| understand what changed in the working copy | `git diff`, `git diff --staged` | `git status` (shows only files) |
| who wrote a line and why | `git blame`, then `git show` of the commit | guessing by the last commit |
| when a fragment of code appeared or vanished | `git log -S"text"` | `blame` (shows only the current line) |
| review a branch | `git diff main...feature` | `main..feature` (also shows others' changes) |
| a file's history after a rename | `git log --follow -- path` | `git log -- path` (breaks off) |

Comparison with analogues: The same questions are solved in SVN by `svn log`, `svn diff` and `svn blame` but the history must be requested from the server. In Git the whole history is local so search is instant and works without a network. Host tools (GitHub, GitLab) give a web version of the same operations but the command line has more power (`-S`, `-L`, `--first-parent`). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. How does `git diff main..feature` differ from `git diff main...feature`?
2. Why does `git log -- file` not show commits before a rename and what to do?
3. How to find the commit in which the line `timeout=30` was removed?

<details>
<summary>Answers</summary>

1. Two dots compare the tips of two branches (they also show what changed in `main` after the fork); three dots compare `feature` with the common ancestor, that is only the branch's changes.
2. Without `--follow` Git looks at the path literally; `git log --follow -- file` continues the history through a rename.
3. `git log -S"timeout=30"` shows commits where the number of occurrences of the string changed; the removing one is among them.

</details>

## Beginner mistakes

- ❌ Reading `git diff` after `git add` and being surprised it is empty → ✅ `git diff --staged`.
- ❌ Mixing up `..` and `...` in `diff` → ✅ for branch review use three dots.
- ❌ Looking for a file's author with `log` only → ✅ `blame` shows lines.

## Summary

- `git log` is filtered by author, text and path; `--graph --decorate` draws branching.
- `git diff` without arguments is the working tree against the index; `--staged` is the index against a commit.
- `A..B` are the commits in `B` but not in `A`; to review a branch `diff main...feature`.
- `blame` shows the author of a line, `log -S` the commit where a text appeared or vanished and `log --follow` the history through a rename.
- A good commit message is the main source of the answer to "why".

**Next:** how to make history linear and clean — `rebase` — in [module 06](../06-rebase/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Viewing the Commit History](https://git-scm.com/book/en/v2/Git-Basics-Viewing-the-Commit-History)
- [git-log](https://git-scm.com/docs/git-log)
- [git-diff](https://git-scm.com/docs/git-diff)
- [git-show](https://git-scm.com/docs/git-show)
