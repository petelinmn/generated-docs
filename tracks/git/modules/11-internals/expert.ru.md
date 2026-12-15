---
title: "Внутреннее устройство: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Внутреннее устройство: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

### Формат объекта

Рыхлый объект — файл `.git/objects/xx/yyyy…`, сжатый zlib. Содержимое до сжатия: `<тип> <размер>\0<данные>`. Идентификатор — хеш этого же потока. Для `tree` данные — последовательность записей `режим имя\0<двоичный хеш>`; для `commit` — текст с заголовками `tree`, `parent`, `author`, `committer`, пустая строка и сообщение.

Режимы записей дерева: `100644` — обычный файл, `100755` — исполняемый, `120000` — символьная ссылка, `040000` — каталог, `160000` — gitlink (подмодуль). Другие права Git не хранит.

### SHA-1 и SHA-256

Исторически идентификатор — SHA-1 (40 hex-символов). Репозиторий в формате SHA-256 создаёт `git init --object-format=sha256`; идентификаторы 64 символа и **несовместимы** с SHA-1: сети из таких репозиториев с обычными обмениваться без перехода нельзя.

```console
$ git init -q --object-format=sha256 r2 && cd r2
$ echo hello | git hash-object --stdin
2cf8d83d9ee29543b34a87727421fdecb7e3f3a183d337639025de576db9ebb4
$ git rev-parse --show-object-format
sha256
```

Git защищается от коллизий SHA-1 (реализация «SHA-1DC» обнаруживает известные атаки), но SHA-256 — долгосрочный путь.

### Pack-файлы

Pack содержит объекты, часть из которых — **дельты** (инструкции «взять фрагмент у базового объекта и дописать»). Git выбирает базу эвристически (похожие по имени и размеру объекты) — не обязательно предыдущую версию. Цепочки дельт ограничены глубиной (`pack.depth`, по умолчанию 50). `.idx` позволяет найти объект по хешу без чтения всего pack.

### Достижимость и сборка мусора

`git gc` = `repack` + `prune` + `pack-refs` + истечение reflog. Достижимым считается всё, до чего можно добраться от ссылок (ветки, теги, stash, reflog). Остальное удаляется после `gc.pruneExpire`.

## Справочник

### Plumbing-команды

| Команда | Действие |
|---|---|
| `hash-object [-w] [-t тип] [--stdin\|файл]` | вычислить (записать) объект |
| `cat-file -t\|-s\|-p\|-e <объект>` | тип, размер, содержимое, существование |
| `cat-file --batch`, `--batch-check` | потоковый вывод многих объектов |
| `ls-tree [-r] [-t] <дерево>` | содержимое дерева |
| `ls-files [-s] [--eol]` | файлы индекса |
| `update-index --add --cacheinfo` | записать в индекс |
| `write-tree`, `read-tree` | индекс ↔ дерево |
| `commit-tree <дерево> [-p родитель]` | создать коммит |
| `update-ref`, `symbolic-ref` | менять ссылки |
| `rev-parse`, `rev-list` | ревизии → хеши; обход |
| `for-each-ref`, `show-ref` | перечисление ссылок |
| `verify-pack`, `count-objects`, `fsck` | диагностика |
| `pack-objects`, `repack`, `prune`, `gc` | упаковка и очистка |

### Каталог .git

| Путь | Содержимое |
|---|---|
| `HEAD` | текущая ветка или хеш |
| `config` | настройки репозитория |
| `objects/` | рыхлые объекты и `pack/` |
| `refs/heads`, `refs/tags`, `refs/remotes` | ссылки; `packed-refs` — упакованные |
| `index` | индекс |
| `logs/` | reflog |
| `hooks/` | хуки |
| `info/exclude` | локальные исключения |
| `ORIG_HEAD`, `MERGE_HEAD`, `FETCH_HEAD`… | служебные ссылки операций |

## Подвохи

### Одинаковое содержимое — один объект, «пустая» папка не хранится

Git не хранит каталоги отдельно: пустой каталог в `tree` отсутствует. Для него кладут файл-заглушку (`.gitkeep`).

### Имя файла не часть blob

```console
$ git ls-tree HEAD
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
040000 tree 943fcef4d43415a41e23c6ae0c4989066e51fa87	src
$ git ls-tree -r HEAD                              # src/a.py and src/lib/b.py have the same content
100644 blob e45c9c2666d44e0327c1f9c239a74c508336053e	c.txt
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/a.py
100644 blob 01b2d72fa7adf9c144566181bb3a2715edb834b1	src/lib/b.py
```

Переименование не хранится: в дереве меняется запись с именем, blob тот же. Поэтому `log --follow` и `blame` вычисляют его по содержимому.

