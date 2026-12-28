---
title: "Переписывание истории: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Переписывание истории: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Удалить секрет полностью

После `filter-branch` файл исчез из ветки, но объект `blob` остаётся в репозитории. Чтобы удалить его физически, уберите все ссылки на него: backup, reflog, затем соберите мусор:

```console
$ git cat-file -t $SECRET_BLOB             # after filter-branch the blob is still in the repository
blob
$ git update-ref -d refs/original/refs/heads/main    # remove filter-branch's backup
$ git reflog expire --expire=now --all               # forget the reflog
$ git gc -q --prune=now                              # delete unreachable objects
$ git cat-file -t $SECRET_BLOB
fatal: git cat-file: could not get object info
```

Порядок: переписать → удалить `refs/original` → очистить reflog → `gc --prune=now`. Это относится к **вашей** копии. На сервере и у коллег старая история остаётся, пока они её не заменят.

> ❗ Если секрет был опубликован, считайте его скомпрометированным: **сначала отзовите его** (смените пароль или ключ), а историю чистите как гигиену. Кэши, форки и запросы на слияние переписыванием не очищаются.

## Опубликовать переписанную историю

После переписывания обычный `push` отклоняется (история разошлась). `--force` перезапишет всё, что на сервере, включая чужие коммиты. `--force-with-lease` перезаписывает ветку, только если на сервере то, что вы видели в последний раз:

```console
$ git commit -q --amend -m "one (amended)"           # in w1; meanwhile a colleague pushed "two"
$ git push --force-with-lease origin main
To /tmp/origin.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/tmp/origin.git'
$ git fetch -q                                       # this updates our idea of the remote...
$ git push --force-with-lease origin main            # ...so the lease no longer protects
To /tmp/origin.git
 + b814730...3150869 main -> main (forced update)
```

Подвох: `git fetch` обновляет ваше представление о сервере, и после него «аренда» уже не защищает: чужой коммит `two (w2)` теряется, хотя вы его не просматривали. Защищённый вариант — явно указать ожидаемое значение: `--force-with-lease=main:<хеш>`.

Коллеги после этого делают `git fetch` и `git rebase --onto origin/main <старая-база>` либо заново клонируют.

## Сравнить версии серии

```console
$ git branch old                                     # remember the version before the rewrite
$ git rebase -q --root --exec 'git commit --amend -q -m "r$(git log -1 --format=%s)"'
$ git range-diff --no-color old...HEAD | head -9
1:  973f448 ! 1:  646fdb6 c1
    @@ Metadata
     Author: Ann <ann@example.com>

      ## Commit message ##
    -    c1
    +    rc1

      ## f1 (new) ##
     @@
```

`range-diff` сопоставляет коммиты старой и новой версий и показывает различия между ними (`!` — изменён, `=` — не изменён). Нужен после rebase или переписывания, чтобы убедиться, что вы изменили именно то, что хотели.

## git filter-repo

`git filter-repo` — отдельный инструмент (скрипт на Python), который Git рекомендует вместо `filter-branch`: он быстрее и безопаснее. Он не входит в Git, его нужно установить отдельно.

> ⚠️ Проверить: команды ниже не запускались в этой лаборатории (установка скрипта из сети не выполнялась); сверьтесь с документацией `git-filter-repo`.

```bash
git filter-repo --invert-paths --path secret.env   # remove a file from all history
git filter-repo --subdirectory-filter src          # keep only src/, make it the root
git filter-repo --replace-text expressions.txt     # replace strings in all file contents
git filter-repo --mailmap mailmap.txt              # rewrite authors
```

Особенности: он требует «свежего» клона (иначе отказывается, `--force` обходит проверку), удаляет `origin` как защиту от случайной отправки и сразу чистит reflog.

## Лучшие практики

- Работайте в свежем клоне; оригинал оставьте как резерв.
- Сообщите команде заранее и назначьте момент, когда ветки замораживаются.
- Не переписывайте теги и релизы, на которые опираются другие.
- После переписывания сверьте результат `range-diff` и `git log --stat`.
- Подключите сканер секретов (см. [10 · Хуки](../10-hooks-and-attributes/basics.ru.md)), чтобы не повторять.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Удалённые репозитории](../03-remotes/advanced.ru.md)

## Источники

- [git-push: --force-with-lease](https://git-scm.com/docs/git-push#Documentation/git-push.txt---force-with-leaseltrefnamegtltexpectgt)
- [git-range-diff](https://git-scm.com/docs/git-range-diff)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-gc](https://git-scm.com/docs/git-gc)
- [git-filter-repo (README)](https://github.com/newren/git-filter-repo)
