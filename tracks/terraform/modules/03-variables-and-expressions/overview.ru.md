---
title: "Переменные и выражения"
lang: ru
track: terraform
kind: module
doc: overview
slug: 03-variables-and-expressions
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Переменные и выражения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Переменные делают конфигурацию настраиваемой, locals убирают повторы, `count` и `for_each` создают несколько экземпляров.

## Ключевые идеи

- Переменная — вход, output — выход.
- Проверка значения ловит ошибку до плана.
- `count` адресует по номеру, `for_each` — по ключу.

## Минимальный пример

```hcl
resource "terraform_data" "queue" {
  for_each = toset(var.queues)
  input    = each.key
}
```

## Когда это нужно

- ✅ Одна конфигурация для нескольких сред и объектов.
- ❌ Переменная для значения, которое никогда не меняется.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | variables, locals, outputs, count и for_each |
| [2. Продвинутая теория](advanced.ru.md) | типы, функции, for-выражения |
| [3. Экспертная теория](expert.ru.md) | приоритет значений, sensitive, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 03-variables-and-expressions level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 03-variables-and-expressions level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [02](../02-hcl-and-resources/overview.ru.md)
- Дальше: [04 · State](../04-state/overview.ru.md)
