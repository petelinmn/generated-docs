---
title: "Git basics: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Git basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Code:** [`examples/04-amend-and-reflog.sh`](code/examples/04-amend-and-reflog.sh), [`examples/05-ignore-tracked.sh`](code/examples/05-ignore-tracked.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## What is inside

```console
$ git cat-file -p HEAD
tree c02d70e10794ce50d45493634b95122baa81db0f
parent 1fab8ac4aa5de8b5a62eb03b189f5c25feae11d8
author Ann Dev <ann@example.com> 1797242400 +0000
committer Ann Dev <ann@example.com> 1797242400 +0000

Extend readme
$ git cat-file -p "HEAD^{tree}"
100644 blob 397b4a7624e35fa60563a9c03b1213d93f7b6546	.gitignore
100644 blob 94954abda49de8615a048f8d2e64b5de848e27a1	readme.md
$ cat .git/HEAD
ref: refs/heads/main
$ cat .git/refs/heads/main
c2142263d431c446b198c071da1248ec2b304fef
```

| Object | Contains |
|---|---|
| blob | file content, without a name |
| tree | names, modes and references to blobs and trees |
| commit | a tree, parents, author, message |
| tag | a signed label on an object |

A branch is a file with a commit hash, `HEAD` is a reference to the current branch.

## Fixing the last commit

```console
$ echo x > x.txt; git add x.txt; git commit -qm wip
$ git log --oneline -1
641696a wip
$ git commit --amend -m "Add x"
[main a86ff5d] Add x
...
$ git log --oneline
a86ff5d Add x
c214226 Extend readme
1fab8ac Add readme
$ git reflog
a86ff5d HEAD@{0}: commit (amend): Add x
641696a HEAD@{1}: commit: wip
c214226 HEAD@{2}: commit: Extend readme
1fab8ac HEAD@{3}: commit (initial): Add readme
```

`--amend` does not change a commit, it creates a new one with another hash. The old `641696a` is still reachable through the **reflog**, a journal of `HEAD` movements. A commit already shared with others should not be rewritten: see [remote repositories](../03-remotes/overview.en.md).

## .gitignore and tracked files

```console
$ echo secret > conf.env; git add conf.env; git commit -qm "Add config"
$ echo conf.env >> .gitignore; echo changed >> conf.env
$ git status --short
 M .gitignore
 M conf.env
$ git rm --cached conf.env
rm 'conf.env'
$ git status --short
 M .gitignore
D  conf.env
$ git commit -qam "Stop tracking config"
$ git show HEAD~1:conf.env
secret
```

A `.gitignore` rule does not affect a file that is already in the repository. `git rm --cached` stops tracking and leaves the file on disk, but old commits keep the content. A leaked secret has to be **replaced**.

To find which rule hides a file:

```console
$ git check-ignore -v app.log
.gitignore:1:*.log	app.log
```

## Renames

Git does not record a rename — it detects it from the similarity of content:

```console
$ git mv x.txt y.txt && git status --short
R  x.txt -> y.txt
$ git commit -qm rename
$ git log --oneline --follow -- y.txt
28f2568 rename
a86ff5d Add x
```

Without `--follow` the file history would start at the rename.

## Best practices

- One commit, one complete change.
- A message title up to ~50 characters, the reason in the body.
- `git add -p` picks changes hunk by hunk.
- Commit `.gitignore`; personal exclusions go into `.git/info/exclude`.

## Related materials

- [Expert](expert.en.md)
- [Secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)

## Sources

- [Pro Git: Git Objects](https://git-scm.com/book/en/v2/Git-Internals-Git-Objects)
- [gitignore](https://git-scm.com/docs/gitignore)
- [git-commit --amend](https://git-scm.com/docs/git-commit#Documentation/git-commit.txt---amend)
