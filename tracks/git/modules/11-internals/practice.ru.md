---
title: "Практикум: как устроен Git"
lang: ru
track: git
kind: module
doc: practice
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Практикум: как устроен Git

🌐 **Русский** · [English](practice.en.md)

Объекты blob, tree и commit, ссылки, коммит, собранный вручную, pack-файлы, индекс и адресация объектов. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Настройки Git берутся из временного файла, поэтому ваш глобальный конфиг не меняется. Переменные действуют до закрытия терминала.

```bash
git --version
mkdir /tmp/git-practice-11 && cd /tmp/git-practice-11   # a new, empty folder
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

## Часть 1. Объект и его идентификатор

```bash
git init -q shop && cd shop
echo "hello" | git hash-object --stdin           # compute the id only
echo "hello" | git hash-object -w --stdin        # and store the object
find .git/objects -type f
git cat-file -t ce0136                           # type
git cat-file -p ce0136                           # content
git cat-file -s ce0136                           # size
printf 'blob 6\0hello\n' | sha1sum               # the id is a hash of "type size\0content"
```

```text
ce013625030ba8dba906f756967f9e9ca394464a
ce013625030ba8dba906f756967f9e9ca394464a
.git/objects/ce/013625030ba8dba906f756967f9e9ca394464a
blob
hello
6
ce013625030ba8dba906f756967f9e9ca394464a *-
```

**Проверка:** идентификаторы из `hash-object` и `sha1sum` совпадают.

## Часть 2. Коммит вручную

```bash
BLOB=$(echo "price=100" | git hash-object -w --stdin)
git update-index --add --cacheinfo 100644,$BLOB,price.cfg    # put it into the index under a name
TREE=$(git write-tree)
git cat-file -p $TREE
COMMIT=$(echo "Initial commit by hand" | git commit-tree $TREE)
git cat-file -p $COMMIT
git update-ref refs/heads/main $COMMIT           # a branch is a file with one id
cat .git/refs/heads/main
cat .git/HEAD
git log --oneline
git status --short                               # " D": only objects were written, there is no file yet
git restore price.cfg
cat price.cfg
```

```text
100644 blob e7efc25f1ba112d646dda41e6fa0190f4a087437	price.cfg
tree bfa537eac113baccaf10bab1c6534634ece42a97
author Ann Dev <ann@example.com> 1798475921 +0400
committer Ann Dev <ann@example.com> 1798475921 +0400

Initial commit by hand
77eb1346b99c4ea5c6330ab66a11e5cd0ca47c92
ref: refs/heads/main
77eb134 Initial commit by hand
 D price.cfg
price=100
```

## Часть 3. Деревья и общие blob-объекты

```bash
mkdir -p src/lib && echo code > src/a.py && cp src/a.py src/lib/b.py
git add . && git commit -qm "Add sources"
git ls-tree HEAD
git ls-tree -r HEAD                              # equal content means one blob
git ls-files -s                                  # the index: mode, blob, stage, path
```

```text
100644 blob e7efc25f1ba112d646dda41e6fa0190f4a087437	price.cfg
040000 tree 943fcef4d43415a41e23c6ae0c4989066e51fa87	src
100644 blob e7efc25f1ba112d646dda41e6fa0190f4a087437	price.cfg
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/a.py
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/lib/b.py
100644 e7efc25f1ba112d646dda41e6fa0190f4a087437 0	price.cfg
100644 01b2d72fa7adf9c144566181bb3a2715edb834b1 0	src/a.py
100644 01b2d72fa7adf9c144566181bb3a2715edb834b1 0	src/lib/b.py
```

## Часть 4. Теги и ссылки

```bash
git tag light
git tag -a annotated -m "A tag object"
git cat-file -t light                            # a commit: a lightweight tag is only a reference
git cat-file -t annotated                        # an object of its own
git cat-file -p annotated | head -3
git pack-refs --all
ls .git/refs/heads .git/refs/tags
grep -c . .git/packed-refs
git show-ref
```

```text
commit
tag
object 219e8396e2c30a5656ea51c9be6b737463270a0a
type commit
tag annotated
.git/refs/heads:

.git/refs/tags:
5
219e8396e2c30a5656ea51c9be6b737463270a0a refs/heads/main
5cafc0548adaa4cda7c0d1d84aa6acffd161a626 refs/tags/annotated
219e8396e2c30a5656ea51c9be6b737463270a0a refs/tags/light
```

## Часть 5. Pack-файлы

```bash
seq 1 2000 > big.txt && git add . && git commit -qm "Big file"
echo extra >> big.txt && git commit -qam "Change one line"
git count-objects -v
git gc -q
git count-objects -v
git verify-pack -v .git/objects/pack/*.idx | awk 'NF==7 {print "delta:", substr($1,1,7), "bytes", $3, "base", substr($7,1,7)}'
```

```text
count: 16
size: 8
in-pack: 0
packs: 0
size-pack: 0
prune-packable: 0
garbage: 0
size-garbage: 0
count: 0
size: 0
in-pack: 16
packs: 2
...
garbage: 0
size-garbage: 0
delta: 7972c09 bytes 7 base 94510b4
```

## Часть 6. Адресация объектов

```bash
git rev-parse HEAD 'HEAD~1' 'HEAD^{tree}' HEAD:big.txt      # commit, parent, tree, blob
git cat-file -p HEAD:price.cfg
git log --oneline 'HEAD@{1}' -1
git rev-list --count HEAD
git fsck --full && echo "repository is consistent"
```

```text
de3396d0ca95a6487531d6da31aad571b2218be7
3eaf7a1799b1841bd96a22f36402e75348d24162
d3ac1803abaa5e9f86efdeb0cbac491f69be737e
94510b456f2ee6664681ce79651f36f4e63ac5e9
price=100
3eaf7a1 Big file
4
dangling blob ce013625030ba8dba906f756967f9e9ca394464a
repository is consistent
```

## Убрать за собой

```bash
cd ~ && rm -rf /tmp/git-practice-11
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
