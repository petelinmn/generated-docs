---
title: "Производительность и память: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, pipelining, slowlog, memory, scan, benchmark]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Производительность и память: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы Redis](../01-redis-basics/overview.ru.md), [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на Redis 8.12.2 (`redis:8`, контейнер на той же машине) и redis-py 8.2.0.

## Зачем это нужно

Redis отвечает за доли миллисекунды, но приложение может всё равно работать медленно: из-за сотен последовательных обращений по сети, из-за одной тяжёлой команды, которая задерживает всех, или потому что память закончилась. Эти три причины встречаются чаще всего, и у каждой есть простое средство.

## Конвейеризация

Каждая команда — это запрос и ответ по сети. Если выполнять 2000 команд подряд, клиент 2000 раз ждёт ответа. **Конвейер** (pipeline) отправляет команды пачкой и читает ответы одним куском:

```python
import redis, time
r = redis.Redis(decode_responses=True)
t = time.perf_counter()
for i in range(2000): r.set(f"k{i}", i)
t1 = time.perf_counter() - t
t = time.perf_counter(); p = r.pipeline(transaction=False)
for i in range(2000): p.set(f"k{i}", i)
p.execute()
t2 = time.perf_counter() - t
print(f"2000 SET: one by one {t1*1000:.0f} ms, pipeline {t2*1000:.0f} ms, ratio {t1/t2:.0f}x")
```

```text
2000 SET: one by one 592 ms, pipeline 13 ms, ratio 46x
```

Тот же эффект видно в `redis-benchmark` (встроенная утилита нагрузочного тестирования), где `-P` задаёт число команд в конвейере:

```text
$ redis-benchmark -q -n 100000 -t set,get -P 1
SET: 164203.61 requests per second, p50=0.151 msec
GET: 155279.50 requests per second, p50=0.159 msec
$ redis-benchmark -q -n 100000 -t set,get -P 16
SET: 1123595.50 requests per second, p50=0.567 msec
GET: 1724138.00 requests per second, p50=0.359 msec
```

Производительность выросла в 7–11 раз; задержка одной команды при этом чуть выше (p50 с 0,15 до 0,57 мс), потому что ответ приходит после всей пачки. Числа получены в контейнере на одной машине и зависят от оборудования.

`pipeline(transaction=False)` в redis-py просто группирует команды. Обычный `r.pipeline()` ещё и оборачивает их в `MULTI`/`EXEC` (см. [модуль 07](../07-transactions-and-scripting/advanced.ru.md)). Если нужна только скорость, а не атомарность, берите `transaction=False`. Для нескольких значений одного типа есть и готовые многоключевые команды: `MGET`, `MSET`.

## Не блокируйте сервер: `KEYS` и `SCAN`

