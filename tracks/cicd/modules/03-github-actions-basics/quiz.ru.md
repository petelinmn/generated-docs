---
title: "Квиз: Основы GitHub Actions"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: Основы GitHub Actions

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где должны лежать файлы workflow?

- A) `ci/`
- B) `.github/workflows/`
- C) `.github/actions/`
- D) В корне репозитория

<details><summary>Ответ</summary>

**B.** В другом месте GitHub их не увидит.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как выполняются два job без `needs`?

- A) По алфавиту
- B) Только первый
- C) Параллельно на разных машинах
- D) По очереди на одной машине

<details><summary>Ответ</summary>

**C.** `act -l` показал оба на стадии 0.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему в job нет файлов репозитория?

- A) Нет `runs-on`
- B) Раннер Windows
- C) Нужен `fetch-depth: 0`
- D) Нет шага `actions/checkout`

<details><summary>Ответ</summary>

**D.** Без checkout рабочая папка пуста.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какие типы активности `pull_request` запускают workflow по умолчанию?

- A) `opened`, `synchronize`, `reopened`
- B) Все типы
- C) Только `opened`
- D) `closed`

<details><summary>Ответ</summary>

**A.** Остальные — через `types`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Почему нет кнопки Run workflow для `workflow_dispatch`, добавленного в ветке фичи?

- A) Нужен self-hosted раннер
- B) Файл должен быть в ветке по умолчанию
- C) Нужен `schedule`
- D) Нужны inputs

<details><summary>Ответ</summary>

**B.** То же для `schedule`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Шаг записал `BUILD_MODE=release` в `$GITHUB_ENV`. Когда переменная видна?

- A) Во всех jobs
- B) Только в `outputs`
- C) Со следующего шага того же job
- D) Сразу в этом шаге

<details><summary>Ответ</summary>

**C.** Первый шаг вывел `unset`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как job `deploy` получает версию из job `build`?

- A) `steps.ver.outputs.version`
- B) Через `GITHUB_ENV`
- C) Никак
- D) `needs.build.outputs.version` при объявленных `outputs`

<details><summary>Ответ</summary>

**D.** `steps` видны только внутри своего job.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Упал шаг 4 из 7. Какие шаги выполнятся дальше?

- A) Только с `if: failure()` или `always()`
- B) Все
- C) Никакие
- D) Только последний

<details><summary>Ответ</summary>

**A.** Неявное условие шагов — `success()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `continue-on-error: true` у шага?

- A) Пропускает шаг
- B) Падение шага не валит job
- C) Повторяет шаг
- D) Скрывает лог

<details><summary>Ответ</summary>

**B.** Шаг `step 3` выполнился после `exit 1`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как скрыть значение, вычисленное во время запуска?

- A) `::debug::`
- B) `GITHUB_ENV`
- C) `::add-mask::значение`
- D) `::group::`

<details><summary>Ответ</summary>

**C.** Лог показал `token is ***`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему шаг `false | echo hi` без `shell` успешен?

- A) GitHub игнорирует пайпы
- B) `echo` всегда успешен
- C) Ошибка act
- D) Оболочка по умолчанию `bash -e {0}` без `pipefail`

<details><summary>Ответ</summary>

**D.** С `shell: bash` шаг падает.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что выведет `echo ${{ matrix.v }}` при `v: [3.10]`?

- A) `3.1`
- B) `3.10`
- C) Ошибку YAML
- D) Пустую строку

<details><summary>Ответ</summary>

**A.** YAML читает `3.10` как число.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Какие права у `GITHUB_TOKEN` в PR из форка?

- A) Как у владельца форка
- B) Только чтение, секреты не передаются
- C) Полные
- D) Токена нет

<details><summary>Ответ</summary>

**B.** Защита от вредоносных PR.
→ [Экспертная теория](expert.ru.md)

</details>
