---
title: "Тесты и политики"
lang: ru
track: terraform
kind: module
doc: overview
slug: 08-testing-and-policy
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Тесты и политики

🌐 **Русский** · [English](overview.en.md)

## Коротко

Проверки от быстрых к дорогим: формат, корректность, условия в коде, тесты и политики организации.

## Ключевые идеи

- `validate` не обращается к платформе.
- `precondition` останавливает план с понятным сообщением.
- `terraform test` проверяет модуль.
- Политики задают запреты для всех.

## Минимальный пример

```bash
terraform fmt -check
terraform validate
terraform test
```

## Когда это нужно

- ✅ Общие модули и инфраструктура, где ошибка дорога.
- ❌ Тесты, повторяющие конфигурацию слово в слово.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | fmt, validate, preconditions, terraform test |
| [2. Продвинутая теория](advanced.ru.md) | моки, check-блоки, линтеры |
| [3. Экспертная теория](expert.ru.md) | policy as code, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 08-testing-and-policy level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 08-testing-and-policy level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [05 · Модули](../05-modules/overview.ru.md)
- Дальше: [09 · CI/CD](../09-ci-cd/overview.ru.md)
