---
title: "Branching and merging: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Branching and merging: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Code:** [`examples/03-conflict.sh`](code/examples/03-conflict.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## The merge commit

```console
$ # "Add search" committed on branch search, "Add docs" on main
$ git merge --no-edit search
Merge made by the 'ort' strategy.
 search.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 search.txt
$ git log --oneline --graph
*   3cb0fa7 Merge branch 'search'
|\
| * 13231f6 Add search
* | ede722a Add docs
|/
* 907322b Add login
* 25ecb04 Initial
```

Both branches moved on, so a commit with two parents appeared. `--no-ff` creates one even where a fast-forward was possible; `--ff-only`, on the contrary, refuses to merge if anything but a fast-forward is needed:

```console
$ git merge --ff-only f3
hint: Diverging branches can't be fast-forwarded, you need to either:
...
fatal: Not possible to fast-forward, aborting.
```

## Conflicts

```console
$ # branch green sets color = green, main sets color = red
$ git merge green
Auto-merging app.cfg
CONFLICT (content): Merge conflict in app.cfg
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.cfg
$ cat app.cfg
title
<<<<<<< HEAD
color = red
=======
color = green
>>>>>>> green
end
```

Between `<<<<<<<` and `=======` is your side (`HEAD`), below it the one being merged. The steps: edit the file, remove the markers, `git add`, `git commit`.

```console
$ printf "title\ncolor = teal\nend\n" > app.cfg && git add app.cfg && git commit --no-edit
[main eea6bc4] Merge branch 'green'
```

Changed your mind: `git merge --abort`. The `zdiff3` style is more useful: it also shows the common ancestor, that is, what each side changed.

```console
$ git config merge.conflictStyle zdiff3; git merge --abort; git merge green >/dev/null; cat app.cfg
title
<<<<<<< HEAD
color = red
||||||| 3cb0fa7
color = blue
=======
color = green
>>>>>>> green
end
```

## Squash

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

All changes of the branch became one ordinary commit with one parent. Git does not know that the branch was merged, so `-d` refuses.

## Detached HEAD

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

Without a branch the commit will sooner or later be removed by garbage collection. Save it with `git branch experiment 6565e5e`.

## Best practices

- Short branches and frequent updates from the main one.
- Run tests after resolving a conflict: a textual merge does not guarantee working code.
- `git branch --merged` shows what can be deleted.

## Related materials

- [Expert](expert.en.md)
- [CI/CD: checks before merging](../../../cicd/modules/09-quality-gates/overview.en.md)

## Sources

- [git-merge](https://git-scm.com/docs/git-merge)
- [merge.conflictStyle](https://git-scm.com/docs/git-config#Documentation/git-config.txt-mergeconflictStyle)
- [Pro Git: Advanced Merging](https://git-scm.com/book/en/v2/Git-Tools-Advanced-Merging)
