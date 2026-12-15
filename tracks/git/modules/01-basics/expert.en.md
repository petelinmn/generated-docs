---
title: "Git basics: expert"
lang: en
track: git
kind: module
doc: expert
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Git basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/03-objects.sh`](code/examples/03-objects.sh), [`examples/06-rename-detection.sh`](code/examples/06-rename-detection.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## Under the hood

Git is a key–value object store where the key is computed from the content: a header `type size\0` plus the data, then SHA-1 (a repository can also be created with SHA-256). Two consequences follow: identical files are stored once, and changing any commit changes the hashes of all its descendants.

```console
$ echo hello | git hash-object --stdin
ce013625030ba8dba906f756967f9e9ca394464a
$ git ls-files -s
100644 397b4a7624e35fa60563a9c03b1213d93f7b6546 0	.gitignore
100644 94954abda49de8615a048f8d2e64b5de848e27a1 0	readme.md
```

The index (`.git/index`) is a sorted list of paths with hashes and information about files on disk; from it `status` quickly knows what has not changed. New objects are written one per file (loose), later `git gc` packs them into a **packfile** with delta compression. Snapshots in the model and deltas in storage do not contradict each other.

## Reference

### State and changes

| Command | Meaning |
|---|---|
| `git status -sb` | short, with the branch |
| `git diff`, `--staged`, `HEAD` | working tree vs index; index vs HEAD; everything vs HEAD |
| `git diff A B`, `A...B` | two commits; from the common ancestor of A and B to B |
| `--stat`, `--name-only`, `--word-diff` | output forms |

### History

| Command | Meaning |
|---|---|
| `git log --oneline --graph --all` | the whole graph |
| `git log -p`, `--stat` | with changes |
| `git log --author=Ann --since="2 weeks"` | filters |
| `git log -S'string'` | where the number of occurrences changed |
| `git log --follow -- path` | following renames |
| `git blame file` | who changed each line |

### Addressing commits

| Notation | Meaning |
|---|---|
| `HEAD~2` | grandparent along the first line |
| `HEAD^2` | second parent of a merge |
| `main@{1}`, `@{yesterday}` | by the reflog |
| `:/text` | the newest commit with such a message |
| `HEAD~1:conf.env` | a file from a commit |

### Undoing

| Need | Command |
|---|---|
| Discard changes of a file | `git restore file` |
| Remove from the index | `git restore --staged file` |
| Bring a file back from a commit | `git restore --source=HEAD~1 file` |
| Fix the last commit | `git commit --amend` |
| Undo a published commit | `git revert <hash>` |
| Move the branch back | `git reset --soft`, `--mixed` (default), `--hard` |

`--soft` keeps the changes in the index, `--mixed` only in the working tree, `--hard` removes them too.

### Settings

Levels: system, global, local (`.git/config`); the one closest to the repository wins. `git config --list --show-origin` shows where a value comes from. Line endings on Windows are controlled by `core.autocrlf` and a `.gitattributes` file (`* text=auto`).

## Gotchas

### The index holds the old version of a file

```console
$ echo 'world' >> readme.md
$ git add readme.md
$ echo 'again' >> readme.md
$ git status --short
MM readme.md
$ git diff --staged
diff --git a/readme.md b/readme.md
index ce01362..94954ab 100644
--- a/readme.md
+++ b/readme.md
@@ -1 +1,2 @@
 hello
+world
$ git diff
diff --git a/readme.md b/readme.md
index 94954ab..0056b4a 100644
--- a/readme.md
+++ b/readme.md
@@ -1,2 +1,3 @@
 hello
 world
+again
```

The file changed again after `git add` — the commit gets what was there at the moment of `add`.

### Empty directories are not tracked

```console
$ mkdir empty
$ git status --short
$
```

Git stores files, not directories. The usual trick is an empty `.gitkeep`.

### ignore does not affect tracked files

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

### amend changes the hash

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

### A secret stays in history

Deleting a file with a new commit erases nothing: `git show <old>:file` brings it back. Rewriting history (`git filter-repo`) does not recall other people's copies, so a secret is always replaced.

## Trade-offs and alternatives

| System | Strength | Price |
|---|---|---|
| Git | speed, cheap branches, offline work | large files and huge repositories need tricks |
| Mercurial | simple interface | small ecosystem |
| Subversion, Perforce | large binary files, locks | a server is needed for almost everything |
| Jujutsu (`jj`) | convenient history editing on top of a Git repository | a young tool |

## Interview questions

**1. Does a commit store changes or a snapshot?**

<details><summary>Answer</summary>

A snapshot: a reference to the tree of all files. Differences are computed when shown.

</details>

**2. What is the index for?**

<details><summary>Answer</summary>

To assemble a commit from chosen changes and see it before recording.

</details>

**3. What is HEAD?**

<details><summary>Answer</summary>

A reference to where you are: usually to a branch, in the detached state directly to a commit.

</details>

**4. How do reset --soft, --mixed and --hard differ?**

<details><summary>Answer</summary>

All move the branch. `--soft` leaves the index and files, `--mixed` resets the index, `--hard` the index and tracked files.

</details>

**5. How does revert differ from reset?**

<details><summary>Answer</summary>

`revert` adds an inverse commit and is safe for shared history, `reset` changes where the branch points.

</details>

**6. Why does a file from .gitignore still get into commits?**

<details><summary>Answer</summary>

It is already tracked. `git rm --cached` is needed.

</details>

**7. How do you get a commit back after reset --hard?**

<details><summary>Answer</summary>

Find it in `git reflog` and create a branch or reset to it, while the objects have not been collected.

</details>

**8. How does Git know a file was renamed?**

<details><summary>Answer</summary>

It compares the content of removed and added files; the similarity threshold is 50% by default.

</details>

**9. Trick: how many copies of a file are stored if it is identical in 100 commits?**

<details><summary>Answer</summary>

One blob: the object name depends only on the content.

</details>

**10. How does HEAD~2 differ from HEAD^2?**

<details><summary>Answer</summary>

`~2` is two steps back along first parents, `^2` is the second parent of a merge commit.

</details>

## Cheat sheet

```bash
git status -sb
git add -p
git diff --staged
git commit
git log --oneline --graph --all
git restore --staged file
git reflog
```

## Related materials

- [Quiz](quiz.en.md)
- [02 · Branching and merging](../02-branching-and-merging/expert.en.md)

## Sources

- [gitrevisions](https://git-scm.com/docs/gitrevisions)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-diff](https://git-scm.com/docs/git-diff)
- [Git Internals: Packfiles](https://git-scm.com/book/en/v2/Git-Internals-Packfiles)
