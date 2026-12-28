---
title: "Rebase: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rebase: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Слияние из [модуля 02](../02-branching-and-merging/basics.ru.md) сохраняет историю как есть, и в ней появляются коммиты слияния. Иногда нужна линейная история, где ветка выглядит выросшей из текущего `main`. Для этого служит `rebase`. К концу модуля читатель умеет:

- перенести ветку на новую базу и объяснить, почему меняются хеши;
- решать конфликты при `rebase`, продолжать, пропускать и отменять;
- свёртывать правки в нужные коммиты (`--fixup`, `--autosquash`);
- следовать «золотому правилу»: не переписывать опубликованное.

## Модель: пересадка коммитов

**Rebase** («перебазирование», смена основы) берёт коммиты вашей ветки, откладывает их и **применяет заново**, один за другим, поверх другой точки. Аналогия: пересадка растения. Каждый коммит — это снимок плюс ссылка на родителя; новый родитель означает другой хеш, поэтому после `rebase` у коммитов **новые хеши**, хотя изменения те же. Старые коммиты не исчезают сразу: они остаются в `git reflog`. **Интерактивный режим** (`-i`) дополнительно позволяет переставить, объединить (`squash`/`fixup`), переименовать или убрать коммиты.

```mermaid
flowchart LR
  subgraph before["before"]
    B1((Base)) --> M1((M1))
    B1 --> F1((F1)) --> F2((F2))
  end
  subgraph after["after rebase main"]
    B2((Base)) --> M2((M1)) --> F1b(("F1'")) --> F2b(("F2'"))
  end
```

## Идея

Ветка `feature` ответвилась от `Base`, а `main` ушла вперёд на коммит `M1`. Слияние добавило бы коммит слияния. Rebase вместо этого «пересаживает» `F1` и `F2` на кончик `main`.

```mermaid
flowchart LR
    subgraph до
    B1((Base)) --> M1a((M1))
    B1 --> F1a((F1)) --> F2a((F2))
    end
    subgraph после
    B2((Base)) --> M2((M1)) --> F1b(("F1′")) --> F2b(("F2′"))
    end
```

## Перенос ветки

```console
$ git log --oneline --graph --all
* 4b68bed M1
| * 8366b8f F2
| * e7336ef F1
|/
* 163d7c2 Base
$ git switch feature
$ git rebase main
Rebasing (1/2)Rebasing (2/2)Successfully rebased and updated refs/heads/feature.
$ git log --oneline --graph --all
* 7db17ca F2
* de2bf1f F1
* 4b68bed M1
* 163d7c2 Base
```

Хеши `F1` и `F2` изменились (`e7336ef` → `de2bf1f`): это уже другие коммиты с тем же содержимым. Старые никуда не делись:

```console
$ git reflog -3
7db17ca HEAD@{0}: rebase (finish): returning to refs/heads/feature
7db17ca HEAD@{1}: rebase (pick): F2
de2bf1f HEAD@{2}: rebase (pick): F1
```

После rebase `main` можно подтянуть простой перемоткой:

```console
$ git switch main
$ git merge --ff-only feature       # now a plain fast-forward
Updating 4b68bed..7db17ca
Fast-forward
$ git log --oneline
7db17ca F2
de2bf1f F1
4b68bed M1
163d7c2 Base
```

## Конфликты

Rebase применяет коммиты по одному и останавливается там, где не получается:

```console
$ git rebase main
hint: "git add/rm <conflicted_files>", then run "git rebase --continue".
hint: You can instead skip this commit: run "git rebase --skip".
hint: To abort and get back to the state before "git rebase", run "git rebase --abort".
Could not apply 61ef57d... # T1
$ git status -sb | head -2
## HEAD (no branch)
AA c.txt
$ echo merged > c.txt && git add c.txt
$ git rebase --continue
Successfully rebased and updated refs/heads/topic.
```

- В конфликтном состоянии вы «вне ветки» (`HEAD (no branch)`).
- Решите конфликт, `git add`, затем `git rebase --continue`.
- `git rebase --skip` отбросит текущий коммит; `--abort` вернёт всё как было.

## Отмена

```console
$ git rebase main
Could not apply cb0a825... # T2
$ git rebase --abort                # back to the state before the rebase
$ git status -sb | head -1
## t2
```

`--abort` безопасен в любой момент до завершения: ветка вернётся ровно к прежнему состоянию.

## Золотое правило

**Не делайте rebase коммитов, которые уже у других.** Их копии у коллег остаются со старыми хешами, и история разъедется. Свои ещё не отправленные коммиты — переписывайте сколько угодно.

## Сценарий: привести ветку в порядок перед слиянием

Рабочая ветка накопила исправление опечатки отдельным коммитом и коммит `wip`; тем временем `main` ушёл вперёд. Перед ревью ветку переносят на свежий `main` и сворачивают исправление в тот коммит, к которому оно относится. `git commit --fixup` помечает такой коммит, а `rebase -i --autosquash` сама ставит его рядом с целью. Редактор списка действий в примере подменён (`GIT_SEQUENCE_EDITOR=true`: принять предложенный порядок без правок).

