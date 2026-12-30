---
title: "Альтернативы: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; остальные инструменты по документации"
status: draft
updated: 2026-12-30
---

# Альтернативы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Критерии

Охват платформ и скорость появления новых возможностей, модель состояния, тестируемость, экосистема модулей, лицензия, поддержка, найм.

## Модель исполнения

HCL-инструменты и Pulumi строят граф и вычисляют разницу на клиенте или сервисе; CloudFormation и ARM делают это на стороне облака и умеют откатывать стек (CloudFormation).

## Подвохи

- Нативные инструменты быстрее получают новые ресурсы.
- Язык общего назначения соблазняет на сложную логику.
- Провайдеры и модули OpenTofu берутся из своего реестра.

## Компромиссы

Универсальность против глубины.

## Code review

Плохо:

```text
Terraform manages the security group; an Ansible task also adds rules to it.
```

Замечания: два владельца: каждый `apply` удаляет или возвращает чужие правила.

Лучше: правила описывает один инструмент.

## Чек-лист code review

- Один ли владелец у ресурса?
- Есть ли план перехода и отката?
- Проверена ли лицензия?

## Вопросы с собеседований

**1. Что такое OpenTofu?**

<details><summary>Ответ</summary>

Открытый форк Terraform.

</details>

**2. Почему появился?**

<details><summary>Ответ</summary>

Смена лицензии Terraform на BSL.

</details>

**3. Bicep и state?**

<details><summary>Ответ</summary>

Состояние ведёт Azure.

</details>

**4. Pulumi отличается чем?**

<details><summary>Ответ</summary>

Языками общего назначения.

</details>

**5. Роль Ansible?**

<details><summary>Ответ</summary>

Настройка внутри систем.

</details>

**6. Когда нативный инструмент?**

<details><summary>Ответ</summary>

Одно облако.

</details>

**7. Можно смешивать?**

<details><summary>Ответ</summary>

Да, с разными ресурсами.

</details>

**8. Как мигрировать?**

<details><summary>Ответ</summary>

Импорт и пустой план.

</details>

**9. CDK — это что?**

<details><summary>Ответ</summary>

Языки, создающие шаблоны CloudFormation.

</details>

**10. Главный риск перехода?**

<details><summary>Ответ</summary>

Пересоздание ресурсов.

</details>

## Шпаргалка

- Мультиоблако — HCL; одно облако — можно нативный; серверы — Ansible.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [OpenTofu migration](https://opentofu.org/docs/intro/migration/)
- [CloudFormation: DeletionPolicy](https://docs.aws.amazon.com/AWSCloudFormation/latest/TemplateReference/aws-attribute-deletionpolicy.html)
