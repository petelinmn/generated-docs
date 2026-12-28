---
title: "Восстановление и bisect"
lang: ru
track: git
kind: module
doc: overview
slug: 09-recovery-and-bisect
part: 2
levels: [1, 2, 3, 4]
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Восстановление и bisect

🌐 **Русский** · [English](overview.en.md)

> Модуль: как вернуть «потерянное» в Git и как найти коммит, внёсший ошибку, бинарным поиском по истории.

## Коротко

В Git почти ничего не пропадает сразу. Коммиты, на которые больше не указывает ни одна ветка, остаются в базе объектов, а **reflog** помнит, где были `HEAD` и ветки. Поэтому удалённую ветку, неудачный `reset --hard` и испорченный rebase обычно можно откатить. Вторая тема модуля — `git bisect`: он делит историю пополам и находит первый плохой коммит за `log₂ N` проверок.

## Ключевые идеи

- Первый шаг при потере: `git reflog` — журнал перемещений `HEAD` и веток, а не история проекта.
- Найденный коммит возвращают веткой или `reset --hard`.
- То, что не было в коммите и не было в индексе, не вернуть; добавленное в индекс — иногда (`git fsck --lost-found`).
- Записи reflog живут по умолчанию 90 дней (достижимые) и 30 дней (недостижимые); сборка мусора затем удаляет объекты.
- `git bisect` ищет **первый плохой** коммит, деля интервал «хорошо–плохо» пополам.
- `bisect run` делает это автоматически по коду возврата скрипта.
- Восстановление работает только в **вашем** репозитории: у reflog нет копии на сервере.

## Минимальный пример

```console
$ git branch -D feature
Deleted branch feature (was d0a9a8d).
$ git reflog | head -4
ac31c85 HEAD@{0}: checkout: moving from feature to main
d0a9a8d HEAD@{1}: commit: F2
6d2a086 HEAD@{2}: commit: F1
ac31c85 HEAD@{3}: checkout: moving from main to feature
$ git branch feature HEAD@{1}         # the tip is in the reflog
$ git log --oneline feature
d0a9a8d F2
6d2a086 F1
ac31c85 Base
```

## Когда использовать и когда нет

| Ситуация | Инструмент |
|---|---|
| Удалена ветка, сделан `reset --hard`, плохой rebase | `reflog` |
| Нужно найти, какой коммит сломал тест | `bisect` |
| Найти потерянный объект без ссылок | `fsck --lost-found` |
| Откатить опубликованное | `revert`, не восстановление |
| Правки не добавлялись в индекс | восстановить нельзя |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | reflog, возврат ветки и коммита, bisect вручную |
| [2. Продвинутая теория](advanced.ru.md) | `bisect run`, термины, `fsck`, откат rebase |
| [3. Экспертная теория](expert.ru.md) | сроки хранения, сборка мусора, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 09-recovery-and-bisect level 5` |
| 6. Тесты | пока не созданы — `/learn git 09-recovery-and-bisect level 6` |

## Связанные материалы

- Раньше: [04 · Отмена изменений](../04-undoing-changes/overview.ru.md), [05 · Изучение истории](../05-exploring-history/overview.ru.md), [06 · Rebase](../06-rebase/overview.ru.md)
- Потерянный stash: [07 · Stash и рабочие деревья](../07-stash-and-worktrees/overview.ru.md)
- Автоматизация проверки: [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Объекты и сборка мусора: [11 · Внутреннее устройство](../11-internals/overview.ru.md)
