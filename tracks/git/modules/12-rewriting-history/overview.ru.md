---
title: "Переписывание истории"
lang: ru
track: git
kind: module
doc: overview
slug: 12-rewriting-history
part: 3
levels: [1, 2, 3, 4]
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Переписывание истории

🌐 **Русский** · [English](overview.en.md)

> Модуль: как изменить уже существующие коммиты, удалить из истории секрет или огромный файл и не навредить коллегам при публикации.

## Коротко

Коммиты неизменны, поэтому «переписать историю» значит создать **новые** коммиты и перенаправить ссылки на них. Локальный `rebase` и `amend` (см. [06 · Rebase](../06-rebase/overview.ru.md)) переписывают несколько коммитов. Этот модуль — про тяжёлые случаи: удалить файл из всей истории, поправить автора или сообщения у сотен коммитов, вычистить секрет, и про то, как опубликовать результат.

## Ключевые идеи

- Переписывание меняет хеши коммита и всех его потомков, поэтому коллегам нужно «перезабрать» репозиторий.
- `git filter-branch` встроен, но медленный и не рекомендован; для серьёзных задач используют `git filter-repo` (отдельный инструмент).
- Старые объекты остаются в репозитории: backup `refs/original`, reflog и сами blob, пока их не удалит `gc`.
- Секрет, попавший на сервер, считается скомпрометированным: сначала **отзовите** его, потом чистите историю.
- Публикуйте результат через `--force-with-lease`, а не `--force`.
- `git range-diff` показывает, чем новая версия серии коммитов отличается от старой.
- Альтернативы без переписывания: `revert`, `git notes`.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Что делать |
|---|---|
| Секрет в истории | отозвать секрет, затем переписать и принудительно отправить |
| Лишний файл или огромный бинарник | переписать историю инструментом (filter-repo) |
| Ошибка в последнем непубличном коммите | `commit --amend` |
| Ошибка в общей ветке | `revert`, а не переписывание |
| Нужна пометка к коммиту | `git notes`, хеш не меняется |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | что значит переписать, filter-branch, исправление автора |
| [2. Продвинутая теория](advanced.ru.md) | удаление секрета до конца, `force-with-lease`, `range-diff`, filter-repo |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 12-rewriting-history level 5` |
| 6. Тесты | пока не созданы — `/learn git 12-rewriting-history level 6` |

## Связанные материалы

- Раньше: [06 · Rebase](../06-rebase/overview.ru.md), [11 · Внутреннее устройство](../11-internals/overview.ru.md)
- Секреты: [Безопасность приложений: секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
- Большие файлы и монорепозитории: [13 · Большие репозитории](../13-large-repositories/overview.ru.md)
- Подписи после переписывания: [15 · Подписи и безопасность](../15-signing-and-security/overview.ru.md)
