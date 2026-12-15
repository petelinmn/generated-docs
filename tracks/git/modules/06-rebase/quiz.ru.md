---
title: "Квиз: Rebase"
lang: ru
track: git
kind: module
doc: quiz
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Rebase

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что происходит с хешами коммитов при rebase?

- A) Не меняются
- B) Меняются: создаются копии с новыми родителями
- C) Удаляются навсегда
- D) Переходят в тег

<details><summary>Ответ</summary>

**B.** Старые коммиты остаются в reflog.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что сделать, если rebase остановился на конфликте и вы запутались?

<details><summary>Ответ</summary>

`git rebase --abort` вернёт ветку в исходное состояние.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чьи коммиты нельзя переписывать rebase?

- A) Ещё не отправленные
- B) Уже забранные другими
- C) Любые локальные
- D) Первого коммита

<details><summary>Ответ</summary>

**B.** Копии у других останутся со старыми хешами.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как продолжить rebase после решения конфликта?

<details><summary>Ответ</summary>

`git add` файлов и `git rebase --continue`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как объединить три последних коммита в один в интерактивном режиме?

- A) `git rebase -i HEAD~3`, у второго и третьего `squash`
- B) `git merge HEAD~3`
- C) `git revert HEAD~3`
- D) `git cherry-pick HEAD~3`

<details><summary>Ответ</summary>

**A.** `fixup` сделает то же без редактирования сообщения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Для чего `git commit --fixup <хеш>` и `rebase --autosquash`?

<details><summary>Ответ</summary>

Коммит получает тему `fixup! …`, а autosquash ставит его под нужный коммит и вливает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `git rebase --onto main dev feat`?

- A) Переносит `feat` целиком на `main`
- B) Переносит коммиты `feat`, которых нет в `dev`, на `main`
- C) Сливает `dev` в `feat`
- D) Удаляет `dev`

<details><summary>Ответ</summary>

**B.** Нужно, когда `feat` выросла из `dev`, а переносить надо только её.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как проверить, что каждый коммит серии проходит тест?

<details><summary>Ответ</summary>

`git rebase main --exec 'команда'`; rebase остановится на первом коммите, где команда упала.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что нужно, чтобы отправить ветку после rebase?

- A) Обычный `git push`
- B) `git push --force-with-lease`
- C) `git pull`
- D) Ничего

<details><summary>Ответ</summary>

**B.** История разошлась; обычный push отклонён.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что делает `rebase.autoStash`?

<details><summary>Ответ</summary>

Прячет незакоммиченные правки на время rebase и возвращает их после.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 При конфликте во время rebase `git checkout --theirs файл` даёт…

- A) версию основы
- B) версию воспроизводимого коммита (вашу)
- C) общего предка
- D) пустой файл

<details><summary>Ответ</summary>

**B.** Стороны поменяны: «ours» — основа, «theirs» — ваш коммит.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему после rebase ветки со слиянием коммит слияния пропал?

<details><summary>Ответ</summary>

Без `--rebase-merges` rebase выбрасывает коммиты слияния и выстраивает остальные линейно.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Как откатить только что завершённый rebase?

<details><summary>Ответ</summary>

`git reset --hard ORIG_HEAD` или найти положение до `rebase (start)` в `git reflog`.
→ [Экспертная теория](expert.ru.md)

</details>
