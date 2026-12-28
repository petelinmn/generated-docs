---
title: "Восстановление и bisect: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Восстановление и bisect: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Ошибки случаются не только в коде, но и в самом Git: затёртая ветка, неудачный `reset --hard`, «что-то сломалось, а когда — неизвестно». Из [модуля 04](../04-undoing-changes/basics.ru.md) известно, что `reset --hard` разрушителен. Этот модуль показывает, как вернуть потерянное и как быстро найти виновника. К концу модуля читатель умеет:

- читать `git reflog` и возвращать ветки и коммиты после `reset --hard` и `branch -D`;
- понимать, что нельзя восстановить;
- искать сломавший коммит бинарным поиском вручную и скриптом (`bisect run`).

## Модель: журнал перемещений и бинарный поиск

**Reflog** — личный журнал: каждый раз, когда `HEAD` или ветка меняют положение (коммит, переключение, `reset`, `rebase`), Git записывает строку. Журнал локальный и хранится ограниченное время (по умолчанию 90 дней для достижимых и 30 для недостижимых записей). Коммиты, на которые больше нет веток, остаются в базе, пока их не удалит сборка мусора, поэтому их можно вернуть по хешу из reflog. **Bisect** — бинарный поиск по истории: известен хороший коммит и плохой, Git берёт середину, вы (или скрипт) говорите, как там, и интервал делится пополам. Для n коммитов нужно около log₂(n) проверок.

```mermaid
flowchart LR
  A["bad: reset --hard / branch -D"] --> R["git reflog: HEAD@{n}"]
  R --> B["git branch name hash / reset --hard HEAD@{n}"]
  C["tests broke, cause unknown"] --> D["git bisect: good + bad"]
  D --> E["middle commit: test → good / bad"]
  E --> D
```

## reflog: журнал перемещений

Каждый раз, когда `HEAD` или ветка меняют положение (коммит, переключение, `reset`, `rebase`), Git записывает это в **reflog**. Журнал локален: на сервер он не отправляется.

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

`HEAD@{n}` — положение `HEAD` n перемещений назад. После `branch -D` коммиты остались в базе: достаточно создать ветку на нужный хеш.

## Вернуть коммит после reset --hard

```console
$ git reset --hard HEAD~2
HEAD is now at ac31c85 Base
$ git reflog -4
ac31c85 HEAD@{0}: reset: moving to HEAD~2
dda292b HEAD@{1}: commit: F3
6d2a086 HEAD@{2}: checkout: moving from main to feature
ac31c85 HEAD@{3}: checkout: moving from feature to main
$ git reset --hard HEAD@{1}
HEAD is now at dda292b F3
```

Запись `HEAD@{1}: commit: F3` — состояние до сброса. `git reset --hard HEAD@{1}` возвращает ветку на неё.

## Журнал конкретной ветки

```console
$ git reflog show feature | head -3        # the journal of one branch
dda292b feature@{0}: reset: moving to HEAD@{1}
ac31c85 feature@{1}: reset: moving to HEAD~2
dda292b feature@{2}: commit: F3
$ git reflog --date=iso -1                 # with dates
dda292b HEAD@{2026-12-10 10:30:00 +0000}: reset: moving to HEAD@{1}
$ git log -g --format="%gd %gs" -2         # the reflog as a log
HEAD@{0} reset: moving to HEAD@{1}
HEAD@{1} reset: moving to HEAD~2
```

`git reflog show ветка` показывает только перемещения этой ветки, `--date=iso` — с датами, `git log -g` — как обычный `log`.

## bisect: найти коммит, сломавший код

Версия 5 из 8 работала, версия 8 нет. Вместо проверки по одной, `bisect` делит интервал пополам:

```console
$ git log --oneline
212be0d Change 8
eecc010 Change 7
830a32d Change 6
2fd60dd Change 5
e6fb8b6 Change 4
08f6a0a Change 3
3269678 Change 2
47bf19b Change 1
ac31c85 Base
$ git bisect start
$ git bisect bad HEAD
$ git bisect good HEAD~7              # Change 1 still worked
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[e6fb8b667004152bc931043bcccf9028d770b952] Change 4
$ git bisect good                     # after testing Change 4
Bisecting: 1 revision left to test after this (roughly 1 step)
[830a32db9c6058f0706bf9bfeccccc40b420e01d] Change 6
$ git bisect bad
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[2fd60ddf8d458ce122fb375a50b01106effdffa9] Change 5
$ git bisect log | grep -v "^#"
git bisect start
git bisect bad 212be0dfa12c02e35ce193df8e2a86cf3100044f
git bisect good 47bf19bfec79d30a0dc3d66dca877c21375abbc1
git bisect good e6fb8b667004152bc931043bcccf9028d770b952
git bisect bad 830a32db9c6058f0706bf9bfeccccc40b420e01d
$ git bisect reset                    # return to where you were
Switched to branch 'main'
```

Три проверки вместо семи нашли первую плохую версию. `git bisect reset` вернёт вас на исходную ветку.

Алгоритм: известный «хороший» и известный «плохой» коммиты задают интервал; Git переключается на середину, вы проверяете и отвечаете `good` или `bad`, интервал сокращается вдвое.

## Что вернуть нельзя

- Незакоммиченные правки и не добавленные в индекс — например, после `reset --hard` или `restore`.
- Коммиты, у которых истёк срок хранения и которые уже собраны `git gc`.
- Чужие репозитории: свой reflog не покажет, что делал коллега.

## Сценарий: найти сломавший коммит автоматически

