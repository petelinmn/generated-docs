---
title: "Большие конфигурации: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Большие конфигурации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Ограничения API

Refresh — запрос на каждый ресурс; высокий параллелизм упирается в лимиты платформы.

## Порядок между state

Terraform не знает о зависимостях разных state: порядок обеспечивает конвейер.

## Подвохи

- `-refresh=false` может применить план по устаревшим данным.
- `remote_state` связывает конфигурации по именам outputs.
- `terraform_remote_state` раскрывает весь state читающему.
- Обновление провайдера может изменить значения по умолчанию.

## Компромиссы

Изоляция против сложности связей.

## Code review

Плохо:

```bash
terraform apply -target=module.reports -lock=false -auto-approve
```

Замечания: частичное применение без блокировки и без проверки.

Лучше: полный план; если отчёты мешают — вынести их в свой state.

## Чек-лист code review

- Нужен ли `-target` и что осталось невыполненным?
- Прочитан ли changelog провайдера?
- Кто владелец state?

## Вопросы с собеседований

**1. Почему план медленный?**

<details><summary>Ответ</summary>

Много ресурсов и запросов.

</details>

**2. Как ускорить?**

<details><summary>Ответ</summary>

Деление state.

</details>

**3. `-target`?**

<details><summary>Ответ</summary>

Часть графа.

</details>

**4. `-replace`?**

<details><summary>Ответ</summary>

Намеренное пересоздание.

</details>

**5. Что такое blast radius?**

<details><summary>Ответ</summary>

Область последствий.

</details>

**6. Как связать state?**

<details><summary>Ответ</summary>

data, параметры, remote_state.

</details>

**7. Риск `refresh=false`?**

<details><summary>Ответ</summary>

Дрейф не виден.

</details>

**8. Как обновлять провайдеры?**

<details><summary>Ответ</summary>

`init -upgrade`, lock, план.

</details>

**9. Параллелизм по умолчанию?**

<details><summary>Ответ</summary>

10.

</details>

**10. Как делить?**

<details><summary>Ответ</summary>

По жизненному циклу и владельцам.

</details>

## Шпаргалка

- Делить по жизненному циклу; `-target` только в аварии.

## Связанные материалы

- [Observability](../../../observability/overview.ru.md)

## Источники

- [Debugging](https://developer.hashicorp.com/terraform/internals/debugging)
- [CLI configuration: plugin cache](https://developer.hashicorp.com/terraform/cli/config/config-file)
