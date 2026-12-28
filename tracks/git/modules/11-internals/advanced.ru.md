---
title: "Внутреннее устройство: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Внутреннее устройство: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Коммит вручную

Команды `commit`, `add` и `branch` можно воспроизвести сантехникой:

```console
$ git update-index --add --cacheinfo 100644,ce013625030ba8dba906f756967f9e9ca394464a,hello.txt
$ git ls-files -s
100644 ce013625030ba8dba906f756967f9e9ca394464a 0	hello.txt
$ git write-tree                                   # the index becomes a tree object
aaa96ced2d9a1c8e72c56b253a0e2fe78393feb7
$ git cat-file -p aaa96ce
100644 blob ce013625030ba8dba906f756967f9e9ca394464a	hello.txt
$ echo "first" | git commit-tree aaa96ce           # a commit with that tree
e105049bda8803e12cc5868c475f9edbaea722a4
$ git cat-file -p e105049
tree aaa96ced2d9a1c8e72c56b253a0e2fe78393feb7
author Ann <ann@example.com> 1796896800 +0000
committer Ann <ann@example.com> 1796896800 +0000

first
$ git update-ref refs/heads/main e105049bda8803e12cc5868c475f9edbaea722a4
$ git log --oneline
e105049 first
```

Последовательность: `update-index` кладёт blob в индекс, `write-tree` превращает индекс в дерево, `commit-tree` создаёт коммит с этим деревом, `update-ref` двигает ветку. Именно это делает `git commit`.

## Теги

```console
$ git tag -a v1 -m "Release 1"
$ git tag light
$ git cat-file -t v1                               # an annotated tag is an object
tag
$ git cat-file -p v1
object 73537395b244e15fd763821d88bc02b56ea7d153
type commit
tag v1
tagger Ann <ann@example.com> 1796896800 +0000

Release 1
$ git cat-file -t light                            # a lightweight tag is just a reference
commit
$ git for-each-ref --format="%(refname) %(objecttype)"
refs/heads/main commit
refs/tags/light commit
refs/tags/v1 tag
```

Аннотированный тег — отдельный объект (`tag`) с автором, датой и сообщением, он ссылается на коммит. Лёгкий тег — просто ссылка `refs/tags/имя` на коммит. `refs/tags/v1^{}` разворачивает аннотированный тег до коммита.

## Ссылки и packed-refs

```console
$ ls .git/refs/heads .git/refs/tags
.git/refs/heads:
main

.git/refs/tags:
light
v1
$ git pack-refs --all
$ ls .git/refs/heads | wc -l
0
$ cat .git/packed-refs
# pack-refs with: peeled fully-peeled sorted
73537395b244e15fd763821d88bc02b56ea7d153 refs/heads/main
73537395b244e15fd763821d88bc02b56ea7d153 refs/tags/light
f185b5bdafa55bb1acfd81d1a27abf8054d4b7c6 refs/tags/v1
^73537395b244e15fd763821d88bc02b56ea7d153
```

Тысячи веток и тегов дали бы тысячи мелких файлов, поэтому `git pack-refs` (его вызывает `gc`) собирает их в один `.git/packed-refs`. Строка `^…` — коммит, на который ссылается аннотированный тег. Git сначала смотрит файл-ссылку, затем `packed-refs`.

## Pack-файлы и дельты

```console
$ seq 1 500 > big.txt                                # 20 commits, each appends one line
$ git count-objects -v | head -4                     # 60 loose objects
count: 60
size: 240
in-pack: 0
packs: 0
$ du -sk .git/objects | cut -f1
472
$ git gc -q
$ git count-objects -v | head -4
count: 0
size: 0
in-pack: 60
packs: 1
$ du -sk .git/objects | cut -f1                      # loose objects became deltas
36
$ git verify-pack -s .git/objects/pack/*.idx
non delta: 41 objects
chain length = 1: 19 objects
.git/objects/pack/pack-31576f0f2d9637fe6c50742fc267bcbe8f1feeef.pack: ok
```

20 коммитов, в каждом дописана одна строка. Рыхлые объекты занимали 472 КБ на диске, после `gc` — 36 КБ: версии одного файла хранятся как **дельты** относительно друг друга (`chain length = 1: 19 objects`). Pack состоит из `.pack` (объекты) и `.idx` (индекс для быстрого поиска). `git gc` запускается автоматически, когда рыхлых объектов становится много.

## Индекс

Индекс (`.git/index`) — бинарный файл: отсортированный список путей с режимом, хешем blob и метаданными файла (время, размер) для быстрого сравнения. `git ls-files -s` его печатает:

```console
$ git ls-files --stage -- c.txt
100644 e45c9c2666d44e0327c1f9c239a74c508336053e 0	c.txt
```

Число `0` — стадия: при конфликте у пути появляются записи со стадиями 1 (общий предок), 2 (наша) и 3 (их).

## Адресация объектов

```console
$ git rev-parse HEAD HEAD^{tree} HEAD~1
0100cef6a088c0c9e86668cad23ec4fd1a8aa950
14ac4437e673e262b15158680a13e529f947ac52
35d79fa4af82f83c8599643b7b48016201119663
$ git cat-file --batch-check <<< "HEAD"
0100cef6a088c0c9e86668cad23ec4fd1a8aa950 commit 197
$ git cat-file -p HEAD
tree 14ac4437e673e262b15158680a13e529f947ac52
parent 35d79fa4af82f83c8599643b7b48016201119663
author Ann <ann@example.com> 1796896800 +0000
committer Ann <ann@example.com> 1796896800 +0000

Big 40
```

`rev-parse` переводит любое выражение ревизии в хеш; `HEAD^{tree}` — дерево коммита; короткий хеш допустим, пока однозначен.

## Лучшие практики

- Не правьте `.git` руками: используйте `update-ref`, `symbolic-ref`.
- Для скриптов предпочитайте plumbing: его вывод стабилен, у porcelain он меняется.
- Не создавайте огромных файлов без нужды: они навсегда в истории (см. модули о больших репозиториях).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Восстановление и bisect](../09-recovery-and-bisect/advanced.ru.md)

## Источники

- [Pro Git: Packfiles](https://git-scm.com/book/en/v2/Git-Internals-Packfiles)
- [git-pack-refs](https://git-scm.com/docs/git-pack-refs)
- [git-verify-pack](https://git-scm.com/docs/git-verify-pack)
- [gitformat-index](https://git-scm.com/docs/gitformat-index)
