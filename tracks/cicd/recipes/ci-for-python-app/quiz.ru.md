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
updated: 2026-12-08
---

# Квиз: CI для Python-проекта

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `uv sync`?

- A) Публикует пакет
- B) Приводит окружение в соответствие с проектом
- C) Пушит в git
- D) Запускает тесты

<details><summary>Ответ</summary>

**B.** Установка по lock-файлу.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Куда поместить pytest?

- A) В `build-system`
- B) Никуда
- C) В группу зависимостей `dev`
- D) В `dependencies`

<details><summary>Ответ</summary>

**C.** Пользователям пакета он не нужен.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что проверяет `ruff format --check`?

- A) Типы
- B) Тесты
- C) Уязвимости
- D) Формат без изменения файлов

<details><summary>Ответ</summary>

**D.** Для CI.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем матрица Python?

- A) Проверить все поддерживаемые версии
- B) Ускорить один тест
- C) Заменить lock
- D) Для публикации

<details><summary>Ответ</summary>

**A.** Поведение различается.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зависимость добавлена без `uv lock`, `--locked`:

- A) Пропустит тесты
- B) Ошибка
- C) Тихо установит
- D) Обновит lock

<details><summary>Ответ</summary>

**B.** Lock обязан быть актуален.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 А `--frozen`?

- A) Установит новую зависимость
- B) Удалит lock
- C) Установит по старому lock, новой зависимости не будет
- D) Тоже ошибка

<details><summary>Ответ</summary>

**C.** Актуальность не проверяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `--output-format github` у ruff?

- A) Автоисправление
- B) Публикацию отчёта на PyPI
- C) Ничего
- D) Аннотации в pull request

<details><summary>Ответ</summary>

**D.** Это команды workflow.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему отчёты выгружают с `!cancelled()`?

- A) Они нужнее всего при провале
- B) Так быстрее
- C) Иначе нет доступа
- D) Это обязательно

<details><summary>Ответ</summary>

**A.** Условие по умолчанию — успех.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 pytest не нашёл тестов. Код:

- A) 2
- B) 5
- C) 0
- D) 1

<details><summary>Ответ</summary>

**B.** Отдельный код.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что нужно job публикации на PyPI?

- A) `contents: write`
- B) Личный компьютер
- C) `id-token: write` и Trusted Publisher
- D) Пароль в репозитории

<details><summary>Ответ</summary>

**C.** Токен выдаётся по OIDC.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему сборка и публикация разделены?

- A) Так быстрее
- B) PyPI требует два workflow
- C) Не нужно разделять
- D) Права на публикацию не достаются коду сборки

<details><summary>Ответ</summary>

**D.** Минимальные привилегии.
→ [Экспертная теория](expert.ru.md)

</details>
