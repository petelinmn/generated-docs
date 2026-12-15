---
title: "Rebase: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Rebase: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Rebase выполняется так:

1. Находит коммиты, которые есть в вашей ветке, но не в новой основе (`основа..ветка`), и откладывает их список (`.git/rebase-merge/git-rebase-todo`).
2. Переводит `HEAD` в **отсоединённое** состояние на новой основе.
3. Для каждого коммита выполняет `cherry-pick`: применяет его изменение как трёхстороннее слияние.
4. В конце переставляет ветку на новый кончик и записывает в `reflog` `rebase (finish)`.

Поэтому каждая копия получает нового родителя и новый хеш, а коммиты, чьё изменение уже есть в основе (эквивалентный патч), пропускаются. Метки `ORIG_HEAD` и reflog хранят старое положение.

В конфликте стороны **поменяны местами**: «ours» — это основа, на которую вы переносите (она уже в `HEAD`), «theirs» — ваш воспроизводимый коммит. При `merge` наоборот.

`rebase -i` по умолчанию **отбрасывает коммиты слияния** и выстраивает остальные линейно; `--rebase-merges` пересоздаёт структуру ветвления.

## Справочник

### Основные ключи

| Ключ | Действие |
|---|---|
| `-i`, `--interactive` | список команд в редакторе |
| `--onto <новая>` | основа, на которую переносить |
| `--root` | переписать с самого первого коммита |
| `--autosquash` | переставить `fixup!`/`squash!` |
| `--autostash` | спрятать правки на время |
| `--exec <cmd>`, `-x` | команда после каждого коммита |
| `--update-refs` | двигать промежуточные ветки |
| `--rebase-merges[=...]`, `-r` | сохранить слияния |
| `--keep-base` | не менять основу |
| `-X<стратегия-опция>` | например `-Xtheirs`, `-Xours` (стороны для rebase поменяны) |
| `--no-ff`, `--force-rebase` | пересоздать коммиты, даже если они не меняются |
| `--continue`, `--skip`, `--abort`, `--quit`, `--edit-todo` | управление остановленным rebase |

### Команды списка

| Команда | Действие |
|---|---|
| `pick`, `reword`, `edit`, `squash`, `fixup`, `drop` | см. продвинутый уровень |
| `fixup -C`, `-c` | взять сообщение этого коммита вместо предыдущего |
| `exec`, `break` | выполнить команду; остановиться |
| `label`, `reset`, `merge` | воссоздание слияний при `--rebase-merges` |
| `update-ref` | передвинуть ветку (создаётся `--update-refs`) |

### Настройки

| Параметр | Значение |
|---|---|
| `rebase.autoSquash` | всегда `--autosquash` для `-i` |
| `rebase.autoStash` | всегда `--autostash` |
| `rebase.updateRefs` | всегда `--update-refs` |
| `pull.rebase` | `git pull` делает rebase |
| `rebase.missingCommitsCheck` | `warn` или `error`, если из списка пропали строки |

## Подвохи

### rebase копирует, а не переносит

```console
$ git reflog -3
7db17ca HEAD@{0}: rebase (finish): returning to refs/heads/feature
7db17ca HEAD@{1}: rebase (pick): F2
de2bf1f HEAD@{2}: rebase (pick): F1
```

Старые коммиты живут в reflog до очистки; поэтому ошибку можно откатить `git reset --hard ORIG_HEAD`.

### Слияние внутри ветки исчезает

```console
$ git rebase main                   # the branch contained a merge commit
$ git log --oneline --graph | head -5
* 18a0795 RY
* 2c913d5 RX
* 2d6542a RZ
* 268b311 M3
* fb54c4e M2
```

Без `--rebase-merges` коммит слияния выбрасывается, и его разрешение конфликтов пропадает. Если ветка содержит слияния, нужен `-r`.

### Опубликованная ветка

```console
$ git rebase main                   # ft was already pushed
Successfully rebased and updated refs/heads/ft.
$ git push
 ! [rejected]        ft -> ft (non-fast-forward)
error: failed to push some refs to '/tmp/tmp.3gSFwCamoc/srv.git'
hint: Updates were rejected because the tip of your current branch is behind
$ git push --force-with-lease
 + c6de840...2c3b0d9 ft -> ft (forced update)
```

Коллега, у которого остался старый `ft`, при `git pull` получит расхождение и сольёт «двойников» ваших коммитов: каждое изменение окажется в истории дважды.

### --ours и --theirs наоборот

