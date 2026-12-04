---
title: "Квиз: Переиспользование"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: Переиспользование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой триггер делает workflow переиспользуемым?

- A) `repository_dispatch`
- B) `workflow_call`
- C) `workflow_dispatch`
- D) `workflow_run`

<details><summary>Ответ</summary>

**B.** Остальные — события запуска, а не вызова.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где указывается `uses` для reusable workflow?

- A) В `on`
- B) В `env`
- C) На уровне job
- D) На уровне шага

<details><summary>Ответ</summary>

**C.** Composite action вызывается шагом.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какие ключи обязательны в `action.yml`?

- A) `name`, `inputs`, `outputs`
- B) `runs` и `branding`
- C) Только `runs`
- D) `name`, `description`, `runs`

<details><summary>Ответ</summary>

**D.** Остальные ключи необязательны.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что обязательно у шага `run` в composite action?

- A) `shell`
- B) `id`
- C) `name`
- D) `working-directory`

<details><summary>Ответ</summary>

**A.** Composite не наследует `defaults.run`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Может ли composite action принимать секреты через `secrets:`?

- A) Только с `inherit`
- B) Нет, только значения через `inputs`
- C) Да
- D) Только `GITHUB_TOKEN`

<details><summary>Ответ</summary>

**B.** Секреты принимает reusable workflow.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Вызывающий workflow задал `env: APP: shop`. Что увидит шаг вызываемого workflow в `${{ env.APP }}`?

- A) Ошибку
- B) Значение из `vars`
- C) Пустую строку
- D) `shop`

<details><summary>Ответ</summary>

**C.** `APP=''` в примере.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Reusable workflow вызван матрицей из двух версий. Что в `needs.test.outputs.summary`?

- A) Массив из двух значений
- B) Значение первого вызова
- C) Пусто
- D) Значение последнего успешно завершившегося вызова

<details><summary>Ответ</summary>

**D.** Output один на все вызовы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Может ли вызываемый workflow выдать себе `contents: write`, если у вызывающего `contents: read`?

- A) Нет, права можно только понизить
- B) Да
- C) Да, через `secrets: inherit`
- D) Только в той же организации

<details><summary>Ответ</summary>

**A.** Во вложенных workflow права те же или строже.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Откуда JavaScript action без библиотек берёт input `who`?

- A) Из `with.json`
- B) Из переменной `INPUT_WHO`
- C) Из аргументов командной строки
- D) Из `$GITHUB_OUTPUT`

<details><summary>Ответ</summary>

**B.** Имя в верхнем регистре с префиксом `INPUT_`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Job на `windows-latest` использует Docker action. Что будет?

- A) Шаг пропустится
- B) Запустится в WSL
- C) Ошибка: Docker actions работают только на Linux
- D) Образ соберётся под Windows

<details><summary>Ответ</summary>

**C.** Для кроссплатформенности — JavaScript.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 `secrets: inherit` при вызове workflow из репозитория другой организации. Что будет?

- A) Передаются все секреты
- B) Передаются только секреты окружения
- C) Передаётся только `GITHUB_TOKEN`
- D) Не работает: `inherit` — только в пределах организации или enterprise

<details><summary>Ответ</summary>

**D.** Ограничение документации.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Сколько уникальных reusable workflows можно вызвать из одного файла?

- A) До 50, включая вложенные деревья
- B) До 10
- C) До 20, без вложенных
- D) Без ограничений

<details><summary>Ответ</summary>

**A.** 10 — это предел уровней вложенности.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему потребители закрепляют actions по SHA, а не по тегу `v1`?

- A) SHA короче
- B) Тег можно передвинуть на другой код, SHA неизменяем
- C) Тег медленнее скачивается
- D) Теги не поддерживаются

<details><summary>Ответ</summary>

**B.** Защита от подмены кода.
→ [Экспертная теория](expert.ru.md)

</details>
