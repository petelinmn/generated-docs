---
title: "Hooks and attributes: expert"
lang: en
track: git
kind: module
doc: expert
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Hooks and attributes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Git looks for an executable `<hooksPath>/<event-name>`, runs it in the root of the working tree (for server hooks, in the repository directory), passes arguments and an environment (`GIT_DIR`, `GIT_INDEX_FILE` and others). For hooks that can cancel, a non-zero code aborts the operation.

Attributes are read from `.gitattributes` (in any directory, applying to its subtree), `.git/info/attributes` (local, **higher priority**) and the global file from `core.attributesFile`. For a single attribute the more specific rule wins; on a tie, the last one in the file.

Line-ending normalization happens on **adding to the index** and on **checkout**: `text` means only `LF` goes into the index; on checkout `eol`, or `core.eol` and `core.autocrlf`, set the line ending of the working copy.

## Reference

### Client-side hooks

| Hook | When | Can cancel |
|---|---|---|
| `pre-commit` | before the message | yes |
| `prepare-commit-msg` | before the editor | yes |
| `commit-msg` | after the message is entered | yes |
| `post-commit` | after the commit | no |
| `pre-rebase` | before a rebase | yes |
| `post-checkout`, `post-merge`, `post-rewrite` | after the operation | no |
| `pre-push` | before pushing | yes |
| `pre-merge-commit` | before a merge commit | yes |
| `pre-auto-gc` | before an automatic `gc` | yes |

### Server-side hooks

| Hook | When |
|---|---|
| `pre-receive` | once before accepting all references; a zero code is needed to accept |
| `update` | once per reference |
| `post-receive` | after accepting (notifications, deployment) |
| `push-to-checkout` | when pushing to the current branch of a non-bare repository |

### Main attributes

| Attribute | Meaning |
|---|---|
| `text`, `text=auto`, `-text` | treat as text; detect; do not touch |
| `eol=lf`, `eol=crlf` | line ending in the working tree |
| `binary` | the same as `-diff -merge -text` |
| `diff=<driver>`, `-diff` | how to compare; do not compare line by line |
| `merge=<driver>`, `-merge` | how to merge; do not merge automatically |
| `filter=<name>` | `clean`/`smudge` filters |
| `export-ignore`, `export-subst` | `git archive` behavior |
| `linguist-*` | hints for the host (GitHub), not for Git itself |

### Settings

| Setting | Meaning |
|---|---|
| `core.hooksPath` | the hooks directory |
| `core.autocrlf` | `true`/`input`/`false`: client-side conversion |
| `core.eol`, `core.safecrlf` | default line ending; a safeguard |
| `core.attributesFile` | global attributes |
| `diff.<name>.textconv`/`command`, `merge.<name>.driver` | drivers |
| `filter.<name>.clean`/`smudge`/`required` | filters |

## Gotchas

### A hook is not cloned

```console
$ git config core.hooksPath .githooks      # a folder inside the repository
$ git commit -qam "fix: shared"
shared pre-commit ran
$ ls c2/.git/hooks | head -3               # a fresh clone: only the samples
applypatch-msg.sample
commit-msg.sample
fsmonitor-watchman.sample
```

A fresh clone contains only the samples: the team's rules do not apply until `core.hooksPath` is set or hooks are installed.

### --no-verify

```console
$ cat .git/hooks/pre-commit
#!/bin/sh
if git diff --cached --name-only | grep -q '\.env$'; then
  echo "pre-commit: refusing to commit a .env file" >&2
  exit 1
fi
$ git add .env
$ git commit -m "add env"; echo "exit $?"
pre-commit: refusing to commit a .env file
exit 1
$ git commit --no-verify -m "add env anyway"; echo "exit $?"
[main 1d56791] add env anyway
 1 file changed, 1 insertion(+)
 create mode 100644 .env
exit 0
```

Every client hook can be bypassed. Mandatory rules belong on the server (`pre-receive`, branch protection, CI).

### merge=ours needs a driver

```console
$ git config merge.ours.driver true           # "true" = keep our side, exit 0
$ echo 'config.ini merge=ours' >> .gitattributes
$ git merge b -m merge                        # both sides changed config.ini
Auto-merging config.ini
Merge made by the 'ort' strategy.
$ cat config.ini
M
```

The attribute `merge=ours` without a `merge.ours.driver` setting does nothing; the driver `true` keeps our version, but only when both sides changed the same place in **conflicting** ways. The `-s ours` strategy is different: it discards everything from the other side.

### filter: what is in the repository and what is on disk

