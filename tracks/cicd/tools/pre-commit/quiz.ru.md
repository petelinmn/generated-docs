---
title: "Квиз: pre-commit"
lang: ru
track: cicd
kind: library
doc: quiz
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-07
---

# Квиз: pre-commit

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какие файлы проверяет коммит?

- A) Файлы из `.gitignore`
- B) Те, что в индексе
- C) Все файлы
- D) Только новые

<details><summary>Ответ</summary>

**B.** Это быстро.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что задаёт `rev`?

- A) Ветку проекта
- B) Номер запуска
- C) Версию репозитория hooks
- D) Версию Python

<details><summary>Ответ</summary>

**C.** Тег или хэш.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делать после `files were modified by this hook`?

- A) Удалить hook
- B) Переустановить
- C) `git reset --hard`
- D) Просмотреть, `git add`, повторить

<details><summary>Ответ</summary>

**D.** Исправления уже в файлах.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что делает `language: fail`?

- A) Падает, если есть подходящие файлы
- B) Падает всегда, даже без файлов
- C) Запускает тесты
- D) Отключает hook

<details><summary>Ответ</summary>

**A.** Удобно для запрета файлов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Как пропустить один hook?

- A) Только удалить из конфига
- B) `SKIP=id`
- C) `--skip id`
- D) `NOHOOK=id`

<details><summary>Ответ</summary>

**B.** Переменная окружения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что получает свой скрипт?

- A) Ничего
- B) JSON
- C) Имена файлов аргументами
- D) Diff на stdin

<details><summary>Ответ</summary>

**C.** Если `pass_filenames` не выключен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно для hook сообщения коммита?

- A) Только `pre-commit install` без настроек
- B) Сервер git
- C) `always_run`
- D) `stages: [commit-msg]` и установка этого типа

<details><summary>Ответ</summary>

**D.** Помогает `default_install_hook_types`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Почему нужен повтор в CI?

- A) Локальный hook можно не ставить или обойти
- B) CI быстрее
- C) hooks не работают на Linux
- D) Не нужен

<details><summary>Ответ</summary>

**A.** Принуждение — на сервере.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Секрет закоммичен через `--no-verify`. Что делать?

- A) Ничего
- B) Отозвать секрет
- C) Достаточно удалить файл
- D) Включить hook

<details><summary>Ответ</summary>

**B.** Он остаётся в истории.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Новый hook добавлен, старые нарушения:

- A) Сломают каждый коммит
- B) Игнорируются навсегда
- C) Найдутся только при `--all-files` или изменении файла
- D) Исправятся сами

<details><summary>Ответ</summary>

**C.** Проверяются изменённые файлы.
→ [Экспертная теория](expert.ru.md)

</details>
