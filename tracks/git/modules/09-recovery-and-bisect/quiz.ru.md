---
title: "Квиз: Восстановление и bisect"
lang: ru
track: git
kind: module
doc: quiz
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Восстановление и bisect

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что показывает `git reflog`?

- A) Историю коммитов ветки
- B) Журнал перемещений `HEAD` и веток
- C) Список тегов
- D) Журнал сервера

<details><summary>Ответ</summary>

**B.** Это локальный журнал, в том числе отброшенных коммитов.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Вы выполнили `git branch -D feature`. Что делать?

<details><summary>Ответ</summary>

Найти хеш последнего коммита в `git reflog` и `git branch feature <хеш>`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `git bisect`?

- A) Делит репозиторий на два
- B) Бинарным поиском по истории находит первый «плохой» коммит
- C) Сливает две ветки
- D) Удаляет старые коммиты

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что обязательно выполнить после bisect?

<details><summary>Ответ</summary>

`git bisect reset`: вернуться на исходную ветку.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как вернуть коммит после `git reset --hard HEAD~2`?

- A) Невозможно
- B) `git reset --hard HEAD@{1}`
- C) `git revert HEAD`
- D) `git pull`

<details><summary>Ответ</summary>

**B.** Запись `HEAD@{1}` — положение до сброса.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что означает код возврата `125` скрипта в `bisect run`?

<details><summary>Ответ</summary>

Коммит нельзя проверить — пропустить его.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Где найти файл, добавленный в индекс, а затем стёртый `reset --hard`?

- A) В `git log`
- B) В dangling blob через `git fsck --lost-found`
- C) В `git stash list`
- D) Нигде

<details><summary>Ответ</summary>

**B.** Файл остался в базе объектов без ссылок.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как отменить завершившийся rebase?

<details><summary>Ответ</summary>

`git reset --hard ORIG_HEAD` сразу после него или `reflog` и возврат к записи перед `rebase (start)`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Скрипт для `bisect run` лежит в репозитории и «пропал». Почему?

<details><summary>Ответ</summary>

Отслеживаемый скрипт меняется при переключении коммитов, в старых его может не быть. Храните его вне репозитория.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как сохранить и повторить сессию bisect?

<details><summary>Ответ</summary>

`git bisect log > файл`, затем `git bisect replay файл`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Сколько по умолчанию хранятся записи reflog на достижимые и недостижимые коммиты?

- A) 90 и 30 дней
- B) 30 и 90 дней
- C) вечно
- D) 7 дней

<details><summary>Ответ</summary>

**A.** (`gc.reflogExpire` и `gc.reflogExpireUnreachable`.)
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему reflog не поможет восстановить ветку, удалённую коллегой на сервере?

<details><summary>Ответ</summary>

Reflog локальный и не передаётся при `push`/`clone`; ваш reflog не содержит действий на сервере.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему нестабильный тест ломает `bisect run`?

<details><summary>Ответ</summary>

Бинарный поиск предполагает, что результат детерминирован; флейки приведут к случайному «первому плохому» коммиту.
→ [Экспертная теория](expert.ru.md)

</details>
