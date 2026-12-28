---
title: "Производительность и память: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 13-performance-and-memory
part: 3
tags: [redis, memory, encodings, listpack, eviction, lru, lfu, lrm, unlink, lazyfree, big-keys, latency-monitor]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Производительность и память: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md); [03 · Хэши, списки, множества](../03-hashes-lists-and-sets/overview.ru.md) · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 (`redis:8`) и redis-py 8.2.0.

## Кодировки: как Redis экономит память

Одно и то же значение Redis может хранить по-разному. Текущую кодировку показывает `OBJECT ENCODING`:

```text
> SET e abc
> OBJECT ENCODING e
"embstr"
> SET s1 <100 символов>
> OBJECT ENCODING s1
"raw"
> SET n1 12345
> OBJECT ENCODING n1
"int"
> HSET h a 1 b 2
> OBJECT ENCODING h
"listpack"
> SADD si 1 2 3
> OBJECT ENCODING si
"intset"
> SADD ss a b
> OBJECT ENCODING ss
"listpack"
> ZADD z 1 a
> OBJECT ENCODING z
"listpack"
> RPUSH l 0 1 2 3 4 5 6 7 8 9
> OBJECT ENCODING l
"listpack"
```

Строки бывают `int` (число, хранится как целое), `embstr` (компактное представление коротких строк) и `raw`. Мелкие хэши, списки, множества и сортированные множества лежат в **listpack** — плотной последовательной структуре, а множества из одних целых — в `intset`. Пока структура маленькая, такое хранение экономит память, а перебор по нескольким элементам быстр.

Когда структура вырастает, Redis переводит её в обычную таблицу. Пороги задаются параметрами (значения по умолчанию в 8.12.2):

| Параметр | По умолчанию | Что ограничивает |
|---|---|---|
| `hash-max-listpack-entries` | `512` | число полей хэша |
| `hash-max-listpack-value` | `64` | длину значения поля в байтах |
| `set-max-intset-entries` | `512` | число целых в `intset` |
| `set-max-listpack-entries` | `128` | число элементов в множестве из `listpack` |
| `zset-max-listpack-entries` | `128` | число элементов сортированного множества |
| `list-max-listpack-size` | `-2` | размер узла списка (в 8 КБ) |

Проверка переходов:

```text
> HSET h a <64 байта>
> OBJECT ENCODING h
"listpack"
> HSET h b <65 байт>
> OBJECT ENCODING h
"hashtable"
> HDEL h b
> OBJECT ENCODING h
"hashtable"
```

Значение в 65 байт перевело хэш в `hashtable`, и обратно он **не вернулся** даже после удаления этого поля. То же с множествами и сортированными: 512 целых остались `intset`, 513-е перевело множество в `hashtable`; сортированное множество из 128 элементов — `listpack`, а 129-й дал `btree`. Длинный список (200 000 элементов) хранится как `quicklist`.

> **Важно.** Увеличивать пороги можно, но listpack — плотная последовательная структура, и операции над ней дорожают с ростом размера, поэтому слишком крупные пороги замедляют работу. Меняйте их только после измерений.

## Экономия на мелких ключах: хэши-«корзины»

У каждого ключа есть накладные расходы. Замер: 10 000 пар ключ–значение, значение 10 байт.

```text
10 000 отдельных ключей (SET u:N ...)   649 136 байт   — 64 байта на ключ
те же данные в хэшах по 100 полей       157 616 байт   — 15 байт на поле
```

Данные разложили по хэшам `b:0 … b:99` (номер хэша — `N // 100`, поле — `N % 100`); каждый хэш остался в кодировке `listpack`. Память сократилась в 4 раза. Минусы приёма: TTL ставится на всю корзину, а для отдельных полей нужна `HEXPIRE` (`HEXPIRE hx 100 FIELDS 1 a` вернул `1`); размер корзины нужно держать ниже порога `hash-max-listpack-entries`, иначе выигрыш пропадёт.

## Политики вытеснения подробнее

