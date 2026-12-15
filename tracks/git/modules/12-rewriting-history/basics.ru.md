---
title: "Переписывание истории: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Переписывание истории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 (контейнер Ubuntu 26.04). Модуль опирается на [11 · Внутреннее устройство](../11-internals/basics.ru.md): хеш коммита зависит от всего его содержимого и родителей.

## Что значит «переписать»

Коммит нельзя изменить, можно создать похожий. Когда вы меняете старый коммит, у него появляется новый хеш, а у каждого потомка — тоже, потому что потомок хранит хеш родителя. Старые коммиты никуда не деваются: на них просто больше не указывает ветка.

```mermaid
flowchart LR
    A[A] --> B[B]
    B --> C[C старый]
    B --> C2[C' новый]
    C2 --> D2[D']
    C --> D[D старый]
```

## filter-branch

`git filter-branch` применяет фильтры ко всем коммитам заданных ссылок (`-- --all` — ко всем).

```console
$ git log --oneline
fff7922 update app
771e3e2 add config
b44a0d7 add app
$ git filter-branch --index-filter 'git rm --cached --ignore-unmatch -q secret.env' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --oneline                  # the commits after the change got new hashes
4f1e3b1 update app
4534b1e add config
b44a0d7 add app
$ git ls-tree -r HEAD --name-only
app.txt
$ git for-each-ref --format='%(refname)'     # a backup of the old branch remains
refs/heads/main
refs/original/refs/heads/main
$ git log --oneline refs/original/refs/heads/main
fff7922 update app
771e3e2 add config
b44a0d7 add app
```

- `--index-filter` меняет индекс каждого коммита без распаковки дерева на диск — быстрее, чем `--tree-filter`.
- Коммит `add app` остался прежним (`b44a0d7`): он не затронут. Следующие получили новые хеши.
- Старая ветка сохранена в `refs/original/…` как страховка.

Фильтры для сообщений и авторов:

```console
$ git filter-branch -f --msg-filter 'sed s/app/application/' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format=%s
update application
add config
add application
$ git filter-branch -f --env-filter 'GIT_AUTHOR_EMAIL=new@example.com; GIT_COMMITTER_EMAIL=new@example.com' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format='%an <%ae>'
Ann <new@example.com>
Ann <new@example.com>
Ann <new@example.com>
```

> Git сам предупреждает, что `filter-branch` медленный и опасный, и рекомендует `git filter-repo`. Подробнее — в продвинутой теории.

## Исправить автора в нескольких коммитах

Для небольшой серии проще `rebase`:

```console
$ git log --format='%s %ae'
c3 wrong@example.com
c2 wrong@example.com
c1 wrong@example.com
$ git rebase -q --root --exec 'git commit --amend --no-edit --reset-author -q'
$ git log --format='%s %ae'
c3 ann@example.com
c2 ann@example.com
c1 ann@example.com
```

`--root` переписывает и первый коммит, `--exec` выполняет команду после каждого коммита, `--reset-author` берёт автора из текущей конфигурации.

## Не переписывать, а пометить

Если нужно лишь прикрепить комментарий, хеш можно не менять:

```console
$ git notes add -m "reviewed" HEAD                   # a note is stored outside the commit: its hash is unchanged
$ git log -1 --format='%h %N'
2f698a6 reviewed
```

Заметки лежат в `refs/notes/commits`, а не в самом коммите. Они не отправляются автоматически (ссылку нужно отправить отдельно).

## Ошибки новичка

- ❌ Переписать общую ветку и отправить `--force` → ✅ договориться с командой, использовать `--force-with-lease`.
- ❌ Считать, что секрет исчез после `filter-branch` → ✅ он остаётся в `refs/original`, reflog и объектах (см. продвинутую теорию).
- ❌ Запускать `filter-branch` в единственной копии репозитория → ✅ сначала сделайте клон или резервную копию.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Rebase](../06-rebase/basics.ru.md)

## Источники

- [git-filter-branch](https://git-scm.com/docs/git-filter-branch)
- [git-rebase](https://git-scm.com/docs/git-rebase)
- [git-notes](https://git-scm.com/docs/git-notes)
- [Pro Git: Rewriting History](https://git-scm.com/book/en/v2/Git-Tools-Rewriting-History)
