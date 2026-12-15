---
title: "Квиз: Большие репозитории"
lang: ru
track: git
kind: module
doc: quiz
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Квиз: Большие репозитории

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `git clone --depth 1`?

- A) Скачивает только один файл
- B) Скачивает только последний коммит
- C) Скачивает одну ветку без истории и объектов
- D) Создаёт пустой репозиторий

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как докачать историю поверхностного клона?

<details><summary>Ответ</summary>

`git fetch --unshallow`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что не скачивает `--filter=blob:none`?

- A) Коммиты
- B) Деревья
- C) Содержимое файлов
- D) Теги

<details><summary>Ответ</summary>

**C.** Они докачиваются при `checkout`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что ограничивает `sparse-checkout`?

<details><summary>Ответ</summary>

Набор файлов и папок в рабочем каталоге.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `--depth 1` не уменьшил `.git` в тестовом репозитории?

- A) Это ошибка Git
- B) Все файлы существуют в последнем коммите, а старых версий нет
- C) `--depth` не работает с `file://`
- D) Нужен `--filter`

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что хранит `commit-graph`?

<details><summary>Ответ</summary>

Метаданные коммитов для быстрого обхода истории.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем нужен Git LFS?

- A) Ускоряет `git status`
- B) Хранит большие файлы вне истории, оставляя в репозитории указатель
- C) Сжимает коммиты
- D) Заменяет `.gitignore`

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой режим клона выбрать для CI, которому нужен только снимок?

<details><summary>Ответ</summary>

`--depth 1`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Какую комбинацию взять для монорепозитория, где нужен один сервис?

<details><summary>Ответ</summary>

`--filter=blob:none --sparse`, затем `sparse-checkout set путь`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как посмотреть, какие объекты отсутствуют в частичном клоне?

<details><summary>Ответ</summary>

`git rev-list --objects --all --missing=print`.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему `incremental-repack` может завершиться ошибкой в свежем репозитории?

<details><summary>Ответ</summary>

Нет pack-файлов, которые можно проиндексировать; сначала нужен `git gc`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Уменьшает ли `sparse-checkout` размер объектов в `.git`?

- A) Да, всегда
- B) Нет: только совместно с частичным клоном они не скачиваются
- C) Только для тегов
- D) Только при `--depth`

<details><summary>Ответ</summary>

**B.**
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что произойдёт с `git blame` в `blob:none`-клоне без сети?

<details><summary>Ответ</summary>

Потребуются отсутствующие blob старых версий, команда завершится ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>
