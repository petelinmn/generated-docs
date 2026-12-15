---
title: "Квиз: Подмодули и subtree"
lang: ru
track: git
kind: module
doc: quiz
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Подмодули и subtree

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что родитель хранит о подмодуле в дереве?

- A) Копию файлов
- B) Хеш коммита (gitlink, режим `160000`)
- C) Только URL
- D) Архив

<details><summary>Ответ</summary>

**B.** URL и путь — в `.gitmodules`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как клонировать проект вместе с подмодулями?

<details><summary>Ответ</summary>

`git clone --recurse-submodules` или `git submodule update --init` после обычного клона.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что нужно сделать в родителе после `pull` внутри подмодуля?

- A) Ничего
- B) `git add путь` и `commit`
- C) Пересоздать подмодуль
- D) `git submodule deinit`

<details><summary>Ответ</summary>

**B.** Новый указатель попадает в репозиторий только после коммита.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что показывает `git diff --submodule`?

<details><summary>Ответ</summary>

Коммиты подмодуля, отличающие старый указатель от нового.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что означает `+` в `git submodule status`?

- A) Подмодуль не инициализирован
- B) Подмодуль на другом коммите, чем записано в родителе
- C) Есть конфликт
- D) Подмодуль удалён

<details><summary>Ответ</summary>

**B.** `-` — не инициализирован, `U` — конфликт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему коммиты в подмодуле на detached HEAD легко потерять?

<details><summary>Ответ</summary>

Их не удерживает ни одна ветка; после `submodule update -f` они остаются только в reflog.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `push.recurseSubmodules=check`?

- A) Для ускорения push
- B) Не даёт отправить родитель, если коммит подмодуля не опубликован
- C) Для шифрования
- D) Для удаления подмодуля

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как выполнить команду во всех подмодулях?

<details><summary>Ответ</summary>

`git submodule foreach 'команда'`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `--squash` в `git subtree add`?

<details><summary>Ответ</summary>

Сворачивает историю библиотеки в один коммит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Какое преимущество subtree для новичков в команде?

<details><summary>Ответ</summary>

Клонируется как обычный репозиторий, никаких `--init`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему `git submodule add /tmp/lib путь` падает с `transport 'file' not allowed`?

<details><summary>Ответ</summary>

Начиная с Git 2.38.1 транспорт `file` запрещён по умолчанию (`protocol.file.allow`) из соображений безопасности.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что остаётся после `deinit` и `git rm`?

- A) Ничего
- B) Репозиторий подмодуля в `.git/modules/…`
- C) Запись в дереве
- D) Строка в `.gitmodules`

<details><summary>Ответ</summary>

**B.** Его удаляют вручную.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что делает `git submodule sync`?

<details><summary>Ответ</summary>

Переносит URL из `.gitmodules` в `.git/config`, если он изменился.
→ [Экспертная теория](expert.ru.md)

</details>
