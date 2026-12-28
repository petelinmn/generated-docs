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
updated: 2026-12-28
---

# Внутреннее устройство: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

До сих пор Git был набором команд. Чтобы понимать, почему `reset`, `rebase` и `reflog` работают именно так, полезно увидеть, из чего Git сделан: это хранилище объектов, адресуемых по содержимому, плюс файлы-указатели. Модуль опирается на [модуль 01](../01-basics/basics.ru.md) (три области) и [модуль 02](../02-branching-and-merging/basics.ru.md) (ветка как указатель). К концу модуля читатель умеет:

- объяснить, как хеш содержимого определяет объект;
- различать четыре вида объектов: blob, tree, commit, tag;
- прочитать ссылки: ветку, `HEAD`;
- собрать коммит командами низкого уровня и объяснить неизменяемость истории.

## Модель: склад с адресом по содержимому

В основе Git лежит **хранилище «ключ — значение»**, где ключ — хеш содержимого (SHA-1 или SHA-256 в новых репозиториях). Одинаковое содержимое всегда даёт одинаковый ключ, поэтому дубликаты не хранятся. Вокруг этого склада четыре вида **объектов**. **Blob** — содержимое файла (без имени). **Tree** — каталог: список записей «режим, тип, хеш, имя». **Commit** — снимок: ссылка на корневой tree, родители, автор, сообщение. **Tag** — аннотированная метка. Объекты неизменны, а «подвижные» вещи — ветки и `HEAD` — это **ссылки (refs)**: маленькие файлы с хешем. Аналогия: библиотека, где книги лежат по номеру, вычисленному из текста, а каталожная карточка («ветка») просто записывает номер.

```mermaid
flowchart LR
  REF["branch main (file)"] --> C2["commit 2"]
  C2 --> C1["commit 1"]
  C2 --> T2["tree"]
  T2 --> B1["blob a"]
  T2 --> B2["blob b"]
  C1 --> T1["tree"]
  T1 --> B1
```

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

## Сценарий: собрать коммит вручную

Команды `git add` и `git commit` — обёртки над несколькими низкоуровневыми. Если выполнить их шаги по одному, видно, из чего состоит история: blob, tree, commit и указатель ветки. Даты зафиксированы переменными окружения, поэтому хеши воспроизводимы.

```bash
export GIT_AUTHOR_DATE="2026-12-01T10:00:00+0000" GIT_COMMITTER_DATE="2026-12-01T10:00:00+0000"
git init -q shop && cd shop
echo "--- 1. a blob: the content of a file, stored by hash"
BLOB=$(echo "price=100" | git hash-object -w --stdin)
echo $BLOB
echo "--- 2. put it into the index under a name, then write a tree"
git update-index --add --cacheinfo 100644,$BLOB,price.cfg
TREE=$(git write-tree)
git cat-file -p $TREE
echo "--- 3. a commit points to the tree"
COMMIT=$(echo "Initial commit by hand" | git commit-tree $TREE)
git cat-file -p $COMMIT
echo "--- 4. a branch is a file with the hash"
git update-ref refs/heads/main $COMMIT
git symbolic-ref HEAD refs/heads/main
cat .git/refs/heads/main
git log --oneline
git status --short
echo "--- the file is missing on disk: only objects were written; restore it from the index"
git restore price.cfg
git status --short
cat price.cfg
echo "--- the same content, the same blob: a second name costs nothing"
cp price.cfg price-copy.cfg && git add price-copy.cfg
git ls-files -s
```

```text
--- 1. a blob: the content of a file, stored by hash
e7efc25f1ba112d646dda41e6fa0190f4a087437
--- 2. put it into the index under a name, then write a tree
100644 blob e7efc25f1ba112d646dda41e6fa0190f4a087437	price.cfg
--- 3. a commit points to the tree
tree bfa537eac113baccaf10bab1c6534634ece42a97
author Ann Dev <ann@example.com> 1796119200 +0000
committer Ann Dev <ann@example.com> 1796119200 +0000

Initial commit by hand
--- 4. a branch is a file with the hash
d2429618c411ddd8eec7e710fb79d0b02a3a1e84
d242961 Initial commit by hand
 D price.cfg
--- the file is missing on disk: only objects were written; restore it from the index
price=100
--- the same content, the same blob: a second name costs nothing
100644 e7efc25f1ba112d646dda41e6fa0190f4a087437 0	price-copy.cfg
100644 e7efc25f1ba112d646dda41e6fa0190f4a087437 0	price.cfg
```

