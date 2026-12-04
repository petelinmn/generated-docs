---
title: "Квиз: Git для CI/CD"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Квиз: Git для CI/CD

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда `git merge` делает fast-forward?

- A) Только с `--squash`
- B) Когда целевая ветка не ушла вперёд с момента ответвления
- C) Всегда
- D) При конфликте

<details><summary>Ответ</summary>

**B.** Указатель просто сдвигается; `--no-ff` заставит создать коммит слияния.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `git merge --abort` при конфликте?

- A) Удаляет ветку
- B) Коммитит с маркерами
- C) Возвращает состояние до слияния
- D) Принимает свою версию

<details><summary>Ответ</summary>

**C.** `git status --short` после него пуст.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какие теги видит `git describe` без `--tags`?

- A) Только лёгкие
- B) Все
- C) Только подписанные
- D) Только аннотированные

<details><summary>Ответ</summary>

**D.** С одним лёгким тегом он падает с подсказкой `try --tags`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что означает `v1.0.0-1-g055e575`?

- A) Тег v1.0.0, 1 коммит после него, хеш 055e575
- B) Версия 1.0.0-1
- C) Первая сборка
- D) Ветка g055e575

<details><summary>Ответ</summary>

**A.** Формат `git describe`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Зачем pull request в CI/CD?

- A) Он заменяет CI
- B) Точка, где CI проверяет изменение и проходит ревью до слияния
- C) Чтобы скачать код
- D) Чтобы создать тег

<details><summary>Ответ</summary>

**B.** Обязательные проверки блокируют красный PR.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Почему после squash-слияния ветка не в `git branch --merged`?

- A) Ошибка Git
- B) Нужен `git fetch`
- C) Её коммиты не попали в `main`, там новый коммит
- D) Squash удаляет ветку

<details><summary>Ответ</summary>

**C.** Удалять — `git branch -D`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что произошло при `git push --force-with-lease` с ответом `stale info`?

- A) Ветка перезаписана
- B) Нет сети
- C) Нужен `--force`
- D) На сервере появились коммиты, которых вы не видели, push отклонён

<details><summary>Ответ</summary>

**D.** `--force` в той же ситуации стёр бы чужой коммит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой тип Conventional Commit поднимает MINOR-версию?

- A) `feat`
- B) `fix`
- C) `docs`
- D) `chore`

<details><summary>Ответ</summary>

**A.** `fix` → PATCH, `!`/`BREAKING CHANGE` → MAJOR.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что нужно workflow для работы с merge queue?

- A) Ничего
- B) Событие `merge_group`
- C) Событие `schedule`
- D) `fetch-depth: 0`

<details><summary>Ответ</summary>

**B.** Иначе проверки в очереди не запустятся.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Сколько правил защиты веток действует на одну ветку одновременно?

- A) Ни одного, если есть rulesets
- B) Два
- C) Одно; rulesets — сколько угодно и вместе с ним
- D) Сколько угодно

<details><summary>Ответ</summary>

**C.** При конфликте действует самое строгое правило.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему в CI `git describe` пишет `No names found`?

- A) Нет прав
- B) Теги не поддерживаются в CI
- C) Нужна другая версия Git
- D) Checkout по умолчанию берёт один коммит без тегов

<details><summary>Ответ</summary>

**D.** `fetch-depth: 0` решает проблему.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 На каком коммите проверяется PR в `pull_request`?

- A) На тестовом коммите слияния `refs/pull/N/merge`
- B) На последнем коммите ветки PR
- C) На `main`
- D) На теге

<details><summary>Ответ</summary>

**A.** Так проверяется результат будущего слияния.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Два PR по отдельности зелёные, после обоих слияний `main` красная. Что защищает?

- A) `fetch-depth: 0`
- B) Merge queue или требование актуальной ветки
- C) Squash
- D) Лёгкие теги

<details><summary>Ответ</summary>

**B.** Каждый PR проверяется вместе с актуальной целью.
→ [Экспертная теория](expert.ru.md)

</details>
