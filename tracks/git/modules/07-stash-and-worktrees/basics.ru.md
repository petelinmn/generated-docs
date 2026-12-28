---
title: "Stash и рабочие деревья: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Stash и рабочие деревья: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

В [модуле 04](../04-undoing-changes/basics.ru.md) изменения отменяли. Но часто работу нужно не отменить, а **отложить**: срочно переключиться на другую задачу, не коммитя наполовину готовый код. К концу модуля читатель умеет:

- прятать и возвращать работу через `git stash` (с неотслеживаемыми файлами и сообщением);
- создавать второй рабочий каталог через `git worktree`;
- выбирать между `stash`, `worktree` и коммитом в личной ветке;
- безопасно удалять рабочие каталоги и записи.

## Модель: ящик и второй стол

Разработчик работает за одним столом (рабочее дерево) с одной веткой. Если пришла срочная задача, есть два выхода. **`stash`** — ящик стола: незаконченное убирают в ящик (стек записей), стол становится чистым, потом работу достают обратно. **`worktree`** — второй стол: каталог с другой веткой рядом, при этом у обоих столов одна база данных репозитория (`.git`). Работа не прячется, а остаётся на своём месте. Третий вариант — просто сделать черновой коммит в личной ветке: он надёжнее, чем запись в стеке, которую легко забыть.

```mermaid
flowchart LR
  A["feature (unfinished)"] -->|"stash push -u"| S["stash stack"]
  S -->|"stash pop --index"| A
  R[("repository .git")] --- A
  R --- H["worktree ../hotfix"]
```

## stash: спрятать и вернуть

```console
$ git status -s
 M a.txt
M  b.txt
?? new.txt
$ git stash
Saved working directory and index state WIP on main: af0943f Base
$ git status -s                     # tracked changes are gone, untracked stays
?? new.txt
$ git stash list
stash@{0}: WIP on main: af0943f Base
$ git stash pop -q                  # apply and drop
$ git status -s                     # b.txt is no longer staged
 M a.txt
 M b.txt
?? new.txt
```

- `git stash` (то же, что `git stash push`) прячет изменения отслеживаемых файлов — и индекса, и рабочего каталога — и возвращает дерево к `HEAD`.
- `git stash list` показывает стек.
- `git stash pop` возвращает последнюю запись и удаляет её; `git stash apply` возвращает, но запись остаётся.
- Неотслеживаемый `new.txt` остался на месте: по умолчанию он не прячется.
- Правки `b.txt`, которые были в индексе, вернулись **не** в индекс. Чтобы сохранить индекс, `git stash pop --index`.

## Дать записи имя

```bash
git stash push -m "wip: форма входа"
```

Без сообщения запись называется `WIP on ветка: хеш тема`; с десятком записей они неразличимы.

## worktree: вторая ветка рядом

```console
$ git worktree add ../hotfix -b hotfix
Preparing worktree (new branch 'hotfix')
HEAD is now at 051c47e Base
$ git worktree list
r      051c47e [main]
hotfix 051c47e [hotfix]
$ cat ../hotfix/.git                 # a file, not a directory
gitdir: /path/to/r/.git/worktrees/hotfix
```

`git worktree add ../hotfix -b hotfix` создаёт каталог `../hotfix` с новой веткой. Основной каталог `r` не тронут: можно оставить там сборку, запущенные тесты и открытые файлы.

Дополнительное дерево — полноценный рабочий каталог: правьте, коммитьте, `git push`. Коммиты видны во всех деревьях, потому что база объектов общая.

Каталог в `../hotfix/.git` — это файл с путём к общему репозиторию, а не копия истории.

## Убрать дерево

```console
$ git worktree remove ../hotfix
$ git worktree list
r 051c47e [main]
$ git branch -d hotfix               # the branch is not removed with the worktree
error: the branch 'hotfix' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D hotfix'
```

`git worktree remove` удаляет каталог (если в нём нет незакоммиченных правок) и регистрацию. Ветка остаётся: теперь она обычная, и её можно слить или удалить.

## Что выбрать

| Задача | Инструмент |
|---|---|
| Минутная отлучка | `stash` |
| Ветка живёт долго | `worktree` |
| Незавершённое нужно сохранить надолго | коммит в личной ветке |

## Сценарий: срочное исправление посреди работы

На ветке `feature/discounts` лежит неоконченная работа: изменение уже в индексе и новый файл `notes.txt`. Приходит срочная ошибка в `main`. Работу нельзя ни коммитить в таком виде, ни потерять. Два способа: спрятать её (`stash`) или не прятать вовсе, а исправить в отдельном рабочем каталоге (`worktree`). В примере сделаны оба.

