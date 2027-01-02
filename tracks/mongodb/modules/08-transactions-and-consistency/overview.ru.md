---
title: "Транзакции и согласованность"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 08-transactions-and-consistency
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Транзакции и согласованность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Изменение одного документа атомарно всегда; для нескольких документов есть **транзакции** (в replica set или шардированном кластере). **Write concern** определяет, когда запись считается подтверждённой, **read concern** — какие данные можно читать.

## Ключевые идеи

- Один документ атомарен
- Транзакции для нескольких
- Конфликт — повторить
- majority переживает отказ
- Транзакции короткие

## Минимальный пример

```javascript
db.accounts.insertMany([{ _id: "a", balance: 100 }, { _id: "b", balance: 0 }]);
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.withTransaction(() => {
  accounts.updateOne({ _id: "a" }, { $inc: { balance: -30 } });
  accounts.updateOne({ _id: "b" }, { $inc: { balance: 30 } });
});
db.accounts.find().toArray()
```

```text
[ { _id: 'a', balance: 70 }, { _id: 'b', balance: 30 } ]
```

## Когда это нужно

- **Нужно:** согласованность нескольких документов.
- **Избегайте:** длинных транзакций и пакетов на миллионы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | фиксация и откат |
| [2. Продвинутая](advanced.ru.md) | конфликты, snapshot, write concern |
| [3. Экспертная](expert.ru.md) | уровни чтения и пределы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: репликация](../09-replication/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [PostgreSQL: транзакции](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
