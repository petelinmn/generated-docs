---
title: "Безопасность и эксплуатация"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 14-security-and-operations
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, authentication, rbac, encryption, backup]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Безопасность и эксплуатация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Защита начинается с **включённой аутентификации**, ролей с минимальными правами, TLS и закрытой сети. Эксплуатация — это резервные копии с проверенным восстановлением, мониторинг и обновления.

## Ключевые идеи

- Аутентификация всегда
- Минимальные права
- Бэкап с проверенным восстановлением
- Репликация не бэкап
- Секреты вне кода

## Минимальный пример

```javascript
// connected as reader
printjson(db.orders.find().toArray());
try { db.orders.insertOne({ _id: 2 }) } catch (e) { print(e.codeName) }
try { db.getSiblingDB("admin").system.users.find().toArray() } catch (e) { print(e.codeName) }
```

```text
[ { _id: 1, total: 5 } ]
Unauthorized
Unauthorized
```

## Когда это нужно

- **Нужно:** любая установка, кроме одноразового стенда.
- **Нельзя:** открытый порт без аутентификации.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | аутентификация и роли |
| [2. Продвинутая](advanced.ru.md) | бэкапы, шифрование, эксплуатация |
| [3. Экспертная](expert.ru.md) | механизмы, роли, инъекции |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Движок хранения](../13-storage-engine/overview.ru.md)
- [Следующий модуль: поиск и временные ряды](../15-search-and-time-series/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
