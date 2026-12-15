---
title: "Stash и рабочие деревья: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Stash и рабочие деревья: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Stash — коммит особого вида, на который указывает ссылка `refs/stash`; предыдущие записи хранятся в её reflog (`stash@{1}` — предыдущая запись reflog). У коммита stash два или три родителя:

```console
$ git stash -u -q
$ git rev-list --parents -n1 stash@{0} | wc -w     # the commit and three parents
4
$ git cat-file -p stash@{0} | head -4
tree <sha>
parent <sha>                        # HEAD when the stash was made
parent <sha>                        # the index
parent <sha>                        # untracked files
$ git show-ref stash
<sha> refs/stash
```

1. `HEAD` на момент stash;
2. коммит с состоянием индекса;
3. (при `-u`/`-a`) коммит с неотслеживаемыми файлами.

Дерево самого коммита — состояние рабочего каталога отслеживаемых файлов. Поэтому `pop` выполняет трёхстороннее слияние: основа — родитель `HEAD`, «их» — дерево stash, «наши» — текущее дерево.

**Рабочее дерево (worktree).** Репозиторий состоит из общей части (`.git`: объекты, ветки, теги, конфиг) и данных каждого дерева: свои `HEAD`, индекс и каталог `.git/worktrees/<имя>/`. Файл `.git` в дополнительном дереве содержит `gitdir: …/.git/worktrees/имя`.

## Справочник

### stash

| Команда | Действие |
|---|---|
| `stash [push] [-m текст] [-- пути]` | спрятать |
| `-u`, `--include-untracked` | и неотслеживаемые |
| `-a`, `--all` | и игнорируемые |
| `-k`, `--keep-index` | оставить индекс |
| `-p`, `--patch` | выбрать фрагменты |
| `-S`, `--staged` | только индекс (Git 2.35+) |
| `stash list` | стек (принимает ключи `git log`) |
| `stash show [-p] [--include-untracked]` | что внутри; с `-p` полный diff |
| `stash apply [--index] [<запись>]` | вернуть, оставить запись |
| `stash pop [--index] [<запись>]` | вернуть и удалить |
| `stash drop [<запись>]` | удалить запись |
| `stash clear` | удалить все |
| `stash branch имя [<запись>]` | ветка из stash |
| `stash create` / `stash store` | создать коммит без записи / положить коммит в стек |

### worktree

| Команда | Действие |
|---|---|
| `worktree add [-b ветка] путь [<коммит>]` | создать дерево |
| `--detach` | без ветки |
| `worktree list [--porcelain]` | список |
| `worktree remove [-f] путь` | удалить; `-f` при правках, `-f -f` для заблокированного |
| `worktree move путь новый` | перенести |
| `worktree lock [--reason текст] / unlock` | защитить |
| `worktree prune [-v]` | убрать записи о пропавших |
| `worktree repair` | восстановить связи после ручного переноса |

### Настройки

| Параметр | Значение |
|---|---|
| `stash.showPatch`, `stash.showStat` | что показывает `stash show` по умолчанию |
| `gc.worktreePruneExpire` | срок хранения записей о пропавших деревьях |
| `worktree.guessRemote` | `worktree add` создаёт ветку по одноимённой удалённой |

## Подвохи

### pop теряет индекс

```console
$ git stash -q
$ git stash pop --index -q          # restore the index too
$ git status -s
 M a.txt
M  b.txt
?? new.txt
```

### Конфликт оставляет запись

```console
$ git stash pop
Auto-merging a.txt
CONFLICT (content): Merge conflict in a.txt
On branch main
...
The stash entry is kept in case you need it again.
$ git stash list                    # still there
stash@{0}: WIP on main: ef4e69b Base
$ git status -s
UU a.txt
M  b.txt
?? new.txt
```

После ручного разрешения запись надо удалить самому, иначе при следующем `pop` вы снова получите те же правки.

### Игнорируемые файлы не прячутся

```console
$ git stash -u -q                   # untracked files too
$ git status -s --ignored           # ignored files stay
!! debug.log
$ git stash pop -q
$ git stash -a -q                   # untracked and ignored
$ git status -s --ignored
$ ls -A | tr "\n" " "
.git .gitignore a.txt b.txt
```

