---
title: "Submodules and subtrees: expert"
lang: en
track: git
kind: module
doc: expert
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Submodules and subtrees: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A submodule consists of three parts:

1. an entry in the parent's tree with mode `160000` and the hash of a commit from another repository (a gitlink): Git does not look for such an object in the parent's database;
2. a section in `.gitmodules` (`path`, `url`, optionally `branch`) that is committed;
3. local configuration in `.git/config` (`submodule.<name>.url`), created by `init`, and the submodule's repository in `.git/modules/<name>`; inside the submodule's folder a `.git` file holds a `gitdir: …` link.

So `git submodule sync` is needed when the URL in `.gitmodules` changes: it copies it into `.git/config`.

A subtree has no special objects: `subtree add` creates ordinary commits (with `--squash`, one squashed commit and a merge commit `Merge commit … as 'lib'`) and adds the service lines `git-subtree-dir` and `git-subtree-split` to the messages, which later commands use to find the synchronisation point.

## Reference

### Submodules

| Command | Effect |
|---|---|
| `submodule add [-b branch] URL path` | add |
| `submodule init` | copy the URL from `.gitmodules` into `.git/config` |
| `submodule update [--init] [--recursive]` | bring to the recorded commit |
| `submodule update --remote` | go to the tip of the tracked branch |
| `submodule status` | state (`-` not initialised, `+` different commit, `U` conflict) |
| `submodule foreach` | run a command in each |
| `submodule sync` | refresh URLs from `.gitmodules` |
| `submodule deinit` | unregister |
| `clone --recurse-submodules` | clone together with them |

### Settings

| Setting | Meaning |
|---|---|
| `submodule.recurse` | apply `checkout`, `pull` and others to submodules too |
| `push.recurseSubmodules` | `check`, `on-demand`, `only`, `no` |
| `diff.submodule` | `log` or `diff` output |
| `submodule.<name>.branch` | the tracked branch for `--remote` |
| `protocol.file.allow` | allow the `file` transport |

## Gotchas

### The `file` transport is forbidden

```console
$ git submodule add /tmp/lib vendor/lib
Cloning into '/tmp/app/vendor/lib'...
fatal: transport 'file' not allowed
fatal: clone of '/tmp/lib' into submodule path '/tmp/app/vendor/lib' failed
$ git -c protocol.file.allow=always submodule add -q /tmp/lib vendor/lib   # a local path needs an explicit allow
$ git commit -qm "add lib"
$ cat .gitmodules
[submodule "vendor/lib"]
	path = vendor/lib
	url = /tmp/lib
$ git submodule status
 630c0c0087cc1a6c8447deea19207a2f0a345a4d vendor/lib (heads/main)
$ git ls-tree HEAD
100644 blob 3ad7f743a14c15e949e06d79495ec884d985dfe4	.gitmodules
100644 blob b80f0bd60822d4fa4893de455958ef32f6c521bf	app.txt
040000 tree 6eaa26b4e4f0407e189d675818b5999955deba3d	vendor
```

Since Git 2.38.1 local paths as a submodule URL are blocked as protection against an attack through a malicious repository. Enable the permission only for a trusted source.

### An empty folder after cloning

```console
$ git clone -q app clone && cd clone
$ ls vendor/lib | wc -l                            # an ordinary clone leaves the folder empty
0
$ git submodule status
-5e849434d9ed730e30b4be03d66e1f3f98cf1e28 vendor/lib
$ git submodule update --init -q
$ ls vendor/lib
lib.txt
$ git clone -q --recurse-submodules app clone2     # or immediately in one command
$ ls clone2/vendor/lib
lib.txt
```

A leading `-` on a `status` line means "not initialised".

### Losing commits in a detached HEAD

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

The commit "detached work" stayed only in the reflog and will be removed by garbage collection.

### The parent refers to an unpublished commit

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

If the submodule has a local commit `ef61983` and the parent committed a pointer to it, `submodule update` fails for colleagues: that commit is not on the server. Enable `push.recurseSubmodules=check`.

### Leftovers after removal