Скидка в проекте внезапно стала нулевой. Известно: десять коммитов назад всё работало. Вместо ручного перебора `bisect` делит интервал пополам, а проверку выполняет скрипт: код выхода `0` означает «хороший» коммит, `1` — «плохой». Проверка — одна строка в `check.sh`.

```bash
git init -q shop && cd shop
printf '#!/bin/sh\n# exit 0 = the commit is good, 1 = bad\n[ "$(cat discount.txt)" = "10" ]\n' > check.sh
chmod +x check.sh
echo 10 > discount.txt && git add . && git commit -qm "Initial: discount 10"
for i in 1 2 3 4 5 6; do echo "note $i" > note$i.txt; git add .; git commit -qm "Change $i"; done
echo 0 > discount.txt && git commit -qam "Refactor pricing"
for i in 7 8; do echo "note $i" > note$i.txt; git add .; git commit -qm "Change $i"; done
git log --oneline | wc -l
echo "--- let bisect run the check on every step"
git bisect start HEAD HEAD~9 >/dev/null
git bisect run ./check.sh 2>&1 | grep -E "^running|is the first bad commit" | sed 's/^[0-9a-f]* is/<hash> is/'
git show -s --format='culprit: %s' refs/bisect/bad
git bisect reset 2>&1 | tail -1
echo "--- undo the culprit without touching the later commits"
git revert --no-edit HEAD~2 >/dev/null
cat discount.txt
git log --oneline | head -2
```

```text
10
--- let bisect run the check on every step
running './check.sh'
running './check.sh'
running './check.sh'
running './check.sh'
<hash> is the first bad commit
culprit: Refactor pricing
Switched to branch 'main'
--- undo the culprit without touching the later commits
10
10ab2ed Revert "Refactor pricing"
978cc82 Change 8
```

### Разбор

- `git bisect start HEAD HEAD~9` задаёт плохой конец (`HEAD`) и хороший (`HEAD~9`). На десяти коммитах хватило четырёх запусков скрипта: каждый запуск сокращает интервал вдвое (логарифм по основанию 2).
- `git bisect run ./check.sh` сам переключается между коммитами, запускает проверку и по коду выхода решает, куда двигаться; итог — «first bad commit» («Refactor pricing»).
- `git bisect reset` возвращает ветку и рабочее дерево в исходное состояние: после поиска нужно обязательно выйти из режима.
- Найденный коммит отменён через `git revert`: поздние коммиты остались (см. [модуль 04](../04-undoing-changes/basics.ru.md)). Код выхода `125` в скрипте означает «пропустить коммит» (например, он не собирается).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| вернуть ветку после `branch -D` или `reset --hard` | `git reflog` + `git branch name hash` | искать в `git log` (недостижимое там не видно) |
| найти коммит, сломавший код, на сотнях коммитов | `git bisect` (лучше `bisect run`) | ручной перебор версий |
| поломка видна только ручной проверкой | `bisect` с ответами `good`/`bad` | гадать по `git log` |
| утрачены несохранённые правки | не восстановить; использовать резервные копии IDE | `reflog` (там только коммиты) |
| нужно узнать, что делал коллега | его репозиторий или журнал сервера | ваш `reflog` |

Сравнение с аналогами: Аналога reflog в SVN нет: удалённая ревизия на сервере потеряна. В Git страховка локальна и работает без сети, но ограничена по времени. `bisect` соответствует «отладке делением пополам» из других сред; автоматизация (`bisect run`) особенно удобна вместе с тестами ([треки о тестировании](../../../python/modules/12-testing-pytest/overview.ru.md)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему `git log` не показывает коммиты после `branch -D`, а `git reflog` показывает?
2. Сколько запусков проверки понадобится `bisect` примерно для 1000 коммитов?
3. Что означает код выхода `125` в скрипте для `git bisect run`?

<details>
<summary>Ответы</summary>

1. `git log` проходит только по достижимым коммитам, начиная с веток; reflog хранит историю перемещений указателей, включая коммиты, на которые больше нет веток.
2. Около десяти, потому что 2¹⁰ = 1024: каждый запуск делит интервал пополам.
3. «Пропустить»: коммит нельзя проверить (например, он не собирается), и `bisect` исключает его из поиска.

</details>

## Ошибки новичка

- ❌ Паниковать после `reset --hard` → ✅ `git reflog` и `reset --hard HEAD@{1}`.
- ❌ Пытаться восстановить по `git log` → ✅ `git log` показывает только достижимое, нужен `reflog`.
- ❌ Забыть `git bisect reset` → ✅ вы останетесь в отсоединённом состоянии посреди истории.

## Итоги

- `git reflog` — журнал перемещений `HEAD`: из него возвращают ветки (`git branch name hash`) и состояние после `reset --hard` (`HEAD@{1}`).
- Журнал локальный и срок хранения ограничен; несохранённые правки в нём не появляются.
- `git bisect` делит интервал между хорошим и плохим коммитом пополам: `git bisect start`, `good`, `bad`.
- `git bisect run script` автоматизирует поиск: код `0` — хороший, `1`–`127` (кроме `125`) — плохой, `125` — пропустить.
- После поиска обязательно `git bisect reset`.

**Дальше:** как автоматизировать проверки при каждом коммите — хуки и атрибуты — в [модуле 10](../10-hooks-and-attributes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Отмена изменений](../04-undoing-changes/basics.ru.md)

## Источники

- [Pro Git: Maintenance and Data Recovery](https://git-scm.com/book/en/v2/Git-Internals-Maintenance-and-Data-Recovery)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-bisect](https://git-scm.com/docs/git-bisect)
