---
title: "Большие репозитории: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Большие репозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Репозиторий из [модуля 01](../01-basics/basics.ru.md) со временем растёт: десятилетия истории, бинарные файлы, монорепозиторий на сотни проектов. Полный клон занимает много времени и места, хотя часто нужен только последний снимок или одна папка. К концу модуля читатель умеет:

- делать поверхностный клон (`--depth`) и догружать историю;
- делать частичный клон (`--filter=blob:none`) и объяснять, откуда подгружаются данные;
- ограничивать рабочее дерево папками через `sparse-checkout`;
- выбирать вариант под CI, разработку и монорепозиторий.

## Модель: что именно скачивать

У клона три измерения: **глубина истории** (сколько коммитов), **содержимое** (деревья и блобы) и **рабочее дерево** (какие файлы лежат на диске). Каждое можно ограничить отдельно. **Поверхностный клон (shallow)** обрезает по глубине: нет старой истории. **Частичный клон (partial)** оставляет всю историю, но не скачивает объекты, которые «обещает» (promisor) подгрузить с сервера по требованию. **Sparse-checkout** не уменьшает базу объектов, а лишь выбирает, какие файлы развернуть на диске; вместе с частичным клоном даёт и экономию скачивания. Аналогия: библиотека. Можно взять только свежий выпуск журнала (shallow), каталог без самих книг (partial) или одну полку (sparse).

```mermaid
flowchart LR
  F["full clone: all commits, trees, blobs, all files"]
  F --> S["--depth: fewer commits"]
  F --> P["--filter=blob:none: no blobs until needed"]
  F --> R["sparse-checkout: fewer files on disk"]
```

## Поверхностный клон

`--depth N` скачивает только последние N коммитов:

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

- `log` видит один коммит, `rev-list --count` — 1.
- `git fetch --unshallow` докачивает остальную историю.
- Ограничения: нельзя клонировать из такого репозитория по умолчанию «как из полного», `blame` и `merge-base` работают неполно.

Подходит для CI: нужен последний снимок, история не нужна.

## Частичный клон

`--filter=blob:none` скачивает все коммиты и деревья, но не содержимое файлов:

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

- Remote получает пометку `promisor`, фильтр запоминается.
- Команды, которым нужен отсутствующий объект (`checkout`, `show`, `blame`), докачивают его автоматически.
- История и `log` работают без сети, пока не нужно содержимое.

Другие фильтры: `tree:0` (даже деревья докачиваются, только коммиты), `blob:limit=1k` (без больших файлов).

## sparse-checkout

Ограничивает рабочий каталог несколькими папками:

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

- `--sparse` включает «cone»-режим: в каталоге только файлы корня.
- `set`, `add`, `disable` управляют списком папок.
- Вместе с `--filter=blob:none` скачиваются только файлы выбранных папок.

## Сценарий: сколько стоит каждый вид клона

Репозиторий из 20 коммитов, в каждом из которых заменяется бинарный файл `svc/data.bin` размером 200 КБ; рядом лежит маленький `docs/notes.txt`. Четыре клона одного репозитория показывают, чем они отличаются. Для частичного клона сервер должен разрешать фильтры (`uploadpack.allowFilter`); крупные хостинги включают это сами. Размеры на другой машине будут немного отличаться.

```bash
git init -q big && cd big
mkdir svc docs
for i in $(seq 1 20); do
  head -c 200000 /dev/urandom > svc/data.bin
  echo "note $i" >> docs/notes.txt
  git add . && git commit -qm "Commit $i"
done
cd ..
git -C big config uploadpack.allowFilter true   # the "server" must allow filters
ROOT=$(pwd -W 2>/dev/null || pwd)
SRC="file://$ROOT/big"
size() { du -sk "$1/.git" | cut -f1; }
git clone -q "$SRC" full
git clone -q --depth 1 "$SRC" shallow
git clone -q --filter=blob:none --no-checkout "$SRC" blobless
git clone -q --filter=blob:none --sparse "$SRC" sparse && git -C sparse sparse-checkout set docs
echo "clone      .git KB  commits  files in the working tree"
for c in full shallow blobless sparse; do
  printf "%-10s %7s  %7s  %s\n" $c $(size $c) $(git -C $c rev-list --count HEAD) $(find $c -path $c/.git -prune -o -type f -print | wc -l)
done
```