```bash
git init -q shop && cd shop
printf 'version=1\n' > app.cfg
printf 'currency=USD\n' > shop.cfg
git add . && git commit -qm "Initial"
git switch -qc feature/discounts
echo 'discount=5' >> shop.cfg
echo 'draft notes' > notes.txt
git add shop.cfg
echo "--- urgent bug in main: hide unfinished work (including the new file)"
git stash push -u -m "wip: discounts"
git status --short
git stash list
echo "--- fix in a separate worktree, the feature branch stays untouched"
git worktree add -q ../hotfix -b hotfix main
echo 'version=2' > ../hotfix/app.cfg
git -C ../hotfix commit -qam "Hotfix: bump version"
git worktree list | awk '{n=split($1,p,"/"); print p[n], $3}'
git worktree remove ../hotfix
git switch -q main && git merge -q --ff-only hotfix && git branch -d hotfix
echo "--- back to the feature: restore the work with the index"
git switch -q feature/discounts
git stash pop --index -q
git status --short
git stash list | wc -l
```

```text
--- urgent bug in main: hide unfinished work (including the new file)
Saved working directory and index state On feature/discounts: wip: discounts
stash@{0}: On feature/discounts: wip: discounts
--- fix in a separate worktree, the feature branch stays untouched
shop [feature/discounts]
hotfix [hotfix]
Deleted branch hotfix (was 45e3f96).
--- back to the feature: restore the work with the index
M  shop.cfg
?? notes.txt
0
```

### Разбор

- `git stash push -u -m "wip: discounts"` прячет и отслеживаемые изменения, и неотслеживаемый `notes.txt` (`-u`), а сообщение помогает отличить запись в `git stash list`. Статус после этого пуст.
- `git worktree add ../hotfix -b hotfix main` создаёт второй каталог с новой веткой от `main`; исправление делается там и не мешает исходной папке. `git worktree list` показывает оба каталога (в выводе оставлены только имена каталогов).
- После слияния `hotfix` и удаления рабочего каталога (`worktree remove`) ветка `hotfix` стала ненужной, и `git branch -d` её удалил, потому что она слита.
- `git stash pop --index` возвращает работу вместе с состоянием индекса: `M  shop.cfg` остаётся в индексе (первая колонка), а `?? notes.txt` — снова неотслеживаемый. Без `--index` изменение вернулось бы в рабочее дерево без подготовки. Запись из стека после `pop` удалена (`0` в конце).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| отлучиться на минуту: срочная правка, `pull`, переключение | `git stash` | коммит «wip» в общей ветке |
| ветка живёт долго, нужен параллельный запуск тестов или сборки | `git worktree` | постоянные `stash` и переключения |
| незавершённая работа должна храниться дольше дня | коммит в личной ветке | `stash` (записи забывают) |
| новые файлы тоже нужно спрятать | `stash push -u` | `stash` без `-u` (они останутся) |
| проверить чужой PR, не трогая свою работу | `git worktree add ../pr-123 origin/pr-branch` | `git checkout` поверх своей работы |

Сравнение с аналогами: Stash и worktree — разные ответы на один вопрос. Stash быстр и не требует нового каталога, но запись легко забыть, а возврат может конфликтовать с изменившейся веткой. Worktree не перемещает код, но занимает место на диске и требует зависимости/сборку для каждого каталога. Аналог worktree — второй клон репозитория: он тоже даёт отдельный каталог, но тяжелее, потому что копирует объекты. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт с `notes.txt`, если выполнить `git stash` без `-u`?
2. Зачем нужен ключ `--index` у `stash pop`?
3. Почему `rm -rf ../hotfix` вместо `git worktree remove` — плохая идея?

<details>
<summary>Ответы</summary>

1. Файл останется в каталоге: по умолчанию прячутся только отслеживаемые файлы. Спрятать новые файлы можно через `-u`.
2. Он возвращает изменения в индекс там, где они были подготовлены; без него всё возвращается в рабочее дерево как неподготовленное.
3. Git продолжит считать каталог зарегистрированным: `git worktree list` покажет его, а ветка останется «занятой». Исправляется `git worktree prune`, но правильнее сразу `git worktree remove`.

</details>

## Ошибки новичка

- ❌ Забыть про запись в stash и потерять работу в списке → ✅ осмысленное сообщение через `-m`, периодический `git stash list`.
- ❌ `git stash` и ждать, что новые файлы спрячутся → ✅ `-u`.
- ❌ Удалить каталог дерева через `rm -rf` → ✅ `git worktree remove` (или `prune` потом).

## Итоги

- `git stash push -u -m "…"` прячет работу, включая новые файлы, и помогает отличить запись.
- `git stash pop` возвращает и удаляет запись, `apply` оставляет её; `--index` сохраняет индекс.
- `git worktree add` создаёт второй рабочий каталог на том же репозитории; ветка в одном каталоге недоступна в другом.
- Для долгой работы коммит в личной ветке надёжнее стека.
- Удалять каталог рабочего дерева нужно командой `git worktree remove`.

**Дальше:** как команда договаривается о ветках и слиянии — рабочие процессы — в [модуле 08](../08-workflows/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Stashing and Cleaning](https://git-scm.com/book/en/v2/Git-Tools-Stashing-and-Cleaning)
- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