Общие правила описаны в [модуле 05](../05-caching/advanced.ru.md#что-делает-redis-когда-память-заполнена). Что важно знать дополнительно. Сервер принимает такие значения `maxmemory-policy`:

```text
noeviction, allkeys-lru, allkeys-lfu, allkeys-random, allkeys-lrm,
volatile-lru, volatile-lfu, volatile-random, volatile-ttl, volatile-lrm
```

- `allkeys-*` выбирают среди **всех** ключей, `volatile-*` — только среди ключей с TTL. Если TTL нет ни у одного ключа, `volatile-*` вести себя будет как `noeviction`: при `volatile-lru` без TTL запись вернула ту же ошибку `command not allowed when used memory > 'maxmemory'`.
- **LRU** (least recently used) вытесняет давно не используемые, **LFU** (least frequently used) — редко используемые. LFU работает по счётчику обращений: его значение показывает `OBJECT FREQ`, но только когда выбрана LFU-политика; иначе команда отвечает ошибкой `An LFU maxmemory policy is not selected`.
- **LRM** (`allkeys-lrm`, `volatile-lrm`) — новая в 8.x политика, учитывающая время последней **записи**, а не чтения. Проверка: при `maxmemory 20mb` писали 40 000 ключей по 1 КБ и каждые 20 записей читали ключ `hot`.

```text
allkeys-lru   hot exists: 1   evicted: 22050
allkeys-lrm   hot exists: 0   evicted: 22052
```

При LRU частые чтения сохранили `hot`, при LRM его вытеснили: чтение его не защищает. Выбирайте LRM, если «свежесть» определяется записью.

> ⚠️ Проверить: точное название и определение LRM (предположительно least recently modified) по официальной документации; поведение выше проверено запуском.

- LRU и LFU приблизительные: Redis выбирает из случайной выборки (`maxmemory-samples`, по умолчанию `5`) и вытесняет лучшего кандидата из неё. Большая выборка точнее и дороже.
- При вытеснении `INFO stats` показывает `evicted_keys`: в замере с `allkeys-lru` после 5000 записей вытеснено 5008 ключей.

## Большие ключи и `UNLINK`

**Большой ключ** — это ключ с огромным значением: список из миллиона элементов, хэш на сотни тысяч полей. С ним связаны три проблемы: перенос по сети, долгое удаление и неравномерная нагрузка (в кластере такой ключ лежит на одном узле).

Найти их помогает `redis-cli --bigkeys`:

```text
$ redis-cli --bigkeys
Biggest   hash found "h" has 1 fields
Biggest string found "big" has 1000000 bytes
Biggest    set found "s" has 513 members
Biggest   zset found "z" has 129 members
...
```

`MEMORY USAGE ключ` показывает размер конкретного ключа: список из 1 000 000 целых занял 4 991 654 байта, строка из миллиона символов — 1 048 598.

`DEL` освобождает память синхронно в основном потоке, а `UNLINK` отсоединяет ключ мгновенно и освобождает память в фоне. В замере на списке из миллиона элементов `UNLINK` занял 0,34 мс, а `DEL` — 0,73 мс; разница здесь небольшая, но она растёт с размером и сложностью структуры. Для больших ключей используйте `UNLINK`; частичные чистки делайте порциями (`SSCAN`, `HSCAN` с `HDEL`/`SREM`, `LTRIM`). Параметры `lazyfree-lazy-user-del`, `lazyfree-lazy-eviction`, `lazyfree-lazy-expire` и `lazyfree-lazy-server-del` включают такое освобождение для `DEL`, вытеснения, истечения и внутренних удалений — в 8.12.2 все они по умолчанию `no`. `FLUSHALL ASYNC` очищает базу в фоне.

## Диагностика задержек

Помимо `SLOWLOG` есть **монитор задержек**. Он выключен (`latency-monitor-threshold 0`); задайте порог в миллисекундах:

```text
> CONFIG SET latency-monitor-threshold 1
OK
> KEYS *           (300 000 ключей)
> LATENCY LATEST
1) 1) "command"
   2) (integer) 1796804708      время события
   3) (integer) 30              последняя задержка, мс
   4) (integer) 30              максимальная, мс
> LATENCY HISTORY command
1) 1) (integer) 1796804708
   2) (integer) 30
```

В `SLOWLOG` эта же команда записана с длительностью 30 530 мкс. Без включённого монитора `LATENCY DOCTOR` отвечает, что мониторинг выключен.

`INFO commandstats` показывает по каждой команде число вызовов и суммарное время (`calls`, `usec`, `usec_per_call`): так видно, какие команды занимают процессор. `CLIENT LIST` и `CLIENT INFO` — состояние клиентов (память, число команд, имя библиотеки), `INFO clients` — число подключений.

`MONITOR` печатает все команды в реальном времени, но заметно замедляет сервер: на боевой системе его не включают.

## Фрагментация

`mem_fragmentation_ratio` в `INFO memory` — отношение занятой операционной системой памяти (RSS) к `used_memory`. В замере после большого пика он был 4,47, а `MEMORY DOCTOR` объяснил, что аллокатор (jemalloc) не отдаёт память системе после пика и это безвредно. Значение сильно больше 1 после удаления ключей — не обязательно утечка. `MEMORY PURGE` просит аллокатор вернуть память. Параметр `activedefrag` (по умолчанию `no`) включает активную дефрагментацию.

## Лучшие практики

- Группируйте команды: конвейер, `MGET`/`MSET`, скрипты.
- Держите значения небольшими; разбивайте большие структуры.
- Используйте `SCAN`-семейство, `UNLINK` и `ASYNC`-варианты.
- Для кэша задайте `maxmemory` и политику; следите за `evicted_keys`.
- Установите разумный `slowlog-log-slower-than` и регулярно читайте `SLOWLOG`.
- Нагружайте сервер реальными командами и объёмами (`redis-benchmark` даёт лишь общее представление).

## Частые ошибки

- ❌ Считать, что хэш вернётся в `listpack` после удаления большого поля → ✅ обратного перехода нет.
- ❌ Выбирать `volatile-*` без TTL у ключей → ✅ ведёт себя как `noeviction`.
- ❌ Ожидать, что LFU-счётчик виден при LRU → ✅ `OBJECT FREQ` работает только с LFU.
- ❌ Удалять огромные ключи `DEL` → ✅ `UNLINK`.
- ❌ Считать любой большой RSS утечкой → ✅ сравните с `used_memory` и пиком.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [03 · Хэши, списки, множества](../03-hashes-lists-and-sets/overview.ru.md); [05 · Кэширование](../05-caching/overview.ru.md); [10 · Cluster](../10-cluster/overview.ru.md) (большие ключи и распределение).
- [Кэширование в system-design](../../../system-design/modules/03-caching/overview.ru.md).

## Источники

- [Memory optimization](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/memory-optimization/), [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [Latency monitoring](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/latency-monitor/), [`UNLINK`](https://redis.io/docs/latest/commands/unlink/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/)
- [`redis-cli`: bigkeys](https://redis.io/docs/latest/develop/tools/cli/)
