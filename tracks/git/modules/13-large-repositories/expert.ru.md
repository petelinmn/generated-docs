---
title: "Большие репозитории: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Большие репозитории: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Частичный клон опирается на протокол v2: клиент отправляет серверу `filter` в запросе `fetch`, сервер собирает pack без исключённых объектов. Недостающие объекты клиент запрашивает по хешу у *promisor remote* («обещающего» remote); для них существует специальный pack с пометкой `.promisor`. Команды, обходящие объекты, должны уметь переживать отсутствие объектов; для диагностики есть `rev-list --missing=print`.

Поверхностный клон хранит список «границ» в `.git/shallow`: коммиты, у которых родители считаются отсутствующими.

## Справочник

### Способы клонирования

| Опция | Что скачивается | Типичный выигрыш |
|---|---|---|
| (по умолчанию) | всё | нет |
| `--depth N` | N последних коммитов | история |
| `--shallow-since=дата` | коммиты после даты | история |
| `--single-branch` | одна ветка | чужие ветки |
| `--filter=blob:none` | коммиты и деревья | содержимое файлов |
| `--filter=blob:limit=N` | без blob больше N | большие файлы |
| `--filter=tree:0` | только коммиты | деревья и файлы |
| `--sparse` | рабочий каталог — корень | рабочий каталог |
| `--no-checkout` | без рабочего каталога | время checkout |

### Команды sparse-checkout

| Команда | Действие |
|---|---|
| `init --cone` | включить режим cone |
| `set пути…` | заменить список |
| `add пути…` | дополнить |
| `list` | показать |
| `reapply` | применить правила заново |
| `disable` | вернуть полный каталог |

### Обслуживание

| Задача `maintenance` | Что делает |
|---|---|
| `gc` | полная сборка мусора |
| `commit-graph` | обновить граф коммитов |
| `prefetch` | скачать объекты в `refs/prefetch/` |
| `loose-objects` | упаковать рыхлые объекты |
| `incremental-repack` | объединять pack-файлы через multi-pack-index |
| `pack-refs` | упаковать ссылки |

## Подвохи

### Поверхностный клон и `blame`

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

В репозитории из одного коммита `git blame` припишет все строки этому коммиту, потому что предков нет.

### Частичный клон ходит в сеть незаметно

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

После клона без `checkout` объектов `blob` нет вообще. `git blame` или `git log -p` на большой истории будут скачивать их по одному и могут идти очень долго или падать без сети. Решение: `git fetch --refetch` или предзагрузка нужных путей.

### sparse-checkout не удаляет объекты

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

После `set svc/a` в рабочем каталоге 10 файлов, но объекты в `.git` остаются, если их скачали ранее.

### `incremental-repack` требует pack-файлов

Для `incremental-repack` нужен уже существующий pack: в пустом свежем репозитории задача завершилась ошибкой `no pack files to index`. Сначала выполните `git gc` (после него задача отработала и создала `multi-pack-index`).

### Мелкие размеры в тестовых репозиториях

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

В репозитории, где файлы не меняются, `--depth` не уменьшает размер. Оценивайте режимы на реальных данных.

## Компромиссы и альтернативы

| Режим | Плюс | Минус |
|---|---|---|
| Полный клон | всё доступно офлайн | долго и много места |
| `--depth` | быстро для CI | неполная история, ограничения слияния |
| `blob:none` | история цела, мало данных | сеть при чтении содержимого |
| `tree:0` | минимальный размер | много запросов к серверу |
| sparse-checkout | компактный рабочий каталог | не уменьшает историю |
| Несколько репозиториев вместо монорепо | независимость | сложнее общие изменения |

## Вопросы с собеседований

**1. Чем поверхностный клон отличается от частичного?**

<details><summary>Ответ</summary>

Поверхностный обрезает историю (`--depth`); частичный сохраняет всю историю, но не скачивает часть объектов (`--filter`) до момента, когда они понадобятся.

</details>

**2. Что значит *promisor remote*?**

<details><summary>Ответ</summary>

Remote, у которого можно докачать недостающие объекты по требованию.

</details>

**3. Когда `--depth 1` нежелателен?**

<details><summary>Ответ</summary>

Для разработки: нет истории для `log`, `blame`, поиска общего предка при слиянии.

</details>

**4. Как получить из поверхностного клона полный?**

<details><summary>Ответ</summary>

`git fetch --unshallow`.

</details>

**5. Что делает `git sparse-checkout set svc/a`?**

<details><summary>Ответ</summary>

Оставляет в рабочем каталоге только корневые файлы и папку `svc/a` (режим cone).

</details>

**6. Что хранит `commit-graph`?**

<details><summary>Ответ</summary>

Метаданные коммитов (родители, дата, поколение), ускоряя обход истории.

</details>

**7. Зачем `multi-pack-index`?**

<details><summary>Ответ</summary>

Единый индекс по нескольким pack-файлам, чтобы не складывать всё в один огромный pack.

</details>

**8. Почему большие бинарные файлы нельзя просто удалить из следующего коммита?**

<details><summary>Ответ</summary>

Они остаются в истории и в каждом клоне. Нужно переписывание истории (см. модуль 12) или хранение вне Git.

</details>

**9. Подвох: `git clone --filter=blob:none`, потом `git blame` без сети. Что будет?**

<details><summary>Ответ</summary>

Для старых версий файла `blame` потребует отсутствующие blob; без сети команда завершится ошибкой.

</details>

**10. Для чего `git maintenance start`?**

<details><summary>Ответ</summary>

Настраивает регулярное фоновое обслуживание (prefetch, commit-graph, repack и т. д.).

</details>

**11. Помогает ли sparse-checkout уменьшить размер `.git`?**

<details><summary>Ответ</summary>

Сам по себе нет; только в сочетании с частичным клоном объекты не скачиваются.

</details>

**12. Что лучше для CI — `--depth 1` или `blob:none`?**

<details><summary>Ответ</summary>

Чаще `--depth 1` (нужен только снимок). `blob:none` полезен, когда нужны история и `log`, но не все файлы.

</details>

## Шпаргалка

```bash
git clone --depth 1 URL
git clone --filter=blob:none URL
git clone --filter=blob:none --sparse URL
git sparse-checkout set путь
git fetch --unshallow
git rev-list --objects --all --missing=print
git commit-graph write --reachable
git maintenance start
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Удалённые репозитории](../03-remotes/expert.ru.md)

## Источники

- [Partial clone design](https://git-scm.com/docs/partial-clone)
- [git-rev-list: --missing](https://git-scm.com/docs/git-rev-list)
- [git-sparse-checkout](https://git-scm.com/docs/git-sparse-checkout)
- [gitformat-commit-graph](https://git-scm.com/docs/gitformat-commit-graph)