`stash -u` не трогает `debug.log`; если сборка зависит от игнорируемого файла, он останется между ветками.

### Одна ветка — одно дерево

```console
$ git worktree add ../again main
Preparing worktree (checking out 'main')
fatal: 'main' is already used by worktree at 'r'
$ git switch hotfix                  # from the main worktree
fatal: 'hotfix' is already used by worktree at 'hotfix'
```

### Ветка не удаляется вместе с деревом

```console
$ git worktree remove ../hotfix
$ git worktree list
r 051c47e [main]
$ git branch -d hotfix               # the branch is not removed with the worktree
error: the branch 'hotfix' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D hotfix'
```

Ветка пережила `worktree remove`, и `git branch -d` отказывается удалять её, если коммиты не слиты.

### stash не для долгого хранения

Записи не привязаны к ветке, их легко потерять в списке, а `drop` и `clear` необратимы без `fsck`.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| `stash` | быстро, одна команда | неявная очередь, не для долгого |
| WIP-коммит + `reset HEAD~` | виден в `log`, живёт в ветке | надо не забыть переписать |
| `worktree` | параллельная работа, сборки не мешают | место на диске, ветка в одном дереве |
| Второй `clone` | полная независимость | дублирует объекты |

## Вопросы с собеседований

**1. Что прячет `git stash` по умолчанию?**

<details><summary>Ответ</summary>

Изменения отслеживаемых файлов: рабочего каталога и индекса. Новые и игнорируемые файлы остаются.

</details>

**2. Чем `pop` отличается от `apply`?**

<details><summary>Ответ</summary>

`pop` удаляет запись после успешного применения; `apply` оставляет её в стеке.

</details>

**3. Что произойдёт, если `pop` дал конфликт?**

<details><summary>Ответ</summary>

Запись остаётся в стеке; конфликт нужно решить и удалить запись вручную (`git stash drop`).

</details>

**4. Как спрятать только один файл?**

<details><summary>Ответ</summary>

`git stash push -- путь`.

</details>

**5. Как вернуть запись, удалённую через `drop`?**

<details><summary>Ответ</summary>

Найти её через `git fsck --unreachable` и положить `git stash store -m … <хеш>`; пока не прошла сборка мусора.

</details>

**6. Как устроена запись stash внутри?**

<details><summary>Ответ</summary>

Коммит с 2–3 родителями (HEAD, индекс, неотслеживаемые), на который указывает `refs/stash`; старые записи в reflog.

</details>

**7. В чём разница `worktree` и второго `clone`?**

<details><summary>Ответ</summary>

Деревья делят одну базу объектов и ветки, клон — отдельная копия. Дерево экономит место и сразу видит новые коммиты.

</details>

**8. Почему `git worktree add ../x main` может завершиться ошибкой?**

<details><summary>Ответ</summary>

Ветка `main` уже открыта в другом дереве; одну ветку можно держать только в одном.

</details>

**9. Что делать, если каталог дерева удалили вручную?**

<details><summary>Ответ</summary>

`git worktree prune` (или `list` покажет `prunable`).

</details>

**10. Как проверить, что при коммите из индекса сборка не зависит от остальных правок?**

<details><summary>Ответ</summary>

`git stash --keep-index`, сборка и тесты, затем `git stash pop`.

</details>

**11. Подвох: после `stash pop` файл больше не в индексе. Почему?**

<details><summary>Ответ</summary>

Индекс без `--index` не восстанавливается.

</details>

**12. Зачем `git stash branch`?**

<details><summary>Ответ</summary>

Создаёт ветку на коммите stash и применяет запись без конфликтов — удобно, если основа за это время сильно изменилась.

</details>

## Шпаргалка

```bash
git stash push -u -m "описание"
git stash list
git stash pop --index
git stash push -- путь
git stash branch новая-ветка
git worktree add ../fix -b fix
git worktree list
git worktree remove ../fix
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Отмена изменений](../04-undoing-changes/expert.ru.md)

## Источники

- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
- [gitrepository-layout: worktrees](https://git-scm.com/docs/gitrepository-layout)
