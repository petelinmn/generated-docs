---
title: "Практикум: submodule и subtree"
lang: ru
track: git
kind: module
doc: practice
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Практикум: submodule и subtree

🌐 **Русский** · [English](practice.en.md)

Подключить чужой репозиторий как submodule и как subtree, клонировать, обновить и убрать. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Настройки Git берутся из временного файла, поэтому ваш глобальный конфиг не меняется. Переменные действуют до закрытия терминала.

```bash
git --version
mkdir /tmp/git-practice-14 && cd /tmp/git-practice-14   # a new, empty folder
export GIT_CONFIG_GLOBAL="$PWD/gitconfig" GIT_CONFIG_NOSYSTEM=1 GIT_PAGER=cat   # an isolated configuration
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
git config --global core.autocrlf false
git config --global advice.detachedHead false
```

```text
git version 2.50.1.windows.1
```

## Часть 1. Библиотека и проект

```bash
git init -q lib && cd lib && echo "lib v1" > lib.txt && git add . && git commit -qm "lib v1" && cd ..
git init -q app && cd app && echo app > app.txt && git add . && git commit -qm "app"
```

## Часть 2. Добавить submodule

Git не разрешает брать submodule из локального пути без явного разрешения. Для своих папок его дают на одну команду.

```bash
git submodule add ../lib vendor/lib 2>&1 | grep -m1 fatal
rm -rf .git/modules/vendor vendor
git -c protocol.file.allow=always submodule add -q ../lib vendor/lib
git commit -qm "Add lib"
cat .gitmodules
git submodule status
git ls-tree HEAD vendor/lib                      # mode 160000: a commit id, not files
cd ..
```

```text
fatal: transport 'file' not allowed
[submodule "vendor/lib"]
	path = vendor/lib
	url = ../lib
 40d650eb7557dcb8b9a096ee4705dd759b789fd4 vendor/lib (heads/main)
160000 commit 40d650eb7557dcb8b9a096ee4705dd759b789fd4	vendor/lib
```

## Часть 3. Клонирование

```bash
git clone -q app clone && cd clone
ls vendor/lib | wc -l                            # an ordinary clone leaves the folder empty
git submodule status                             # "-" = not initialised
git -c protocol.file.allow=always submodule update --init -q
ls vendor/lib
cd ..
git -c protocol.file.allow=always clone -q --recurse-submodules app clone2
ls clone2/vendor/lib
```

```text
0
-40d650eb7557dcb8b9a096ee4705dd759b789fd4 vendor/lib
lib.txt
lib.txt
```

## Часть 4. Обновить версию библиотеки

```bash
cd lib && echo "lib v2" > lib.txt && git commit -qam "lib v2" && cd ../app
git -c protocol.file.allow=always submodule update --remote -q
git status --short
git diff --submodule
git add vendor/lib && git commit -qm "Bump lib"
```

```text
From /tmp/git-practice-14/lib
   40d650e..a20555a  main       -> origin/main
 M vendor/lib
Submodule vendor/lib 40d650e..a20555a:
  > lib v2
```

## Часть 5. Работа внутри submodule и удаление

```bash
git -C vendor/lib status | head -1
git -C vendor/lib switch -q main                 # switch to a branch before committing inside
git -C vendor/lib status | head -1
git submodule deinit -q -f vendor/lib
git rm -q -f vendor/lib
rm -rf .git/modules/vendor/lib
git commit -qm "Remove lib"
git submodule status | wc -l
cd ..
```

```text
HEAD detached at a20555a
On branch main
0
```

## Часть 6. Subtree

```bash
git init -q app2 && cd app2 && echo app > app.txt && git add . && git commit -qm "app"
git subtree add --prefix=vendor/lib ../lib main --squash 2>&1 | tail -1
cat vendor/lib/lib.txt
git log --oneline
cd .. && git clone -q app2 app2-clone && ls app2-clone/vendor/lib      # no extra steps for a clone
cd lib && echo "lib v3" > lib.txt && git commit -qam "lib v3" && cd ../app2
git subtree pull --prefix=vendor/lib ../lib main --squash -m "Update lib to v3" 2>&1 | tail -1
cat vendor/lib/lib.txt
git log --oneline | head -3
```

```text
Added dir 'vendor/lib'
lib v2
998c0ed Merge commit '231bdd68fddded1cde17e9be853c5f0458a1c435' as 'vendor/lib'
231bdd6 Squashed 'vendor/lib/' content from commit a20555a
92cde30 app
lib.txt
 1 file changed, 1 insertion(+), 1 deletion(-)
lib v3
5d7600e Update lib to v3
5fa2c94 Squashed 'vendor/lib/' changes from a20555a..5446b41
998c0ed Merge commit '231bdd68fddded1cde17e9be853c5f0458a1c435' as 'vendor/lib'
```

## Убрать за собой

```bash
cd ~ && rm -rf /tmp/git-practice-14
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