```console
$ git submodule deinit -f vendor/lib
Cleared directory 'vendor/lib'
Submodule 'vendor/lib' (/tmp/lib) unregistered for path 'vendor/lib'
$ git rm -q -f vendor/lib
$ ls .git/modules                                  # the module's repository is still here
vendor
$ rm -rf .git/modules/vendor/lib                   # remove it by hand for a clean state
```

`deinit` and `rm` do not delete `.git/modules/…`; adding again at the same path may pick up the old state.

### Subtree and history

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

With `--squash` the history keeps one "Squashed … content" commit and a merge commit. Changes can be sent back to the source repository with `subtree push`, but mixing `--squash` and non-squash use tangles the history.

## Trade-offs and alternatives

| Method | Plus | Minus |
|---|---|---|
| Submodule | exact commit, a clear boundary | extra commands, detached HEAD |
| Subtree | clones like an ordinary repository | mixes history, sending back is harder |
| Package manager | versions, cache, familiar | needs a registry or package |
| Monorepo | atomic changes | scaling (see module 13) |
| Copying files (vendoring) | simple | no link to the source |

## Interview questions

**1. What does the parent repository store about a submodule?**

<details><summary>Answer</summary>

In the tree an entry with mode `160000` and the submodule commit's hash; in `.gitmodules` the path and URL.

</details>

**2. Why is the submodule folder empty after `git clone`?**

<details><summary>Answer</summary>

The submodule is not initialised. You need `git submodule update --init` or `clone --recurse-submodules`.

</details>

**3. What does `+` before a hash in `submodule status` mean?**

<details><summary>Answer</summary>

The submodule is at a different commit than recorded in the parent.

</details>

**4. Why can commits in a submodule be lost?**

<details><summary>Answer</summary>

`submodule update` leaves a detached HEAD; commits without a branch are held only by the reflog.

</details>

**5. How do you update a submodule to the tip of a branch?**

<details><summary>Answer</summary>

`git submodule update --remote`, then commit the new pointer in the parent.

</details>

**6. How does a subtree differ from a submodule for a repository user?**

<details><summary>Answer</summary>

A subtree clones like an ordinary repository with no extra steps; a submodule needs initialisation.

</details>

**7. What is `--squash` in `subtree add` for?**

<details><summary>Answer</summary>

It collapses the library's history into one commit so as not to pollute your own.

</details>

**8. What is `git submodule sync` for?**

<details><summary>Answer</summary>

When the URL in `.gitmodules` has changed, `sync` copies it into `.git/config` and the submodule's configuration.

</details>

**9. Gotcha: the parent committed a pointer to a local submodule commit. What do colleagues see?**

<details><summary>Answer</summary>

An error on `submodule update`: that commit is not on the server. `push.recurseSubmodules=check` prevents it.

</details>

**10. Why can `git submodule add /local/path` fail?**

<details><summary>Answer</summary>

Since Git 2.38.1 the `file` transport is forbidden by default (`protocol.file.allow`).

</details>

**11. How do you remove a submodule completely?**

<details><summary>Answer</summary>

`git submodule deinit -f path`, `git rm -f path`, then if needed delete `.git/modules/path`.

</details>

**12. When is a submodule a bad choice?**

<details><summary>Answer</summary>

When the dependency often changes together with the project (a monorepo is better) or a ready package exists.

</details>

## Cheat sheet

```bash
git submodule add URL path
git clone --recurse-submodules URL
git submodule update --init --recursive
git submodule update --remote
git submodule foreach 'git status -s'
git submodule status
git config push.recurseSubmodules check
git submodule deinit -f path && git rm -f path
git subtree add --prefix=lib URL main --squash
git subtree pull --prefix=lib URL main --squash
```

## Related materials

- [Quiz](quiz.en.md)
- [03 · Remotes](../03-remotes/expert.en.md)

## Sources

- [gitsubmodules](https://git-scm.com/docs/gitsubmodules)
- [git-config](https://git-scm.com/docs/git-config)
- [git-config: protocol.allow](https://git-scm.com/docs/git-config)
- [git-subtree](https://github.com/git/git/blob/master/contrib/subtree/git-subtree.adoc)
