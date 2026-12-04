---
title: "Квиз: Quality gates"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Квиз: Quality gates

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Job `lint` красный, но PR можно слить. Почему?

- A) Нужен `permissions: checks: write`
- B) Проверка не отмечена обязательной в защите ветки
- C) Линтер работает только на `main`
- D) Нужен `continue-on-error`

<details><summary>Ответ</summary>

**B.** Блокирует обязательная проверка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `--cov-fail-under=90`?

- A) Показывает только 90% строк
- B) Повышает покрытие до 90%
- C) Ненулевой код выхода при покрытии ниже 90%
- D) Пропускает тесты при покрытии ниже 90%

<details><summary>Ответ</summary>

**C.** `FAIL Required test coverage of 90% not reached`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему в CI запускают `ruff format --check`, а не `ruff format`?

- A) `--check` быстрее
- B) Без `--check` ruff не работает в CI
- C) Разницы нет
- D) Без `--check` файлы исправятся на раннере, и проверка пройдёт

<details><summary>Ответ</summary>

**D.** `--check` показывает diff и падает.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем `--output-format=github` у линтера?

- A) Ошибки становятся аннотациями в diff PR
- B) Линтер публикует результаты в GitHub Pages
- C) Без него ruff не находит ошибок
- D) Ускоряет проверку

<details><summary>Ответ</summary>

**A.** Строки `::error file=…`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Почему версию линтера закрепляют?

- A) Иначе не работает кэш
- B) Новая версия с новыми правилами не должна внезапно ломать CI
- C) Старые версии быстрее
- D) Так требует GitHub

<details><summary>Ответ</summary>

**B.** Обновления — отдельными PR через Dependabot.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Какое право нужно workflow CodeQL для загрузки результатов?

- A) `contents: write`
- B) `packages: write`
- C) `security-events: write`
- D) `checks: write`

<details><summary>Ответ</summary>

**C.** Результаты загружаются в code scanning.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Нужен ли шаг сборки между `init` и `analyze` CodeQL для Python?

- A) Да, всегда
- B) Да, `pip install`
- C) Только с default setup
- D) Нет, только для компилируемых языков

<details><summary>Ответ</summary>

**D.** Python анализируется по исходникам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что по умолчанию значит `fail-on-severity` в dependency-review-action?

- A) `low`
- B) `critical`
- C) `high`
- D) Не падать никогда

<details><summary>Ответ</summary>

**A.** Значения: low, moderate, high, critical.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Какой `package-ecosystem` обновляет версии actions в workflow?

- A) `docker`
- B) `github-actions`
- C) `actions`
- D) `npm`

<details><summary>Ответ</summary>

**B.** Директория — `/`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Чем Renovate отличается от Dependabot?

- A) Только обновления безопасности
- B) Работает только в GitLab
- C) Отдельный инструмент для многих платформ с гибкими правилами и автослиянием
- D) Это новое имя Dependabot

<details><summary>Ответ</summary>

**C.** Конфигурация — `renovate.json`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Переименовали job `test` в `tests`, все PR заблокированы. Почему?

- A) Имена jobs нельзя менять
- B) Сбросился кэш
- C) Нужен новый токен
- D) Защита ветки ждёт проверку со старым именем

<details><summary>Ответ</summary>

**D.** Обязательная проверка задаётся именем.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему покрытие 100% не гарантирует хороших тестов?

- A) Покрытие считает выполненные строки, а не проверки
- B) Покрытие считается неточно
- C) Покрытие не учитывает ветки
- D) Гарантирует

<details><summary>Ответ</summary>

**A.** Тест без `assert` даёт то же покрытие.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Без настройки `cooldown` Dependabot предложит версию, вышедшую час назад?

- A) Только для обновлений безопасности
- B) Нет: для обновлений версий по умолчанию пауза 3 дня
- C) Да, сразу
- D) Нет, пауза 30 дней

<details><summary>Ответ</summary>

**B.** На обновления безопасности пауза не действует.
→ [Экспертная теория](expert.ru.md)

</details>
