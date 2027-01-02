---
title: "Рефакторинг и импорт"
lang: ru
track: terraform
kind: module
doc: overview
slug: 07-refactoring-and-import
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Рефакторинг и импорт

🌐 **Русский** · [English](overview.en.md)

## Коротко

Структуру кода можно менять, не трогая реальные объекты: для этого есть `moved`, `removed` и `import`.

## Ключевые идеи

- Переименование без `moved` — это удаление и создание.
- `removed` перестаёт управлять, не удаляя.
- `import` берёт под управление существующее.
- Цель рефакторинга — план без изменений объектов.

## Минимальный пример

```hcl
moved {
  from = terraform_data.web
  to   = terraform_data.frontend
}
```

## Когда это нужно

- ✅ Наведение порядка в коде и перенос ручных ресурсов.
- ❌ Изменение самих объектов под видом рефакторинга.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | moved, removed, import |
| [2. Продвинутая теория](advanced.ru.md) | генерация конфигурации, перенос между модулями |
| [3. Экспертная теория](expert.ru.md) | дрейф, разделение state, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 07-refactoring-and-import level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 07-refactoring-and-import level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [04 · State](../04-state/overview.ru.md), [05 · Модули](../05-modules/overview.ru.md)
- Дальше: [08 · Тесты и политики](../08-testing-and-policy/overview.ru.md)
