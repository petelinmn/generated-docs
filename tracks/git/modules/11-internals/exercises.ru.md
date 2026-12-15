---
title: "Упражнения: Внутреннее устройство"
lang: ru
track: git
kind: module
doc: exercises
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Внутреннее устройство

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Хеш содержимого

**Задача:** вычислите хеш строки `hello` (с переводом строки) и убедитесь, что вручную `sha1sum` даёт тот же результат.

**Ожидаемый результат:** `ce013625030ba8dba906f756967f9e9ca394464a`.

<details><summary>Подсказка</summary>

Git хеширует `blob 6\0hello\n`.

</details>

<details><summary>Решение</summary>

```console
$ echo "hello" | git hash-object --stdin          # compute the id only
ce013625030ba8dba906f756967f9e9ca394464a
$ echo "hello" | git hash-object -w --stdin       # and store the object
ce013625030ba8dba906f756967f9e9ca394464a
$ git cat-file -t ce013625030ba8dba906f756967f9e9ca394464a
blob
$ git cat-file -p ce013625030ba8dba906f756967f9e9ca394464a
hello
$ git cat-file -s ce013625030ba8dba906f756967f9e9ca394464a
6
$ find .git/objects -type f | sed "s|.git/objects/||"
ce/013625030ba8dba906f756967f9e9ca394464a
$ printf "blob 6\0hello\n" | sha1sum              # the id is a hash of "type size\0content"
ce013625030ba8dba906f756967f9e9ca394464a  -
```

</details>

## 2. 🟡 Коммит руками

**Задача:** создайте коммит с одним файлом, не используя `git add` и `git commit`.

**Ожидаемый результат:** `git log --oneline` показывает коммит `first`.

<details><summary>Подсказка</summary>

Цепочка: blob → индекс → дерево → коммит → ветка.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🟡 Один blob на два файла

**Задача:** создайте два файла с одинаковым содержимым в разных каталогах и убедитесь, что blob один.

**Ожидаемый результат:** одинаковый хеш у обеих записей `ls-tree -r`.

<details><summary>Подсказка</summary>

`git ls-tree -r HEAD`.

</details>

<details><summary>Решение</summary>

```console
$ git ls-tree HEAD
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
040000 tree 943fcef4d43415a41e23c6ae0c4989066e51fa87	src
$ git ls-tree -r HEAD                              # src/a.py and src/lib/b.py have the same content
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/a.py
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/lib/b.py
```

</details>

## 4. 🔴 Аннотированный тег как объект

**Задача:** создайте аннотированный и лёгкий теги и определите тип объекта, на который указывает каждый.

**Ожидаемый результат:** `tag` и `commit`.

<details><summary>Подсказка</summary>

`git cat-file -t` и `git for-each-ref`.

</details>

<details><summary>Решение</summary>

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

</details>

## 5. 🔴 Измерить эффект gc

**Задача:** сделайте 20 коммитов, дописывая строку в большой файл, и сравните размер объектов до и после `gc`.

**Ожидаемый результат:** размер уменьшается на порядок, в pack есть дельты.

<details><summary>Подсказка</summary>

`du -sk .git/objects`, `git verify-pack -s`.

</details>

<details><summary>Решение</summary>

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

</details>
