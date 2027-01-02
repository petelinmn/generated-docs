---
title: "Окружения"
lang: ru
track: terraform
kind: module
doc: overview
slug: 06-environments
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Окружения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Окружения — отдельные копии инфраструктуры с отдельным state. Их различают workspaces или каталоги.

## Ключевые идеи

- У каждого окружения свой state.
- Workspaces делят state, но не доступ и не код.
- Для prod часто выбирают отдельный каталог.

## Минимальный пример

```bash
terraform workspace new prod
```

## Когда это нужно

- ✅ Несколько копий одной инфраструктуры.
- ❌ Разные по составу системы под видом окружений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | workspaces и раздельные каталоги |
| [2. Продвинутая теория](advanced.ru.md) | tfvars, изоляция доступа |
| [3. Экспертная теория](expert.ru.md) | структуры репозитория, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 06-environments level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 06-environments level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [04 · State](../04-state/overview.ru.md)
- Дальше: [07 · Рефакторинг](../07-refactoring-and-import/overview.ru.md)
