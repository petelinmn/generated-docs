---
title: "Внутреннее устройство"
lang: ru
track: git
kind: module
doc: overview
slug: 11-internals
part: 3
levels: [1, 2, 3, 4]
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Внутреннее устройство

🌐 **Русский** · [English](overview.en.md)

> Модуль: из чего на самом деле состоит репозиторий Git: объекты, ссылки, индекс, pack-файлы.

## Коротко

Под удобными командами Git — простая модель: **база данных «ключ — значение»**, где ключ — хеш содержимого. В ней всего четыре вида объектов: `blob` (содержимое файла), `tree` (каталог), `commit` (снимок и родители) и `tag` (аннотированный тег). Ветки, теги и `HEAD` — всего лишь файлы со ссылкой на хеш. Понимание этой модели объясняет, почему коммиты неизменны, откуда берутся хеши и почему переименование «не хранится».

## Ключевые идеи

- Идентификатор объекта — хеш от `тип размер\0содержимое` (SHA-1; SHA-256 — для новых репозиториев).
- Одинаковое содержимое — один объект: дубликатов нет.
- `commit` указывает на `tree` и родителей; изменение чего-либо меняет хеш всей цепочки.
- Ветка — файл с одним хешем; `HEAD` — ссылка на ветку (или прямо на коммит).
- Объекты лежат «рыхлыми» файлами, а `git gc` упаковывает их в pack с дельта-сжатием.
- **Фарфор** (porcelain: `commit`, `merge`) строится на **сантехнике** (plumbing: `hash-object`, `write-tree`).
- Ничего не удаляется сразу: недостижимые объекты живут до сборки мусора.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Понять, почему Git ведёт себя именно так | эта модель |
| Посмотреть содержимое объекта | `git cat-file -p` |
| Скриптовая работа без побочных эффектов | plumbing: `rev-parse`, `ls-tree`, `for-each-ref` |
| Повседневная работа | porcelain, а не plumbing |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | blob, tree, commit, ссылки, `HEAD` |
| [2. Продвинутая теория](advanced.ru.md) | коммит вручную, теги, `packed-refs`, pack-файлы, индекс |
| [3. Экспертная теория](expert.ru.md) | справочник plumbing, формат объектов, SHA-256, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 11-internals level 5` |
| 6. Тесты | пока не созданы — `/learn git 11-internals level 6` |

## Связанные материалы

- Раньше: [01 · Основы Git](../01-basics/overview.ru.md), [09 · Восстановление и bisect](../09-recovery-and-bisect/overview.ru.md)
- Хеши и целостность: [Криптография: хеш-функции](../../../cryptography/overview.ru.md)
- Дальше: [12 · Переписывание истории](../12-rewriting-history/overview.ru.md)
- Gitlink в деле: [14 · Подмодули и subtree](../14-submodules-and-subtrees/overview.ru.md)
- Подлинность авторства: [15 · Подписи и безопасность](../15-signing-and-security/overview.ru.md)
