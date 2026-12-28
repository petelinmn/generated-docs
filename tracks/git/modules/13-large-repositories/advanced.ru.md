---
title: "Большие репозитории: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Большие репозитории: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Сравнение размеров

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

В этом тестовом репозитории (10 коммитов, в каждом добавляется новый файл) `--depth 1` не экономит, потому что все файлы существуют и в последнем коммите. Выигрыш `--depth` виден, когда файлы меняются и накапливают версии. `--filter=blob:none` исключает содержимое файлов (184 КБ вместо 484 КБ), а `tree:0` оставляет только коммиты.

## Обслуживание

Большой репозиторий замедляют не только объекты, но и их организация: десятки pack-файлов, обход истории. Для этого есть граф коммитов и multi-pack-index:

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

- `commit-graph` — файл с метаданными коммитов (родители, даты): ускоряет `log`, `merge-base`, `--contains`.
- `multi-pack-index` — общий индекс по нескольким pack-файлам.
- `git maintenance run --task=…` запускает задачи по отдельности; `git maintenance start` настраивает фоновый запуск по расписанию.

Стратегия `maintenance.strategy=incremental` включает набор лёгких задач вместо тяжёлого `gc`.

## Большие файлы

Каждая версия большого бинарника навсегда остаётся в истории. Варианты:

| Подход | Как работает | Минус |
|---|---|---|
| Git LFS | в репозитории указатель, файл — на отдельном сервере | нужен сервер и клиент |
| Внешнее хранилище (S3, артефакты) | в Git только ссылка или хеш | вручную согласовывать версии |
| Частичный клон `blob:limit=…` | большие файлы скачиваются по требованию | зависит от сервера |

> ⚠️ Проверить: Git LFS в лабораторном образе не установлен, поэтому его команды (`git lfs track`, `git lfs install`) здесь не запускались; сверьтесь с документацией Git LFS.

## Монорепозитории

- Разделяйте владение каталогами (CODEOWNERS), чтобы изменения не пересекались.
- Комбинируйте `--filter=blob:none` и `sparse-checkout` для разработчиков, а `--depth 1` — для CI.
- Включайте файловый монитор (`core.fsmonitor`) и untracked cache: они ускоряют `git status`.

> ⚠️ Проверить: влияние `core.fsmonitor` на скорость в этой лаборатории не измерялось; сверьтесь с документацией `git-config` и `git-fsmonitor--daemon`.

## Лучшие практики

- Для CI — `--depth 1`; для разработки — `--filter=blob:none`.
- Не коммитьте артефакты сборки и большие бинарные файлы; если уже закоммитили — см. [12 · Переписывание истории](../12-rewriting-history/basics.ru.md).
- Запустите `git maintenance start` на машинах разработчиков.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [11 · Внутреннее устройство](../11-internals/advanced.ru.md)

## Источники

- [git-maintenance](https://git-scm.com/docs/git-maintenance)
- [git-commit-graph](https://git-scm.com/docs/git-commit-graph)
- [git-multi-pack-index](https://git-scm.com/docs/git-multi-pack-index)
- [Git LFS](https://git-lfs.com/)
- [git-fsmonitor--daemon](https://git-scm.com/docs/git-fsmonitor--daemon)