### Изменения, видимые в ref, но не в историях

Ссылку можно поставить на любой объект, не только на коммит (тег на blob, `refs/…` на tree). Это допустимо, но большинство команд ждёт коммит.

### Хеш не защита от подмены автора

Хеш гарантирует целостность содержимого, а не подлинность: поля `author` и `committer` любой может задать произвольно. Подлинность даёт подпись (модуль 15).

### Размер .git не равен размеру истории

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

До `gc` рыхлые объекты занимают намного больше, чем pack.

## Компромиссы и альтернативы

| Решение | Плюс | Минус |
|---|---|---|
| Снимки, а не разницы | быстрые ветки и checkout | pack нужен для компактности |
| Адресация по содержимому | дедупликация, целостность | хеш меняется при любой правке |
| SHA-256 | криптостойкость | несовместимость и слабая поддержка |
| Рыхлые объекты | просто и быстро записывать | много файлов |
| Packfile | компактно, дельты | дороже писать и менять |

## Вопросы с собеседований

**1. Из каких объектов состоит репозиторий Git?**

<details><summary>Ответ</summary>

`blob` (содержимое файла), `tree` (каталог), `commit` (снимок и родители), `tag` (аннотированный тег).

</details>

**2. Как вычисляется идентификатор объекта?**

<details><summary>Ответ</summary>

SHA-1 (или SHA-256) от `тип размер\0содержимое`.

</details>

**3. Что такое ветка с точки зрения устройства?**

<details><summary>Ответ</summary>

Файл `refs/heads/имя` с хешем коммита; коммит новой работы просто перезаписывает его.

</details>

**4. Почему переименование файла «не хранится»?**

<details><summary>Ответ</summary>

В `tree` меняется имя записи, а blob остаётся тем же; `diff`, `log --follow` и `blame` определяют переименование по сходству содержимого.

</details>

**5. Что делает `git gc`?**

<details><summary>Ответ</summary>

Упаковывает рыхлые объекты в pack с дельтами, упаковывает ссылки, удаляет недостижимые объекты по истечении срока и очищает старые записи reflog.

</details>

**6. Чем лёгкий тег отличается от аннотированного?**

<details><summary>Ответ</summary>

Лёгкий — только ссылка на коммит; аннотированный — отдельный объект `tag` с автором, датой, сообщением (и подписью).

</details>

**7. Почему изменение старого коммита меняет все последующие?**

<details><summary>Ответ</summary>

Коммит хранит хеши родителей, а его хеш считается от всего содержимого, включая их. Любое изменение каскадом меняет хеши потомков.

</details>

**8. Как создать коммит без `git commit`?**

<details><summary>Ответ</summary>

`hash-object -w`, `update-index --cacheinfo`, `write-tree`, `commit-tree`, `update-ref`.

</details>

**9. Что значит стадия в `git ls-files -s`?**

<details><summary>Ответ</summary>

`0` — обычная запись; `1`, `2`, `3` — общий предок, наша и их версии при конфликте слияния.

</details>

**10. Подвох: можно ли подделать автора коммита?**

<details><summary>Ответ</summary>

Да: `author` и `committer` — просто текст, хеш лишь защищает целостность. Подлинность обеспечивает подпись коммита.

</details>

**11. Почему пустой каталог нельзя закоммитить?**

<details><summary>Ответ</summary>

Git хранит файлы, а каталоги существуют в `tree` лишь как контейнеры записей; пустой `tree` не создаётся. Кладут `.gitkeep`.

</details>

**12. Чем SHA-256-репозиторий отличается от обычного?**

<details><summary>Ответ</summary>

Идентификаторы по 64 символа и другой хеш; репозитории несовместимы с SHA-1 без преобразования. Создаётся `git init --object-format=sha256`.

</details>

## Шпаргалка

```bash
git cat-file -p <объект>          # содержимое
git cat-file -t <объект>          # тип
git ls-tree -r HEAD               # дерево рекурсивно
git rev-parse HEAD HEAD^{tree}
git ls-files -s                   # индекс
git for-each-ref                  # все ссылки
git count-objects -v              # рыхлые и упакованные
git gc                            # упаковка и очистка
git verify-pack -v .git/objects/pack/*.idx
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы Git](../01-basics/expert.ru.md)

## Источники

- [gitformat-pack](https://git-scm.com/docs/gitformat-pack)
- [gitformat-signature и hash-function-transition](https://git-scm.com/docs/hash-function-transition)
- [gitglossary](https://git-scm.com/docs/gitglossary)
- [Pro Git: Git Internals](https://git-scm.com/book/en/v2/Git-Internals-Plumbing-and-Porcelain)