```text
clone      .git KB  commits  files in the working tree
full          4000       20  2
shallow        274        1  2
blobless        85       20  0
sparse          94       20  1
```

### Разбор

- Полный клон скачивает все 20 версий файла: примерно 4 МБ в `.git` (20 × 200 КБ несжимаемых случайных данных).
- `--depth 1` берёт только последний коммит: один коммит в истории и одна версия файла (около 270 КБ), но истории нет, а `blame` и поиск по старым коммитам не работают.
- `--filter=blob:none` скачивает все коммиты и деревья, но не содержимое файлов: история полная (20 коммитов), `.git` около 85 КБ, а файлов в рабочем дереве нет (`--no-checkout`). Содержимое подгружается по требованию при `checkout` или `show`.
- `--sparse` вместе с `sparse-checkout set docs` оставляет в рабочем дереве один файл из каталога `docs` и докачивает только нужные блобы: около 94 КБ.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сборка в CI нужен только последний снимок | `--depth 1` | полный клон |
| ежедневная разработка в большом репозитории | `--filter=blob:none` | `--depth` (нет истории) |
| монорепозиторий, нужна одна подсистема | `--filter=blob:none --sparse` + `sparse-checkout set path` | полный клон |
| нужны `blame`, поиск по истории | полный или частичный клон | поверхностный клон |
| огромные бинарные файлы в истории | частичный клон; Git LFS | полный клон |

Сравнение с аналогами: Поверхностный клон дёшев, но ломает работу с историей; частичный сохраняет историю и экономит место, но требует сети при первом обращении к содержимому и поддержки фильтров сервером. Альтернатива для больших бинарных файлов — Git LFS (хранит указатели в Git, а содержимое отдельно). Для монорепозиториев используют также `git sparse-checkout` вместе со `scalar`. Подробнее — в [продвинутой теории](advanced.ru.md); основы работы с серверами — в [модуле 03](../03-remotes/basics.ru.md).

## Попробуйте сами

1. Почему `git blame` плохо работает в клоне с `--depth 1`?
2. Что произойдёт, если в частичном клоне выполнить `git show` для старого коммита без сети?
3. Уменьшает ли `sparse-checkout` размер `.git` без `--filter`?

<details>
<summary>Ответы</summary>

1. В клоне нет предков коммитов, поэтому не из чего определить автора строк до последнего коммита; `git fetch --unshallow` догружает историю.
2. Git попытается подгрузить недостающий blob с сервера и выдаст ошибку, если сервера нет: promisor-объекты нельзя получить локально.
3. Нет: все объекты остаются в `.git`, ограничивается только набор файлов на диске. Размер `.git` уменьшает фильтр `--filter=blob:none`.

</details>

## Ошибки новичка

- ❌ `--depth 1` в рабочей машине разработчика, потом удивление, что `git log` короткий → ✅ для разработки используйте `--filter=blob:none`.
- ❌ Ждать, что `git clone --filter` работает на любом сервере → ✅ сервер должен разрешать фильтры.
- ❌ Думать, что sparse-checkout уменьшает `.git` → ✅ он уменьшает только рабочий каталог; объекты не скачиваются лишь вместе с `--filter`.

## Итоги

- `--depth N` скачивает только N последних коммитов; `git fetch --unshallow` догружает остальное.
- `--filter=blob:none` оставляет всю историю, а содержимое файлов подгружает по требованию.
- `sparse-checkout set path` ограничивает файлы на диске; экономия скачивания появляется вместе с фильтром.
- CI обычно использует `--depth 1`, разработка — частичный клон.
- Для больших бинарных файлов подходит Git LFS.

**Дальше:** как подключать внешние проекты внутрь репозитория — подмодули и поддеревья — в [модуле 14](../14-submodules-and-subtrees/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Удалённые репозитории](../03-remotes/basics.ru.md)

## Источники

- [git-clone: --depth, --filter, --sparse](https://git-scm.com/docs/git-clone)
- [git-sparse-checkout](https://git-scm.com/docs/git-sparse-checkout)
- [Partial clone](https://git-scm.com/docs/partial-clone)
- [Pro Git: Git Tools — Bundling](https://git-scm.com/book/en/v2/Git-Tools-Bundling)
