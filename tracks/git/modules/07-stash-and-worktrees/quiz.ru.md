---
title: "Квиз: Stash и рабочие деревья"
lang: ru
track: git
kind: module
doc: quiz
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Stash и рабочие деревья

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что вернёт `git stash`, если в каталоге есть только новый неотслеживаемый файл?

- A) Спрячет файл
- B) Сообщит, что нет локальных изменений
- C) Удалит файл
- D) Закоммитит файл

<details><summary>Ответ</summary>

**B.** По умолчанию прячутся только изменения отслеживаемых файлов; для новых нужен `-u`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем `pop` отличается от `apply`?

<details><summary>Ответ</summary>

`pop` удаляет запись после применения, `apply` оставляет.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как увидеть список спрятанных записей?

- A) `git stash list`
- B) `git log stash`
- C) `git stash show -all`
- D) `git branch --stash`

<details><summary>Ответ</summary>

**A.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `git worktree add ../hotfix -b hotfix`?

<details><summary>Ответ</summary>

Создаёт рабочий каталог `../hotfix` с новой веткой `hotfix` на той же базе объектов; основной каталог остаётся нетронутым.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Файл был в индексе, после `stash pop` он «изменён, но не добавлен». Как сохранить индекс?

- A) `git stash pop --index`
- B) `git stash apply -f`
- C) `git add` после `pop` — иначе нельзя
- D) `git stash -u`

<details><summary>Ответ</summary>

**A.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как спрятать вместе с неотслеживаемыми и игнорируемыми файлами?

<details><summary>Ответ</summary>

`git stash -a` (`--all`); `-u` прячет только неотслеживаемые.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `git stash pop` дал конфликт. Что с записью?

- A) Удалена
- B) Остаётся в стеке
- C) Превращена в ветку
- D) Закоммичена

<details><summary>Ответ</summary>

**B.** После разрешения её удаляют вручную: `git stash drop`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как спрятать только один файл?

<details><summary>Ответ</summary>

`git stash push -- путь`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему `git worktree add ../x main` не работает?

<details><summary>Ответ</summary>

Ветка `main` уже открыта в другом рабочем дереве; ветку можно держать только в одном.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Вы удалили каталог дополнительного дерева командой `rm -rf`. Что в `git worktree list`?

- A) Ничего не изменится
- B) Дерево помечено `prunable`
- C) Репозиторий повреждён
- D) Ветка удалена

<details><summary>Ответ</summary>

**B.** `git worktree prune` уберёт запись.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Сколько родителей у коммита stash, созданного с `-u`?

<details><summary>Ответ</summary>

Три: `HEAD`, коммит индекса и коммит неотслеживаемых файлов.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Как вернуть запись stash после `git stash drop`?

- A) Никак
- B) `git fsck --unreachable`, затем `git stash store`
- C) `git stash undo`
- D) `git reflog stash`

<details><summary>Ответ</summary>

**B.** Запись — обычный коммит, пока не собран мусор.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что останется после `git worktree remove ../hotfix`?

<details><summary>Ответ</summary>

Ветка `hotfix` и её коммиты: удаляется только каталог и регистрация. Ветку нужно слить или удалить отдельно.
→ [Экспертная теория](expert.ru.md)

</details>
