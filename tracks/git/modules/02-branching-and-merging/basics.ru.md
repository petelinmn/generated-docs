---
title: "Ветки и слияния: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Ветки и слияния: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/01-fast-forward.sh`](code/examples/01-fast-forward.sh), [`examples/02-merge-commit.sh`](code/examples/02-merge-commit.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

Примеры проверены на Git 2.53; в репозитории один файл `app.cfg` и начальный коммит.

## Что такое ветка

```mermaid
flowchart LR
    A[25ecb04] --> B[907322b]
    M((main)) -.-> B
    H((HEAD)) -.-> M
```

Ветка — файл с хешем коммита. При новом коммите текущая ветка передвигается на него.

| Команда | Действие |
|---|---|
| `git branch` | список веток, `*` — текущая |
| `git switch имя` | перейти |
| `git switch -c имя` | создать и перейти |
| `git merge имя` | слить ветку в текущую |
| `git branch -d имя` | удалить слитую ветку |

`git checkout` делает то же и многое другое; `switch` и `restore` разделили эти задачи.

## Ветка и слияние

```console
$ git switch -c feature
Switched to a new branch 'feature'
$ echo 'login' > login.txt; git add .; git commit -qm "Add login"
$ git switch main
Switched to branch 'main'
$ ls
app.cfg
$ git merge feature
Updating 25ecb04..907322b
Fast-forward
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git branch -d feature
Deleted branch feature (was 907322b).
```

После переключения на `main` файла `login.txt` нет: рабочий каталог соответствует ветке. Слияние сделало **fast-forward** — `main` не имел своих коммитов, и указатель просто передвинулся.

## Ошибки новичка

- ❌ Начали работать в `main` → ✅ `git switch -c feature`: незакоммиченные правки переедут вместе с вами.
- ❌ Слили не в ту сторону: `merge` всегда меняет **текущую** ветку.
- ❌ Десятки мёртвых веток → удаляйте слитые.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы Git](../01-basics/basics.ru.md)

## Источники

- [Pro Git: Basic Branching and Merging](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-switch](https://git-scm.com/docs/git-switch)
