---
title: "pre-commit: expert"
lang: en
track: cicd
kind: library
doc: expert
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-08
---

# pre-commit: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reference, CI and pitfalls.

## What gets checked

```console
$ pre-commit run no-print
no print in source...................................(no files to check)Skipped
$ pre-commit run no-print --all-files
no print in source.......................................................Failed
- hook id: no-print
- exit code: 1

legacy.py:1:print("old")
```

With nothing staged the hook is skipped even though the repository contains a violation. For pull requests a revision range is handy:

```console
$ pre-commit run no-print --from-ref HEAD~1 --to-ref HEAD
no print in source.......................................................Failed
- hook id: no-print
- exit code: 1

legacy.py:1:print("old")
```

## Validating the configuration

```console
$ pre-commit validate-config .pre-commit-config.yaml
```

```console
$ pre-commit validate-config .pre-commit-config.yaml

==> File .pre-commit-config.yaml
==> At Config()
==> At key: repos
==> At Repository(repo='local')
==> At key: hooks
==> At Hook(id='x')
=====> Missing required key: name
```

## Key and command reference

| Key | Purpose |
|---|---|
| `files`, `exclude` | selection by path |
| `types`, `types_or`, `exclude_types` | selection by type |
| `args` | arguments before the file list |
| `stages` | `pre-commit`, `pre-push`, `commit-msg`, `manual` and others |
| `pass_filenames: false` | do not pass files |
| `always_run` | run even without matching files |
| `require_serial` | do not split files across parallel processes |
| `additional_dependencies` | packages for the hook environment |
| `fail_fast` | stop at the first failure |

| Command | Action |
|---|---|
| `autoupdate` | bump `rev` to the latest tags |
| `install --hook-type pre-push` | install a hook for another stage |
| `run --hook-stage manual` | run manual checks |
| `clean`, `gc` | clear the environment cache |
| `try-repo` | try a hook repository |

## CI and security

```yaml
- uses: actions/setup-python@v7
  with:
    python-version: '3.13'
- run: pip install pre-commit==4.7.0
- run: pre-commit run --all-files --show-diff-on-failure
```

- A hook from a third-party repository is code that runs on your machine. For sensitive projects pin `rev` to a full hash: a tag can be moved.
- `pre-commit autoupdate --freeze` writes the hash and a comment with the tag.
- Cache `~/.cache/pre-commit` keyed by the configuration hash.
- `.git/hooks` is not cloned: every contributor runs `pre-commit install`.

> ⚠️ Check: the CI step, `autoupdate`, `clean`, `gc`, `try-repo`, the `pre-push` and `manual` stages and caching were not run.

## Interview questions

<details><summary>1. What does `install` do?</summary>

Writes a script into `.git/hooks`.

→ [basics](basics.en.md#first-configuration)

</details>

<details><summary>2. Why is the commit aborted after a fix?</summary>

The file changed but the change is not staged.

→ [basics](basics.en.md#install-and-the-first-commit)

</details>

<details><summary>3. Why `--all-files`?</summary>

To check existing files.

→ [basics](basics.en.md#running-by-hand)

</details>

<details><summary>4. Can a hook be bypassed?</summary>

Yes, `--no-verify` and `SKIP`.

→ [advanced](advanced.en.md#skipping-checks)

</details>

<details><summary>5. How to check a commit message?</summary>

A `commit-msg` stage hook.

→ [advanced](advanced.en.md#a-custom-script-and-the-commit-msg-stage)

</details>

<details><summary>6. What does `run` check with nothing staged?</summary>

Nothing.

→ [expert](expert.en.md#what-gets-checked)

</details>

<details><summary>7. Why is a hash safer than a tag?</summary>

A tag can be moved.

→ [expert](expert.en.md#ci-and-security)

</details>

<details><summary>8. Are hooks cloned?</summary>

No.

→ [expert](expert.en.md#ci-and-security)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Linux shell basics](../../../linux/modules/03-shell-basics/overview.en.md)

## Sources

- [pre-commit documentation](https://pre-commit.com/)
- [pre-commit-hooks](https://github.com/pre-commit/pre-commit-hooks/blob/v6.0.0/README.md)
- [Git hooks](https://git-scm.com/docs/githooks)
