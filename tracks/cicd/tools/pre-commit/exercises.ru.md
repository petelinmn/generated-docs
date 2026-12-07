---
title: "Упражнения: pre-commit"
lang: ru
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

# Упражнения: pre-commit

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Запретить TODO

**Задача:** hook на `pygrep`, который находит `TODO`.

**Ожидаемый результат:** проверка падает и показывает строку.

<details><summary>Подсказка</summary>

`entry` — регулярное выражение.

</details>

<details><summary>Решение</summary>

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

## 2. Исключить каталог

**Задача:** тот же запрет, но не для `vendor/`.

**Ожидаемый результат:** проверка проходит.

<details><summary>Подсказка</summary>

`exclude`.

</details>

<details><summary>Решение</summary>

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

## 3. Запретить ключи

**Задача:** не допускать файлы `*.pem`.

**Ожидаемый результат:** проверка называет файл.

<details><summary>Подсказка</summary>

`language: fail`.

</details>

<details><summary>Решение</summary>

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
