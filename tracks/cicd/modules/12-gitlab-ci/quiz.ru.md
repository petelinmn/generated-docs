---
title: "Квиз: GitLab CI/CD"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 12-gitlab-ci
part: 2
tags: [ci,cd,gitlab-ci,pipelines,rules,ci-components,review-apps]
versions: "GitLab CI/CD 19.x, GitLab Runner, python:3.12-slim, docker:29"
status: draft
updated: 2026-12-04
---

# Квиз: GitLab CI/CD

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как выполняются jobs одной стадии?

- A) Только вручную
- B) Параллельно; следующая стадия ждёт их успешного завершения
- C) По очереди в порядке в файле
- D) В одном контейнере

<details><summary>Ответ</summary>

**B.** Порядок между стадиями, параллельность внутри.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Ни одно правило в `rules` job не совпало. Что будет?

- A) Пайплайн падает
- B) Job становится ручным
- C) Job не добавляется в пайплайн
- D) Job запускается с `on_success`

<details><summary>Ответ</summary>

**C.** Первое совпавшее правило решает; нет совпадений — нет job.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему на push в ветку с открытым MR создаются два пайплайна?

- A) Ошибка GitLab
- B) Из-за `interruptible`
- C) Из-за двух раннеров
- D) Branch pipeline и MR pipeline без `workflow:rules`, которые их разводят

<details><summary>Ответ</summary>

**D.** Шаблон с `$CI_OPEN_MERGE_REQUESTS`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем артефакты отличаются от кэша?

- A) Артефакты гарантированно передаются в следующие стадии; кэш — необязательное ускорение
- B) Ничем
- C) Кэш передаётся в следующие стадии, артефакты нет
- D) Артефакты живут вечно

<details><summary>Ответ</summary>

**A.** Кэш может не найтись.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 MR-пайплайн из feature-ветки не видит переменную `DEPLOY_KEY`. Вероятная причина?

- A) Переменные недоступны в MR
- B) Переменная protected, а ветка не защищена
- C) Переменная masked
- D) Нужен `needs`

<details><summary>Ответ</summary>

**B.** Protected — только защищённые ветки и теги.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает `needs: []`?

- A) Job ждёт все стадии
- B) Job не получает переменных
- C) Job стартует сразу при создании пайплайна
- D) Job никогда не запускается

<details><summary>Ответ</summary>

**C.** Пустой список зависимостей.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Сколько jobs создаст `parallel:matrix` с `PYTHON_VERSION: [3.12, 3.13]` и `DB: [postgres, sqlite]`?

- A) 2
- B) 1
- C) 8
- D) 4

<details><summary>Ответ</summary>

**D.** Все комбинации, максимум 200.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `strategy: mirror` у триггер-job?

- A) Чтобы статус триггер-job повторял статус дочернего пайплайна
- B) Чтобы зеркалировать репозиторий
- C) Чтобы запустить пайплайн дважды
- D) Чтобы копировать переменные

<details><summary>Ответ</summary>

**A.** Без него триггер успешен сразу после создания дочернего пайплайна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как подставить входной параметр компонента в его конфигурацию?

- A) `%inputs.stage%`
- B) `$[[ inputs.stage ]]`
- C) `${{ inputs.stage }}`
- D) `$INPUT_STAGE`

<details><summary>Ответ</summary>

**B.** `${{ }}` — синтаксис GitHub Actions.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как удалить review app после слияния MR?

- A) `resource_group`
- B) Удалить `.gitlab-ci.yml`
- C) `on_stop` с job, у которого `environment.action: stop`, и `auto_stop_in`
- D) `when: always` у deploy

<details><summary>Ответ</summary>

**C.** GitLab запускает stop-job при удалении ветки или по таймеру.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Job `lint` упал: `sh: 1: ruff: not found`, хотя ruff ставился в `test`. Почему?

- A) ruff не работает в GitLab
- B) Нужен `needs: [test]`
- C) Нужен `cache: policy: push`
- D) Каждый job — новый контейнер; установленное не переносится

<details><summary>Ответ</summary>

**D.** Код 127 — команда не найдена.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Плановый пайплайн запускает job с `rules: - changes: [src/**/*]` каждый раз. Почему?

- A) Без push-события `changes` всегда истинно; нужен `compare_to`
- B) Шаблон неверный
- C) Расписание игнорирует rules
- D) Нужен `when: never`

<details><summary>Ответ</summary>

**A.** То же для новых веток, тегов, ручных запусков.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Можно ли использовать в `rules` переменную, которую job записал в dotenv-артефакт?

- A) Только в `workflow:rules`
- B) Нет: rules вычисляются при создании пайплайна
- C) Да, в следующей стадии
- D) Да, через `needs`

<details><summary>Ответ</summary>

**B.** Jobs к этому моменту ещё не выполнялись.
→ [Экспертная теория](expert.ru.md)

</details>
