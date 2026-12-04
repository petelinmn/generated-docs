---
title: "Квиз: Безопасность конвейера"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 14-pipeline-security
part: 3
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Квиз: Безопасность конвейера

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему `run: echo "${{ github.event.pull_request.title }}"` опасен?

- A) Выражения запрещены в `run`
- B) Заголовок подставляется в текст скрипта и может закрыть кавычку и добавить команды
- C) Заголовок может быть пустым
- D) `echo` не работает с Unicode

<details><summary>Ответ</summary>

**B.** В act job `vulnerable` выполнил `INJECTED…`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как правильно передать заголовок PR в скрипт?

- A) Через `toJSON()`
- B) Экранировать `\"`
- C) `env: TITLE: ${{ … }}` и `"$TITLE"` в скрипте
- D) В одинарных кавычках

<details><summary>Ответ</summary>

**C.** Переменная окружения — данные, не код.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `permissions: {}` на уровне workflow?

- A) Дать все права
- B) Отключить секреты
- C) Запретить запуск из форков
- D) Убрать все права по умолчанию; jobs получают нужные явно

<details><summary>Ответ</summary>

**D.** Не названные права становятся `none`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем `actions/checkout@3d3c42e…` лучше `actions/checkout@v7`?

- A) Полный SHA нельзя перенести на другой коммит
- B) Быстрее скачивается
- C) v7 устарел
- D) Тег не работает в act

<details><summary>Ответ</summary>

**A.** Тег — изменяемая ссылка.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Получает ли `pull_request` из форка секреты репозитория?

- A) Да, если PR одобрен
- B) Нет, и `GITHUB_TOKEN` только на чтение
- C) Да, все
- D) Только с `permissions: write-all`

<details><summary>Ответ</summary>

**B.** В отличие от `pull_request_target`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что нужно job, чтобы получить OIDC-токен GitHub?

- A) `contents: write`
- B) Self-hosted раннер
- C) `permissions: id-token: write`
- D) Секрет `OIDC_TOKEN`

<details><summary>Ответ</summary>

**C.** Издатель — `token.actions.githubusercontent.com`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какое условие `sub` в доверительной политике самое безопасное?

- A) `repo:acme/shop:*`
- B) `repo:acme/*`
- C) `repo:acme*`
- D) `repo:acme/shop:environment:production`

<details><summary>Ответ</summary>

**D.** `repo:acme*` пускает даже `acme-evil`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем использовать `pull_request_target`?

- A) Действия над метаданными PR (метки, комментарии) без запуска кода PR
- B) Сборка PR из форков с секретами
- C) Ускорение проверок PR
- D) Замена `pull_request` везде

<details><summary>Ответ</summary>

**A.** Он даёт секреты и токен на запись.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как безопасно прокомментировать PR результатами сборки кода из форка?

- A) Отключить защиту checkout
- B) `pull_request` собирает в артефакт, `workflow_run` читает артефакт как данные и комментирует
- C) `pull_request_target` с checkout кода PR
- D) Передать секрет в форк

<details><summary>Ответ</summary>

**B.** Права и чужой код в разных workflow.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Зачем `persist-credentials: false` в checkout?

- A) Запретить чтение репозитория
- B) Это значение по умолчанию
- C) Не хранить токен, если job не делает push
- D) Ускорить checkout

<details><summary>Ответ</summary>

**C.** По умолчанию — `true`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 `run: echo '${{ github.head_ref }}'` в одинарных кавычках. Безопасно?

- A) Да: в одинарных кавычках shell не раскрывает `$()`
- B) Да: имена веток не содержат спецсимволов
- C) Только в Windows
- D) Нет: значение может закрыть кавычку

<details><summary>Ответ</summary>

**D.** Подстановка — до shell.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 actionlint не нашёл замечаний в workflow `pull_request_target` с checkout кода PR. Значит, он безопасен?

- A) Нет: такие сочетания ищут zizmor или ревью
- B) Да
- C) Да, если есть `permissions`
- D) Да, если checkout v7

<details><summary>Ответ</summary>

**A.** `exit=0` на опасном примере.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Job выкладки без `environment` получает роль по OIDC с `sub` `…:ref:refs/heads/main`. Риск?

- A) Роль будет доступна форкам
- B) Роль получит любой workflow из `main` без ручного одобрения
- C) Никакого
- D) Токен не выпустится

<details><summary>Ответ</summary>

**B.** Окружение добавляет проверяющих.
→ [Экспертная теория](expert.ru.md)

</details>