```console
$ git config filter.upper.clean "tr a-z A-Z"
$ git config filter.upper.smudge cat
$ echo '*.shout filter=upper' >> .gitattributes
$ echo hello > a.shout && git add a.shout
$ git show :a.shout                           # what is stored
HELLO
$ cat a.shout                                 # what is on disk
hello
```

`clean` runs on adding to the index, `smudge` on checkout. A filter must be deterministic and idempotent; `filter.<name>.required=true` makes its absence an error.

### -diff is not binary

```console
$ echo '*.lock -diff' >> .gitattributes
$ git diff deps.lock
diff --git a/deps.lock b/deps.lock
index 1f25f40..0d5b62c 100644
Binary files a/deps.lock and b/deps.lock differ
```

`-diff` disables line-by-line comparison, but the file is still text for merging; `binary` disables both merging and normalization.

### autocrlf versus .gitattributes

`core.autocrlf` is a personal machine setting; `text`/`eol` in `.gitattributes` are shared and take precedence. For a team rely on the file in the repository.

### Changing the rules does not change commits

After adding `* text=auto`, old files with `CRLF` stay as they are until they are re-saved or `git add --renormalize .` is run.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| Hooks in `.git/hooks` | simple | not shared |
| `core.hooksPath` + a folder in the repository | shared and versioned | an enabling step is needed |
| A hook manager (pre-commit and others) | an ecosystem of ready checks | dependence on a tool |
| Server hooks / CI | mandatory | late detection |
| `core.autocrlf` | automatic on the client | not shared, non-obvious |
| `.gitattributes` | shared and explicit | must be tuned once |

## Interview questions

**1. Where are hooks stored and are they transferred on clone?**

<details><summary>Answer</summary>

In `.git/hooks`; no, they are not. A team puts them in the repository and enables them with `core.hooksPath`.

</details>

**2. How do you skip `pre-commit`?**

<details><summary>Answer</summary>

`git commit --no-verify` (`-n`). That is why mandatory control is done on the server.

</details>

**3. Which exit code cancels an operation?**

<details><summary>Answer</summary>

Any non-zero one for hooks that can cancel (`pre-commit`, `commit-msg`, `pre-push`…). For `post-*` the code is ignored.

</details>

**4. How do client hooks differ from server hooks?**

<details><summary>Answer</summary>

Client hooks run on the developer's machine and are optional; server hooks (`pre-receive`, `update`, `post-receive`) run when the server receives a push and enforce policy.

</details>

**5. What does `* text=auto` do?**

<details><summary>Answer</summary>

Git detects text files itself and stores them in the repository with `LF`, converting on checkout according to the settings.

</details>

**6. How do you check which attributes apply to a file?**

<details><summary>Answer</summary>

`git check-attr -a path`; line endings in the index and tree: `git ls-files --eol`.

</details>

**7. How do you exclude a directory from `git archive`?**

<details><summary>Answer</summary>

`tests/ export-ignore` in `.gitattributes`.

</details>

**8. What is `git add --renormalize .` for?**

<details><summary>Answer</summary>

It recalculates already tracked files under the new normalization rules after `.gitattributes` changed.

</details>

**9. What do the `clean` and `smudge` filters do?**

<details><summary>Answer</summary>

`clean` transforms content when adding to the index, `smudge` on checkout. LFS works this way, for example.

</details>

**10. Gotcha: the attribute `merge=ours` did not work. Why?**

<details><summary>Answer</summary>

The `merge.ours.driver` driver was not configured; without it the attribute is useless.

</details>

**11. How does `-diff` differ from `binary`?**

<details><summary>Answer</summary>

`-diff` disables line-by-line diff; `binary` equals `-diff -merge -text`, so it also forbids automatic merging and normalization.

</details>

**12. Where should hooks live so that everyone has them?**

<details><summary>Answer</summary>

In a folder of the repository (for example `.githooks`) with `core.hooksPath`, or in a hook manager with an install step.

</details>

## Cheat sheet

```bash
git config core.hooksPath .githooks
git commit --no-verify
printf '* text=auto\n*.sh text eol=lf\n' > .gitattributes
git add --renormalize .
git ls-files --eol
git check-attr -a path
git archive HEAD -o app.zip        # honors export-ignore
```

## Related materials

- [Quiz](quiz.en.md)
- [03 · Remote repositories](../03-remotes/expert.en.md)

## Sources

- [githooks](https://git-scm.com/docs/githooks)
- [gitattributes](https://git-scm.com/docs/gitattributes)
- [git-config: core.autocrlf, core.safecrlf](https://git-scm.com/docs/git-config)
- [git-archive](https://git-scm.com/docs/git-archive)
