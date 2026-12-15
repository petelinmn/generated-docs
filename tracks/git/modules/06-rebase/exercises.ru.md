---
title: "Упражнения: Rebase"
lang: ru
track: git
kind: module
doc: exercises
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Rebase

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Обновить ветку

**Задача:** `main` ушла вперёд на один коммит. Перенесите `feature` на её кончик без коммита слияния.

**Ожидаемый результат:** история линейна: `Base`, `M1`, `F1`, `F2`.

<details><summary>Подсказка</summary>

Находясь на `feature`, выполните rebase на `main`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Сжать «wip»

**Задача:** у вас коммиты `Work 1` — `Work 4`. Объедините первые два, удалите третий, переименуйте четвёртый.

**Ожидаемый результат:** три коммита: `Base`, `Work 1`, `Work 4, reworded`.

<details><summary>Подсказка</summary>

`rebase -i`, команды `squash`, `drop`, `reword`.

</details>

<details><summary>Решение</summary>

```console
$ # the list after editing (squash 2 into 1, drop 3, reword 4):
pick 311712f # Work 1
squash caf139f # Work 2
drop 55fb16e # Work 3
reword 8994f65 # Work 4
$ git log --oneline
db6ccc2 Work 4, reworded
ded19b3 Work 1
163d7c2 Base
```

</details>

## 3. 🟡 Исправить старый коммит

**Задача:** после `Add a1` и `Add a2` вы поняли, что забыли строку в `a1`. Исправьте так, чтобы история осталась из двух коммитов.

**Ожидаемый результат:** два коммита; `a1` содержит обе строки.

<details><summary>Подсказка</summary>

`git commit --fixup` и autosquash.

</details>

<details><summary>Решение</summary>

```console
$ git log --oneline | head -3
b78b033 fixup! Add a1
546d40f Add a2
be2c653 Add a1
$ GIT_SEQUENCE_EDITOR=true git rebase -i --autosquash main
Rebasing (2/3)Rebasing (3/3)Successfully rebased and updated refs/heads/ai.
$ git log --oneline | head -2
4587009 Add a2
6d86379 Add a1
$ cat a1                            # the fixup was folded into "Add a1"
1
1b
```

</details>

## 4. 🔴 Вынуть ветку из чужой

**Задача:** `feat2` выросла из `dev`, а `dev` не готова. Перенесите на `main` только коммиты `feat2`.

**Ожидаемый результат:** история `feat2` — `FEAT` поверх `main`, без `D1`.

<details><summary>Подсказка</summary>

`--onto` с тремя аргументами.

</details>

<details><summary>Решение</summary>

```console
$ git log --oneline --graph base2..feat2    # feat2 grew out of dev, dev out of base2
* 9ab759e FEAT
* e1c4e46 D1
$ git rebase --onto main dev feat2          # take what is after dev and put it on main
Rebasing (1/1)Successfully rebased and updated refs/heads/feat2.
$ git log --oneline | head -2
7102225 FEAT
268b311 M3
```

</details>
