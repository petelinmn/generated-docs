---
title: "Модули"
lang: ru
track: terraform
kind: module
doc: overview
slug: 05-modules
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Модули

🌐 **Русский** · [English](overview.en.md)

## Коротко

Модуль — папка с конфигурацией, которую вызывают с параметрами. Им переиспользуют проверенные наборы ресурсов.

## Ключевые идеи

- Любая папка с `.tf` — модуль.
- Переменные — интерфейс, outputs — результат.
- Внешние модули фиксируют по версии.

## Минимальный пример

```hcl
module "orders" {
  source = "./modules/queue"
  name   = "orders"
}
```

## Когда это нужно

- ✅ Повторяющийся набор связанных ресурсов.
- ❌ Обёртка вокруг одного ресурса без добавленной пользы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | локальный модуль, входы и выходы, адреса |
| [2. Продвинутая теория](advanced.ru.md) | источники и версии, композиция |
| [3. Экспертная теория](expert.ru.md) | проектирование интерфейса, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 05-modules level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 05-modules level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [03](../03-variables-and-expressions/overview.ru.md)
- Дальше: [06 · Окружения](../06-environments/overview.ru.md)
