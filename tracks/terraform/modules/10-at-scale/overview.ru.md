---
title: "Большие конфигурации"
lang: ru
track: terraform
kind: module
doc: overview
slug: 10-at-scale
part: 3
levels: [1, 2, 3, 4]
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Большие конфигурации

🌐 **Русский** · [English](overview.en.md)

## Коротко

Чем больше ресурсов в одном state, тем медленнее план и шире последствия ошибки. Конфигурацию делят по жизненным циклам и владельцам.

## Ключевые идеи

- Один state — одна зона поражения.
- Делят по частоте изменений и командам.
- `-target` — аварийное средство.
- Версии провайдеров обновляют намеренно.

## Минимальный пример

```bash
terraform plan -replace=terraform_data.reports
```

## Когда это нужно

- ✅ План идёт долго, несколько команд мешают друг другу.
- ❌ Дробление проекта из десяти ресурсов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | медленный план, -target и -replace, разделение state |
| [2. Продвинутая теория](advanced.ru.md) | связи между частями, обновления провайдеров |
| [3. Экспертная теория](expert.ru.md) | производительность, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 10-at-scale level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 10-at-scale level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [06 · Окружения](../06-environments/overview.ru.md), [07 · Рефакторинг](../07-refactoring-and-import/overview.ru.md)
- Дальше: [11 · Альтернативы](../11-alternatives/overview.ru.md)
