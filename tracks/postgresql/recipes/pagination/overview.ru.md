---
title: "Пагинация"
lang: ru
track: postgresql
kind: recipe
doc: overview
slug: pagination
part: 2
levels: [1, 2, 3, 4]
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Пагинация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Keyset-пагинация продолжает список после последней показанной строки и не замедляется на дальних страницах, в отличие от `OFFSET`.

## Ключевые идеи

- Порядок полный: добавляйте уникальный ключ.
- Условие — сравнение строк `(a, id) < (...)`, индекс — по тем же столбцам.
- `OFFSET` читает пропущенные строки и даёт повторы при вставках.

## Минимальный пример

```sql
SELECT id, title FROM posts
WHERE (created_at, id) < ($1, $2)
ORDER BY created_at DESC, id DESC LIMIT 20;
```

## Когда применять, а когда нет

- ✅ Ленты и API.
- ❌ Нужен переход на произвольный номер страницы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | курсор и полный порядок |
| [2. Production](advanced.ru.md) | сравнение с `OFFSET`, курсор в API |
| [3. Масштаб](expert.ru.md) | краевые случаи, альтернативы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql pagination level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql pagination level 6` |

## Связанные материалы

- Пререквизиты: [индексы](../../modules/05-indexes/overview.ru.md)
- То же в других треках: [дизайн API](../../../system-design/modules/05-api-design/overview.ru.md)
