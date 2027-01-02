---
title: "Безопасность"
lang: ru
track: mssql
kind: module
doc: overview
slug: 13-security
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Безопасность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Кто может войти, что может делать и какие строки и значения увидит.

## Ключевые идеи

- Логин — сервер, пользователь — база.
- `DENY` сильнее `GRANT`.
- RLS фильтрует строки.
- Маскирование не защита.
- Параметры против инъекций.

## Минимальный пример

```sql
GRANT SELECT ON SCHEMA::sales TO reader;
```

## Когда применять, а когда нет

- ✅ Всегда.
- ❌ Не считайте маскирование шифрованием.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | логины, роли |
| [2. Продвинутая теория](advanced.ru.md) | `DENY`, цепочка владения, RLS |
| [3. Экспертная теория](expert.ru.md) | шифрование и маскирование |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 13 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [основы](../01-mssql-basics/overview.ru.md)
- Дальше: [эксплуатация](../14-operations/overview.ru.md)
- Аналог: [PostgreSQL: безопасность](../../../postgresql/modules/13-security/overview.ru.md)
- Безопасность приложений: [Инъекции](../../../application-security/modules/02-injection/overview.ru.md)
