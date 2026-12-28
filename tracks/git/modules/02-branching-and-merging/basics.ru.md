---
title: "Ветки и слияния: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Ветки и слияния: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Код:** [`examples/01-fast-forward.sh`](code/examples/01-fast-forward.sh), [`examples/02-merge-commit.sh`](code/examples/02-merge-commit.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## О чём этот модуль

В [модуле 01](../01-basics/basics.ru.md) история была одной линией коммитов. Реальная работа параллельна: фича, исправление ошибки и эксперимент идут одновременно. Ветки позволяют вести их отдельно и потом объединять. К концу модуля читатель умеет:

- создавать ветки, переключаться между ними и удалять их;
- объяснять, что ветка — это указатель на коммит;
- отличать fast-forward от коммита слияния;
- решать простой конфликт слияния.

## Модель: закладка в книге

**Ветка (branch)** — не копия файлов, а «закладка»: файл с хешем одного коммита. Новый коммит сдвигает закладку текущей ветки вперёд. `HEAD` — указатель на текущую ветку, то есть «где вы сейчас». Поэтому создавать ветки дёшево: это запись нескольких байтов, а не копирование проекта. **Слияние (merge)** — объединение двух линий истории. Если одна линия просто продолжает другую, закладка сдвигается (**fast-forward**). Если обе ушли вперёд, Git сводит их **коммитом слияния** с двумя родителями.

```mermaid
flowchart LR
  A["base"] --> B["main: tax 15"]
  A --> C["feature: tax 12"]
  B --> M["merge commit"]
  C --> M
```

## Что такое ветка

```mermaid
flowchart LR
    A[25ecb04] --> B[907322b]
    M((main)) -.-> B
    H((HEAD)) -.-> M
```

Ветка — файл с хешем коммита. При новом коммите текущая ветка передвигается на него.

| Команда | Действие |
|---|---|
| `git branch` | список веток, `*` — текущая |
| `git switch имя` | перейти |
| `git switch -c имя` | создать и перейти |
| `git merge имя` | слить ветку в текущую |
| `git branch -d имя` | удалить слитую ветку |

`git checkout` делает то же и многое другое; `switch` и `restore` разделили эти задачи.

## Ветка и слияние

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

После переключения на `main` файла `login.txt` нет: рабочий каталог соответствует ветке. Слияние сделало **fast-forward** — `main` не имел своих коммитов, и указатель просто передвинулся.

## Сценарий: две ветки изменили одну строку

Fast-forward возможен, только если у `main` нет собственных коммитов. Если обе ветки продвинулись, Git создаёт коммит слияния; а если они изменили одни и те же строки, слияние останавливается на конфликте, и решение принимает человек.

```bash
git init -q shop && cd shop
printf 'currency=USD\ntax=10\n' > app.cfg
git add . && git commit -qm "Initial config"
git switch -qc feature
sed -i 's/tax=10/tax=12/' app.cfg
git commit -qam "Raise tax to 12"
git switch -q main
sed -i 's/tax=10/tax=15/' app.cfg
git commit -qam "Raise tax to 15"
echo "--- diverged: a merge is needed"
git log --oneline --graph --all
echo "--- merge"
git merge feature
echo "--- status during a conflict"
git status --short
cat app.cfg
echo "--- resolve: choose a value, mark as resolved, finish"
printf 'currency=USD\ntax=15\n' > app.cfg
git add app.cfg
git commit -qm "Merge feature: keep tax 15"
git log --oneline --graph
git branch -d feature
```

```text
--- diverged: a merge is needed
* 42ce94c Raise tax to 15
| * ca7af16 Raise tax to 12
|/  
* 04e040a Initial config
--- merge
Auto-merging app.cfg
CONFLICT (content): Merge conflict in app.cfg
Automatic merge failed; fix conflicts and then commit the result.
--- status during a conflict
UU app.cfg
currency=USD
<<<<<<< HEAD
tax=15
=======
tax=12
>>>>>>> feature
--- resolve: choose a value, mark as resolved, finish
*   06aa7a2 Merge feature: keep tax 15
|\  
| * ca7af16 Raise tax to 12
* | 42ce94c Raise tax to 15
|/  
* 04e040a Initial config
Deleted branch feature (was ca7af16).
```

### Разбор

- `git log --graph --all` показывает расхождение: два коммита, растущие от общего родителя. Простого перемещения указателя нет — нужен новый коммит с двумя родителями.
- `git merge feature` сообщает `CONFLICT (content)`: обе ветки изменили строку `tax`. Слияние остановлено, в статусе файл помечен `UU` (изменён обеими сторонами), а в файле стоят маркеры `<<<<<<<` (наша версия), `=======`, `>>>>>>>` (их версия).
- Конфликт решают редактированием: оставляют нужные строки, убирают маркеры, затем `git add` (отмечает файл как решённый) и `git commit`. Прервать слияние можно командой `git merge --abort`.
- Итоговый граф показывает коммит слияния с двумя родителями; ветку `feature` после этого можно удалить: все её коммиты достижимы из `main`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| новая функция или исправление, не мешающие `main` | ветка на задачу | работа прямо в `main` |
| ветка только продолжает `main` | слияние fast-forward | лишний коммит слияния |
| обе ветки менялись | merge (коммит слияния) | ручное копирование файлов |
| хочется линейную историю | rebase ([модуль 06](../06-rebase/basics.ru.md)) | merge, если история не важна |
| уже слитая ветка | `git branch -d` | накопление мёртвых веток |

Сравнение с аналогами: В централизованных системах (SVN) ветка — это копия каталога на сервере, и создание дорого. В Git ветка — указатель, поэтому ветвление используют постоянно ([модуль 08](../08-workflows/basics.ru.md) о типичных процессах). Слияние сохраняет историю как есть, а rebase пересобирает её линейно; выбор зависит от командных договорённостей. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт, если в сценарии убрать ветку `feature` командой `git branch -D feature` до слияния?
2. Почему после `git switch main` в рабочем дереве нет файлов, созданных в `feature`?
3. Как отменить начатое слияние с конфликтом?

<details>
<summary>Ответы</summary>

1. Коммит «Raise tax to 12» перестанет быть достижим по имени ветки: он остаётся в репозитории, но найти его можно только по хешу или через `git reflog` ([модуль 09](../09-recovery-and-bisect/basics.ru.md)).
2. Рабочее дерево всегда соответствует текущей ветке: Git подменяет файлы при переключении; коммиты ветки `feature` остаются в репозитории.
3. `git merge --abort` возвращает состояние до слияния.

</details>

## Ошибки новичка

- ❌ Начали работать в `main` → ✅ `git switch -c feature`: незакоммиченные правки переедут вместе с вами.
- ❌ Слили не в ту сторону: `merge` всегда меняет **текущую** ветку.
- ❌ Десятки мёртвых веток → удаляйте слитые.

## Итоги

- Ветка — указатель на коммит; создание дёшево.
- `git switch -c name` создаёт ветку и переходит на неё; `git branch -d` удаляет слитую.
- Слияние делает fast-forward, если ветка просто продолжает текущую, иначе создаёт коммит слияния.
- Конфликт возникает при изменении одних строк: правим файл, `git add`, `git commit`; `git merge --abort` отменяет.
- `merge` меняет текущую ветку: проверяйте, где вы, прежде чем сливать.

**Дальше:** как делиться ветками с другими людьми — удалённые репозитории, `push` и `pull` — в [модуле 03](../03-remotes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы Git](../01-basics/basics.ru.md)

## Источники

- [Pro Git: Basic Branching and Merging](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-switch](https://git-scm.com/docs/git-switch)
