---
title: "Практикум: переписывание истории"
lang: ru
track: git
kind: module
doc: practice
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Практикум: переписывание истории

🌐 **Русский** · [English](practice.en.md)

Смена автора, удаление секрета из всех коммитов, публикация переписанной истории, `range-diff` и заметки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Настройки Git берутся из временного файла, поэтому ваш глобальный конфиг не меняется. Переменные действуют до закрытия терминала.

```bash
git --version
mkdir /tmp/git-practice-12 && cd /tmp/git-practice-12   # a new, empty folder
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

## Часть 1. Инструмент filter-repo

`git filter-repo` не входит в Git и ставится отдельно.

```bash
python -m pip install --user git-filter-repo
```

```bash
git filter-repo --version
```

```text
a40bce548d2c
```

## Часть 2. Репозиторий с секретом

```bash
git init -q --bare server.git
git clone -q server.git work 2>/dev/null && cd work
echo "print('shop')" > app.py && git add . && git commit -qm "Add app"
echo "DB_PASSWORD=hunter2" > secret.env
echo "db = connect(password='hunter2')" >> app.py
git add . && git commit -qm "Add database access"
echo "print('v2')" >> app.py && git commit -qam "Update app"
git push -q origin main
git log --oneline -S"hunter2"                    # the secret is in history
cd ..
```

```text
08e522c Add database access
```

## Часть 3. Удаляем секрет

Сначала секрет отзывают или меняют: копии истории уже могли разойтись. `filter-repo` переписывает историю и по умолчанию работает только в свежем клоне.

```bash
git clone -q --no-local server.git clean && cd clean
printf 'hunter2==>***REMOVED***\n' > ../replacements.txt
git filter-repo --quiet --invert-paths --path secret.env --replace-text ../replacements.txt     # DANGEROUS: rewrites history
git log --oneline
git log --all --oneline -S"hunter2" | wc -l      # 0: gone from every commit
git show HEAD:app.py
git remote -v | wc -l                            # filter-repo removes the remote on purpose
```

```text
NOTICE: Removing 'origin' remote; see 'Why is my origin removed?'
        in the manual if you want to push back there.
        (was /tmp/git-practice-12/server.git)
New history written in 0.68 seconds; now repacking/cleaning...
Completely finished after 1.40 seconds.
fedf42f Update app
2ccf91b Add database access
b3f2501 Add app
0
print('shop')
db = connect(password='***REMOVED***')
print('v2')
0
```

## Часть 4. Публикация переписанной истории

```bash
git remote add origin ../server.git
git push --force --mirror origin 2>&1 | tail -1  # DANGEROUS: replaces everything on the server
git -C ../server.git log --oneline
cd ..
git -C work fetch -q
git -C work status -sb | head -1                 # the old clone has diverged
git -C work log --oneline -S"hunter2" | wc -l    # and still has the secret: clone again
```

```text
 + 775303f...fedf42f main -> main (forced update)
fedf42f Update app
2ccf91b Add database access
b3f2501 Add app
## main...origin/main [ahead 2, behind 2]
1
```

## Часть 5. Смена автора

```bash
git init -q authors && cd authors
for i in 1 2 3; do echo $i > f$i; git add .; git -c user.email=wrong@example.com commit -qm "c$i"; done
git log --format='%s %ae'
git rebase -q -r --root --exec 'git commit --amend --no-edit --reset-author -q'
git log --format='%s %ae'
```

```text
c3 wrong@example.com
c2 wrong@example.com
c1 wrong@example.com
c3 ann@example.com
c2 ann@example.com
c1 ann@example.com
```

## Часть 6. range-diff: что изменилось в серии

```bash
git switch -qc v1 && echo a > a.txt && git add . && git commit -qm "Add a" && seq 1 10 > b.txt && git add . && git commit -qm "Add b"
git switch -qc v2 main && git cherry-pick v1~1 >/dev/null && seq 1 10 | sed 's/^5$/five/' > b.txt && git add . && git commit -qm "Add b"
git range-diff main v1 v2
```

```text
1:  01e095a = 1:  01e095a Add a
2:  4622e16 ! 2:  afc6d64 Add b
    @@ b.txt (new)
     +2
     +3
     +4
    -+5
    ++five
     +6
     +7
     +8
```

## Часть 7. Заметки: комментарий без переписывания

```bash
git switch -q main
git rev-parse --short HEAD
git notes add -m "reviewed" HEAD
git rev-parse --short HEAD                       # the id is the same
git log -1 --format='%h %s | note: %N'
```

```text
9d3b519
9d3b519
9d3b519 c3 | note: reviewed
```

## Убрать за собой

```bash
cd ~ && rm -rf /tmp/git-practice-12
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
