---
title: "Workflows: expert"
lang: en
track: git
kind: module
doc: expert
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Workflows: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Comparing processes

| | Trunk-based | GitHub flow | Git flow |
|---|---|---|---|
| Main branches | `main` | `main` | `main` + `develop` |
| Branch lifetime | hours to days | days | days to weeks |
| Release | from `main`, often | from `main` after merge | via `release/*` |
| Fixing a released version | a new release | a new release | `hotfix/*`, carried into both branches |
| Unfinished work in `main` | behind a flag | not merged | `develop` accepts it |
| Complexity | low | low | high |

**Trunk-based** requires automated checks and feature flags: a broken commit in `main` is visible to everyone at once. **Git flow** lowers risk at the price of long-lived branches and conflicts between them; for continuous deployment it is considered excessive.

## Under the hood: merge methods and history

- A **merge commit** creates a commit with two parents; `git log --first-parent` shows the "main" line where each merge is one entry.
- **Squash** creates an ordinary commit with no link to the branch: the graph cannot tell that the branch was merged, so `branch --merged` and `git cherry` do not recognize it.
- **Rebase + ff** keeps every branch commit but with new hashes; references to the old hashes (in comments, the tracker) stop matching.

`cherry-pick` creates a **new** commit with the same patch and another parent (a new hash). `git cherry` and `git log --cherry-pick --left-right` compare by patch id (`git patch-id`), so they find such copies.

## Reference

### cherry-pick

| Option | Effect |
|---|---|
| `-x` | append "(cherry picked from commit …)" |
| `-n`, `--no-commit` | apply without committing |
| `-m n` | the parent for a merge commit |
| `-e` | edit the message |
| `--continue`, `--skip`, `--abort`, `--quit` | control a stopped process |
| `-s`, `-S` | `Signed-off-by`; signature |
| `--allow-empty`, `--keep-redundant-commits` | keep empty commits |

### merge: methods

| Option | Effect |
|---|---|
| `--ff` (default) | fast-forward when possible |
| `--no-ff` | always a merge commit |
| `--ff-only` | fast-forward only, otherwise an error |
| `--squash` | prepare the changes without a commit or link |
| `-s ours`, `-X ours/theirs` | a strategy and its options for conflicts |

### Tags and versions

| Command | Effect |
|---|---|
| `git tag -a v1.0 -m …` | an annotated tag |
| `git tag -s` | a signed one |
| `git describe [--tags] [--always] [--dirty]` | a version from history |
| `git tag --contains <commit>`, `git branch --contains` | where a commit is present |
| `git tag -l 'v1.*' --sort=-version:refname` | a list by version number |
| `git push --follow-tags`, `git push origin <tag>` | pushing |

## Gotchas

### A branch after a squash is "not merged"

```console
$ git merge --squash topic            # topic has two commits
Updating 19dab95..6014546
Fast-forward
Squash commit -- not updating HEAD
 2 files changed, 2 insertions(+)
$ git status -s                       # staged, not committed
A  t1
A  t2
$ git commit -m "Add topic (squashed)"
$ git branch --merged main            # topic is not listed: Git does not see it as merged
* main
$ git branch -d topic
error: the branch 'topic' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D topic'
```

### Carrying instead of merging creates duplicates

If a fix was copied by `cherry-pick` into a release branch and the branches are merged later, Git sees two different commits with the same change. This is usually harmless (the changes match and the merge goes through), but later edits to the same lines can produce false conflicts.

### describe without annotated tags

`git describe` sees only annotated tags by default; lightweight ones need `--tags`, and with no suitable tags the command fails: use `--always` for a fallback value.

### Tags do not travel by themselves

```console
$ git tag -a v1.1 -m "Release 1.1"
$ git describe
v1.1
$ git commit -m "After"
$ git describe                        # tag, commits since, g + short hash
v1.1-1-g448c7f3
$ git tag --contains HEAD~1
v1.1
$ git tag -l "v1.*" --sort=-version:refname
v1.1
v1.0
```

