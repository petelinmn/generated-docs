---
title: "Квиз: Внутреннее устройство"
lang: ru
track: git
kind: module
doc: quiz
slug: 11-internals
part: 3
tags: [git, internals, objects, blob, tree, commit, refs, packfile, sha-256, plumbing]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Внутреннее устройство

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Из чего состоит идентификатор объекта Git?

- A) Из имени файла
- B) Из хеша от `тип размер\0содержимое`
- C) Из даты создания
- D) Из номера по порядку

<details><summary>Ответ</summary>

**B.** Поэтому одинаковое содержимое даёт одинаковый хеш.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что хранит `blob`?

<details><summary>Ответ</summary>

Содержимое файла без имени; имя и права лежат в `tree`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что такое ветка?

- A) Копия репозитория
- B) Файл с хешем одного коммита
- C) Список всех коммитов
- D) Тип объекта

<details><summary>Ответ</summary>

**B.** Файл `.git/refs/heads/имя`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что содержит `.git/HEAD` на ветке `main`?

<details><summary>Ответ</summary>

`ref: refs/heads/main`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какая команда превращает индекс в объект `tree`?

- A) `commit-tree`
- B) `write-tree`
- C) `update-ref`
- D) `hash-object`

<details><summary>Ответ</summary>

**B.** `commit-tree` создаёт коммит из готового дерева.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем лёгкий тег отличается от аннотированного?

<details><summary>Ответ</summary>

Лёгкий — ссылка на коммит; аннотированный — отдельный объект `tag` с автором, датой и сообщением.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему после `git gc` каталог `.git/objects` стал намного меньше?

- A) Удалены коммиты
- B) Рыхлые объекты упакованы в pack, похожие версии хранятся дельтами
- C) Сжат рабочий каталог
- D) Удалены теги

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем нужен `packed-refs`?

<details><summary>Ответ</summary>

Хранит много ссылок одним файлом вместо тысяч мелких; Git сначала ищет файл-ссылку, затем в `packed-refs`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что означает стадия `0` в `git ls-files -s`?

<details><summary>Ответ</summary>

Обычная запись без конфликта; `1`/`2`/`3` — предок, наша и их версии при конфликте.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как получить хеш дерева коммита?

<details><summary>Ответ</summary>

`git rev-parse HEAD^{tree}`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему нельзя закоммитить пустой каталог?

<details><summary>Ответ</summary>

Каталоги существуют только как записи `tree`, а пустое дерево не создаётся; кладут `.gitkeep`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Гарантирует ли хеш коммита, что автор настоящий?

- A) Да
- B) Нет: он защищает целостность, а поля автора произвольны
- C) Только для тегов
- D) Только в SHA-256

<details><summary>Ответ</summary>

**B.** Подлинность даёт подпись.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что значит режим `160000` в дереве?

<details><summary>Ответ</summary>

Gitlink: запись о коммите другого репозитория — так хранятся подмодули.
→ [Экспертная теория](expert.ru.md)

</details>
