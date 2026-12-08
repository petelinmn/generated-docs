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
updated: 2026-12-08
---

# Квиз: pre-commit

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где лежит конфигурация?

- A) `setup.cfg`
- B) `.pre-commit-config.yaml`
- C) `.git/config`
- D) `.github/hooks.yml`

<details><summary>Ответ</summary>

**B.** Файл в корне репозитория.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какие файлы проверяет коммит?

- A) Только новые
- B) Файлы из `.gitignore`
- C) Те, что в индексе
- D) Все файлы

<details><summary>Ответ</summary>

**C.** Это быстро.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что задаёт `rev`?

- A) Версию Python
- B) Ветку проекта
- C) Номер запуска
- D) Версию репозитория hooks

<details><summary>Ответ</summary>

**D.** Тег или хэш.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делать после `files were modified by this hook`?

- A) Просмотреть, `git add`, повторить
- B) Удалить hook
- C) Переустановить
- D) `git reset --hard`

<details><summary>Ответ</summary>

**A.** Исправления уже в файлах.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `language: fail`?

- A) Отключает hook
- B) Падает, если есть подходящие файлы
- C) Падает всегда, даже без файлов
- D) Запускает тесты

<details><summary>Ответ</summary>

**B.** Удобно для запрета файлов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как пропустить один hook?

- A) `NOHOOK=id`
- B) Только удалить из конфига
- C) `SKIP=id`
- D) `--skip id`

<details><summary>Ответ</summary>

**C.** Переменная окружения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что получает свой скрипт?

- A) Diff на stdin
- B) Ничего
- C) JSON
- D) Имена файлов аргументами

<details><summary>Ответ</summary>

**D.** Если `pass_filenames` не выключен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нужно для hook сообщения коммита?

- A) `stages: [commit-msg]` и установка этого типа
- B) Только `pre-commit install` без настроек
- C) Сервер git
- D) `always_run`

<details><summary>Ответ</summary>

**A.** Помогает `default_install_hook_types`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему нужен повтор в CI?

- A) Не нужен
- B) Локальный hook можно не ставить или обойти
- C) CI быстрее
- D) hooks не работают на Linux

<details><summary>Ответ</summary>

**B.** Принуждение — на сервере.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Секрет закоммичен через `--no-verify`. Что делать?

- A) Включить hook
- B) Ничего
- C) Отозвать секрет
- D) Достаточно удалить файл

<details><summary>Ответ</summary>

**C.** Он остаётся в истории.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Новый hook добавлен, старые нарушения:

- A) Исправятся сами
- B) Сломают каждый коммит
- C) Игнорируются навсегда
- D) Найдутся только при `--all-files` или изменении файла

<details><summary>Ответ</summary>

**D.** Проверяются изменённые файлы.
→ [Экспертная теория](expert.ru.md)

</details>
