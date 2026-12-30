---
title: "Terraform в CI/CD: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Terraform в CI/CD: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Угрозы

План выполняет код провайдеров и `external` data source: изменение из чужой ветки может прочитать секреты конвейера. Поэтому планы для внешних вкладчиков не получают учётных данных.

## Очерёдность

Одна очередь на state; применение в порядке слияния.

## Подвохи

- Lock-файл без хешей других платформ ломает `init` в CI: `providers lock -platform=…`.
- Комментарий с планом может раскрыть чувствительные значения.
- Артефакт плана нужно ограничивать по доступу и сроку.

## Компромиссы

Apply до слияния или после: что считать источником правды.

## Code review

Плохо:

```yaml
on: pull_request_target
steps:
  - uses: actions/checkout@v4
    with: { ref: "${{ github.event.pull_request.head.sha }}" }
  - run: terraform plan
    env: { ADMIN_KEY: "${{ secrets.ADMIN_KEY }}" }
```

Замечания: чужой код выполняется с секретом администратора.

Лучше: `pull_request` без секретов для внешних веток, OIDC с правами чтения. Фрагмент не запускался.

## Чек-лист code review

- Применяется ли тот же план?
- Временные ли учётные данные?
- Кто может запустить конвейер с секретами?

## Вопросы с собеседований

**1. Зачем `-out`?**

<details><summary>Ответ</summary>

Применить ровно проверенное.

</details>

**2. Что такое stale plan?**

<details><summary>Ответ</summary>

State изменился.

</details>

**3. Коды `-detailed-exitcode`?**

<details><summary>Ответ</summary>

0, 1, 2.

</details>

**4. Почему OIDC?**

<details><summary>Ответ</summary>

Нет долгоживущих ключей.

</details>

**5. Как искать дрейф?**

<details><summary>Ответ</summary>

План по расписанию.

</details>

**6. Опасен ли `plan` чужого кода?**

<details><summary>Ответ</summary>

Да.

</details>

**7. Что в план-файле?**

<details><summary>Ответ</summary>

Действия и значения.

</details>

**8. Как избежать параллельных запусков?**

<details><summary>Ответ</summary>

Очередь и блокировка.

</details>

**9. `-lock-timeout`?**

<details><summary>Ответ</summary>

Ждать блокировку.

</details>

**10. Зачем одобрение окружения?**

<details><summary>Ответ</summary>

Человек перед изменением prod.

</details>

## Шпаргалка

- PR: plan → ревью; main: apply сохранённого; расписание: дрейф.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Environment variables](https://developer.hashicorp.com/terraform/cli/config/environment-variables)
- [show](https://developer.hashicorp.com/terraform/cli/commands/show)