```bash
git init -q shop && cd shop
echo base > app.txt && git add . && git commit -qm "Base"
git switch -qc feature
echo cart > cart.txt && git add . && git commit -qm "Add cart"
echo coupon > coupon.txt && git add . && git commit -qm "Add coupon"
echo "typo in the cart" >> cart.txt && git add . && git commit -q --fixup HEAD~1
echo wip > wip.txt && git add . && git commit -qm "wip"
git log --oneline
echo "--- main moved on in the meantime"
git switch -q main && echo news > news.txt && git add . && git commit -qm "News page" && git switch -q feature
echo "--- clean up and replant: --autosquash folds the fixup into its target"
GIT_SEQUENCE_EDITOR=true git rebase -q -i --autosquash main
git log --oneline --graph --all
git show --stat --format=%s HEAD~2 | head -4
echo "--- main can now fast-forward"
git switch -q main && git merge --ff-only feature | tail -2
```

```text
906246f wip
a9349b5 fixup! Add cart
23915ed Add coupon
0c6482b Add cart
5d143af Base
--- main moved on in the meantime
--- clean up and replant: --autosquash folds the fixup into its target
* f4fec49 wip
* 2edad8b Add coupon
* 978bf99 Add cart
* fb9dd07 News page
* 5d143af Base
Add cart

 cart.txt | 2 ++
 1 file changed, 2 insertions(+)
--- main can now fast-forward
 create mode 100644 coupon.txt
 create mode 100644 wip.txt
```

### Разбор

- До перебазирования четыре коммита: `Add cart`, `Add coupon`, `fixup! Add cart` и `wip`. Приставка `fixup!` в сообщении — метка для `--autosquash`.
- После `rebase -i --autosquash main` остаются три коммита поверх `News page`: исправление растворилось в `Add cart` (коммит `Add cart` теперь содержит и `cart.txt` с исправленной строкой), а граф линейный.
- Хеши всех перенесённых коммитов изменились: это новые коммиты с теми же изменениями. Поэтому, если ветка уже опубликована, потребуется `--force-with-lease` ([модуль 03](../03-remotes/basics.ru.md)), и действует золотое правило: перебазировать можно только то, чем не пользуются другие.
- Коммит `wip` остался: его можно удалить или объединить командами `drop` и `squash` в списке интерактивного режима.
- Наконец, `merge --ff-only` продвигает `main` простым перемещением указателя, без коммита слияния.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| обновить свою ветку на свежем `main` без коммита слияния | `git rebase main` | merge (если важна точная история) |
| убрать лишние и временные коммиты перед ревью | `rebase -i` (`fixup`, `squash`, `drop`) | оставить `wip` в истории |
| ветку уже забрали коллеги | merge | rebase (разойдутся хеши) |
| общая ветка `main` | merge или fast-forward | rebase |
| ошибся во время rebase | `git rebase --abort` | дорабатывать «как получится» |

Сравнение с аналогами: Основная альтернатива — слияние ([модуль 02](../02-branching-and-merging/basics.ru.md)): оно честно показывает, как развивалась работа, но засоряет историю коммитами слияния; `rebase` даёт линейную историю, но переписывает коммиты. Многие команды выбирают одно правило: `rebase` для своей ветки до публикации, merge для общих. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему после `git rebase main` у коммитов ветки другие хеши?
2. Что делать в середине `rebase` при конфликте и как отменить всё?
3. Почему нельзя делать `rebase` общей ветки, на которую уже ссылаются коллеги?

<details>
<summary>Ответы</summary>

1. Хеш коммита зависит от содержимого и от родителя; у перенесённых коммитов родитель другой, поэтому это новые коммиты с теми же изменениями.
2. Исправить файл, `git add`, затем `git rebase --continue`; `git rebase --skip` пропустит коммит, `git rebase --abort` вернёт состояние до начала.
3. У коллег останутся старые коммиты с прежними хешами, а у вас новые: история разойдётся, и потребуется ручное объединение.

</details>

## Ошибки новичка

- ❌ `git rebase` на общей ветке `main` → ✅ rebase только своей рабочей ветки.
- ❌ Паника при конфликте → ✅ `git rebase --abort` и разбор спокойно.
- ❌ Решать конфликт и забыть `git add` → ✅ `git rebase --continue` скажет, что осталось.
- ❌ Ждать, что `--ours` и `--theirs` означают то же, что при merge → ✅ при rebase стороны **поменяны** (подробнее в экспертном уровне).

## Итоги

- `rebase` применяет коммиты ветки заново поверх новой базы; хеши меняются.
- Конфликт решают поштучно: правка, `git add`, `git rebase --continue`; `--abort` возвращает всё назад.
- `commit --fixup` и `rebase -i --autosquash` сворачивают правки в нужные коммиты.
- Золотое правило: не переписывать коммиты, которые уже есть у других.
- После `rebase` основную ветку продвигают `merge --ff-only`.

**Дальше:** как временно отложить работу и вести несколько веток одновременно — `stash` и `worktree` — в [модуле 07](../07-stash-and-worktrees/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Rebasing](https://git-scm.com/book/en/v2/Git-Branching-Rebasing)
- [git-rebase](https://git-scm.com/docs/git-rebase)
