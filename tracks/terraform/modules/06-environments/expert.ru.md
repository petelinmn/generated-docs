---
title: "Окружения: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Окружения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Workspaces и HCP Terraform

Название совпадает, смысл шире: там workspace — отдельная единица с переменными, правами и историей запусков.

## Инструменты поверх

Terragrunt и Terraform Stacks уменьшают повторы между каталогами.

> ⚠️ Проверить: Terragrunt и Stacks здесь не запускались.

## Подвохи

- `default` нельзя удалить.
- Локально state workspaces лежат в `terraform.tfstate.d`.
- `.terraform/environment` хранит выбор и не коммитится.
- В CI выбор задают явно (`TF_WORKSPACE`).

## Компромиссы

Меньше повторов против сильнее изоляция.

## Code review

Плохо:

```hcl
count = terraform.workspace == "prod" ? 3 : 1
size  = terraform.workspace == "prod" ? "large" : "small"
```

Замечания: различия окружений размазаны по коду; новый workspace молча получит «не прод».

Лучше: переменные `replicas` и `size` из tfvars с проверками.

## Чек-лист code review

- Раздельны ли state и права?
- Уникальны ли имена?
- Видно ли в CI, куда применяется?

## Вопросы с собеседований

**1. Что такое workspace?**

<details><summary>Ответ</summary>

Отдельный state той же конфигурации.

</details>

**2. Изолирует ли он доступ?**

<details><summary>Ответ</summary>

Нет.

</details>

**3. Когда каталоги?**

<details><summary>Ответ</summary>

Постоянные окружения с разными правами.

</details>

**4. Как различать значения?**

<details><summary>Ответ</summary>

tfvars.

</details>

**5. Где state workspaces локально?**

<details><summary>Ответ</summary>

`terraform.tfstate.d`.

</details>

**6. Можно удалить `default`?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Как задать workspace в CI?**

<details><summary>Ответ</summary>

`TF_WORKSPACE`.

</details>

**8. Что такое продвижение?**

<details><summary>Ответ</summary>

Одна версия по окружениям.

</details>

**9. Риск одного state?**

<details><summary>Ответ</summary>

Ошибка заденет всё.

</details>

**10. Частичный backend?**

<details><summary>Ответ</summary>

Значения при `init`.

</details>

## Шпаргалка

- Временные копии — workspaces; prod — отдельный каталог и аккаунт.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [Backend configuration](https://developer.hashicorp.com/terraform/language/backend)
- [Variable definition files](https://developer.hashicorp.com/terraform/language/values/variables)
