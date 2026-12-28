---
title: "Ветки и слияния"
lang: ru
track: git
kind: module
doc: overview
slug: 02-branching-and-merging
part: 1
levels: [1, 2, 3, 4, 5]
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Ветки и слияния

🌐 **Русский** · [English](overview.en.md)

> Модуль: ветки, fast-forward и слияние, конфликты, detached HEAD.

## Коротко

**Ветка** в Git — это подвижный указатель на коммит, поэтому создаётся мгновенно. В ветке развивают изменение отдельно от основной линии, а затем **сливают** (merge) обратно. Если обе стороны изменили одно и то же место, Git останавливается с **конфликтом**, и решение принимает человек.

## Ключевые идеи

- `git switch -c имя` создаёт ветку и переходит в неё.
- Если основная ветка не двигалась, слияние — это просто перемотка указателя (**fast-forward**).
- Иначе создаётся **коммит слияния** с двумя родителями.
- Слияние сравнивает три версии: общего предка и обе стороны.
- Конфликт — не авария: `git merge --abort` всегда возвращает назад.
- Коммит без ветки легко потерять (**detached HEAD**).

## Минимальный пример

```console
$ git switch -c feature
Switched to a new branch 'feature'
$ echo 'login' > login.txt; git add .; git commit -qm "Add login"
$ git switch main
Switched to branch 'main'
$ ls
app.cfg
$ git merge feature
Updating 25ecb04..907322b
Fast-forward
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git branch -d feature
Deleted branch feature (was 907322b).
```

## Когда использовать и когда нет

| Ситуация | Что делать |
|---|---|
| Любая задача дольше одного коммита | отдельная ветка |
| Хочется видеть, что изменение было веткой | `merge --no-ff` |
| В `main` нужен один аккуратный коммит | `merge --squash` |
| Долгоживущие ветки на месяцы | избегайте: конфликты растут |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | создать ветку, переключиться, слить |
| [2. Продвинутая теория](advanced.ru.md) | коммит слияния, конфликты, squash, detached HEAD |
| [3. Экспертная теория](expert.ru.md) | трёхстороннее слияние, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | скрипты во временных репозиториях: fast-forward, merge-коммит, конфликт, squash и detached HEAD; [решения упражнений](code/solutions/) |
| 6. Тесты | пока не созданы — `/learn git 02-branching-and-merging level 6` |

## Связанные материалы

- Раньше: [01 · Основы Git](../01-basics/overview.ru.md)
- Дальше: [03 · Удалённые репозитории](../03-remotes/overview.ru.md)
- Стратегии ветвления: [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Отмена слияния: [04 · Отмена изменений](../04-undoing-changes/overview.ru.md)
- Просмотр ветвей: [05 · Изучение истории](../05-exploring-history/overview.ru.md)
- Альтернатива слиянию: [06 · Rebase](../06-rebase/overview.ru.md)
- Несколько веток одновременно: [07 · Stash и рабочие деревья](../07-stash-and-worktrees/overview.ru.md)
- Процессы команды: [08 · Процессы работы](../08-workflows/overview.ru.md)
