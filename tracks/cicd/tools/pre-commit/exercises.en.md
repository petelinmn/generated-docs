---
title: "Exercises: pre-commit"
lang: en
track: cicd
kind: library
doc: exercises
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-07
---

# Exercises: pre-commit

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Ban TODO

**Task:** a `pygrep` hook that finds `TODO`.

**Expected result:** the check fails and shows the line.

<details><summary>Hint</summary>

`entry` is a regular expression.

</details>

<details><summary>Solution</summary>

`.pre-commit-config.yaml`:

```yaml
repos:
  - repo: local
    hooks:
      - id: no-todo
        name: no TODO
        language: pygrep
        entry: TODO
        types: [python]
```

`a.py`:

```python
x = 1  # TODO
```

```console
$ pre-commit run --all-files
no TODO..................................................................Failed
- hook id: no-todo
- exit code: 1

a.py:1:x = 1  # TODO
```

</details>

## 2. Exclude a directory

**Task:** the same ban, except in `vendor/`.

**Expected result:** the check passes.

<details><summary>Hint</summary>

`exclude`.

</details>

<details><summary>Solution</summary>

`.pre-commit-config.yaml`:

```yaml
repos:
  - repo: local
    hooks:
      - id: no-todo
        name: no TODO
        language: pygrep
        entry: TODO
        types: [python]
        exclude: ^vendor/
```

`vendor/a.py`:

```python
# TODO
```

`b.py`:

```python
x = 1
```

```console
$ pre-commit run --all-files
no TODO..................................................................Passed
```

</details>

## 3. Ban key files

**Task:** do not allow `*.pem` files.

**Expected result:** the check names the file.

<details><summary>Hint</summary>

`language: fail`.

</details>

<details><summary>Solution</summary>

`.pre-commit-config.yaml`:

```yaml
repos:
  - repo: local
    hooks:
      - id: no-pem
        name: no key files
        language: fail
        entry: do not commit key files
        files: \.pem$
```

`server.pem`:

```text
demo
```

```console
$ pre-commit run --all-files
no key files.............................................................Failed
- hook id: no-pem
- exit code: 1

do not commit key files

server.pem
```

</details>
