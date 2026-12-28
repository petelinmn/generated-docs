---
title: "Отмена изменений: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Отмена изменений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Ошибки неизбежны: не тот файл в индексе, неудачный коммит, лишний мусор в папке. Из [модуля 01](../01-basics/basics.ru.md) известны три области и `git restore`; из [модуля 03](../03-remotes/basics.ru.md) — что опубликованную историю нельзя переписывать. К концу модуля читатель умеет:

- определить, где находится изменение, и выбрать команду;
- вернуть файл (`restore`), передвинуть ветку (`reset`) и отменить коммит без переписывания истории (`revert`);
- безопасно удалять неотслеживаемые файлы (`clean -n`);
- отличать команды, после которых данные можно вернуть, от необратимых.

## Модель: три места и три способа вернуться

Изменение может быть в трёх местах: рабочее дерево, индекс или история коммитов. Команда зависит от того, откуда и куда вы возвращаетесь. **`restore`** работает с файлами: копирует версию из индекса или коммита в рабочее дерево (или убирает из индекса). **`reset`** двигает **указатель ветки** назад, а в зависимости от режима трогает и индекс, и рабочее дерево. **`revert`** не двигает ничего назад: он добавляет **новый коммит** с обратным изменением, поэтому история сохраняется. Аналогия: ластик, машина времени и «исправление» поверх.

```mermaid
flowchart LR
  W["working tree"] <-->|"restore / add"| I["index"]
  I <-->|"commit / reset"| H["HEAD (branch)"]
  H -->|"revert: new commit on top"| H
```

## Где находится изменение

У правки три возможных места: рабочий каталог, индекс, история. Команда зависит от того, откуда и куда вы хотите вернуться.

```mermaid
flowchart LR
    W[Рабочий каталог] -- git add --> I[Индекс]
    I -- git commit --> H[Коммит HEAD]
    I -- "restore --staged" --> W
    H -- "restore" --> W
    H -- "reset --soft" --> I
```

## restore: вернуть файл

```console
$ git status -s
M  a.txt
 M b.txt
$ git restore --staged a.txt        # unstage: the file stays modified
$ git status -s
 M a.txt
 M b.txt
$ git restore a.txt                 # discard the edit: back to the index version
$ git status -s
 M b.txt
$ git restore --source=HEAD~1 a.txt # take the file from an older commit
$ cat a.txt
a
$ git status -s
 M a.txt
 M b.txt
```

- `git restore файл` берёт содержимое из индекса и **затирает** правку в рабочем каталоге.
- `git restore --staged файл` убирает файл из индекса; правка остаётся в каталоге.
- `--source=коммит` берёт содержимое из любого коммита или ветки.

Это новые команды вместо перегруженных `checkout -- файл` и `reset файл`; старые работают, но `restore` понятнее.

## reset: передвинуть ветку

```console
$ git log --oneline
570d4b4 Three
c3b8f84 Two
57fe232 One
$ git reset --soft HEAD~1           # only the branch moves
$ git status -s
M  a.txt
 M b.txt
$ git reset HEAD~1                  # mixed (default): the branch and the index move
$ git status -s
 M a.txt
 M b.txt
$ git reset --hard HEAD~1           # everything moves; edits are gone
HEAD is now at c3b8f84 Two
```

| Режим | Ветка | Индекс | Рабочий каталог |
|---|---|---|---|
| `--soft` | двигается | не меняется | не меняется |
| `--mixed` (по умолчанию) | двигается | сбрасывается | не меняется |
| `--hard` | двигается | сбрасывается | сбрасывается |

`--hard` — единственный режим, который уничтожает несохранённые правки.

## revert: отменить, не стирая историю

```console
$ git revert HEAD --no-edit
[main eeab6d9] Revert "Three"
 Date: Mon Dec 14 10:05:00 2026 +0000
 1 file changed, 1 deletion(-)
$ git log --oneline
eeab6d9 Revert "Three"
912b11d Three
c3b8f84 Two
57fe232 One
```

`revert` создаёт новый коммит с обратным изменением. Старый коммит остаётся в истории, поэтому команда безопасна для веток, которыми пользуются другие.

## clean: убрать неотслеживаемое

```console
$ git clean -n                      # dry run: only untracked files
Would remove junk.txt
$ git clean -nd                     # directories too
Would remove junk.txt
Would remove tmpdir/
$ git clean -ndx                    # ignored files too
Would remove junk.txt
Would remove tmpdir/
Would remove x.log
$ git clean -fd                     # do it: x.log is ignored and survives
Removing junk.txt
Removing tmpdir/
```

По умолчанию `clean` отказывается работать без `-f`, поэтому сначала смотрите `-n`. Игнорируемые файлы удаляются только с `-x`.

## Что выбрать

| Нужно | Команда |
|---|---|
| Вернуть один файл | `restore` |
| Убрать последний локальный коммит, правки оставить | `reset --soft HEAD~1` |
| Убрать последний локальный коммит и правки | `reset --hard HEAD~1` |
| Отменить опубликованный коммит | `revert` |

## Сценарий: отменить коммит из середины истории

Акция закончилась, и нужно вернуть цену, не трогая коммиты после неё. `reset` здесь не подходит: он отбросил бы и всё последующее. `revert` создаёт новый коммит с обратным изменением и работает для любого коммита.

