---
title: "Отмена изменений: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Отмена изменений: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Три «дерева» Git — `HEAD` (последний коммит), индекс и рабочий каталог. Каждая команда отмены переписывает некоторые из них:

| Команда | HEAD (ветка) | Индекс | Рабочий каталог |
|---|---|---|---|
| `reset --soft` | да | нет | нет |
| `reset [--mixed]` | да | да | нет |
| `reset --hard` | да | да | да |
| `restore --staged` | нет | да | нет |
| `restore` (`--worktree`) | нет | нет | да |
| `restore -SW` | нет | да | да |
| `revert` | новый коммит | да | да |

`reset` — это передвижение ссылки: коммиты остаются в базе объектов, пока их не удалит сборка мусора (`git gc`); пока на них есть запись в reflog, они считаются достижимыми. `revert` строит трёхсторонне слияние: основа — отменяемый коммит, «их» — его родитель, «наши» — `HEAD`; поэтому откат может конфликтовать.

## Справочник

### restore

| Ключ | Действие |
|---|---|
| `--staged` (`-S`) | восстановить индекс (из `HEAD` или `--source`) |
| `--worktree` (`-W`) | восстановить рабочий каталог; по умолчанию, если нет `--staged` |
| `--source=<tree-ish>` | откуда брать содержимое; без него — индекс (для `-W`) или `HEAD` (для `-S`) |
| `-p`, `--patch` | выбрать фрагменты интерактивно |
| `--ours`, `--theirs` | при конфликте выбрать сторону |

### reset

| Режим | Особенность |
|---|---|
| `--soft`, `--mixed`, `--hard` | см. таблицу выше |
| `--keep` | как `--hard`, но прерывается, если файл с вашими локальными правками надо перезаписать |
| `--merge` | сбрасывает индекс и файлы, различающиеся между коммитом и `HEAD`; сохраняет правки, не затронутые индексом |
| `reset <коммит> -- путь` | только индекс по этому пути; ветка не двигается |

### revert

| Ключ | Действие |
|---|---|
| `-m n`, `--mainline n` | номер родителя при откате слияния |
| `-n`, `--no-commit` | не создавать коммит |
| `--no-edit` | не открывать редактор |
| `-s`, `--signoff` | добавить `Signed-off-by` |
| `--continue`, `--skip`, `--abort`, `--quit` | управление остановленным откатом |

### clean

| Ключ | Действие |
|---|---|
| `-n` | показать, что будет удалено |
| `-f` | разрешить удаление (по умолчанию нужен из-за `clean.requireForce`) |
| `-d` | включая каталоги |
| `-x` | включая игнорируемые файлы |
| `-X` | только игнорируемые файлы |
| `-e шаблон` | исключить |
| `-i` | интерактивный режим |

## Подвохи

### restore --staged в пустом репозитории

```console
$ git init -q e && cd e && echo x > x && git add x
$ git restore --staged x            # there is no commit yet to restore from
fatal: could not resolve 'HEAD'
$ git rm --cached x                 # this works
$ git status -s
?? x
```

Нет коммита — нет источника для восстановления индекса. Используйте `git rm --cached`.

### reset --hard не трогает неотслеживаемые файлы

`reset --hard` откатывает отслеживаемые файлы, а новый файл, не добавленный в индекс, останется. Чтобы вычистить и его, нужен `git clean`.

### Откат слияния и повторное слияние

```console
$ git revert -m 1 HEAD --no-edit
[main 2825f1c] Revert "Merge branch 'feature'"
$ git merge feature                 # bring the branch back
Already up to date.
$ ls
base.txt
m.txt
$ git revert HEAD --no-edit         # revert the revert instead
[main 68c6f15] Reapply "Merge branch 'feature'"
$ ls
base.txt
f.txt
m.txt
```

Мерж-коммит `revert`ом не «удалён»: он остаётся предком, поэтому `git merge` видит ветку как уже слитую.

### «Потерянный» индекс

```console
$ echo precious > a.txt; git add a.txt
$ git reset --hard
HEAD is now at b3fe701 One
$ cat a.txt
base
$ git fsck --lost-found
dangling blob fbbdf22a3483e250b1a1ffe75e0dab4e58d7af3c
$ git show fbbdf22
precious
```

