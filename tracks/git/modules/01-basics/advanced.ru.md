---
title: "Основы Git: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Основы Git: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Код:** [`examples/04-amend-and-reflog.sh`](code/examples/04-amend-and-reflog.sh), [`examples/05-ignore-tracked.sh`](code/examples/05-ignore-tracked.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Что лежит внутри

```console
$ git cat-file -p HEAD
tree c02d70e10794ce50d45493634b95122baa81db0f
parent 1fab8ac4aa5de8b5a62eb03b189f5c25feae11d8
author Ann Dev <ann@example.com> 1797242400 +0000
committer Ann Dev <ann@example.com> 1797242400 +0000

Extend readme
$ git cat-file -p "HEAD^{tree}"
100644 blob 397b4a7624e35fa60563a9c03b1213d93f7b6546	.gitignore
100644 blob 94954abda49de8615a048f8d2e64b5de848e27a1	readme.md
$ cat .git/HEAD
ref: refs/heads/main
$ cat .git/refs/heads/main
c2142263d431c446b198c071da1248ec2b304fef
```

| Объект | Содержит |
|---|---|
| blob | содержимое файла, без имени |
| tree | имена, права и ссылки на blob и tree |
| commit | дерево, родителей, автора, сообщение |
| tag | подписанную метку на объект |

Ветка — это файл с хешем коммита, `HEAD` — ссылка на текущую ветку.

## Исправить последний коммит

```console
$ echo x > x.txt; git add x.txt; git commit -qm wip
$ git log --oneline -1
641696a wip
$ git commit --amend -m "Add x"
[main a86ff5d] Add x
...
$ git log --oneline
a86ff5d Add x
c214226 Extend readme
1fab8ac Add readme
$ git reflog
a86ff5d HEAD@{0}: commit (amend): Add x
641696a HEAD@{1}: commit: wip
c214226 HEAD@{2}: commit: Extend readme
1fab8ac HEAD@{3}: commit (initial): Add readme
```

`--amend` не меняет коммит, а создаёт новый с другим хешем. Старый `641696a` пока доступен через **reflog** — журнал перемещений `HEAD`. Коммит, который уже отправлен другим, переписывать не стоит: см. [удалённые репозитории](../03-remotes/overview.ru.md).

## .gitignore и уже отслеживаемые файлы

```console
$ echo secret > conf.env; git add conf.env; git commit -qm "Add config"
$ echo conf.env >> .gitignore; echo changed >> conf.env
$ git status --short
 M .gitignore
 M conf.env
$ git rm --cached conf.env
rm 'conf.env'
$ git status --short
 M .gitignore
D  conf.env
$ git commit -qam "Stop tracking config"
$ git show HEAD~1:conf.env
secret
```

Правило в `.gitignore` не действует на файл, который уже в репозитории. `git rm --cached` прекращает отслеживание и оставляет файл на диске, но в старых коммитах содержимое остаётся. Утёкший секрет нужно **менять**.

Узнать, какое правило скрывает файл:

```console
$ git check-ignore -v app.log
.gitignore:1:*.log	app.log
```

## Переименования

Git не записывает переименование — он определяет его по похожести содержимого:

```console
$ git mv x.txt y.txt && git status --short
R  x.txt -> y.txt
$ git commit -qm rename
$ git log --oneline --follow -- y.txt
28f2568 rename
a86ff5d Add x
```

Без `--follow` история файла начиналась бы с переименования.

## Лучшие практики

- Один коммит — одно законченное изменение.
- Заголовок сообщения до ~50 символов, причина — в теле.
- `git add -p` — выбирать изменения по кускам.
- `.gitignore` коммитят; личные исключения кладут в `.git/info/exclude`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)

## Источники

- [Pro Git: Git Objects](https://git-scm.com/book/en/v2/Git-Internals-Git-Objects)
- [gitignore](https://git-scm.com/docs/gitignore)
- [git-commit --amend](https://git-scm.com/docs/git-commit#Documentation/git-commit.txt---amend)
