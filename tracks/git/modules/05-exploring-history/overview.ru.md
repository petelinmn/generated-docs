---
title: "Изучение истории"
lang: ru
track: git
kind: module
doc: overview
slug: 05-exploring-history
part: 1
levels: [1, 2, 3, 4]
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Изучение истории

🌐 **Русский** · [English](overview.en.md)

> Модуль: как искать ответы в истории — `log`, `diff`, `show`, `blame`, поиск по содержимому и синтаксис ревизий.

## Коротко

История Git — база данных вопросов: «кто и когда это изменил», «когда пропала эта строка», «что вошло в релиз». На каждый вопрос есть команда. `git log` перечисляет коммиты, `git diff` сравнивает два состояния, `git show` показывает один коммит, `git blame` называет автора каждой строки, а «кирка» (`log -S`/`-G`) находит коммит, в котором строка появилась или исчезла.

## Ключевые идеи

- Ревизия — это не только хеш: `HEAD~2`, `main@{1}`, `:/текст`, `A..B` — способы указать коммиты.
- `A..B` — «в B, но не в A»; `A...B` — «в одном из двух, но не в обоих».
- `git diff A...B` сравнивает с общим предком, `A..B` — два конца.
- `git log -- путь` по умолчанию **не следует** за переименованием; нужен `--follow`.
- `git log -S` ищет коммиты, где **изменилось число вхождений** строки; `-G` — где изменилась строка, подходящая под regex.
- `blame` показывает последний коммит строки, а не «виновника»: форматирование перекрывает настоящий источник (лечится `-w` и `.git-blame-ignore-revs`).

## Минимальный пример

```console
$ git log --oneline
536a68b Rename calc
d0307ba Fix sub order
caa5c1f Add readme
17b143d Refactor sub
c3ddf89 Add sub
f25ee94 Add calc
$ git log --author=Bob --oneline
17b143d Refactor sub
c3ddf89 Add sub
$ git log --grep=sub -i --oneline
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
$ git log --format="%h %an %ad %s" --date=short -3
536a68b Ann 2026-12-11 Rename calc
d0307ba Ann 2026-12-11 Fix sub order
caa5c1f Ann 2026-12-11 Add readme
$ git log --stat -1
    Rename calc

 calc.py => math_ops.py | 0
 1 file changed, 0 insertions(+), 0 deletions(-)
```

## Когда использовать и когда нет

| Вопрос | Команда |
|---|---|
| Что случилось с проектом | `log --oneline --graph` |
| Что изменил коммит | `show` |
| Что изменится при слиянии | `diff main...feature` |
| Откуда взялась строка | `blame`, затем `log -L` |
| Когда появилась или исчезла строка | `log -S` |
| Кто делал больше всего | `shortlog -sn` |
| Найти регрессию автоматически | `git bisect` (модуль о восстановлении) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | `log`, `show`, `diff`, диапазоны |
| [2. Продвинутая теория](advanced.ru.md) | поиск по содержимому, `blame`, история файла, `grep` |
| [3. Экспертная теория](expert.ru.md) | справочник форматов и ревизий, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 05-exploring-history level 5` |
| 6. Тесты | пока не созданы — `/learn git 05-exploring-history level 6` |

## Связанные материалы

- Раньше: [01 · Основы Git](../01-basics/overview.ru.md), [02 · Ветки и слияния](../02-branching-and-merging/overview.ru.md)
- Отмена найденного: [04 · Отмена изменений](../04-undoing-changes/overview.ru.md)
- Поиск по тексту вне Git: [Linux: grep и sed](../../../linux/modules/03-shell-basics/overview.ru.md)
- Поиск регрессии: [09 · Восстановление и bisect](../09-recovery-and-bisect/overview.ru.md)
