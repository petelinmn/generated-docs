---
title: "Внутреннее устройство: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Внутреннее устройство: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши у вас будут другими, но у одинакового содержимого хеш всегда одинаков.

## Объект: хеш от содержимого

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

- `git hash-object` считает идентификатор; `-w` ещё и записывает объект в `.git/objects`.
- Хеш — SHA-1 от строки `blob 6\0hello\n`: тип, размер, нулевой байт, содержимое. Поэтому одинаковые файлы в любом репозитории имеют один и тот же хеш.
- Файл лежит в `.git/objects/ce/0136…`: первые два символа — каталог.
- `git cat-file -t` — тип, `-p` — содержимое, `-s` — размер.

## Четыре вида объектов

| Объект | Что хранит |
|---|---|
| `blob` | содержимое файла (без имени!) |
| `tree` | список записей: режим, тип, хеш, имя |
| `commit` | хеш дерева, родители, автор, коммиттер, сообщение |
| `tag` | аннотированный тег: объект, имя, автор, сообщение |

```mermaid
flowchart LR
    C2[commit 2] --> T2[tree]
    C2 --> C1[commit 1]
    C1 --> T1[tree]
    T2 --> B1[blob a]
    T2 --> B2[blob b]
    T1 --> B1
```

Имя файла живёт в `tree`, а не в `blob`. Поэтому одинаковое содержимое под разными именами — один blob:

```console
$ git ls-tree HEAD
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
040000 tree 943fcef4d43415a41e23c6ae0c4989066e51fa87	src
$ git ls-tree -r HEAD                              # src/a.py and src/lib/b.py have the same content
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/a.py
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/lib/b.py
```

`src/a.py` и `src/lib/b.py` ссылаются на один и тот же хеш.

## Ссылки

```console
$ cat .git/refs/heads/main                         # a branch is a file with one hash
e105049bda8803e12cc5868c475f9edbaea722a4
$ cat .git/HEAD                                    # HEAD points at a branch
ref: refs/heads/main
$ git symbolic-ref HEAD
refs/heads/main
```

Ветка — это файл `.git/refs/heads/имя` с хешем коммита. `HEAD` обычно содержит `ref: refs/heads/main`, то есть «я на ветке main». Новый коммит записывает новый хеш в файл ветки — вот и всё «движение ветки».

## Неизменность

Объект нельзя изменить: любое изменение даёт другой хеш и, значит, другой объект. Коммит хранит хеши родителей, поэтому изменение любого старого коммита меняет хеши всех потомков. Так работают `rebase` и `commit --amend`: они создают **новые** объекты, а старые остаются, пока их не уберёт сборка мусора.

## Ошибки новичка

- ❌ Считать, что Git хранит «разницы» между версиями → ✅ он хранит снимки, а разницы вычисляет (и сжимает в pack).
- ❌ Думать, что ветка — это набор коммитов → ✅ ветка — указатель на один коммит.
- ❌ Ручной правкой `.git` чинить репозиторий → ✅ для этого есть `git update-ref`, `git symbolic-ref`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы Git](../01-basics/basics.ru.md)

## Источники

- [Pro Git: Git Objects](https://git-scm.com/book/en/v2/Git-Internals-Git-Objects)
- [Pro Git: Git References](https://git-scm.com/book/en/v2/Git-Internals-Git-References)
- [git-cat-file](https://git-scm.com/docs/git-cat-file)
- [git-hash-object](https://git-scm.com/docs/git-hash-object)
