---
title: "Валидация схемы и её эволюция"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 10-schema-validation
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Валидация схемы и её эволюция

🌐 **Русский** · [English](overview.en.md)

## Коротко

Гибкая схема не значит «любая». Коллекции задают **validator** с `$jsonSchema`; уровень и действие определяют строгость. Форму данных меняют постепенно: версионирование документов и миграции.

## Ключевые идеи

- Гибкость с правилами
- Проверка при записи
- Старые данные проверяйте запросом
- Меняйте поэтапно
- Версия документа помогает

## Минимальный пример

```javascript
try {
  db.users.insertOne({ email: "nope", age: NumberInt(-1) });
} catch (e) {
  print(e.code, e.message);
  printjson(e.errInfo.details.schemaRulesNotSatisfied[0].propertiesNotSatisfied.map(p => p.propertyName));
}
```

```text
121 Document failed validation
[
  'email',
  'age'
]
```

## Когда это нужно

- **Нужно:** общие коллекции, несколько писателей.
- **Избыточно:** одноразовые данные.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | validator и ошибка |
| [2. Продвинутая](advanced.ru.md) | уровни, аудит, миграция |
| [3. Экспертная](expert.ru.md) | стратегии эволюции |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: change streams](../11-change-streams/overview.ru.md)
- [Репликация](../09-replication/overview.ru.md)
- [Контрактные тесты](../../../testing/modules/07-contract-and-api-tests/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
