---
title: "Большие репозитории"
lang: ru
track: git
kind: module
doc: overview
slug: 13-large-repositories
part: 3
levels: [1, 2, 3, 4]
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Большие репозитории

🌐 **Русский** · [English](overview.en.md)

> Модуль: как работать с репозиториями, которые весят гигабайты и содержат миллионы файлов: частичные и поверхностные клоны, sparse-checkout, обслуживание, большие файлы.

## Коротко

Обычный `git clone` скачивает всю историю и все версии всех файлов. На больших репозиториях и монорепозиториях это долго и места требует много. Git умеет брать только нужное: **поверхностный клон** (`--depth`) — только последние коммиты, **частичный клон** (`--filter`) — без части объектов (их докачивают по требованию), **sparse-checkout** — только нужные каталоги в рабочем каталоге. А регулярное обслуживание (`maintenance`) ускоряет локальные команды.

## Ключевые идеи

- `--depth N` обрезает историю; `--filter=blob:none` оставляет всю историю, но не скачивает содержимое файлов заранее.
- Частичный клон помечает remote как *promisor*: недостающие объекты докачиваются автоматически.
- `sparse-checkout` ограничивает рабочий каталог; вместе с `--filter` даёт «скачивает и показывает только свой сервис».
- Файловый монитор, граф коммитов и multi-pack-index ускоряют `status`, `log` и поиск объектов.
- Большие бинарные файлы хранят вне истории (Git LFS и аналоги), иначе репозиторий растёт навсегда.
- Выбор режима — компромисс между размером, скоростью и тем, что доступно без сети.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Режим |
|---|---|
| CI, нужен только последний снимок | `--depth 1` |
| Разработка с полной историей, но тяжёлыми файлами | `--filter=blob:none` |
| Монорепозиторий, нужен один сервис | `--filter=blob:none` + `--sparse` |
| Нужна `blame`/`log` по всей истории офлайн | полный клон |
| Огромные бинарные файлы | LFS или внешнее хранилище |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | поверхностный и частичный клоны, sparse-checkout |
| [2. Продвинутая теория](advanced.ru.md) | сравнение размеров, обслуживание, граф коммитов, большие файлы, монорепозитории |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 13-large-repositories level 5` |
| 6. Тесты | пока не созданы — `/learn git 13-large-repositories level 6` |

## Связанные материалы

- Раньше: [03 · Удалённые репозитории](../03-remotes/overview.ru.md), [11 · Внутреннее устройство](../11-internals/overview.ru.md), [12 · Переписывание истории](../12-rewriting-history/overview.ru.md)
- Монорепозитории и CI: [CI/CD: рабочие процессы Git](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Зависимости внутри репозитория: [14 · Подмодули и subtree](../14-submodules-and-subtrees/overview.ru.md)
