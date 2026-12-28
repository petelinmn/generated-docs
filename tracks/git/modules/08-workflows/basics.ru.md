---
title: "Процессы работы: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Процессы работы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Команды из модулей [02](../02-branching-and-merging/basics.ru.md), [03](../03-remotes/basics.ru.md) и [06](../06-rebase/basics.ru.md) — это инструменты. Рабочий процесс (workflow) — договорённость команды, как ими пользоваться: где живёт работа, как она попадает в `main`, кто и когда ревьюит. К концу модуля читатель умеет:

- вести задачу по циклу «ветка → push → pull request → слияние → уборка»;
- выбирать между merge commit, squash и rebase при слиянии PR;
- находить слитые ветки и убирать устаревшие записи;
- формулировать правила короткой ветки и стабильного `main`.

## Модель: конвейер задач

Команда работает как конвейер. У `main` одна роль: всегда быть рабочим. Каждая задача идёт на отдельной короткой ветке; её отправляют на сервер и открывают **pull request** (PR, merge request) — запрос на слияние, где коллеги смотрят изменения и запускаются автоматические проверки. После одобрения ветку сливают и удаляют. PR — функция хостинга (GitHub, GitLab), а не Git; за ним стоят обычные команды. Три способа слияния дают разный вид истории: **merge commit** сохраняет ветку, **squash** склеивает её в один коммит, **rebase** делает историю линейной.

```mermaid
flowchart LR
  M["main (always works)"] -->|"switch -c"| F["feature branch"]
  F -->|"push + PR"| R["review + checks"]
  R -->|"merge / squash / rebase"| M
  R -->|"delete branch"| X["cleanup"]
```

## Ветка на задачу

Базовый цикл почти любого процесса:

```bash
git switch main && git pull --ff-only
git switch -c feature/login        # короткая ветка на одну задачу
# работа, коммиты
git push -u origin feature/login   # затем pull request
```

Правила, которые делают этот цикл безопасным:

- ветка живёт **коротко**: чем дольше, тем больнее слияние;
- ветка отвечает за **одну** цель: проще ревью и откат;
- `main` всегда рабочая: проверки обязательны до слияния.

## Три способа слить pull request

| Способ | Команда | Результат |
|---|---|---|
| Merge commit | `git merge --no-ff` | граф с ответвлением, все коммиты сохранены |
| Squash | `git merge --squash` | один коммит вместо ветки |
| Rebase | `git rebase` + `merge --ff-only` | линейная история, коммиты сохранены (с новыми хешами) |

```console
$ git merge --no-ff t3 -m "Merge t3"  # a merge commit even when a fast-forward is possible
Merge made by the 'ort' strategy.
$ git log --oneline --graph -4
*   8d5de8f Merge t3
|\
| * 10a9452 T3
|/
* 95b72e6 Add topic (squashed)
```

`--no-ff` создаёт коммит слияния даже тогда, когда достаточно перемотки: на графе видно, что ветка была.

```console
$ git merge --squash topic            # topic has two commits
Updating 19dab95..6014546
Fast-forward
Squash commit -- not updating HEAD
 2 files changed, 2 insertions(+)
$ git status -s                       # staged, not committed
A  t1
A  t2
$ git commit -m "Add topic (squashed)"
$ git branch --merged main            # topic is not listed: Git does not see it as merged
* main
$ git branch -d topic
error: the branch 'topic' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D topic'
```

Squash склеивает ветку в один коммит. История `main` короче, но Git теряет связь: ветка `topic` для него **не слита**, поэтому `git branch -d` отказывается её удалять (нужен `-D`). Хостинги удаляют такие ветки сами.

## Какие ветки уже слиты

```console
$ git branch --merged                 # fully merged into the current branch
* main
  t3
$ git branch --no-merged
  release/1.0
  topic
```

`--merged` помогает убрать старые ветки; для веток, слитых squash-ом, он не работает.

## Сценарий: полный цикл задачи от ветки до уборки

Типичный день команды: Аня берёт задачу, делает ветку, отправляет её на ревью; Боб (в роли того, кто сливает pull request) вливает ветку в `main` и удаляет её на сервере; Аня убирает за собой. Сервер в примере — локальный bare-репозиторий; на GitHub и GitLab слияние и удаление ветки делает кнопка в интерфейсе, а у Ани команды те же.

```bash
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null && git clone -q server.git bob 2>/dev/null
cd ann && echo base > app.txt && git add . && git commit -qm "Base" && git push -q origin main
echo "--- Ann: a branch per task, pushed for review"
git switch -qc feature/login
echo login > login.txt && git add . && git commit -qm "Add login form"
git push -q -u origin feature/login
git branch -vv
echo "--- the review is done: Bob merges the branch into main and deletes it on the server"
cd ../bob && git pull -q && git fetch -q
git switch -q main && git merge -q --no-ff origin/feature/login -m "Merge feature/login"
git push -q origin main
git push origin --delete feature/login 2>&1 | tail -1
cd ../ann
echo "--- Ann after the merge: the remote branch is gone but her local record remains"
git fetch -q
git branch -r
git fetch -q --prune
git branch -r
echo "--- clean up local branches that were merged"
git switch -q main && git pull -q --ff-only
git branch --merged
git branch -d feature/login
git log --oneline --graph
```