Redis выполняет команды в одном потоке ([модуль 01](../01-redis-basics/advanced.ru.md#однопоточная-модель)). Пока идёт тяжёлая команда, остальные клиенты ждут. Классический пример — `KEYS`, которая проходит по всем ключам:

```text
> KEYS *
```

На 300 000 ключах она заняла 30 мс и попала в журнал медленных команд (см. ниже). Вместо неё используйте `SCAN`, который отдаёт ключи порциями и не блокирует сервер надолго ([подробнее](../02-strings-and-keys/advanced.ru.md#как-ведёт-себя-scan)):

```text
> SCAN 0 COUNT 10
1) "73728"
2) 1) "scan:66911"
   2) "scan:95310"
   ...
```

Первый элемент ответа — курсор для следующего вызова (`0` означает конец). В замере по 100 000 ключей `KEYS` с шаблоном выполнилась за 5,7 мс одним блоком, а полный обход `SCAN` с `COUNT 1000` — за 52 мс суммарно, но из многих коротких вызовов: сервер всё время оставался отзывчивым. `SCAN` медленнее по суммарному времени, зато не замораживает остальных.

## Журнал медленных команд: `SLOWLOG`

Redis записывает команды, которые выполнялись дольше порога `slowlog-log-slower-than` (по умолчанию `10000` микросекунд, то есть 10 мс). Хранится `slowlog-max-len` записей (по умолчанию 128). Чтобы увидеть работу, порог временно снижают до нуля:

```text
> CONFIG SET slowlog-log-slower-than 0
OK
> SLOWLOG RESET
OK
> SET a 1
> KEYS *
> SLOWLOG GET 2
1) 1) (integer) 8                       идентификатор записи
   2) (integer) 1796804677              время (Unix)
   3) (integer) 6                       длительность, микросекунды
   4) 1) "KEYS"
      2) "*"
   5) "172.17.0.1:43206"                 адрес клиента
   6) ""                                 имя клиента
2) 1) (integer) 7
   ...
> SLOWLOG LEN
(integer) 4
> CONFIG SET slowlog-log-slower-than 10000
OK
```

После имени клиента в 8.12.2 идут ещё два числовых поля (в примере они опущены).

> ⚠️ Проверить: назначение этих двух полей по документации `SLOWLOG GET`.

Длительность — время самого выполнения команды без сети. Не оставляйте порог `0` на боевом сервере: журнал заполнится любыми командами.

## Память: что смотреть

```text
> INFO memory
used_memory:7345352             байт, занятых данными и служебными структурами
used_memory_human:7.01M
used_memory_rss:37683200        память, которую видит операционная система
used_memory_peak:676326272      максимум за время работы
maxmemory:0                     0 — без ограничения
> MEMORY USAGE mykey
(integer) 133
```

`MEMORY USAGE ключ` возвращает размер ключа в байтах вместе со служебными данными: строка из 100 символов заняла 133 байта, а число `12345` — 21. `used_memory_rss` может сильно превышать `used_memory`: после пика память не сразу возвращается системе (в проверке пик был 645 МБ, текущее значение — 7 МБ). Для разбора можно спросить сам сервер: `MEMORY DOCTOR` объяснит такие ситуации словами.

## Ограничение памяти

Без `maxmemory` Redis растёт, пока не упрётся в память машины. Параметр `maxmemory` ограничивает объём данных, а `maxmemory-policy` (по умолчанию `noeviction`) решает, что делать на пределе. При `noeviction` чтение и `DEL` работают, а записи отвергаются:

```text
OOM command not allowed when used memory > 'maxmemory'.
```

В замере при `maxmemory 20mb` ошибка появилась после 18 053 ключей по 1 КБ; даже запись маленького значения была отвергнута, а `DEL` прошёл. Для кэша обычно выбирают политику вытеснения (подробнее — [модуль 05](../05-caching/advanced.ru.md#что-делает-redis-когда-память-заполнена) и [продвинутый уровень](advanced.ru.md#политики-вытеснения-подробнее)).

## Что выбрать

| Проблема | Средство |
|---|---|
| Много команд подряд, высокая задержка сети | конвейер, `MGET`/`MSET` |
| Нужно перебрать ключи | `SCAN`, а не `KEYS` |
| Непонятно, какие команды тормозят | `SLOWLOG GET` |
| Память растёт | `INFO memory`, `MEMORY USAGE`, `maxmemory` |
| Хочется знать пропускную способность | `redis-benchmark` |

## Частые ошибки новичков

- ❌ Цикл из тысяч отдельных команд → ✅ конвейер.
- ❌ `KEYS *` на боевом сервере → ✅ `SCAN`.
- ❌ Оставить `slowlog-log-slower-than 0` → ✅ вернуть значение по умолчанию.
- ❌ Не задавать `maxmemory` для кэша → ✅ `maxmemory` и политика вытеснения.
- ❌ Читать скорость из одного замера → ✅ повторять замеры и сравнивать соотношения.

## Связанные материалы

- Назад: [12 · JSON, поиск и векторы](../12-json-search-and-vectors/overview.ru.md). Дальше: [продвинутая теория](advanced.ru.md).
- [01 · Основы Redis](../01-redis-basics/overview.ru.md); [05 · Кэширование](../05-caching/overview.ru.md); [07 · Транзакции и скрипты](../07-transactions-and-scripting/overview.ru.md).
- [Кэширование в system-design](../../../system-design/modules/03-caching/overview.ru.md).

## Источники

- [Pipelining](https://redis.io/docs/latest/develop/using-commands/pipelining/), [`SCAN`](https://redis.io/docs/latest/commands/scan/), [`SLOWLOG`](https://redis.io/docs/latest/commands/slowlog-get/)
- [`INFO`](https://redis.io/docs/latest/commands/info/), [`MEMORY USAGE`](https://redis.io/docs/latest/commands/memory-usage/), [Benchmarks](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/benchmarks/)
- [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
