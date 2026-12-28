---
title: "Rewriting history: basics"
lang: en
track: git
kind: module
doc: basics
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rewriting history: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

[Module 11](../11-internals/basics.en.md) showed that commits are immutable and their hashes depend on content and parents. So "fixing an old commit" means creating a new chain. Sometimes it is necessary: a secret was committed by accident, a wrong author, a huge file. By the end of the module the reader can:

- explain what "rewriting history" means and why descendants' hashes change;
- use `git filter-branch` and know why `git filter-repo` is better;
- fix the author in a small series of commits through `rebase --exec`;
- leave a comment on a commit without rewriting (`git notes`).

## The model: copying a chain with a fix

History is a chain of commits where each stores the hash of its parent. A commit cannot be changed but a **copy of the chain** can be built with a fix: the needed commit is edited and all its descendants are recreated with new parents and their hashes change. The old chain stays in the database while no branch refers to it and until garbage collection removes it. So after rewriting "other" copies keep living with colleagues and the copy on the server diverges from the new one. This action is appropriate only while history is unpublished or by agreement with the whole team.

```mermaid
flowchart LR
  A["A"] --> B["B"]
  B --> C["C (old)"]
  C --> D["D (old)"]
  B --> C2["C' (fixed)"]
  C2 --> D2["D'"]
  M["branch main"] -.->|"moved"| D2
```

## What "rewriting" means

A commit cannot be changed, only a similar one can be created. When you change an old commit it gets a new hash, and so does every descendant, because a descendant stores its parent's hash. The old commits do not go anywhere: a branch simply no longer points at them.

```mermaid
flowchart LR
    A[A] --> B[B]
    B --> C[C old]
    B --> C2[C' new]
    C2 --> D2[D']
    C --> D[D old]
```

## filter-branch

`git filter-branch` applies filters to all commits of the given references (`-- --all` means all of them).

```console
$ git log --oneline
fff7922 update app
771e3e2 add config
b44a0d7 add app
$ git filter-branch --index-filter 'git rm --cached --ignore-unmatch -q secret.env' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --oneline                  # the commits after the change got new hashes
4f1e3b1 update app
4534b1e add config
b44a0d7 add app
$ git ls-tree -r HEAD --name-only
app.txt
$ git for-each-ref --format='%(refname)'     # a backup of the old branch remains
refs/heads/main
refs/original/refs/heads/main
$ git log --oneline refs/original/refs/heads/main
fff7922 update app
771e3e2 add config
b44a0d7 add app
```

- `--index-filter` changes each commit's index without checking the tree out to disk, which is faster than `--tree-filter`.
- The commit `add app` stayed the same (`b44a0d7`): it is unaffected. The following ones got new hashes.
- The old branch is kept in `refs/original/…` as a safety net.

Filters for messages and authors:

```console
$ git filter-branch -f --msg-filter 'sed s/app/application/' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format=%s
update application
add config
add application
$ git filter-branch -f --env-filter 'GIT_AUTHOR_EMAIL=new@example.com; GIT_COMMITTER_EMAIL=new@example.com' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format='%an <%ae>'
Ann <new@example.com>
Ann <new@example.com>
Ann <new@example.com>
```

> Git itself warns that `filter-branch` is slow and dangerous and recommends `git filter-repo`. See the advanced material for details.

## Fixing the author in a few commits

For a small series `rebase` is simpler:

```console
$ git log --format='%s %ae'
c3 wrong@example.com
c2 wrong@example.com
c1 wrong@example.com
$ git rebase -q --root --exec 'git commit --amend --no-edit --reset-author -q'
$ git log --format='%s %ae'
c3 ann@example.com
c2 ann@example.com
c1 ann@example.com
```

`--root` rewrites the first commit too, `--exec` runs a command after each commit, `--reset-author` takes the author from the current configuration.

## Annotate instead of rewrite

If you only need to attach a comment, the hash can stay:

```console
$ git notes add -m "reviewed" HEAD                   # a note is stored outside the commit: its hash is unchanged
$ git log -1 --format='%h %N'
2f698a6 reviewed
```

Notes live in `refs/notes/commits`, not in the commit itself. They are not sent automatically (the reference must be pushed separately).

## A scenario: remove a leaked password from the whole history

A file `secret.env` and a password right in the code got into a commit. Deleting the file with a new commit is not enough: the password stays in old versions. History must be rewritten. For this Git recommends a separate tool `git filter-repo` (installed separately, for example `pip install git-filter-repo`); it is faster and safer than `filter-branch`. It works only on a fresh clone so that the original repository does not suffer.

