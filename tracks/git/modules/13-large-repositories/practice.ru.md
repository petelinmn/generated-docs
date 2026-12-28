---
title: "Практикум: большие репозитории"
lang: ru
track: git
kind: module
doc: practice
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Практикум: большие репозитории

🌐 **Русский** · [English](practice.en.md)

Неполные клоны (shallow, blobless, sparse), сравнение размеров, обслуживание и Git LFS. Сервер — соседняя папка по протоколу `file://`. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Настройки Git берутся из временного файла, поэтому ваш глобальный конфиг не меняется. Переменные действуют до закрытия терминала.

```bash
git --version
mkdir /tmp/git-practice-13 && cd /tmp/git-practice-13   # a new, empty folder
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

## Часть 1. Репозиторий-образец

```bash
git init -q big && cd big
mkdir -p svc/a svc/b docs
for i in $(seq 1 10); do
  head -c 200000 /dev/urandom > svc/a/data.bin
  echo "note $i" >> docs/notes.txt
  echo "b $i" > svc/b/b.txt
  git add . && git commit -qm "Commit $i"
done
git config uploadpack.allowFilter true           # the "server" must allow filters
cd ..
ROOT=$(pwd -W 2>/dev/null || pwd); SRC="file://$ROOT/big"
```

## Часть 2. Shallow

```bash
git clone -q --depth 1 "$SRC" shallow
git -C shallow rev-list --count HEAD
git -C shallow rev-parse --is-shallow-repository
git -C shallow fetch -q --unshallow
git -C shallow rev-list --count HEAD
```

```text
1
true
10
```

## Часть 3. Blobless

```bash
git clone -q --filter=blob:none --no-checkout "$SRC" blobless
git -C blobless config remote.origin.partialclonefilter
git -C blobless cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
git -C blobless checkout -q main                 # blobs of the current commit are fetched now
git -C blobless cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
```

```text
blob:none
warning: This repository uses promisor remotes. Some objects may not be loaded.
     10 commit
     50 tree
warning: This repository uses promisor remotes. Some objects may not be loaded.
      3 blob
     10 commit
     50 tree
```

## Часть 4. Sparse checkout

```bash
git clone -q --filter=blob:none --sparse "$SRC" sparse && cd sparse
ls                                               # only the files of the root
git sparse-checkout set docs
find . -path ./.git -prune -o -type f -print
git sparse-checkout add svc/b
find . -path ./.git -prune -o -type f -print
git sparse-checkout disable
find . -path ./.git -prune -o -type f -print | wc -l
cd ..
```

```text
./docs/notes.txt
./docs/notes.txt
./svc/b/b.txt
3
```

## Часть 5. Сравнение размеров

```bash
git clone -q "$SRC" full
git clone -q --depth 1 "$SRC" shallow1
git clone -q --filter=blob:none --no-checkout "$SRC" blobless1
for c in full shallow1 blobless1; do
  printf '%-10s %6s KB  %3s commits\n' $c $(du -sk $c/.git | cut -f1) $(git -C $c rev-list --count HEAD)
done
```

```text
full         2037 KB   10 commits
shallow1      274 KB    1 commits
blobless1      85 KB   10 commits
```

## Часть 6. Обслуживание

```bash
cd big
git count-objects -vH
git maintenance run --task=gc
git commit-graph write --reachable
git count-objects -vH
cd ..
```

```text
count: 90
size: 1.91 MiB
in-pack: 0
packs: 0
size-pack: 0 bytes
prune-packable: 0
garbage: 0
size-garbage: 0 bytes
count: 0
size: 0 bytes
in-pack: 90
packs: 1
size-pack: 1.92 MiB
prune-packable: 0
garbage: 0
size-garbage: 0 bytes
```

## Часть 7. Большие файлы: Git LFS

```bash
git init -q media && cd media
git lfs install --local                          # hooks and filters for this repository only
git lfs track '*.bin'
head -c 1000000 /dev/urandom > video.bin
git add . && git commit -qm "Add video"
git cat-file -p HEAD:video.bin                   # Git stores a small pointer
git cat-file -s HEAD:video.bin
git lfs ls-files
```

```text
Updated Git hooks.
Git LFS initialized.
Tracking "*.bin"
version https://git-lfs.github.com/spec/v1
oid sha256:<id>
size 1000000
132
490592b107 * video.bin
```

## Убрать за собой

```bash
cd ~ && rm -rf /tmp/git-practice-13
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
