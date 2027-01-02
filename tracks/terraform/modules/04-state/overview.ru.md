---
title: "State"
lang: ru
track: terraform
kind: module
doc: overview
slug: 04-state
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# State

🌐 **Русский** · [English](overview.en.md)

## Коротко

State связывает блоки конфигурации с реальными объектами. Без него Terraform не знает, что уже создал.

## Ключевые идеи

- State — не кэш, а память инструмента.
- Секреты лежат в нём открытым текстом.
- В команде state хранят удалённо с блокировкой.

## Минимальный пример

```bash
terraform state list
terraform state show random_password.db
```

## Когда это нужно

- ✅ Любая работа с Terraform.
- ❌ Редактировать файл state руками.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем нужен state, просмотр, секреты, потеря |
| [2. Продвинутая теория](advanced.ru.md) | удалённое хранение и блокировки |
| [3. Экспертная теория](expert.ru.md) | формат, операции над state, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn terraform 04-state level 5` |
| 6. Тесты | ещё не создан — `/learn terraform 04-state level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [03](../03-variables-and-expressions/overview.ru.md)
- Дальше: [05 · Модули](../05-modules/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