```bash
git init -q origin_repo && cd origin_repo
echo "print('shop')" > app.py
git add . && git commit -qm "Add app"
echo "DB_PASSWORD=hunter2" > secret.env
echo "db = connect(password='hunter2')" >> app.py
git add . && git commit -qm "Add database access"
echo "print('v2')" >> app.py
git commit -qam "Update app"
cd ..
echo "--- the secret is in history, not only in the last commit"
git -C origin_repo log --oneline -S"hunter2"
echo "--- rewrite a fresh clone (filter-repo refuses to run in a used repository)"
git clone -q origin_repo clean 2>/dev/null && cd clean
printf 'hunter2==>***REMOVED***\n' > ../replacements.txt
git filter-repo --quiet --invert-paths --path secret.env --replace-text ../replacements.txt
git log --oneline
echo "--- the secret is gone from every commit and every object reachable from a branch"
git log --all -S"hunter2" --oneline | wc -l
git grep -n "REMOVED" HEAD -- app.py
git remote | wc -l
git show --stat --format=%s HEAD~1 | head -3
```

```text
--- the secret is in history, not only in the last commit
e2ab15b Add database access
--- rewrite a fresh clone (filter-repo refuses to run in a used repository)
NOTICE: Removing 'origin' remote; see 'Why is my origin removed?'
        in the manual if you want to push back there.
        (was /lab/origin_repo)
New history written in 0.47 seconds; now repacking/cleaning...
Completely finished after 1.01 seconds.
71092e1 Update app
00b6ae8 Add database access
c9d75ea Add app
--- the secret is gone from every commit and every object reachable from a branch
0
HEAD:app.py:2:db = connect(password='***REMOVED***')
0
Add database access

 app.py | 1 +
```

### Walkthrough

- Before the cleanup `git log -S"hunter2"` finds the commit `Add database access`: the password is in history although the last commit no longer changes it.
- `--invert-paths --path secret.env` removes the file from all commits and `--replace-text` replaces a string in the content of other files. All commits after the first edit got new hashes: the messages are the same, the content is different ([module 11](../11-internals/basics.en.md)).
- After the cleanup `git log --all -S"hunter2"` is empty (`0`) and `app.py` holds `***REMOVED***`. The tool itself removed the `origin` remote (`git remote` prints nothing) so that the result is not pushed over the shared repository by accident: first the team is told and then `git push --force-with-lease` is run ([module 03](../03-remotes/basics.en.md)).
- Rewriting history is half the job. The password may already have been copied so it **must be changed** at the source service; colleagues and the host keep old copies and caches.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| fix the author in 2–3 recent local commits | `rebase --exec` with `--reset-author` | `filter-branch` |
| remove a leaked file or secret from the whole history | `git filter-repo` on a fresh clone, then change the secret | a new commit that deletes it |
| remove a huge accidentally committed file | `git filter-repo --strip-blobs-bigger-than` | `filter-branch` (slow) |
| leave a mark on a commit (review, ticket) | `git notes` | rewriting (the hash changes) |
| history is already published and downloaded by colleagues | do not rewrite; `revert` | `push --force` without agreement |

Comparison with analogues: `filter-branch` is built into Git but Git itself warns: it is slow and leads to mistakes easily. The recommended replacement is `git filter-repo` (a separate tool; fast and safer by default). `BFG Repo-Cleaner` is another option for typical tasks (removing files and secrets). A small series needs only `rebase`. [Module 15](../15-signing-and-security/basics.en.md) is about secrets and signatures and after rewriting commit signatures are lost. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why do the commits after the changed one have different hashes after `filter-repo`?
2. Is deleting the file with the password with a new commit enough? What to do after rewriting history?
3. When is `git notes` enough instead of rewriting?

<details>
<summary>Answers</summary>

1. A commit hash includes the hash of its parent; the changed parent got a new hash so the descendants are recreated with new hashes.
2. No: the password stays in old commits. History must be rewritten, the team informed, the result pushed and the password changed without fail: old copies could have spread.
3. When only a mark must be added (for example "reviewed"): a note is stored separately and the commit hash does not change; it is pushed to the server separately.

</details>

## Beginner mistakes

- ❌ Rewriting a shared branch and pushing with `--force` → ✅ agree with the team and use `--force-with-lease`.
- ❌ Thinking a secret is gone after `filter-branch` → ✅ it stays in `refs/original`, the reflog and the objects (see the advanced material).
- ❌ Running `filter-branch` in the only copy of a repository → ✅ make a clone or backup first.

## Summary

- A commit is immutable: "rewriting" means building a new chain with new hashes for descendants.
- For a small series `rebase --exec`; for the whole history `git filter-repo` on a fresh clone and not `filter-branch`.
- Removing a secret from history does not undo its leak: the secret must be changed.
- Rewritten published history is pushed only by agreement and with `--force-with-lease`.
- `git notes` adds a mark without changing the hash.

**Next:** how to work with huge repositories — shallow clones and sparse-checkout — in [module 13](../13-large-repositories/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [06 · Rebase](../06-rebase/basics.en.md)

## Sources

- [git-filter-branch](https://git-scm.com/docs/git-filter-branch)
- [git-rebase](https://git-scm.com/docs/git-rebase)
- [git-notes](https://git-scm.com/docs/git-notes)
- [Pro Git: Rewriting History](https://git-scm.com/book/en/v2/Git-Tools-Rewriting-History)