### Merge commits and `-m`

`git cherry-pick` and `git revert` of a merge commit require `-m n`, otherwise an error: Git does not know against which parent to take the change.

## Trade-offs and alternatives

| Choice | Plus | Minus |
|---|---|---|
| Merge commit | whole history and the branch boundary | noise, a non-linear graph |
| Squash | a clean history on `main` | small commits are lost, the branch is "not merged" |
| Rebase | linear history with commits | rewrites hashes |
| Long release branches | supporting versions | fixes carried by hand |
| Feature flags | integration without release | code complexity, debt to remove flags |

## Interview questions

**1. How does trunk-based differ from Git flow?**

<details><summary>Answer</summary>

Trunk-based has one main branch and short task branches, releases from it, and hides unfinished work behind flags. Git flow uses `develop`, `release/*`, `hotfix/*` and long-lived branches.

</details>

**2. How does a squash merge differ from an ordinary one?**

<details><summary>Answer</summary>

Squash creates one ordinary commit with no link to the branch; an ordinary merge creates a commit with two parents and keeps all of the branch's commits.

</details>

**3. Why does `git branch -d` refuse to delete a branch after a squash merge?**

<details><summary>Answer</summary>

Its commits are not reachable from `main`, so Git does not see the branch as merged; you need `-D`.

</details>

**4. What does `cherry-pick -x` do?**

<details><summary>Answer</summary>

It copies a commit and appends the original's hash to the message.

</details>

**5. How do you carry a fix from `main` to a release branch?**

<details><summary>Answer</summary>

`git switch release/X; git cherry-pick -x <hash>`; the fix is made in `main` first.

</details>

**6. How do you find which `main` commits have not reached the release branch?**

<details><summary>Answer</summary>

`git cherry -v release/X main`: `+` means absent from the branch, `-` means an equivalent patch is already there.

</details>

**7. What does `git describe` show?**

<details><summary>Answer</summary>

The nearest reachable annotated tag, the number of commits after it and a short hash: `v1.1-1-g448c7f3`.

</details>

**8. What is `--no-ff` for?**

<details><summary>Answer</summary>

To keep a merge commit, so the graph shows a branch existed and the whole merge can be undone with one `revert -m 1`.

</details>

**9. Gotcha: `git tag v1` created a tag, but `git describe` does not see it. Why?**

<details><summary>Answer</summary>

The tag is lightweight and `describe` looks for annotated ones by default. Use `-a` or `--tags`.

</details>

**10. What are a fork and a pull request?**

<details><summary>Answer</summary>

A fork is your own copy of someone else's repository on the host; a pull request is a proposal to merge a branch into the original project, with review and checks.

</details>

**11. When is `merge --ff-only` useful?**

<details><summary>Answer</summary>

When you must be sure no merge commit is created: the command fails if a fast-forward is impossible.

</details>

**12. How do you hand over a commit without a shared server?**

<details><summary>Answer</summary>

`git format-patch` and `git am` (or `git bundle`).

</details>

## Cheat sheet

```bash
git switch -c feature/x
git push -u origin feature/x
git merge --no-ff | --squash | --ff-only
git cherry-pick -x <hash>
git cherry -v release/1.0 main
git tag -a v1.1 -m "Release 1.1" && git push --follow-tags
git describe --tags --always
git format-patch -1 HEAD && git am *.patch
```

## Related materials

- [Quiz](quiz.en.md)
- [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/expert.en.md)

## Sources

- [git-merge: merge strategies](https://git-scm.com/docs/git-merge)
- [git-cherry](https://git-scm.com/docs/git-cherry)
- [git-patch-id](https://git-scm.com/docs/git-patch-id)
- [Pro Git: Maintaining a Project](https://git-scm.com/book/en/v2/Distributed-Git-Maintaining-a-Project)