При конфликте в rebase `git checkout --ours файл` берёт версию **основы** (то, на что переносите), а `--theirs` — вашего коммита. Из-за этого `-Xtheirs` при rebase означает «предпочесть мои коммиты».

### Коммит остался пустым

Если изменение коммита уже есть в основе, Git пропускает его сам; если коммит стал пустым после ручного разрешения, rebase остановится: решите `git rebase --skip` или `git commit --allow-empty`.

### Дата коммита меняется

Дата автора сохраняется, дата коммиттера — нет: после rebase все копии получают текущую дату коммиттера. В `git log` порядок по умолчанию идёт по дате коммиттера.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| `rebase` | линейная история, нет шума слияний | переписывает хеши, повторные конфликты |
| `merge` | история точная и безопасная | коммиты слияния, нелинейный граф |
| `merge --squash` | один чистый коммит | теряется детальная история |
| `cherry-pick` | точечный перенос | дубли при последующем слиянии |
| `rerere` | запоминает решения конфликтов | включать осознанно |

## Вопросы с собеседований

**1. Чем rebase отличается от merge?**

<details><summary>Ответ</summary>

`merge` соединяет ветки коммитом слияния и сохраняет историю как есть. `rebase` воспроизводит коммиты поверх другой основы, создавая копии с новыми хешами и линейную историю.

</details>

**2. Почему нельзя делать rebase публичных коммитов?**

<details><summary>Ответ</summary>

Копии у других остаются со старыми хешами; при обмене история расходится, изменения дублируются.

</details>

**3. Что делает `git rebase --onto A B C`?**

<details><summary>Ответ</summary>

Берёт коммиты, которые есть в `C`, но не в `B`, и воспроизводит их поверх `A`.

</details>

**4. Как объединить три последних коммита в один?**

<details><summary>Ответ</summary>

`git rebase -i HEAD~3`, оставить `pick` у первого, у остальных `squash` или `fixup`; либо `git reset --soft HEAD~3` и новый коммит.

</details>

**5. Как отменить rebase, который уже завершился?**

<details><summary>Ответ</summary>

`git reset --hard ORIG_HEAD` сразу после него или `git reflog` и `reset --hard` на запись до `rebase (start)`.

</details>

**6. Что такое autosquash?**

<details><summary>Ответ</summary>

Режим `rebase -i`, при котором коммиты `fixup!` и `squash!` автоматически ставятся под нужный коммит и сливаются.

</details>

**7. Почему при rebase `--theirs` — это ваши изменения?**

<details><summary>Ответ</summary>

Потому что rebase стоит на новой основе («ours») и применяет ваши коммиты по одному («theirs»).

</details>

**8. Подвох: после rebase ветки со слиянием коммит слияния пропал. Почему?**

<details><summary>Ответ</summary>

Без `--rebase-merges` слияния отбрасываются, коммиты выстраиваются линейно.

</details>

**9. Как проверить, что каждый коммит ветки проходит тесты?**

<details><summary>Ответ</summary>

`git rebase main --exec 'make test'`: команда выполняется после каждого коммита.

</details>

**10. Зачем `--force-with-lease` после rebase?**

<details><summary>Ответ</summary>

История разошлась, обычный push отклонён; lease перезапишет ветку, только если сервер не менялся с вашего последнего `fetch`.

</details>

**11. Что делает `--update-refs`?**

<details><summary>Ответ</summary>

Передвигает и промежуточные ветки, которые указывали на переносимые коммиты.

</details>

**12. Чем `squash` отличается от `fixup`?**

<details><summary>Ответ</summary>

Оба вливают коммит в предыдущий; `squash` объединяет сообщения и открывает редактор, `fixup` отбрасывает сообщение.

</details>

## Шпаргалка

```bash
git rebase main                      # перенести ветку
git rebase -i HEAD~4                 # прибрать четыре коммита
git commit --fixup <хеш> && git rebase -i --autosquash main
git rebase --onto main старая ветка
git rebase main --exec 'make test'
git rebase --continue | --skip | --abort
git reset --hard ORIG_HEAD           # откат завершённого rebase
git push --force-with-lease          # после rebase опубликованной ветки
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Отмена изменений](../04-undoing-changes/expert.ru.md)

## Источники

- [git-rebase](https://git-scm.com/docs/git-rebase)
- [git-rebase: Merge strategies / ours и theirs](https://git-scm.com/docs/git-rebase#_merge_strategies)
- [git-config: rebase.*](https://git-scm.com/docs/git-config#Documentation/git-config.txt-rebaseautoSquash)
