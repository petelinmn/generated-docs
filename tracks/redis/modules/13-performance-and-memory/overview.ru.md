---
title: "Производительность и память"
lang: ru
track: redis
kind: module
doc: overview
slug: 13-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [redis, performance, memory, pipelining, eviction, maxmemory, slowlog, latency, big-keys, encodings]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Производительность и память

🌐 **Русский** · [English](overview.en.md)

## Коротко

Redis быстр, потому что держит данные в памяти и выполняет команды в одном потоке; но на практике его скорость упирается в два предела: **число сетевых кругов** и **объём памяти**. Первый лечится конвейеризацией (pipelining) и отказом от долгих команд (`KEYS`, огромные ключи), второй — компактными структурами (кодировки), политикой вытеснения (`maxmemory`) и контролем размера ключей. Диагностика строится на нескольких инструментах: `SLOWLOG`, монитор задержек, `INFO`, `MEMORY USAGE`, `redis-benchmark` и `redis-cli --bigkeys`.

## Ключевые идеи

- Одна команда — один сетевой круг: 2000 отдельных `SET` заняли 592 мс, а конвейер из тех же команд — 13 мс (в 46 раз быстрее).
- Одна медленная команда блокирует всех: `KEYS *` по 300 000 ключей занял 30 мс и попал в `SLOWLOG`.
- Память зависит от **кодировки**: мелкие хэши, списки, множества и сортированные множества хранятся компактно (`listpack`, `intset`), а при превышении порогов переходят в обычные таблицы.
- Тысячи мелких ключей дороже, чем те же данные в хэшах: 64 байта на ключ против 15 байт на поле хэша в нашем замере.
- При достижении `maxmemory` Redis либо отказывает в записи (`noeviction`), либо вытесняет ключи по политике (LRU, LFU, случайно, по TTL).
- Удаляйте большие структуры через `UNLINK` (в фоне), перебирайте ключи через `SCAN`, а не `KEYS`.
- Меряйте: `redis-benchmark`, `SLOWLOG`, `LATENCY`, `INFO commandstats`.

## Минимальный пример

```python
import redis, time
r = redis.Redis(decode_responses=True)
t = time.perf_counter()
for i in range(2000): r.set(f"k{i}", i)           # 2000 сетевых кругов
t1 = time.perf_counter() - t
t = time.perf_counter(); p = r.pipeline(transaction=False)
for i in range(2000): p.set(f"k{i}", i)
p.execute()                                       # один круг
t2 = time.perf_counter() - t
print(f"{t1*1000:.0f} ms vs {t2*1000:.0f} ms")
```

```text
592 ms vs 13 ms
```

(абсолютные числа зависят от машины и сети; важно соотношение).

## Когда применять, а когда нет

- ✅ Много независимых команд подряд — конвейер.
- ✅ Нужно уложить большой набор мелких значений в память — хэши и компактные кодировки.
- ✅ Redis работает как кэш — `maxmemory` и политика вытеснения.
- ❌ Конвейер не заменяет транзакцию: команды в нём не атомарны (см. [модуль 07](../07-transactions-and-scripting/overview.ru.md)).
- ❌ Не оптимизируйте вслепую: сначала измерьте (`SLOWLOG`, `INFO`).
- ❌ Не включайте `MONITOR` на нагруженном сервере для разбора: он замедляет работу.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовый](basics.ru.md) | конвейеризация, `KEYS` против `SCAN`, `SLOWLOG`, `INFO memory`, `maxmemory` |
| [2. Продвинутый](advanced.ru.md) | кодировки и пороги, экономия памяти, политики вытеснения, большие ключи, `UNLINK`, монитор задержек |
| [3. Экспертный](expert.ru.md) | справочник параметров, устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn redis 13 level 5` |
| 6. Тесты | ещё не созданы — `/learn redis 13 level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы Redis](../01-redis-basics/overview.ru.md); [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md); [03 · Хэши, списки, множества](../03-hashes-lists-and-sets/overview.ru.md).
- Дальше: [14 · Безопасность и эксплуатация](../14-security-and-operations/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md).
- Аналоги: [кэширование в system-design](../../../system-design/modules/03-caching/overview.ru.md).
Диагностика из командной строки (`--bigkeys`, `--memkeys`, `--latency`): [redis-cli](../../tools/redis-cli/overview.ru.md).
