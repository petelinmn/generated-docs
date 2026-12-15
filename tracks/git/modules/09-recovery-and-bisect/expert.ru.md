---
title: "Восстановление и bisect: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Восстановление и bisect: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Reflog** — файлы `.git/logs/HEAD` и `.git/logs/refs/heads/<ветка>`: на каждое перемещение строка «старый хеш, новый хеш, автор, время, сообщение». Он существует **только** в локальном репозитории и не копируется при `clone` и `push`. У голого (bare) репозитория reflog по умолчанию отключён (`core.logAllRefUpdates`).

**Достижимость.** Сборщик мусора считает достижимыми объекты, на которые указывают ветки, теги, `stash` **и записи reflog**. Когда запись reflog истекает, коммит становится недостижимым и подлежит удалению при `git gc` (после `gc.pruneExpire`).

**Сроки по умолчанию:**

| Параметр | Значение |
|---|---|
| `gc.reflogExpire` | 90 дней (достижимые записи) |
| `gc.reflogExpireUnreachable` | 30 дней (записи на недостижимые коммиты) |
| `gc.pruneExpire` | 2 недели (рыхлые недостижимые объекты) |

`git gc` запускается автоматически, поэтому в долго живущих репозиториях «ничто не теряется» верно только на время сроков.

**Bisect** — бинарный поиск по графу. Для линейной истории из N коммитов нужно около `log₂ N` проверок; для графа с ветвлением Git выбирает коммит, который делит множество подозреваемых как можно ровнее. Состояние хранится в `.git/BISECT_*` и в ссылках `refs/bisect/*`.

## Справочник

### reflog

| Команда | Действие |
|---|---|
| `git reflog [show] [ref]` | журнал `HEAD` или ссылки |
| `git reflog expire --expire=<срок> [--all]` | удалить старые записи |
| `git reflog delete ref@{n}` | удалить запись |
| `ref@{n}`, `ref@{время}` | n-е перемещение; положение в момент (`HEAD@{yesterday}`) |
| `git log -g` | reflog в формате `log` |

### bisect

| Команда | Действие |
|---|---|
| `start [bad [good…]] [-- путь]` | начать |
| `good`, `bad`, `skip` (`old`, `new`) | отметить коммит |
| `run <команда>` | автоматически (коды `0`, `1–127`, `125`, `>127`) |
| `log`, `replay <файл>` | сохранить и повторить |
| `visualize`, `view` | показать подозреваемых |
| `reset [коммит]` | закончить |
| `--term-old`, `--term-new`; `terms` | свои термины |
| `--first-parent` | идти по основной линии |
| `--no-checkout` | не переключать рабочий каталог |

### fsck и gc

| Команда | Действие |
|---|---|
| `git fsck [--lost-found] [--unreachable] [--no-reflogs]` | проверка целостности, поиск недостижимого |
| `git gc [--prune=<срок>]` | сборка мусора |
| `git prune` | удалить недостижимые рыхлые объекты |
| `git reflog expire --expire=now --all && git gc --prune=now` | удалить немедленно (необратимо) |

## Подвохи

### reflog не на сервере

Если ветку удалил коллега на общем сервере, его reflog вам не поможет: коммиты ищите у тех, кто делал `fetch` (`origin/ветка` в их копии) или в локальном reflog, если вы сами её видели.

### Недостижимые объекты живут ограниченно

```console
$ git reflog expire --expire=now --all    # forget what the reflog remembers
$ git fsck --unreachable | grep commit | cut -c1-30
unreachable commit ce855a89f85
unreachable commit d0a9a8dbf90
unreachable commit dda292b95b6
unreachable commit 6d2a0868a11
$ git gc --prune=now -q                   # and delete the objects
$ git cat-file -t ce855a89f8598e916f3a3d83dd604dae85b2bc21
fatal: git cat-file: could not get object info
```

После `reflog expire --expire=now` и `gc --prune=now` объект исчез безвозвратно. Не делайте этого, пока не убедитесь, что ничего не нужно.

### bisect и коммиты слияния

Если «плохой» коммит внутри ветки слияния, `bisect` честно доберётся до него по графу. Но если проверка зависит от нескольких веток, может понадобиться `--first-parent`.

### Тест, не зависящий от кода

