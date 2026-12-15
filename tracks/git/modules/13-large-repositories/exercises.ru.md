---
title: "Упражнения: Большие репозитории"
lang: ru
track: git
kind: module
doc: exercises
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Большие репозитории

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Поверхностный клон

**Задача:** клонируйте репозиторий с `--depth 1`, посчитайте коммиты, затем докачайте историю.

**Ожидаемый результат:** 1 коммит, затем 10.

<details><summary>Подсказка</summary>

`git rev-list --count HEAD`, `git fetch --unshallow`.

</details>

<details><summary>Решение</summary>

```console
$ git clone -q --depth 1 file:///tmp/srv shallow && cd shallow
$ git log --oneline
8cf111a c10
$ git rev-list --count HEAD
1
$ git rev-parse --is-shallow-repository
true
$ git fetch -q --unshallow                 # get the rest of the history
$ git rev-list --count HEAD
10
$ git rev-parse --is-shallow-repository
false
```

</details>

## 2. 🟡 Клон без файлов

**Задача:** сделайте клон `--filter=blob:none --no-checkout` и покажите, что объектов `blob` нет, а после `checkout` они появились.

**Ожидаемый результат:** сначала только `commit` и `tree`, затем и `blob`.

<details><summary>Подсказка</summary>

`git cat-file --batch-all-objects --batch-check='%(objecttype)'`.

</details>

<details><summary>Решение</summary>

```console
$ git clone -q --filter=blob:none --no-checkout file:///tmp/srv blobless && cd blobless
$ git config remote.origin.promisor
true
$ git config remote.origin.partialclonefilter
blob:none
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     10 commit
     50 tree
$ git checkout -q main                     # blobs of the current commit are fetched now
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     40 blob
     10 commit
     50 tree
```

</details>

## 3. 🟡 Один сервис из монорепозитория

**Задача:** клонируйте так, чтобы в рабочем каталоге оказалась только папка `svc/a`.

**Ожидаемый результат:** в рабочем каталоге 10 файлов.

<details><summary>Подсказка</summary>

`--sparse` и `sparse-checkout set`.

</details>

<details><summary>Решение</summary>

```console
$ git clone -q --filter=blob:none --sparse file:///tmp/srv sparse && cd sparse
$ ls                                       # cone mode: only files of the root
$ git sparse-checkout set svc/a
$ ls
svc
$ find . -path ./.git -prune -o -type f -print | wc -l
10
$ git sparse-checkout add docs
$ ls
docs
svc
$ git sparse-checkout disable
$ ls
docs
svc
```

</details>

## 4. 🔴 Сравнить режимы

**Задача:** измерьте размер `.git` для полного клона, `--depth 1`, `blob:none` и `tree:0`; объясните различия.

**Ожидаемый результат:** таблица размеров и объяснение, почему `--depth 1` не помог.

<details><summary>Подсказка</summary>

`du -sk x/.git`, `--no-checkout`.

</details>

<details><summary>Решение</summary>

```console
$ for m in "" "--depth 1" "--filter=blob:none" "--filter=tree:0"; do git clone -q --no-checkout $m file:///tmp/srv x; du -sk x/.git; rm -rf x; done
484	# full
484	# --depth 1 (every file already exists in the tip commit)
184	# --filter=blob:none
184	# --filter=tree:0
$ git clone -q --no-checkout --filter=tree:0 file:///tmp/srv x && cd x
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     10 commit
```

</details>

## 5. 🔴 Обслуживание

**Задача:** создайте граф коммитов и multi-pack-index.

**Ожидаемый результат:** файл `commit-graph` и `multi-pack-index` в каталогах `.git`.

<details><summary>Подсказка</summary>

Сначала `git gc`, затем `maintenance run --task=incremental-repack`.

</details>

<details><summary>Решение</summary>

```console
$ git commit-graph write --reachable
$ ls .git/objects/info
commit-graph
$ git gc -q                                # incremental-repack needs an existing pack
$ git maintenance run --task=incremental-repack
$ ls .git/objects/pack | sed 's/pack-[0-9a-f]*/pack-H/' | sort | uniq -c
      1 multi-pack-Hindex
      1 pack-H.idx
      1 pack-H.pack
      1 pack-H.rev
```

</details>
