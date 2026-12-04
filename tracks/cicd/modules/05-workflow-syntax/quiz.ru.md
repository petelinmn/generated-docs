---
title: "Квиз: Синтаксис workflow"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: Синтаксис workflow

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `LEVEL` задан на уровне workflow, job и шага. Что увидит шаг?

- A) Ошибку дублирования
- B) Значение уровня шага
- C) Значение уровня workflow
- D) Значение уровня job

<details><summary>Ответ</summary>

**B.** Ближайший уровень побеждает: `LEVEL=step`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какие кавычки используются для строк в выражениях?

- A) Любые
- B) Обратные
- C) Только одинарные
- D) Только двойные

<details><summary>Ответ</summary>

**C.** Двойные кавычки в выражении — ошибка.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт обращение к несуществующему свойству `github.event.foo`?

- A) Ошибку запуска
- B) `null` с предупреждением
- C) `false`
- D) Пустую строку

<details><summary>Ответ</summary>

**D.** Отсутствующее свойство — пустая строка.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Можно ли указать `branches` и `branches-ignore` для одного события?

- A) Нет, используют `branches` с `!`-шаблонами
- B) Да, применяются оба
- C) Да, побеждает `branches-ignore`
- D) Только для тегов

<details><summary>Ответ</summary>

**A.** Документация запрещает их сочетание.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что выведет `${{ join(fromJSON('[1, 2, 3]'), '+') }}`?

- A) `1,2,3`
- B) `1+2+3`
- C) `6`
- D) `[1, 2, 3]`

<details><summary>Ответ</summary>

**B.** `join` склеивает элементы разделителем.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 При `--input dry-run=false` (boolean) выполнится ли шаг с `if: github.event.inputs.dry-run`?

- A) Ошибка типа
- B) Только в act
- C) Да: там строка `'false'`, она истинна
- D) Нет: значение `false`

<details><summary>Ответ</summary>

**C.** Используйте `inputs.dry-run`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `test` упал. Какое условие запустит `report`, но не при отмене запуска?

- A) `needs.test.result == 'failure'`
- B) `success()`
- C) Условие не нужно
- D) `${{ !cancelled() }}`

<details><summary>Ответ</summary>

**D.** Без статусной функции действует неявный `success()`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем плох `paths-ignore: ['**.md']` для обязательной проверки?

- A) PR только с `.md` будет ждать проверку в Pending
- B) Проверка станет зелёной без запуска
- C) Workflow упадёт
- D) Ничем

<details><summary>Ответ</summary>

**A.** Пропущенный workflow не создаёт проверку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `concurrency` без `cancel-in-progress`, когда приходят три запуска подряд?

- A) Все три параллельно
- B) Первый выполняется, второй ожидающий отменяется, третий ждёт
- C) Все три выполняются по очереди
- D) Отменяется первый

<details><summary>Ответ</summary>

**B.** По умолчанию `queue: single` — один ожидающий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как передать вычисленный список шардов в матрицу?

- A) Матрица не может быть динамической
- B) Через артефакт
- C) JSON в `$GITHUB_OUTPUT` → `outputs` → `fromJSON(needs.plan.outputs.shards)`
- D) Через `GITHUB_ENV`

<details><summary>Ответ</summary>

**C.** Пример `Pipeline` дал три шарда.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что выведет шаг `Empty string in the ternary idiom` из примера Pitfall?

- A) `suffix=[]`
- B) `suffix=[true]`
- C) Ошибку выражения
- D) `suffix=[fallback]`

<details><summary>Ответ</summary>

**D.** `''` ложно, поэтому результатом становится правый операнд.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `if: !cancelled()` не работает?

- A) В YAML `!` — тег, значение становится пустым
- B) Функции `cancelled` нет
- C) Отрицание запрещено
- D) Нужен `always()`

<details><summary>Ответ</summary>

**A.** actionlint: `string should not be empty`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему actionlint ругается на `if: matrix.os == 'linux'` у job?

- A) Ошибка actionlint
- B) Условие job вычисляется до раскрытия матрицы
- C) `matrix` нельзя сравнивать со строкой
- D) Нужен `${{ }}`

<details><summary>Ответ</summary>

**B.** В `jobs.<id>.if` доступны `github`, `needs`, `vars`, `inputs`.
→ [Экспертная теория](expert.ru.md)

</details>
