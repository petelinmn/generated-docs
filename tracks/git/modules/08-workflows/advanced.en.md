---
title: "Workflows: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Workflows: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Release branches and carrying fixes over

When a released version must be supported, a branch `release/1.0` is created from the tag; new work continues on the main branch. The fix is found in `main` and **copied** into the release branch:

```console
$ git log --oneline --graph --all     # main has two new commits, release/1.0 is at the tag
* eb3c1f3 Fix crash
* 691e5b2 Add feature
* 21f9083 Initial
$ git switch release/1.0
$ git cherry-pick -x eb3c1f3          # copy only the fix
[release/1.0 2e29f05] Fix crash
 1 file changed, 1 insertion(+)
$ git log --oneline --graph --all
* eb3c1f3 Fix crash
* 691e5b2 Add feature
| * 2e29f05 Fix crash
|/
* 21f9083 Initial
$ git log -1 --format=%B
Fix crash

(cherry picked from commit eb3c1f325032e66bc5ed70770765e5097591455f)
```

`-x` appends the hash of the original commit to the message: later it is clear where the copy came from. The rule: fix in `main` (or as far "upstream" as possible) and carry downward, not the other way round.

### What is already carried over

```console
$ git cherry -v release/1.0 main      # "-" = an equivalent patch is already there
+ 691e5b25226f3146b0b922b82902237e1758725b Add feature
- eb3c1f325032e66bc5ed70770765e5097591455f Fix crash
```

`git cherry` compares patches, not hashes: `-` means an equivalent change is already in the branch.

### A conflict during cherry-pick

```console
$ git cherry-pick main
Auto-merging c.txt
CONFLICT (add/add): Merge conflict in c.txt
error: could not apply 19dab95... C main
hint: After resolving the conflicts, mark them with
hint: "git add/rm <pathspec>", then run
hint: "git cherry-pick --continue".
$ git cherry-pick --abort
```

The way out is as in a merge: edit, `git add`, `git cherry-pick --continue`; `--skip` and `--abort` exist too. A range: `git cherry-pick A..B`, a merge commit: `-m 1`.

## Tags and versions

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

Annotated tags (`-a`) store the author, date and message; they are what `git describe` uses. `v1.1-1-g448c7f3` means "one commit after `v1.1`, hash `448c7f3`": a handy version string for a build. Tags are not pushed on their own (`git push --follow-tags`).

## Patches by email

```console
$ git format-patch -1 HEAD -o /tmp/patches
/tmp/patches/0001-After.patch
$ cd ../other-repo
$ git am /tmp/patches/0001-After.patch   # the commit arrives with author and message
Applying: After
```

`format-patch` turns commits into mail-like files, `am` applies them keeping the author and message. This is how projects that take contributions by mailing list work (for example the Linux kernel).

## Ranges for release notes

```console
$ git log --oneline --no-merges v1.0..main    # what is in the release
$ git shortlog -s v1.0..main
     7	Ann
$ git merge-base main release/1.0               # where the lines diverged
21f9083cbdaf1165c47c50f02d1561ca25b41548
```

`v1.0..main` is everything that landed after the tag; `merge-base` shows where two lines diverged.

## Best practices

- One fix, one commit, suitable for `cherry-pick`.
- Fix in the main branch and carry to release branches with `-x`.
- Tag only commits that passed CI; use annotated and signed tags for releases.
- Agree on a merge method and enforce it in the hosting settings.

## Related materials

- [Expert](expert.en.md)
- [03 · Remote repositories](../03-remotes/advanced.en.md)

## Sources

- [git-cherry-pick](https://git-scm.com/docs/git-cherry-pick)
- [git-describe](https://git-scm.com/docs/git-describe)
- [git-format-patch](https://git-scm.com/docs/git-format-patch)
- [git-am](https://git-scm.com/docs/git-am)
