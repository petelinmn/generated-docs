---
title: "Hooks and attributes"
lang: en
track: git
kind: module
doc: overview
slug: 10-hooks-and-attributes
part: 2
levels: [1, 2, 3, 4]
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Hooks and attributes

🌐 [Русский](overview.ru.md) · **English**

> Module: how to automate actions during Git operations (hooks) and how to control how Git treats files (`.gitattributes`: line endings, filters, drivers).

## In a nutshell

**Hooks** are executable scripts Git runs at certain moments (before a commit, after a merge, before a push). They check messages, forbid secrets, run linters. **Attributes** are rules in `.gitattributes` that tell Git how to treat particular paths: whether a file is text, which line endings to use, how to compare and merge, what to leave out of an archive.

## Key ideas

- Hooks live in `.git/hooks` and are **not transferred** on `clone`; for a team they are put in the repository and enabled with `core.hooksPath`.
- A "guard" hook (`pre-commit`, `commit-msg`, `pre-push`) cancels the operation with a non-zero exit code; `--no-verify` skips it.
- Server-side hooks (`pre-receive`, `update`, `post-receive`) are the only mandatory control; client hooks can be bypassed.
- A hook must be executable, otherwise Git ignores it (with a hint).
- `.gitattributes` is versioned and applies to everyone, unlike personal `core.autocrlf` settings.
- `* text=auto` plus `eol=` in `.gitattributes` is a reliable way to keep line endings uniform.
- Filters (`clean`/`smudge`) and drivers (`diff`, `merge`) extend Git with your own commands.

## Minimal example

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

## When to use it and when not

| Task | Choice |
|---|---|
| Keep `.env` or a secret out of a commit | `pre-commit` (and a scanner on the server) |
| A uniform message format | `commit-msg` |
| A check before pushing | `pre-push` |
| A mandatory policy for everyone | a server hook / branch protection |
| Uniform line endings in a team | `.gitattributes` |
| Binary files without a pointless diff | `binary` / `-diff` |

## Material levels

| Level | Contents |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | the `pre-commit` and `commit-msg` hooks, `core.hooksPath`, `text=auto` |
| [2. Advanced](advanced.en.md) | `pre-push`, shared hooks, `eol`, `export-ignore`, `check-attr` |
| [3. Expert](expert.en.md) | the list of hooks and attributes, filters and drivers, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn git 10-hooks-and-attributes level 5` |
| 6. Tests | not generated yet — `/learn git 10-hooks-and-attributes level 6` |

## Related materials

- Earlier: [01 · Git basics](../01-basics/overview.en.md), [03 · Remote repositories](../03-remotes/overview.en.md)
- Secrets in a repository: [Application security: secrets](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
- Checks in a pipeline: [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/overview.en.md)
- Line endings in Linux and Windows: [Linux: shell basics](../../../linux/modules/03-shell-basics/overview.en.md)
- Commit signatures: [15 · Signing and security](../15-signing-and-security/overview.en.md)