Содержимое файла, добавленного в индекс, живёт как dangling blob, но сборка мусора удалит его после срока хранения (`gc.pruneExpire`, по умолчанию 2 недели).

### reset после публикации

Если вы сделали `reset` и `push --force-with-lease` на общую ветку, коллеги получат расхождение и могут вернуть старые коммиты. Для общих веток — только `revert`.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| `reset` + force push | чистая история | ломает чужие копии |
| `revert` | безопасно для общих веток | шум в истории |
| `commit --amend` | быстро для последнего коммита | тот же эффект переписывания |
| `stash` | временная защита правок | легко забыть |

## Вопросы с собеседований

**1. Чем reset отличается от revert?**

<details><summary>Ответ</summary>

`reset` двигает ветку назад и переписывает историю; `revert` добавляет коммит с обратным изменением и историю сохраняет. Опубликованное отменяют `revert`.

</details>

**2. Чем отличаются `--soft`, `--mixed` и `--hard`?**

<details><summary>Ответ</summary>

`--soft` двигает только ветку; `--mixed` ещё и сбрасывает индекс; `--hard` ещё и рабочий каталог (правки теряются).

</details>

**3. Как убрать файл из индекса, оставив правки?**

<details><summary>Ответ</summary>

`git restore --staged файл` (или `git reset файл`).

</details>

**4. Как вернуть случайно выполненный `reset --hard`?**

<details><summary>Ответ</summary>

Закоммиченное — через `git reflog` и `git reset --hard HEAD@{n}` (или `ORIG_HEAD`). Несохранённые и не добавленные в индекс правки не вернуть.

</details>

**5. Что делает `git revert -m 1`?**

<details><summary>Ответ</summary>

Отменяет коммит слияния, считая «основной линией» первого родителя, то есть ветку, в которую сливали.

</details>

**6. Почему после отката слияния ветку нельзя просто слить снова?**

<details><summary>Ответ</summary>

Коммит слияния остался в истории, и Git считает изменения ветки учтёнными. Нужно откатить сам коммит отката.

</details>

**7. Чем `git restore .` опасен?**

<details><summary>Ответ</summary>

Затирает все несохранённые правки в отслеживаемых файлах; вернуть их нельзя.

</details>

**8. Как безопасно использовать `git clean`?**

<details><summary>Ответ</summary>

Сначала `-n` (сухой прогон), затем `-f`; `-d` для каталогов, `-x` для игнорируемых только если нужно.

</details>

**9. Подвох: `git restore --staged x` в новом репозитории падает. Почему?**

<details><summary>Ответ</summary>

Нет `HEAD`, из которого можно восстановить индекс. Используйте `git rm --cached x`.

</details>

**10. Как отменить три последних коммита одним коммитом?**

<details><summary>Ответ</summary>

`git revert -n HEAD~3..HEAD`, затем один `git commit`.

</details>

**11. Что такое ORIG_HEAD?**

<details><summary>Ответ</summary>

Ссылка, куда `reset`, `merge`, `rebase` и ряд других команд сохраняют прежнее положение `HEAD`, чтобы можно было вернуться.

</details>

**12. Чем `reset --keep` отличается от `--hard`?**

<details><summary>Ответ</summary>

`--keep` не затирает файлы с локальными правками: если надо перезаписать такой файл, команда прерывается.

</details>

## Шпаргалка

```bash
git restore --staged файл        # из индекса
git restore файл                 # выбросить правки
git reset --soft HEAD~1          # отменить коммит, правки в индексе
git reset --hard ORIG_HEAD       # вернуться после неудачной команды
git revert -n HEAD~3..HEAD       # отменить диапазон одним коммитом
git revert -m 1 <merge>          # отменить слияние
git clean -nd                    # посмотреть, что исчезнет
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/expert.ru.md)

## Источники

- [git-restore](https://git-scm.com/docs/git-restore)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-clean](https://git-scm.com/docs/git-clean)
- [git-gc: gc.pruneExpire](https://git-scm.com/docs/git-gc)
