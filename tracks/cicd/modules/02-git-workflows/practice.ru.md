---
title: "Практикум: Git для CI/CD"
lang: ru
track: cicd
kind: module
doc: practice
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Практикум: Git для CI/CD

🌐 **Русский** · [English](practice.en.md)

Ветка на задачу, merge-коммит, конфликт, теги релизов и `git describe`. Защита веток настраивается на GitHub. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, Git, [act](https://github.com/nektos/act) (запускает workflow локально в контейнерах) и [actionlint](https://github.com/rhysd/actionlint) (проверяет YAML). Первый запуск act скачивает образ раннера в несколько гигабайт. Всё происходит в новой папке; на GitHub ничего не отправляется.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci02 && cd learn-ci02
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig02" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Часть 1. Ветка и слияние

```bash
echo 'app' > app.txt; git add app.txt; git commit -qm "feat: initial app"
git switch -q -c feature/login
echo login > login.txt; git add login.txt; git commit -qm "feat: add login"
git switch -q main
echo hotfix > hotfix.txt; git add hotfix.txt; git commit -qm "fix: urgent hotfix"
git merge -q --no-ff -m "Merge feature/login" feature/login
git log --oneline --graph
```

```text
*   37511ca Merge feature/login
|\
| * d885c2d feat: add login
* | 303fbe0 fix: urgent hotfix
|/
* ce7a6d3 feat: initial app
```

## Часть 2. Конфликт двух веток

```bash
git switch -q -c fix-a; echo A > app.txt; git commit -qam "change a"
git switch -q main; git switch -q -c fix-b; echo B > app.txt; git commit -qam "change b"
git switch -q fix-a
git merge fix-b
git status --short
cat app.txt
git merge --abort; cat app.txt
git switch -q main
```

```text
Auto-merging app.txt
CONFLICT (content): Merge conflict in app.txt
Automatic merge failed; fix conflicts and then commit the result.
UU app.txt
?? .actrc
<<<<<<< HEAD
A
=======
B
>>>>>>> fix-b
A
```

## Часть 3. Теги и версии

```bash
git tag v0.9.0 HEAD~1                          # a lightweight tag
git describe --tags
git tag -a v1.0.0 -m "Release 1.0.0"           # an annotated tag: author, date and message
git describe
git cat-file -t v1.0.0; git cat-file -t v0.9.0
echo more >> app.txt; git commit -qam "feat: more"
git describe                                   # tag, commits after it, short id
```

```text
v0.9.0-2-g37511ca
v1.0.0
tag
commit
v1.0.0-1-ge8d917d
```

## Часть 4. Защита ветки на GitHub

⚠️ Проверить: настройка выполняется в веб-интерфейсе своего тестового репозитория и при составлении практикума не выполнялась. Откройте Settings → Rules → Rulesets → New branch ruleset, цель — `main`, включите «Require a pull request before merging» и «Require status checks to pass». Прямой `git push` в `main` после этого отклоняется.

## Убрать за собой

```bash
cd ../.. && rm -rf learn-ci02 gitconfig02
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
