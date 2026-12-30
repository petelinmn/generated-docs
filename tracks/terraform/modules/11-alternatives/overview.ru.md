---
title: "Альтернативы"
lang: ru
track: terraform
kind: module
doc: overview
slug: 11-alternatives
part: 3
levels: [1, 2, 3, 4]
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; остальные инструменты по документации"
status: draft
updated: 2026-12-30
---

# Альтернативы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Инструментов инфраструктуры как кода несколько. Они различаются языком, способом хранения состояния, охватом платформ и лицензией.

## Ключевые идеи

- Выбирают по платформам и команде.
- OpenTofu — открытый форк Terraform.
- Ansible настраивает, а не ведёт учёт ресурсов.
- Переход стоит дорого.

## Минимальный пример

```bash
tofu init && tofu plan
```

## Когда это нужно

- ✅ Выбор инструмента для нового проекта.
- ❌ Переписывать работающее ради моды.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | OpenTofu, Pulumi, Bicep, CloudFormation, Ansible и выбор |
| [2. Продвинутая теория](advanced.ru.md) | миграция |
| [3. Экспертная теория](expert.ru.md) | критерии и компромиссы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 11-alternatives level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 11-alternatives level 6` |

## Связанные материалы

- Раньше: [01](../01-infrastructure-as-code/overview.ru.md)
- [Облака](../../../cloud/overview.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md)
