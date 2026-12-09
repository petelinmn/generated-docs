---
title: "Распределённая блокировка на Redis: продвинутый уровень"
lang: ru
track: redis
kind: recipe
doc: advanced
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, lease, fencing-token, renewal]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Распределённая блокировка на Redis: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0.

## Продление аренды

Если работа идёт дольше срока, владелец продлевает аренду, но только если блокировка всё ещё его: `SET` с условием `IFEQ`.

```python
print(r.execute_command("SET", "lock:a", token, "IFEQ", token, "PX", 5000))
print(r.execute_command("SET", "lock:a", token, "IFEQ", "wrong", "PX", 5000))
```

```text
OK
None
```

Продление чужим токеном не проходит (`None`). Для версий до 8.4 это делает скрипт Lua с проверкой `GET` и `PEXPIRE`.

## Ожидание блокировки

Простой способ: повторять попытки через короткие паузы, пока не захватится или не выйдет общее время.

```python
def acquire(key, ttl_ms, wait_s=5.0):
    token = uuid.uuid4().hex
    deadline = time.time() + wait_s
    while time.time() < deadline:
        if r.set(key, token, nx=True, px=ttl_ms):
            return token
        time.sleep(0.01)
    return None
```

Паузу полезно делать случайной и растущей, чтобы ожидающие не бились в ключ одновременно.

## Взаимное исключение

Проверка: 8 потоков по 20 раз берут блокировку, читают общий счётчик, ждут и записывают значение +1. Блокировка гарантирует, что не будет потерянных обновлений:

```text
counter 160  violations 0
```

160 = 8 × 20, одновременных владельцев не было.

## Истечение аренды

Самое тонкое место. Если владелец A «завис» дольше срока (пауза сборщика мусора, сеть), блокировка перейдёт к B, и A об этом не знает:

```text
B acquires after A's lease expired: True
A's release attempt: 0   (token mismatch — A is not harmed)
still B's: True
```

Токен защищает **блокировку** от снятия не тем, но не защищает **ресурс**: пока A думает, что владеет, он может записать в хранилище устаревшие данные.

## Токены ограждения

Надёжное решение — выдавать с каждой блокировкой возрастающее число (счётчик `INCR`) и проверять его на стороне ресурса:

```python
t1 = r.incr("fence")   # A gets 1
t2 = r.incr("fence")   # B gets 2

store = {"max": 0}
def write(token, val):
    if token < store["max"]:
        return "rejected"
    store["max"] = token
    return "ok"

print(write(t2, "b"), write(t1, "a"))
```

```text
ok rejected
```

Запись A с устаревшим токеном 1 отвергнута. Это требует поддержки токена в самом хранилище.

## Лучшие практики

- ✅ Срок аренды больше обычного времени работы, но короткий; продлевайте по мере работы.
- ✅ Токен — случайный и уникальный.
- ✅ Снятие и продление — только условные.
- ✅ Для критичных данных — токены ограждения.
- ✅ Блокировка защищает эффективность; корректность обеспечивает хранилище.

## Частые ошибки

- ❌ Считать, что владение блокировкой длится вечно → ✅ помнить об аренде.
- ❌ Длинная работа без продления → ✅ продлевать или разбить задачу.
- ❌ Ожидание без предела → ✅ общий срок ожидания.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [09 · Репликация и Sentinel](../../modules/09-replication-and-sentinel/overview.ru.md); [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md).

## Источники

- [`SET`](https://redis.io/docs/latest/commands/set/), [`DELEX`](https://redis.io/docs/latest/commands/delex/)
- [Distributed locks with Redis](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/)
