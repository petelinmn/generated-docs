---
title: "Exploring history"
lang: en
track: git
kind: module
doc: overview
slug: 05-exploring-history
part: 1
levels: [1, 2, 3, 4]
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Exploring history

🌐 [Русский](overview.ru.md) · **English**

> Module: how to find answers in history: `log`, `diff`, `show`, `blame`, content search and revision syntax.

## In a nutshell

Git history is a database of questions: "who changed this and when", "when did this line disappear", "what went into the release". Each question has a command. `git log` lists commits, `git diff` compares two states, `git show` displays one commit, `git blame` names the author of each line, and the "pickaxe" (`log -S`/`-G`) finds the commit where a string appeared or vanished.

## Key ideas

- A revision is more than a hash: `HEAD~2`, `main@{1}`, `:/text`, `A..B` are ways to name commits.
- `A..B` means "in B but not in A"; `A...B` means "in one of the two but not in both".
- `git diff A...B` compares with the common ancestor, `A..B` compares the two tips.
- `git log -- path` does **not** follow renames by default; you need `--follow`.
- `git log -S` finds commits where the **number of occurrences** of a string changed; `-G` finds commits where a line matching a regex changed.
- `blame` shows the last commit that touched a line, not the "culprit": reformatting hides the real source (fixed with `-w` and `.git-blame-ignore-revs`).

## Minimal example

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

## When to use it and when not

| Question | Command |
|---|---|
| What happened to the project | `log --oneline --graph` |
| What a commit changed | `show` |
| What a merge will bring | `diff main...feature` |
| Where a line came from | `blame`, then `log -L` |
| When a string appeared or vanished | `log -S` |
| Who contributed the most | `shortlog -sn` |
| Find a regression automatically | `git bisect` (the recovery module) |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | `log`, `show`, `diff`, ranges |
| [2. Advanced](advanced.en.md) | content search, `blame`, file history, `grep` |
| [3. Expert](expert.en.md) | format and revision reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 05-exploring-history level 5` |
| 6. Tests | not generated yet — `/learn git 05-exploring-history level 6` |

## Related materials

- Earlier: [01 · Git basics](../01-basics/overview.en.md), [02 · Branching and merging](../02-branching-and-merging/overview.en.md)
- Undoing what you found: [04 · Undoing changes](../04-undoing-changes/overview.en.md)
- Text search outside Git: [Linux: grep and sed](../../../linux/modules/03-shell-basics/overview.en.md)
- Finding a regression: [09 · Recovery and bisect](../09-recovery-and-bisect/overview.en.md)
