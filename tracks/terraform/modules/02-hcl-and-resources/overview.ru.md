---
title: "HCL и ресурсы"
lang: ru
track: terraform
kind: module
doc: overview
slug: 02-hcl-and-resources
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# HCL и ресурсы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Конфигурация Terraform состоит из блоков на языке HCL. Ссылки между блоками задают порядок создания.

## Ключевые идеи

- Блок имеет тип, метки и тело.
- Ссылка на атрибут создаёт зависимость.
- Независимые ресурсы создаются параллельно.
- `data` только читает.

## Минимальный пример

```hcl
resource "terraform_data" "database" {
  input = terraform_data.network.output
}
```

## Когда это нужно

- ✅ Любая конфигурация Terraform.
- ❌ Сложная программная логика — для неё HCL не предназначен.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | блоки, ссылки, зависимости, граф, источники данных |
| [2. Продвинутая теория](advanced.ru.md) | lifecycle, тайм-ауты |
| [3. Экспертная теория](expert.ru.md) | построение графа, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 02-hcl-and-resources level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 02-hcl-and-resources level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [01](../01-infrastructure-as-code/overview.ru.md)
- Дальше: [03 · Переменные](../03-variables-and-expressions/overview.ru.md)
