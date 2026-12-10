---
title: "redis-py"
lang: ru
track: redis
kind: library
doc: overview
slug: redis-py
part: 2
levels: [1, 2, 3, 4]
tags: [redis-py, redis, python, client, pipeline, asyncio, resp3]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py

🌐 **Русский** · [English](overview.en.md)

## Коротко

`redis-py` (пакет `redis` в PyPI) — официальный клиент Redis для Python. Каждая команда Redis — метод клиента с тем же именем, ответы превращаются в объекты Python. Внутри — пул подключений, конвейеры и транзакции, скрипты Lua, pub/sub, асинхронный клиент `redis.asyncio`, клиенты для Redis Cluster и Sentinel и кэш на стороне клиента.

## Ключевые идеи

- Один клиент `redis.Redis` на процесс: внутри потокобезопасный пул подключений.
- По умолчанию ответы — `bytes`; `decode_responses=True` даёт `str`. Числа приходят строками, отсутствующий ключ — `None`.
- `pipeline()` — пакет команд за один сетевой обмен, по умолчанию в `MULTI`/`EXEC`; ошибка одной команды не откатывает остальные.
- Атомарное «прочитать — изменить — записать»: `r.transaction(func, *keys)` (`WATCH`) или `register_script` (Lua).
- `scan_iter` вместо `keys`; повторы (`Retry`) — только для сетевых сбоев.
- redis-py 8 по умолчанию говорит с сервером по RESP3, сохраняя прежнюю форму ответов (`legacy_responses=True`).

## Минимальный пример

```python
import redis

r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.set("visits", 0)
r.incr("visits")
print(r.get("visits"), r.get("missing"))
```

```text
1 None
```

## Когда применять, а когда нет

- ✅ Любой код на Python, работающий с Redis: кэш, очереди, счётчики, блокировки, сессии.
- ✅ asyncio-приложения — через `redis.asyncio`.
- ❌ Разовая проверка данных или диагностика сервера — быстрее в [redis-cli](../../tools/redis-cli/overview.ru.md).
- ❌ Другие языки: для .NET — StackExchange.Redis ([кэширование в C#](../../../csharp/recipes/caching/overview.ru.md)), для Node.js — `node-redis`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовый](basics.ru.md) | подключение, `bytes` и `str`, команды и типы результатов, ошибки |
| [2. Продвинутый](advanced.ru.md) | пул, конвейеры, транзакции и `WATCH`, скрипты, pub/sub, `scan_iter`, тайм-ауты и повторы |
| [3. Экспертный](expert.ru.md) | справочник параметров, RESP3 и форма ответов, кэш на клиенте, asyncio, кластер, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |

## Связанные материалы

- Модули: [01 · Основы Redis](../../modules/01-redis-basics/overview.ru.md); [05 · Кэширование](../../modules/05-caching/overview.ru.md); [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md).
- Рядом: [redis-cli](../../tools/redis-cli/overview.ru.md); рецепты [ограничителя частоты](../../recipes/rate-limiter/overview.ru.md) и [распределённой блокировки](../../recipes/distributed-lock/overview.ru.md).
- Другие треки: [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md).
- [clickhouse-connect — клиент ClickHouse для Python](../../../clickhouse/libraries/clickhouse-connect/overview.ru.md)
