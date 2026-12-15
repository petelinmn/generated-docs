---
title: "Квиз: Процессы работы"
lang: ru
track: git
kind: module
doc: quiz
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Процессы работы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `git merge --no-ff`?

- A) Запрещает слияние
- B) Создаёт коммит слияния даже при возможной перемотке
- C) Удаляет ветку
- D) Выполняет rebase

<details><summary>Ответ</summary>

**B.** На графе остаётся видна ветка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько коммитов добавит `git merge --squash topic` с двумя коммитами в `topic`?

<details><summary>Ответ</summary>

Ни одного сама: изменения попадают в индекс, а один итоговый коммит вы создаёте сами.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему ветки должны жить недолго?

<details><summary>Ответ</summary>

Чем дольше она расходится с `main`, тем больше конфликтов и сложнее ревью.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое pull request?

- A) Команда Git
- B) Функция хостинга: предложение слить ветку с ревью и проверками
- C) Тип тега
- D) Синоним `git pull`

<details><summary>Ответ</summary>

**B.** Git сам PR не знает, под ним обычные ветки и слияния.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как перенести одно исправление из `main` в `release/1.0`?

- A) `git merge main`
- B) `git cherry-pick -x <хеш>` на ветке `release/1.0`
- C) `git rebase main`
- D) `git revert <хеш>`

<details><summary>Ответ</summary>

**B.** `A` принесёт и все остальные изменения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что означает `-` в выводе `git cherry -v`?

<details><summary>Ответ</summary>

Эквивалентный патч уже есть в ветке; `+` — коммит ещё не перенесён.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему после squash-слияния `git branch -d topic` отказывает?

<details><summary>Ответ</summary>

Коммиты ветки не достижимы из `main`; Git не считает её слитой. Нужен `-D`.
→ [Базовая теория](basics.ru.md)

</details>

## 8. 🟡 Что покажет `git describe` на коммите через один после `v1.1`?

- A) `v1.1`
- B) `v1.1-1-g<хеш>`
- C) `1.1`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Тег, число коммитов после него и хеш.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как передать коммит без общего сервера?

<details><summary>Ответ</summary>

`git format-patch`, затем `git am`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что делает `-x` у `cherry-pick`?

<details><summary>Ответ</summary>

Дописывает в сообщение «(cherry picked from commit …)» с хешем оригинала.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Чем Git flow отличается от trunk-based по времени жизни веток?

<details><summary>Ответ</summary>

В Git flow ветки `develop`, `release/*` долгоживущие; в trunk-based все ветки задач короткие, основная ветка единственная.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 `git describe` падает с ошибкой в репозитории с лёгкими тегами. Почему?

- A) Их нет вообще
- B) По умолчанию учитываются только аннотированные
- C) Нужен `git gc`
- D) Теги не отправлены

<details><summary>Ответ</summary>

**B.** Используйте `--tags` или `--always`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему `cherry-pick` коммита слияния без `-m` падает?

<details><summary>Ответ</summary>

У слияния два родителя, и Git не знает, относительно какого считать изменение. `-m 1` — относительно первого.
→ [Экспертная теория](expert.ru.md)

</details>
