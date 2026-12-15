---
title: "Branching and merging: expert"
lang: en
track: git
kind: module
doc: expert
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Branching and merging: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/04-squash-and-detached.sh`](code/examples/04-squash-and-detached.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## Under the hood

A merge finds the **merge base**, the best common ancestor (`git merge-base main feature`), and compares three versions of every file:

| Base | Ours | Theirs | Result |
|---|---|---|---|
| A | A | B | B |
| A | B | A | B |
| A | B | B | B |
| A | B | C | conflict if the changes touch the same place |

The default strategy is `ort`. During a conflict the index holds three versions of a file numbered 1 (base), 2 (ours), 3 (theirs):

```console
$ git ls-files -u
100644 745c332df39f590c3e3197e8fa200e71ce7a328a 1	app.cfg
100644 b85f84dc5a6d7f509060af0d70a722e6e87d7391 2	app.cfg
100644 a43c58f1e807da61b36f5506a941cc39750b8053 3	app.cfg
```

`git add` replaces these three entries with one — that is how Git learns the conflict is resolved.

## Reference

### Branches

| Command | Effect |
|---|---|
| `git branch -vv` | branches with upstreams and how far behind |
| `git branch -a`, `-r` | all; remote only |
| `git branch -m old new` | rename |
| `git branch --contains <hash>` | branches that have a commit |
| `git branch --merged`, `--no-merged` | merged and not |
| `git switch -` | to the previous branch |
| `git switch --orphan name` | a branch without history |

### Merging

| Option | Effect |
|---|---|
| `--ff`, `--no-ff`, `--ff-only` | fast-forward policy |
| `--squash` | changes without a merge commit |
| `--no-commit` | stop before committing |
| `-X ours`, `-X theirs` | take one side in conflicting places |
| `-s ours` | record a merge taking nothing from the other branch |
| `--abort`, `--continue` | cancel; continue |

### During a conflict

| Command | Effect |
|---|---|
| `git checkout --ours file`, `--theirs` | take a whole version |
| `git diff` | only the conflicting places |
| `git log --merge -p` | commits of both sides that touched the conflict |
| `git mergetool` | an external tool |
| `git config rerere.enabled true` | remember resolutions and reapply them |

## Gotchas

### “ours” and “theirs”

In `merge`, “ours” is the current branch. In `rebase` commits are replayed on top of the other branch, so “ours” is that branch and “theirs” are your commits.

### -X ours and -s ours are different

`-X ours` picks our side only in conflicting places and takes the other changes. `-s ours` ignores the other branch completely but marks it merged.

### After squash the branch is “not merged”

```console
$ git merge --squash f3 && git status --short
Automatic merge went well; stopped before committing as requested
Squash commit -- not updating HEAD
A  three.txt
$ git commit -qm "Squash three"
$ git branch -d f3
error: the branch 'f3' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D f3'
hint: Disable this message with "git config set advice.forceDeleteBranch false"
$ git cat-file -p HEAD | grep -c ^parent
1
```

### A commit in detached HEAD

```console
$ git switch --detach HEAD~1
HEAD is now at ebf8c46 Use red
$ echo exp > exp.txt; git add .; git commit -qm "Experiment"
$ git switch main
Warning: you are leaving 1 commit behind, not connected to
any of your branches:

  6565e5e Experiment

If you want to keep it by creating a new branch, this may be a good time
to do so with:

 git branch <new-branch-name> 6565e5e

Switched to branch 'main'
```

### A merge with no conflict but with an error

One branch renamed a function, another added a call to the old name in a different file. Git merges silently, the build fails. The protection is tests on the merge result.

## Trade-offs and alternatives

| Way | History | Price |
|---|---|---|
| merge commit | truthful, branches visible | a tangled graph |
| squash | one commit per task | intermediate steps are lost |
| rebase and fast-forward | linear | rewrites hashes |

## Interview questions

**1. Why are branches cheap in Git?**

<details><summary>Answer</summary>

A branch is a file with a hash: nothing is copied.

</details>

**2. What is a fast-forward?**

<details><summary>Answer</summary>

Moving a pointer forward when the target commit is a descendant of the current one; no new commit is needed.

</details>

**3. What is a three-way merge?**

<details><summary>Answer</summary>

Comparing both sides with the common ancestor: it shows who changed what.

</details>

**4. How do you see what each side changed in a conflict?**

<details><summary>Answer</summary>

Turn on `merge.conflictStyle=zdiff3` or look at `git log --merge -p`.

</details>

**5. How do you cancel a merge in progress and a finished one?**

<details><summary>Answer</summary>

In progress: `merge --abort`. Unpublished: `reset --hard ORIG_HEAD`. Published: `revert -m 1 <commit>`.

</details>

**6. Trick: after reverting a merge commit the branch is merged again — and there are no changes. Why?**

<details><summary>Answer</summary>

Git considers the old commits of the branch already merged. Revert the revert or rewrite the branch commits.

</details>

**7. What is detached HEAD?**

<details><summary>Answer</summary>

`HEAD` points to a commit, not to a branch; new commits are anchored nowhere.

</details>

**8. Why is -X theirs dangerous?**

<details><summary>Answer</summary>

It silently throws away your changes in every conflicting place.

</details>

**9. What does rerere do?**

<details><summary>Answer</summary>

It records how a conflict was resolved and repeats that on the next identical collision.

</details>

**10. Why can git branch -d refuse to delete a branch?**

<details><summary>Answer</summary>

Its commits are not reachable from the upstream or `HEAD`: deleting may lose them.

</details>

## Cheat sheet

```bash
git switch -c feature
git merge --no-ff feature
git merge --abort
git log --oneline --graph --all
git branch --merged
```

## Related materials

- [Quiz](quiz.en.md)
- [03 · Remote repositories](../03-remotes/expert.en.md)

## Sources

- [git-merge: how conflicts are presented](https://git-scm.com/docs/git-merge#_how_conflicts_are_presented)
- [merge-strategies](https://git-scm.com/docs/merge-strategies)
- [git-rerere](https://git-scm.com/docs/git-rerere)
- [git-rebase](https://git-scm.com/docs/git-rebase)