```bash
git init -q shop && cd shop
printf 'price=100\n' > price.cfg
printf 'title=Shop\n' > site.cfg
git add . && git commit -qm "Initial"
printf 'price=80\n' > price.cfg && git commit -qam "Cut price to 80 (promo)"
printf 'title=Online Shop\n' > site.cfg && git commit -qam "Rename the site"
echo 'footer=2026' >> site.cfg && git commit -qam "Add footer"
git log --oneline
echo "--- the promo is over: undo the middle commit, keep the later ones"
git revert --no-edit HEAD~2 | head -1
cat price.cfg site.cfg
git log --oneline
echo "--- forgot a file in the last commit: amend (only before the push)"
echo 'ok' > checklist.txt
git add checklist.txt
git commit -q --amend --no-edit
git show --stat --oneline HEAD | head -4
echo "--- reset --hard cannot be undone for edits, but commits live in the reflog"
git reset -q --hard HEAD~2
git log --oneline
git reflog | head -3
```

```text
738db92 Add footer
97abad0 Rename the site
e7678bb Cut price to 80 (promo)
c700ae2 Initial
--- the promo is over: undo the middle commit, keep the later ones
[main 108b934] Revert "Cut price to 80 (promo)"
price=100
title=Online Shop
footer=2026
108b934 Revert "Cut price to 80 (promo)"
738db92 Add footer
97abad0 Rename the site
e7678bb Cut price to 80 (promo)
c700ae2 Initial
--- forgot a file in the last commit: amend (only before the push)
7400f43 Revert "Cut price to 80 (promo)"
 checklist.txt | 1 +
 price.cfg     | 2 +-
 2 files changed, 2 insertions(+), 1 deletion(-)
--- reset --hard cannot be undone for edits, but commits live in the reflog
97abad0 Rename the site
e7678bb Cut price to 80 (promo)
c700ae2 Initial
97abad0 HEAD@{0}: reset: moving to HEAD~2
7400f43 HEAD@{1}: commit (amend): Revert "Cut price to 80 (promo)"
108b934 HEAD@{2}: revert: Revert "Cut price to 80 (promo)"
```

### Разбор

- `git revert HEAD~2` отменяет изменение цены: `price.cfg` снова `price=100`, при этом переименование и подвал в `site.cfg` на месте. В истории появился новый коммит `Revert "Cut price to 80 (promo)"`, а старые остались.
- `git commit --amend --no-edit` дополняет последний коммит забытым файлом без изменения сообщения; хеш коммита меняется, поэтому после `push` так делать нельзя (см. [модуль 03](../03-remotes/basics.ru.md)).
- `git reset --hard HEAD~2` откатывает ветку и рабочее дерево на два коммита назад. Сами коммиты остались в `git reflog`, поэтому их можно вернуть ([модуль 09](../09-recovery-and-bisect/basics.ru.md)); а вот несохранённые правки в файлах `--hard` уничтожает навсегда.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| вернуть один файл | `git restore file` | `reset --hard` (теряет всё) |
| убрать файл из индекса | `git restore --staged file` | `git rm` |
| последний локальный коммит неудачен | `reset --soft HEAD~1` или `commit --amend` | `revert` (лишний коммит) |
| коммит уже опубликован | `git revert` | `reset` + `push --force` |
| убрать мусор из папки | `git clean -n`, потом `-fd` | `rm -rf` вслепую |

Сравнение с аналогами: Эти команды покрывают то, что в других системах делают «откат» и «отмена ревизии». В SVN `revert` означает «сбросить локальные правки» (аналог `git restore`), а отмена коммита делается обратным слиянием; в Git `revert` — именно новый обратный коммит. Для истории, которую уже видят другие, безопасен только `revert`; `reset` годится для локальной работы. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Чем `git reset --soft HEAD~1` отличается от `git reset --hard HEAD~1` по судьбе правок?
2. Что произойдёт при `git revert HEAD~2`, если позднее коммиты трогали те же строки?
3. Почему `git clean -fd` нужно запускать только после `git clean -n`?

<details>
<summary>Ответы</summary>

1. `--soft` двигает только ветку: изменения последнего коммита остаются в индексе; `--hard` двигает ветку, индекс и рабочее дерево, правки пропадают.
2. Git попытается применить обратное изменение к текущим файлам и при пересечении строк остановится на конфликте; его решают как конфликт слияния, затем `git revert --continue`.
3. `clean` удаляет неотслеживаемые файлы безвозвратно (их нет в истории); `-n` показывает список, и можно убедиться, что среди них нет нужного.

</details>

## Ошибки новичка

- ❌ `git reset --hard`, «чтобы всё починилось» → ✅ сначала `git status` и `git stash`: `--hard` стирает правки без возможности вернуть.
- ❌ `reset` на ветке, которую уже забрали коллеги → ✅ используйте `revert`.
- ❌ `git clean -fd` без `-n` → ✅ сначала посмотрите, что будет удалено.

## Итоги

- Сначала определите, где изменение: рабочее дерево, индекс или история.
- `restore` возвращает файлы, `reset` двигает ветку (`--soft`/`--mixed`/`--hard`), `revert` создаёт обратный коммит.
- `revert` безопасен для опубликованной истории; `reset` и `amend` — только для локальной.
- `reset --hard` и `clean -f` необратимы для несохранённых и неотслеживаемых данных; перед ними `git status`, `git clean -n`.
- Закоммиченное можно найти в `git reflog`, даже если ветка сдвинута.

**Дальше:** как находить нужные коммиты и сравнивать версии — `log`, `diff`, `show` — в [модуле 05](../05-exploring-history/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы Git](../01-basics/basics.ru.md)

## Источники

- [Pro Git: Undoing Things](https://git-scm.com/book/en/v2/Git-Basics-Undoing-Things)
- [git-restore](https://git-scm.com/docs/git-restore)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-revert](https://git-scm.com/docs/git-revert)
- [git-clean](https://git-scm.com/docs/git-clean)
