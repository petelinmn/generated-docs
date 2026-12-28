---
title: "Submodules and subtrees: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Submodules and subtrees: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Working inside a submodule

```console
$ git submodule foreach 'echo "$name $sha1 $(git log -1 --format=%s)"'
Entering 'vendor/lib'
vendor/lib 630c0c0087cc1a6c8447deea19207a2f0a345a4d lib v1
$ echo x >> vendor/lib/lib.txt && git status --short
 m vendor/lib
$ git -C vendor/lib commit -q --allow-empty -m "local"   # a commit inside the submodule
$ git status --short
 M vendor/lib
$ git submodule status
+ef6198378c657b3b2bcf7f3b9f39467603c248a9 vendor/lib (heads/main)
$ git config push.recurseSubmodules check          # refuse to push if the submodule commit is unpublished
$ git config push.recurseSubmodules
check
```

- `submodule foreach` runs a command in every submodule (`$name`, `$sha1`, `$path` are available).
- A lowercase `m` in `status` means the submodule has uncommitted changes inside; `M` means the pointer changed.
- A `+` sign in `submodule status` means the submodule is at a different commit than recorded in the parent.
- `push.recurseSubmodules=check` refuses to push the parent if the submodule's commit is not published.

## Detached HEAD

```console
$ git -C vendor/lib branch --show-current           # prints an empty line: HEAD is detached
$ git -C vendor/lib rev-parse --short HEAD
5e84943
$ git -C vendor/lib checkout -q --detach && git -C vendor/lib commit -q --allow-empty -m "detached work"
$ git submodule update -f
Submodule path 'vendor/lib': checked out '630c0c0087cc1a6c8447deea19207a2f0a345a4d'
$ git -C vendor/lib reflog | head -3               # the work survives only in the reflog
630c0c0 HEAD@{0}: checkout: moving from fc15fefdf5b31b354610887f0ca792983a1703ba to 630c0c0087cc1a6c8447deea19207a2f0a345a4d
fc15fef HEAD@{1}: commit: detached work
ef61983 HEAD@{2}: checkout: moving from main to HEAD
```

`submodule update` switches the submodule to the recorded commit in detached HEAD mode. Commits made in that state are held by nothing: after `update -f` they remained only in the reflog (see [09 · Recovery](../09-recovery-and-bisect/basics.en.md)). Before working, switch to a branch: `git -C vendor/lib switch main`.

## Remove a submodule

```console
$ git submodule deinit -f vendor/lib
Cleared directory 'vendor/lib'
Submodule 'vendor/lib' (/tmp/lib) unregistered for path 'vendor/lib'
$ git rm -q -f vendor/lib
$ ls .git/modules                                  # the module's repository is still here
vendor
$ rm -rf .git/modules/vendor/lib                   # remove it by hand for a clean state
```

The `.git/modules/…` folder stays: if you later add a submodule at the same path, Git may reuse the old repository.

## Subtree

`git subtree` (shipped with Git; it was available in the lab container) copies another repository into a directory of yours:

```console
$ git subtree add --prefix=lib /tmp/lib main --squash | tail -1
Added dir 'lib'
$ ls lib
lib.txt
$ git log --oneline
482737f Merge commit 'b5e17a679c963ef491bdbd2709aa8c54e48c5d46' as 'lib'
762deff mono
b5e17a6 Squashed 'lib/' content from commit 5e84943
$ git subtree pull --prefix=lib /tmp/lib main --squash | tail -1   # after "lib v3" appeared upstream
 1 file changed, 1 insertion(+), 1 deletion(-)
$ cat lib/lib.txt
v3
```

- `--squash` collapses the library's history into one commit; without it the whole history comes in.
- `subtree pull` updates the directory, `subtree push` sends changes back to the source repository.
- Cloning needs no extra steps: the code lies in ordinary files.

## Best practices

- Pin submodules at tags or verified commits and update deliberately.
- In CI clone with `--recurse-submodules` (and remember `--depth` and `--filter`, see [13 · Large repositories](../13-large-repositories/basics.en.md)).
- If developers often change both the submodule and the parent, consider a monorepo.
- For dependencies that have packages use a package manager.

## Related materials

- [Expert](expert.en.md)
- [11 · Internals](../11-internals/advanced.en.md)

## Sources

- [git-submodule: foreach, update, deinit](https://git-scm.com/docs/git-submodule)
- [git-config: submodule.\*, push.recurseSubmodules](https://git-scm.com/docs/git-config)
- [git-subtree (contrib)](https://github.com/git/git/blob/master/contrib/subtree/git-subtree.adoc)
- [Pro Git: Submodules](https://git-scm.com/book/en/v2/Git-Tools-Submodules)