### Разбор

- `git hash-object -w` кладёт содержимое в `.git/objects` и возвращает хеш: это blob без имени.
- `git update-index --add --cacheinfo` вписывает в индекс запись «режим 100644, этот blob, имя `price.cfg`», а `git write-tree` превращает индекс в объект tree: список записей «режим, тип, хеш, имя».
- `git commit-tree` создаёт коммит: ссылка на tree, автор, сообщение. Родителя нет, поэтому это корневой коммит.
- Ветка `main` — файл `.git/refs/heads/main` с хешем коммита; `git update-ref` его записывает, а `git symbolic-ref HEAD` направляет `HEAD` на ветку. После этого обычные `git log` и `git status` работают как с любым репозиторием; `status` показывает ` D price.cfg`, потому что на диск ничего не записывалось, только объекты, и `git restore` берёт файл из индекса.
- Файл `price-copy.cfg` с тем же содержимым получает тот же хеш blob: две записи в индексе, один объект. Поэтому Git не тратит место на дубликаты.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| понять, почему `rebase` меняет хеши | модель объектов | заучивать команды |
| восстановить повреждённый репозиторий | `git fsck`, `git update-ref` | править `.git` вручную |
| скрипты и инструменты поверх Git | низкоуровневые команды (`cat-file`, `ls-tree`, `rev-parse`) | разбор вывода `git log` |
| узнать, есть ли такой файл в истории | хеш содержимого (`git hash-object`) | сравнение по имени |
| повседневная работа | обычные команды (`add`, `commit`) | plumbing (избыточно) |

Сравнение с аналогами: Многие системы (SVN, Perforce) хранят изменения как последовательность различий между версиями. Git хранит снимки и вычисляет различия, а адресация по содержимому даёт дедупликацию и проверку целостности. Похожая идея — в Docker-слоях и в IPFS. Плата: история неизменна, поэтому «исправление» коммита создаёт новые объекты (`amend`, `rebase`). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему два файла с одинаковым содержимым в разных каталогах не занимают в репозитории двойное место?
2. Что хранится в файле `.git/refs/heads/main`?
3. Почему изменение старого коммита меняет хеши всех последующих?

<details>
<summary>Ответы</summary>

1. Содержимое одинаково, значит, хеш blob одинаков и объект один; имена хранятся в tree, а не в blob.
2. Хеш коммита, на который указывает ветка (40 шестнадцатеричных символов). «Перемещение ветки» — перезапись этого файла.
3. Коммит содержит хеш родителя; изменённый родитель получает новый хеш, поэтому хеш потомка, включающий его, тоже меняется — вся цепочка.

</details>

## Ошибки новичка

- ❌ Считать, что Git хранит «разницы» между версиями → ✅ он хранит снимки, а разницы вычисляет (и сжимает в pack).
- ❌ Думать, что ветка — это набор коммитов → ✅ ветка — указатель на один коммит.
- ❌ Ручной правкой `.git` чинить репозиторий → ✅ для этого есть `git update-ref`, `git symbolic-ref`.

## Итоги

- Git — хранилище объектов, адресуемых по хешу содержимого; одинаковое содержимое — один объект.
- Четыре вида объектов: blob (содержимое), tree (каталог), commit (снимок), tag (метка).
- Имя файла хранится в tree, а не в blob.
- Ветка и `HEAD` — файлы-ссылки; создание коммита записывает новый хеш в файл ветки.
- Объекты неизменны: `amend` и `rebase` создают новые объекты, старые остаются до сборки мусора.

**Дальше:** как переписывать историю целиком: изменение автора, удаление файла из всех коммитов — в [модуле 12](../12-rewriting-history/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы Git](../01-basics/basics.ru.md)

## Источники

- [Pro Git: Git Objects](https://git-scm.com/book/en/v2/Git-Internals-Git-Objects)
- [Pro Git: Git References](https://git-scm.com/book/en/v2/Git-Internals-Git-References)
- [git-cat-file](https://git-scm.com/docs/git-cat-file)
- [git-hash-object](https://git-scm.com/docs/git-hash-object)
