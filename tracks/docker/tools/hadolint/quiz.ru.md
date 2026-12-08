---
title: "Квиз: hadolint"
lang: ru
track: docker
kind: library
doc: quiz
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# Квиз: hadolint

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужно ли hadolint собирать образ?

- A) Только в CI
- B) Нет
- C) Да
- D) Только для `RUN`

<details><summary>Ответ</summary>

**B.** Анализ статический.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто проверяет shell в `RUN`?

- A) Python
- B) Никто
- C) ShellCheck
- D) BuildKit

<details><summary>Ответ</summary>

**C.** Отсюда правила `SC`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что плохо в `FROM python:latest`?

- A) Тег не существует
- B) Образ не скачивается
- C) Ничего
- D) Содержимое меняется со временем

<details><summary>Ответ</summary>

**D.** Сборка не воспроизводима.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем копировать локальные файлы?

- A) `COPY`
- B) `ADD`
- C) `RUN cp`
- D) `VOLUME`

<details><summary>Ответ</summary>

**A.** У `ADD` есть неочевидное поведение.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что меняет `--failure-threshold error`?

- A) Меняет формат
- B) Только код возврата
- C) Отключает проверки
- D) Исправляет файл

<details><summary>Ответ</summary>

**B.** Замечания всё равно выводятся.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Действие `# hadolint ignore=DL3008` над `RUN`:

- A) Весь проект
- B) Никакого
- C) Только эта инструкция
- D) Весь файл

<details><summary>Ответ</summary>

**C.** Для файла есть `global`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой формат подходит для code scanning?

- A) `tty`
- B) `gnu`
- C) `png`
- D) `sarif`

<details><summary>Ответ</summary>

**D.** SARIF понимают платформы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `RUN curl … | sh` без pipefail, curl упал:

- A) Сборка может пройти
- B) Всегда ошибка
- C) Повтор curl
- D) Отмена слоя

<details><summary>Ответ</summary>

**A.** Статус даёт последняя команда.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `docker build --check` на файле с замечаниями:

- A) Исправляет файл
- B) Возвращает ненулевой код
- C) Всегда 0
- D) Собирает образ

<details><summary>Ответ</summary>

**B.** Это видно в запусках.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Цена закрепления версий apt-пакетов:

- A) Больше слоёв
- B) Нет цены
- C) Их надо обновлять, старые исчезают
- D) Медленнее запуск контейнера

<details><summary>Ответ</summary>

**C.** Репозитории не хранят всё.
→ [Экспертная теория](expert.ru.md)

</details>
