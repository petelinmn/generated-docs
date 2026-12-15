---
title: "Квиз: Переписывание истории"
lang: ru
track: git
kind: module
doc: quiz
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Переписывание истории

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему переписывание старого коммита меняет хеши потомков?

- A) Git пересчитывает все хеши при каждой команде
- B) Потомок хранит хеш родителя, а хеш коммита считается от содержимого
- C) Так устроен `reflog`
- D) Меняется только дата

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой фильтр `filter-branch` быстрее для удаления файла: `--tree-filter` или `--index-filter`?

<details><summary>Ответ</summary>

`--index-filter`: он не распаковывает дерево на диск.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где `filter-branch` хранит старую версию ветки?

- A) `refs/original/…`
- B) `.git/backup`
- C) В заметках
- D) Нигде

<details><summary>Ответ</summary>

**A.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как исправить автора в нескольких последних коммитах?

<details><summary>Ответ</summary>

`git rebase --exec 'git commit --amend --no-edit --reset-author -q'` с нужной базой (или `--root` для всей истории).
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Файл удалён `filter-branch`. Доступен ли его blob?

- A) Нет, сразу удалён
- B) Да, пока есть `refs/original`, reflog и не выполнен `gc --prune=now`
- C) Только на сервере
- D) Только в stash

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какова правильная последовательность очистки?

<details><summary>Ответ</summary>

Переписать → удалить `refs/original` → `reflog expire --expire=now --all` → `gc --prune=now`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `--force-with-lease`?

- A) То же, что `--force`
- B) Отправляет, только если ветка на сервере совпадает с известной вам
- C) Блокирует ветку
- D) Создаёт копию

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему `--force-with-lease` может перезаписать чужой коммит?

<details><summary>Ответ</summary>

Если сделан `fetch`, а новые коммиты вы не проверили, «ожидаемое» значение уже обновлено. Укажите хеш явно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Для чего `git range-diff`?

<details><summary>Ответ</summary>

Сравнить старую и новую версии серии коммитов после rebase или переписывания.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Пароль попал в публичный репозиторий. Первое действие?

- A) `filter-branch`
- B) Отозвать пароль
- C) Удалить репозиторий
- D) `git revert`

<details><summary>Ответ</summary>

**B.** Остальное — после: кэши и форки сохраняют копию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что происходит с заметками `git notes` при переписывании?

<details><summary>Ответ</summary>

Остаются привязаны к старым хешам, если не настроено копирование (`notes.rewriteRef`).
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Чем `filter-repo` принципиально отличается от `filter-branch` по реализации?

- A) Он читает поток `fast-export` и пишет `fast-import`, без процесса на коммит
- B) Работает только на сервере
- C) Не меняет хеши
- D) Переписывает объекты на месте

<details><summary>Ответ</summary>

**A.**
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Когда вместо переписывания нужно использовать `revert`?

<details><summary>Ответ</summary>

Когда ошибка в общей ветке, на которую опираются другие, и секрет удалять не требуется.
→ [Экспертная теория](expert.ru.md)

</details>
