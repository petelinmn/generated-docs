---
title: "Эксплуатация и наблюдаемость"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 14-operations
part: 3
levels: [1, 2, 3, 4]
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Эксплуатация и наблюдаемость

🌐 **Русский** · [English](overview.en.md)

## Коротко

Эксплуатация — это настройка сервера, наблюдение за ним и регулярное обслуживание: параметры, статистика, логи, `VACUUM`, расширения.

## Ключевые идеи

- `context` в `pg_settings` определяет, нужен ли перезапуск.
- Настройки наследуются: сервер, база, роль, сессия.
- `pg_stat_activity` — что происходит сейчас, `pg_stat_statements` — что стоит дорого.
- Autovacuum не отключают, а настраивают.
- Соединения дороги; используйте пул.

## Минимальный пример

```sql
SELECT pid, state, left(query, 60) FROM pg_stat_activity WHERE state <> 'idle';
```

## Когда применять, а когда нет

- ✅ Мониторинг и алерты — для любой production-базы.
- ❌ Копировать чужие значения параметров без замеров.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | параметры, активные запросы, логи |
| [2. Продвинутая теория](advanced.ru.md) | таймауты, `pg_stat_statements`, autovacuum, соединения |
| [3. Экспертная теория](expert.ru.md) | справочник, диагностика, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql 14-operations level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql 14-operations level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- [MVCC и VACUUM](../06a-mvcc-and-vacuum/overview.ru.md)
- Пререквизиты: [06 · Транзакции](../06-transactions/overview.ru.md), [09 · Производительность](../09-performance-explain/overview.ru.md)
- Дальше: библиотеки и рецепты из [дорожной карты PostgreSQL](../../overview.ru.md)
- То же в других треках: [наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)
