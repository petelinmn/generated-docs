---
title: "03 · Cleaning up merged branches"
lang: en
track: git
kind: code-review
doc: task
slug: 03-prune-branches
part: 3
tags: [code-review]
versions: "Git 2.4x, GNU bash 5 (Git Bash on Windows also works); every test uses a temporary repository and a local bare remote"
status: draft
updated: 2026-12-16
---


# 03 · Cleaning up merged branches 🔴

🌐 [Русский](03-prune-branches.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The script `prune_branches.sh [--dry-run]` removes branches already merged into `main`: local ones and their copies on `origin`.

Requirements:

- Only branches **merged into `main`** are deleted, no matter which branch you are on.
- `main`, `develop` and the current branch are never deleted.
- A branch is deleted in the safe way: an error if it holds anything unmerged.
- If the branch exists on `origin`, it is deleted there too.
- With `--dry-run` the script only prints `would delete <branch>` and changes nothing, neither locally nor on the server.

## Code

`prune_branches.sh`:

```bash
#!/bin/bash
for b in $(git branch --merged | grep -v main); do
  echo "deleting $b"
  if [ "$1" != "--dry-run" ]; then
    git branch -D $b
  fi
  git push origin --delete $b
done
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · blocker · `--merged` without an argument counts from the current branch**

Without an argument `git branch --merged` lists the branches merged into `HEAD`, not into `main`. Run on the `child` branch, the script deletes `base`, which `child` grew from, although it is not merged into `main`; the requirement is about `main` specifically. It must be `git branch --merged main`.

**PR comment:** "Blocker: it needs `git branch --merged main`"

</details>

<details><summary>Problem 2</summary>

**Line 2 · important · a substring filter and parsing `git branch` output**

`grep -v main` drops every line containing `main`: the branch `maintenance-fix` is never cleaned and `develop` is not protected at all and gets deleted. Also the current branch is marked with `* ` in the output, and an unquoted `$(…)` turns `*` into the list of files in the directory: the script tries to delete branches named `README.md` and `f.txt`. Names are printed with `--format='%(refname:short)'` and compared whole against the list of protected ones.

**PR comment:** "Compare names whole; protect `main`, `develop` and the current branch"

</details>

<details><summary>Problem 3</summary>

**Line 5 · important · force deletion with `-D`**

`-D` deletes a branch even if it holds unmerged commits. If the choice of branches turns out wrong (as above) there is no safety net. `-d` refuses to delete an unmerged branch and returns an error, which is what the requirements ask for.

**PR comment:** "Use `git branch -d`"

</details>

<details><summary>Problem 4</summary>

**Line 7 · blocker · the server deletion runs even with `--dry-run`**

The `--dry-run` check surrounds only the local deletion, while `git push origin --delete` always runs: a "trial" run wipes branches on the server, from where nobody can bring them back except those who still have them locally. The command also runs for branches that are not on `origin` and fails. The branch is looked up first with `git ls-remote --exit-code --heads origin <branch>`, and the whole deletion block is skipped with `--dry-run`.

**PR comment:** "Blocker: delete nothing with `--dry-run`, on the server too"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** An unquoted `$b` is usually suspicious, but here it is not a mistake: a Git branch name cannot contain spaces or glob characters (`*`, `?`, `[`), so there will never be more than one word. The mistake is in how the list of branches is obtained, not in `$b` itself.

</details>

<details><summary>Comments that do not count</summary>

Before deleting a branch on the server make sure there is no open PR from it, and branches merged by squash are not seen by `--merged`: their commits differ. For those, compare through the PRs or use `git cherry`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/prune-branches/prune_branches.sh](code/fixed/prune-branches/prune_branches.sh), [code/tests/prune-branches.bats](code/tests/prune-branches.bats).

```bash
cd tracks/git/code-review/code
bats tests/prune-branches.bats
```

</details>

<details><summary>Related materials</summary>

- [Branching and merging](../modules/02-branching-and-merging/overview.en.md)
- [Remote repositories](../modules/03-remotes/overview.en.md)
- [Workflows](../modules/08-workflows/overview.en.md)
- [Recovery and bisect](../modules/09-recovery-and-bisect/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Git: git-branch (--merged, -d, -D, --format)](https://git-scm.com/docs/git-branch)
- [Git: git-push (--delete)](https://git-scm.com/docs/git-push)
- [Git: git-ls-remote](https://git-scm.com/docs/git-ls-remote)
- [Git: git-check-ref-format (what a branch name can contain)](https://git-scm.com/docs/git-check-ref-format)

</details>
