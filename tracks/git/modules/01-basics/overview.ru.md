---
title: "Основы Git"
lang: ru
track: git
kind: module
doc: overview
slug: 01-basics
part: 1
levels: [1, 2, 3, 4, 5]
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Основы Git

🌐 **Русский** · [English](overview.en.md)

> Модуль: репозиторий, три области, коммиты, история и `.gitignore`.

## Коротко

**Git** — распределённая система контроля версий: хранит историю проекта снимками (**commit**), позволяет вернуться к любому из них и объединять работу нескольких людей. Репозиторий целиком лежит на вашем компьютере в папке `.git`, поэтому почти все операции работают без сети.

## Ключевые идеи

- Три области: **рабочий каталог** → **индекс** (staging area) → **репозиторий**.
- Коммит — это снимок всех отслеживаемых файлов, а не набор изменений.
- `git add` берёт содержимое файла **в момент вызова**.
- У коммита есть родитель: история образует граф.
- Имя объекта — хеш его содержимого; изменить коммит «на месте» нельзя.
- `.gitignore` действует только на ещё не отслеживаемые файлы.

## Минимальный пример

```console
$ git init demo
Initialized empty Git repository in /lab/g/demo/.git/
$ cd demo
$ echo 'hello' > readme.md; echo '*.log' > .gitignore; echo noise > app.log
$ git status --short
?? .gitignore
?? readme.md
$ git add .
$ git status --short
A  .gitignore
A  readme.md
$ git commit -m "Add readme"
[main (root-commit) 1fab8ac] Add readme
 2 files changed, 2 insertions(+)
 create mode 100644 .gitignore
 create mode 100644 readme.md
```

## Когда использовать и когда нет

| Задача | Подходит ли Git |
|---|---|
| Код, конфигурация, документы в тексте | да |
| Большие бинарные файлы | плохо: нужен Git LFS или хранилище артефактов |
| Секреты | нет: история сохраняет их навсегда |
| Резервная копия всего диска | нет |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | init, add, commit, status, diff, log |
| [2. Продвинутая теория](advanced.ru.md) | объекты, исправление коммита, `.gitignore`, переименования |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | скрипты во временных репозиториях: первый коммит, три области, объекты, `--amend` и reflog, игнорирование отслеживаемого файла, определение переименования; [решения упражнений](code/solutions/) |
| 6. Тесты | пока не созданы — `/learn git 01-basics level 6` |

## Связанные материалы

- Дальше: [02 · Ветки и слияния](../02-branching-and-merging/overview.ru.md)
- Git в конвейерах: [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Секреты в репозитории: [секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
- Отмена изменений: [04 · Отмена изменений](../04-undoing-changes/overview.ru.md)
- Поиск в истории: [05 · Изучение истории](../05-exploring-history/overview.ru.md)
- Отложить работу: [07 · Stash и рабочие деревья](../07-stash-and-worktrees/overview.ru.md)
- Хуки и атрибуты: [10 · Хуки и атрибуты](../10-hooks-and-attributes/overview.ru.md)
- Внутреннее устройство: [11 · Внутреннее устройство](../11-internals/overview.ru.md)
