---
title: "pre-commit: продвинутая теория"
lang: ru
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

# pre-commit: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Локальные hooks без загрузок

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

`pygrep` ищет регулярное выражение в файлах, `fail` всегда падает с текстом из `entry`. Файл `scripts/tool.py` исключён по `exclude`. `files` и `exclude` — регулярные выражения Python, `types` — теги вида файла.

## Пропуск проверок

```console
$ SKIP=no-env-files pre-commit run
no print in source.......................................................Failed
- hook id: no-print
- exit code: 1

app.py:1:print("debug")

env files must not be committed.........................................Skipped
```

А весь hook обходится флагом git:

```console
$ git commit --no-verify -q -m "wip"
$ git log --format=%s
wip
```

Файл `.env` попал в историю. Поэтому серверная проверка обязательна, а утёкший секрет нужно отозвать, а не только удалить из репозитория.

## Свой скрипт и стадия commit-msg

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

`default_stages` ограничивает остальные hooks стадией `pre-commit`: без него они запускались бы и на `commit-msg`. `language: unsupported` (раньше `system`, имя всё ещё принимается) запускает программу из вашего окружения и передаёт ей список файлов.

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

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Основы shell в Linux](../../../linux/modules/03-shell-basics/overview.ru.md)

## Источники

- [pre-commit documentation](https://pre-commit.com/)
- [pre-commit-hooks](https://github.com/pre-commit/pre-commit-hooks/blob/v6.0.0/README.md)
- [Git hooks](https://git-scm.com/docs/githooks)