```text
--- Ann: a branch per task, pushed for review
* feature/login 24cba63 [origin/feature/login] Add login form
  main          e0cf322 [origin/main] Base
--- the review is done: Bob merges the branch into main and deletes it on the server
 - [deleted]         feature/login
--- Ann after the merge: the remote branch is gone but her local record remains
  origin/HEAD -> origin/main
  origin/feature/login
  origin/main
  origin/HEAD -> origin/main
  origin/main
--- clean up local branches that were merged
  feature/login
* main
Deleted branch feature/login (was 24cba63).
*   13c1df3 Merge feature/login
|\  
| * 24cba63 Add login form
|/  
* e0cf322 Base
```

### Разбор

- Ветка `feature/login` отслеживает `origin/feature/login` (`git branch -vv`): `-u` при первой отправке настроил связь.
- Слияние сделано с `--no-ff`, поэтому в графе виден коммит слияния и ветка, хотя `fast-forward` был возможен. Как пользоваться тремя способами слияния, показывает таблица выше.
- После удаления ветки на сервере у Ани остаётся запись `origin/feature/login`. `git fetch --prune` убирает устаревшие записи.
- `git branch --merged` перечисляет слитые ветки: `feature/login` можно удалить безопасной командой `-d`. Если бы PR слили через squash, Git не увидел бы ветку слитой, и потребовался бы `-D` (см. раздел выше).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| обычная задача в команде | короткая ветка на задачу + PR | коммиты прямо в `main` |
| важна история разработки | merge commit (`--no-ff`) | squash (потеряет коммиты ветки) |
| нужен лаконичный `main`, ветка с шумными коммитами | squash | merge commit |
| нужна линейная история с отдельными коммитами | rebase + fast-forward | merge commit |
| долгая разработка большой фичи | разбить на мелкие PR, флаги функций | ветка на месяцы |
| исправление в выпущенной версии | ветка от тега или релизной ветки | правка в `main` с пересборкой всего |

Сравнение с аналогами: Известные модели — GitHub Flow (одна ветка `main` и короткие ветки), GitFlow (дополнительно `develop` и релизные ветки) и trunk-based development (все коммитят в `main` очень маленькими шагами с флагами функций). GitHub Flow проще всего и подходит большинству; GitFlow оправдан при редких версиях, которые поддерживают параллельно; trunk-based требует зрелых автоматических тестов. Процессы CI/CD — в [треке CI/CD](../../../cicd/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему `git branch -d` отказывается удалять ветку, слитую через squash?
2. Что делает `git fetch --prune` и когда он нужен?
3. Чем `git merge --no-ff` отличается от обычного `git merge`, если ветка просто продолжает `main`?

<details>
<summary>Ответы</summary>

1. Squash создаёт новый коммит, не связанный с коммитами ветки: для Git ветка не слита. Ветку удаляют `-D` или на хостинге, убедившись, что PR слит.
2. Удаляет локальные записи об удалённых ветках, которых уже нет на сервере; нужен после слияния PR с удалением ветки.
3. Обычный `git merge` сделал бы fast-forward без нового коммита; `--no-ff` всё равно создаёт коммит слияния, и в графе видно, что ветка существовала.

</details>

## Ошибки новичка

- ❌ Долгоживущая «моя» ветка → ✅ чаще забирайте `main` (`rebase` или `merge`) и дробите задачу.
- ❌ Коммитить прямо в `main` в команде → ✅ защита ветки и PR.
- ❌ Огромный PR → ✅ небольшие изменения, ревью за час.
- ❌ Удалять ветку после squash-слияния через `-d` и пугаться → ✅ так и должно быть, используйте `-D` или удаление на хостинге.

## Итоги

- Рабочий цикл: короткая ветка на задачу → push → PR → слияние → удаление ветки.
- `main` должен быть рабочим: проверки и ревью обязательны до слияния.
- Способы слияния: merge commit (сохраняет ветку), squash (один коммит), rebase (линейная история).
- `git branch --merged` находит слитые ветки; после squash он их не видит.
- `git fetch --prune` убирает записи об удалённых ветках.

**Дальше:** что делать, когда что-то пошло не так, — `reflog` и `bisect` — в [модуле 09](../09-recovery-and-bisect/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Branching Workflows](https://git-scm.com/book/en/v2/Git-Branching-Branching-Workflows)
- [Pro Git: Distributed Workflows](https://git-scm.com/book/en/v2/Distributed-Git-Distributed-Workflows)
- [git-merge](https://git-scm.com/docs/git-merge)
