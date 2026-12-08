---
title: "pre-commit: advanced"
lang: en
track: cicd
kind: library
doc: advanced
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-08
---

# pre-commit: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Your own checks, filters and stages.

## Local hooks without downloads

`.pre-commit-config.yaml`:

```yaml
repos:
  - repo: local
    hooks:
      - id: no-print
        name: no print in source
        language: pygrep
        entry: '^\s*print\('
        types: [python]
        exclude: ^scripts/
      - id: no-env-files
        name: env files must not be committed
        language: fail
        entry: remove the file from the index
        files: (^|/)\.env$
```

```console
$ pre-commit run
no print in source.......................................................Failed
- hook id: no-print
- exit code: 1

app.py:1:print("debug")

env files must not be committed..........................................Failed
- hook id: no-env-files
- exit code: 1

remove the file from the index

.env
```

`pygrep` searches for a regular expression in files, `fail` always fails with the `entry` text. `scripts/tool.py` is left out by `exclude`. `files` and `exclude` are Python regular expressions, `types` are file type tags.

## Skipping checks

```console
$ SKIP=no-env-files pre-commit run
no print in source.......................................................Failed
- hook id: no-print
- exit code: 1

app.py:1:print("debug")

env files must not be committed.........................................Skipped
```

And git can bypass the whole hook:

```console
$ git commit --no-verify -q -m "wip"
$ git log --format=%s
wip
```

The `.env` file is now in history. That is why a server-side check is mandatory, and a leaked secret must be revoked, not merely deleted.

## A custom script and the commit-msg stage

`tools/docstring.py`:

```python
import sys

bad = []
for path in sys.argv[1:]:
    first = open(path, encoding="utf-8").readline()
    if not first.startswith('"""'):
        bad.append(path)
for path in bad:
    print(f"{path}: missing module docstring")
sys.exit(1 if bad else 0)
```

`.pre-commit-config.yaml`:

```yaml
default_install_hook_types: [pre-commit, commit-msg]
default_stages: [pre-commit]
repos:
  - repo: local
    hooks:
      - id: docstring
        name: module docstring
        language: unsupported
        entry: python tools/docstring.py
        types: [python]
        exclude: ^tools/
      - id: conventional
        name: conventional commit message
        language: pygrep
        entry: '^(feat|fix|docs|chore)(\(.+\))?!?: .+'
        args: [--negate, --multiline]
        stages: [commit-msg]
```

`default_stages` limits the other hooks to the `pre-commit` stage: without it they would run at `commit-msg` too. `language: unsupported` (formerly `system`, still accepted) runs a program from your environment and passes it the file list.

```console
$ pre-commit install
pre-commit installed at .git/hooks/pre-commit
pre-commit installed at .git/hooks/commit-msg
```

```console
$ git commit -m "update"
module docstring.........................................................Passed
conventional commit message..............................................Failed
- hook id: conventional
- exit code: 1

.git/COMMIT_EDITMSG
```

```console
$ git commit -m "feat: add module"
module docstring.........................................................Passed
conventional commit message..............................................Passed
[main (root-commit) 84da4e2] feat: add module
 3 files changed, 28 insertions(+)
 create mode 100644 .pre-commit-config.yaml
 create mode 100644 good.py
 create mode 100644 tools/docstring.py
```

## Related materials

- [Expert theory](expert.en.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Linux shell basics](../../../linux/modules/03-shell-basics/overview.en.md)

## Sources

- [pre-commit documentation](https://pre-commit.com/)
- [pre-commit-hooks](https://github.com/pre-commit/pre-commit-hooks/blob/v6.0.0/README.md)
- [Git hooks](https://git-scm.com/docs/githooks)
