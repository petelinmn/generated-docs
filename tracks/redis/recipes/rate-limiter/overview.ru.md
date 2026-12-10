---
title: "Ограничитель частоты на Redis"
lang: ru
track: redis
kind: recipe
doc: overview
slug: rate-limiter
part: 2
levels: [1, 2, 3, 4]
tags: [rate-limiting, redis, token-bucket, sliding-window, fixed-window, lua]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Ограничитель частоты на Redis

🌐 **Русский** · [English](overview.en.md)

## Коротко

Рецепт: ограничить число запросов клиента за период, храня счётчики в Redis, чтобы лимит действовал сразу для всех экземпляров приложения. Три алгоритма: **фиксированное окно** (счётчик с TTL), **скользящее окно** (журнал в отсортированном множестве) и **token bucket** (ведро с токенами, скрипт Lua). Главное требование — **атомарность** проверки и обновления: её даёт скрипт.

## Ключевые идеи

- Фиксированное окно: `INCR` + TTL; дёшево, но на стыке окон допускает до двойного лимита.
- Скользящее окно: ZSET с метками времени; точно, но память растёт с лимитом.
- Token bucket: ёмкость и скорость пополнения; допускает всплеск при ограниченной средней скорости.
- Проверка и обновление выполняются в одном скрипте — иначе гонки.
- Время берётся на сервере (`TIME`), чтобы часы клиентов не влияли.
- Ключ несёт идентификатор клиента, а TTL гарантирует очистку.

## Минимальный пример

```python
FW = r.register_script("""
local c = redis.call('INCR', KEYS[1])
if c == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
return c
""")
print([FW(keys=["fw:u1"], args=[1000]) <= 3 for _ in range(5)])
```

```text
[True, True, True, False, False]
```

## Когда применять, а когда нет

- ✅ Несколько экземпляров приложения с общим лимитом на клиента.
- ✅ Защита API от перебора и всплесков.
- ❌ Если лимит нужен только внутри одного процесса — хватит встроенного ограничителя фреймворка (например, [rate limiting в ASP.NET Core](../../../csharp/recipes/rate-limiting/overview.ru.md)).
- ❌ Redis — не замена шлюзу: он ограничивает частоту, но не защищает от сетевых атак.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовый](basics.ru.md) | фиксированное окно, ответ клиенту |
| [2. Продвинутый](advanced.ru.md) | скользящее окно, token bucket, атомарность, `TIME` |
| [3. Экспертный](expert.ru.md) | сравнение алгоритмов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |

## Связанные материалы

- Модули: [02 · Строки и ключи](../../modules/02-strings-and-keys/overview.ru.md); [04 · Отсортированные множества](../../modules/04-sorted-sets/overview.ru.md); [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md).
- Рядом: [рецепт распределённой блокировки](../distributed-lock/overview.ru.md).
- Другие треки: [rate limiting в ASP.NET Core](../../../csharp/recipes/rate-limiting/overview.ru.md); [паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md).
Клиент из примеров: [redis-py](../../libraries/redis-py/overview.ru.md).
