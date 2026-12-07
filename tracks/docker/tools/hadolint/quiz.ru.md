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
updated: 2026-12-07
---

# Квиз: hadolint

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Кто проверяет shell в `RUN`?

- A) Никто
- B) ShellCheck
- C) BuildKit
- D) Python

<details><summary>Ответ</summary>

**B.** Отсюда правила `SC`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что плохо в `FROM python:latest`?

- A) Образ не скачивается
- B) Ничего
- C) Содержимое меняется со временем
- D) Тег не существует

<details><summary>Ответ</summary>

**C.** Сборка не воспроизводима.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем копировать локальные файлы?

- A) `ADD`
- B) `RUN cp`
- C) `VOLUME`
- D) `COPY`

<details><summary>Ответ</summary>

**D.** У `ADD` есть неочевидное поведение.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что меняет `--failure-threshold error`?

- A) Только код возврата
- B) Отключает проверки
- C) Исправляет файл
- D) Меняет формат

<details><summary>Ответ</summary>

**A.** Замечания всё равно выводятся.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Действие `# hadolint ignore=DL3008` над `RUN`:

- A) Никакого
- B) Только эта инструкция
- C) Весь файл
- D) Весь проект

<details><summary>Ответ</summary>

**B.** Для файла есть `global`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой формат подходит для code scanning?

- A) `gnu`
- B) `png`
- C) `sarif`
- D) `tty`

<details><summary>Ответ</summary>

**C.** SARIF понимают платформы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `RUN curl … | sh` без pipefail, curl упал:

- A) Всегда ошибка
- B) Повтор curl
- C) Отмена слоя
- D) Сборка может пройти

<details><summary>Ответ</summary>

**D.** Статус даёт последняя команда.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `docker build --check` на файле с замечаниями:

- A) Возвращает ненулевой код
- B) Всегда 0
- C) Собирает образ
- D) Исправляет файл

<details><summary>Ответ</summary>

**A.** Это видно в запусках.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Цена закрепления версий apt-пакетов:

- A) Нет цены
- B) Их надо обновлять, старые исчезают
- C) Медленнее запуск контейнера
- D) Больше слоёв

<details><summary>Ответ</summary>

**B.** Репозитории не хранят всё.
→ [Экспертная теория](expert.ru.md)

</details>