Если скрипт проверяет по внешним данным или недетерминирован (флейки), `bisect` укажет на случайный коммит. Отмечайте `skip` не собираемые коммиты и перепроверяйте найденный.

### Скрипт внутри репозитория

Отслеживаемый скрипт тоже меняется при переключении коммитов; для `bisect run` кладите его вне рабочего каталога.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| `reflog` | возвращает почти всё локальное | срок, не на сервере |
| Резервная ветка | надёжно и явно | нужно помнить |
| `bisect` вручную | без скрипта | долго при сложных проверках |
| `bisect run` | автоматически, воспроизводимо | нужен детерминированный тест |
| `git log -S` | найти, где изменилась строка | не находит поведенческую регрессию |

## Вопросы с собеседований

**1. Что такое reflog и чем он отличается от `git log`?**

<details><summary>Ответ</summary>

Локальный журнал перемещений `HEAD` и веток. `git log` показывает достижимую историю коммитов, reflog — что происходило с указателями, включая отброшенные коммиты.

</details>

**2. Как вернуть удалённую ветку?**

<details><summary>Ответ</summary>

Найти хеш последнего коммита в `git reflog` и выполнить `git branch имя <хеш>`.

</details>

**3. Как вернуть работу после `git reset --hard`?**

<details><summary>Ответ</summary>

Закоммиченную — `git reset --hard HEAD@{n}` или `ORIG_HEAD`. Незакоммиченное и не добавленное в индекс вернуть нельзя.

</details>

**4. Сколько проверок нужно `bisect` на 1000 коммитов?**

<details><summary>Ответ</summary>

Около десяти (`log₂ 1000 ≈ 10`).

</details>

**5. Что означают коды возврата в `bisect run`?**

<details><summary>Ответ</summary>

`0` — хороший, `1–127` кроме `125` — плохой, `125` — пропустить, больше `127` — прервать.

</details>

**6. Что такое dangling blob?**

<details><summary>Ответ</summary>

Объект-файл без ссылок: например, добавленный в индекс и затем сброшенный. Находится через `git fsck --lost-found`.

</details>

**7. Сколько хранится reflog?**

<details><summary>Ответ</summary>

По умолчанию 90 дней для достижимых записей и 30 для записей на недостижимые коммиты; затем удаляются и сами объекты при `gc` (`gc.pruneExpire`, 2 недели).

</details>

**8. Подвох: `git bisect` указал на странный коммит, хотя тест нестабилен. Почему?**

<details><summary>Ответ</summary>

Недетерминированный тест нарушает допущение бинарного поиска, и результат случаен. Нужен стабильный тест; сомнительные коммиты — `skip`.

</details>

**9. Как отменить rebase, который уже завершился?**

<details><summary>Ответ</summary>

`git reset --hard ORIG_HEAD` сразу после него или `reflog` и возврат к записи перед `rebase (start)`.

</details>

**10. Можно ли восстановить коммит, удалённый на сервере?**

<details><summary>Ответ</summary>

Не своим reflog: у вас его записей нет. Нужна чья-то копия (`origin/ветка` у коллеги) или резервная копия сервера.

</details>

**11. Как ограничить bisect одним каталогом?**

<details><summary>Ответ</summary>

`git bisect start -- путь`: рассматриваются только коммиты, меняющие этот путь.

</details>

**12. Как навсегда удалить недостижимые объекты?**

<details><summary>Ответ</summary>

`git reflog expire --expire=now --all`, затем `git gc --prune=now`; необратимо.

</details>

## Шпаргалка

```bash
git reflog
git branch имя <хеш>              # вернуть удалённую ветку
git reset --hard HEAD@{1}         # вернуть положение до команды
git reset --hard ORIG_HEAD        # после rebase / merge / reset
git fsck --lost-found             # потерянные объекты
git bisect start HEAD <хороший>
git bisect run ./test.sh
git bisect reset
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Отмена изменений](../04-undoing-changes/expert.ru.md)

## Источники

- [git-gc](https://git-scm.com/docs/git-gc)
- [git-config: gc.reflogExpire](https://git-scm.com/docs/git-config#Documentation/git-config.txt-gcreflogExpire)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-bisect](https://git-scm.com/docs/git-bisect)
