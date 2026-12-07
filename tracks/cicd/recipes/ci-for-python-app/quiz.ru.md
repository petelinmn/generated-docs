---
title: "Квиз: CI для Python-проекта"
lang: ru
track: cicd
kind: recipe
doc: quiz
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Квиз: CI для Python-проекта

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Куда поместить pytest?

- A) Никуда
- B) В группу зависимостей `dev`
- C) В `dependencies`
- D) В `build-system`

<details><summary>Ответ</summary>

**B.** Пользователям пакета он не нужен.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что проверяет `ruff format --check`?

- A) Тесты
- B) Уязвимости
- C) Формат без изменения файлов
- D) Типы

<details><summary>Ответ</summary>

**C.** Для CI.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем матрица Python?

- A) Ускорить один тест
- B) Заменить lock
- C) Для публикации
- D) Проверить все поддерживаемые версии

<details><summary>Ответ</summary>

**D.** Поведение различается.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Зависимость добавлена без `uv lock`, `--locked`:

- A) Ошибка
- B) Тихо установит
- C) Обновит lock
- D) Пропустит тесты

<details><summary>Ответ</summary>

**A.** Lock обязан быть актуален.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 А `--frozen`?

- A) Удалит lock
- B) Установит по старому lock, новой зависимости не будет
- C) Тоже ошибка
- D) Установит новую зависимость

<details><summary>Ответ</summary>

**B.** Актуальность не проверяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что даёт `--output-format github` у ruff?

- A) Публикацию отчёта на PyPI
- B) Ничего
- C) Аннотации в pull request
- D) Автоисправление

<details><summary>Ответ</summary>

**C.** Это команды workflow.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему отчёты выгружают с `!cancelled()`?

- A) Так быстрее
- B) Иначе нет доступа
- C) Это обязательно
- D) Они нужнее всего при провале

<details><summary>Ответ</summary>

**D.** Условие по умолчанию — успех.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 pytest не нашёл тестов. Код:

- A) 5
- B) 0
- C) 1
- D) 2

<details><summary>Ответ</summary>

**A.** Отдельный код.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что нужно job публикации на PyPI?

- A) Личный компьютер
- B) `id-token: write` и Trusted Publisher
- C) Пароль в репозитории
- D) `contents: write`

<details><summary>Ответ</summary>

**B.** Токен выдаётся по OIDC.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему сборка и публикация разделены?

- A) PyPI требует два workflow
- B) Не нужно разделять
- C) Права на публикацию не достаются коду сборки
- D) Так быстрее

<details><summary>Ответ</summary>

**C.** Минимальные привилегии.
→ [Экспертная теория](expert.ru.md)

</details>
