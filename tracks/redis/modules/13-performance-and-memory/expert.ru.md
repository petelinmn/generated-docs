---
title: "Производительность и память: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, memory, encodings, eviction, slowlog, latency, io-threads, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Производительность и память: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория · **Время:** ~3 ч

Все значения по умолчанию и примеры получены на Redis 8.12.2 (`CONFIG GET`).

## Справочник

### Параметры памяти и вытеснения

| Параметр | По умолчанию | Назначение |
|---|---|---|
| `maxmemory` | `0` | предел данных в байтах (`0` — без предела) |
| `maxmemory-policy` | `noeviction` | политика на пределе; допустимые значения — см. ниже |
| `maxmemory-samples` | `5` | размер выборки для приблизительных LRU/LFU/LRM |
| `lfu-log-factor` | `10` | насколько медленно растёт счётчик LFU |
| `lfu-decay-time` | `1` | время затухания счётчика LFU (минуты) |
| `maxmemory-clients` | `0` | предел памяти всех клиентов (`0` — выключен) |
| `activedefrag` | `no` | активная дефрагментация |
| `active-expire-effort` | `1` | усилие фонового удаления истёкших ключей |

Допустимые значения `maxmemory-policy` (из сообщения об ошибке сервера при неверном значении): `volatile-lru`, `volatile-lfu`, `volatile-random`, `volatile-ttl`, `volatile-lrm`, `allkeys-lru`, `allkeys-lfu`, `allkeys-random`, `allkeys-lrm`, `noeviction`.

> ⚠️ Проверить: назначение `lfu-log-factor`, `lfu-decay-time`, `active-expire-effort` и `maxmemory-clients` взято из документации и не проверялось запуском; подтверждены только значения по умолчанию.

### Освобождение памяти в фоне

| Параметр | По умолчанию |
|---|---|
| `lazyfree-lazy-user-del` | `no` |
| `lazyfree-lazy-eviction` | `no` |
| `lazyfree-lazy-expire` | `no` |
| `lazyfree-lazy-server-del` | `no` |
| `replica-lazy-flush` | `no` |

### Кодировки и пороги

| Тип | Компактная кодировка | Обычная | Порог (параметр, по умолчанию) |
|---|---|---|---|
| Строка | `int`, `embstr` | `raw` | — |
| Хэш | `listpack` | `hashtable` | `hash-max-listpack-entries` 512, `hash-max-listpack-value` 64 |
| Множество | `intset`, `listpack` | `hashtable` | `set-max-intset-entries` 512, `set-max-listpack-entries` 128 |
| Сортированное множество | `listpack` | `btree` (в 8.12.2) | `zset-max-listpack-entries` 128 |
| Список | `listpack` | `quicklist` | `list-max-listpack-size` -2 |

### Диагностика

| Инструмент | Что показывает |
|---|---|
| `SLOWLOG GET/LEN/RESET`, `slowlog-log-slower-than` (10000 мкс), `slowlog-max-len` (128) | медленные команды |
| `LATENCY LATEST/HISTORY/DOCTOR`, `latency-monitor-threshold` (0 — выключен) | события задержки |
| `INFO` (`memory`, `stats`, `commandstats`, `clients`, `keyspace`) | сводные счётчики |
| `MEMORY USAGE/STATS/DOCTOR/PURGE` | расход памяти |
| `OBJECT ENCODING/FREQ/IDLETIME/HELP` | кодировка и обращения |
| `CLIENT LIST/INFO/KILL`, `maxclients` (10000) | клиенты |
| `redis-cli --bigkeys` | самые большие ключи по типам |
| `redis-benchmark` | нагрузочный тест |
| `MONITOR` | поток всех команд (замедляет сервер) |

## Внутреннее устройство

### Потоки

Команды выполняются в одном основном потоке ([модуль 01](../01-redis-basics/advanced.ru.md#однопоточная-модель)). В 8.12.2 параметр `io-threads` по умолчанию равен `1`, а в `CLIENT LIST` у каждого клиента есть поле `io-thread`. Параметр нельзя менять на лету:

```text
> CONFIG SET io-threads 4
(error) CONFIG SET failed (possibly related to argument 'io-threads') - can't set immutable config
```

> ⚠️ Проверить: как именно потоки ввода-вывода делят работу с основным потоком в Redis 8 и когда их стоит включать (по документации); здесь подтверждены только значение по умолчанию и неизменяемость параметра.

### Конвейер и сервер

Ответы на команды из конвейера накапливаются в выходном буфере клиента. В `CLIENT LIST` поля `qbuf` (входной буфер), `obl`/`oll`/`omem` (выходной буфер) и `tot-mem` показывают, сколько памяти занимает клиент; поля `avg-pipeline-len-sum`/`avg-pipeline-len-cnt` дают среднюю длину конвейера. Для клиентов задан предел буфера `client-output-buffer-limit`: по умолчанию `normal 0 0 0`, `slave 268435456 67108864 60`, `pubsub 33554432 8388608 60` — медленный подписчик или реплика отключаются при превышении.

### Накладные расходы

Из замеров: ключ со строкой в 100 байт — 133 байта (`MEMORY USAGE`), `int` 12345 — 21 байт, поле хэша в `listpack` — около 15 байт, отдельный ключ с 10-байтным значением — около 64 байт. Хэш с 200 полями по 100 байт (кодировка `hashtable`) занял 28 239 байт.

## Подвохи

### 1. Кодировка не возвращается назад

```text
> HSET h b <65 байт>      → hashtable
> HDEL h b                → по-прежнему hashtable
```

### 2. Операции над строкой делают её `raw`

```text
> SET n 10
> APPEND n 0
> OBJECT ENCODING n
"raw"
```

Число `10`, изменённое через `APPEND`, перестало быть `int` и осталось `raw` даже после `SETRANGE`. Новый `SET` числа снова даёт `int`.

### 3. `volatile-*` без TTL — это `noeviction`

При политике `volatile-lru` и ключах без TTL запись вернула `command not allowed when used memory > 'maxmemory'`.

### 4. `OBJECT FREQ` только при LFU

```text
> OBJECT FREQ a
(error) An LFU maxmemory policy is not selected, access frequency not tracked. Please note that when switching between policies at runtime LRU and LFU data will take some time to adjust.
```

Сообщение предупреждает: после смены политики данные LRU/LFU подстраиваются не сразу. Сразу после переключения на LFU счётчик существующего ключа показал `0`, а после двух чтений — `2`.

### 5. `noeviction`: записи отвергаются, даже мелкие

При заполненной памяти не только `SET` большого значения, но и `SET k0 small` получил ошибку, а `GET` и `DEL` сработали.

### 6. LRM не учитывает чтение

Ключ, который постоянно читали, вытеснен при `allkeys-lrm` и сохранён при `allkeys-lru`.

### 7. Неверное значение параметра

```text
> CONFIG SET maxmemory-policy bogus
(error) CONFIG SET failed (possibly related to argument 'maxmemory-policy') - argument(s) must be one of the following: volatile-lru, volatile-lfu, volatile-random, volatile-ttl, volatile-lrm, allkeys-lru, allkeys-lfu, allkeys-random, allkeys-lrm, noeviction
```

### 8. `DEBUG` отключён

```text
> DEBUG SLEEP 0
(error) DEBUG command not allowed. If the enable-debug-command option is set to "local", you can run it from a local connection, otherwise you need to set this option in the configuration file, and then restart the server.
```

Для имитации медленной команды в тестах пользуйтесь реальной тяжёлой командой вроде `KEYS *` на большой базе.

### 9. Мониторинг задержек выключен

`LATENCY LATEST` вернул `[]`, а `LATENCY DOCTOR` — сообщение о выключенном мониторе. Включите порог заранее: события, произошедшие до включения, потеряны.

### 10. Журнал медленных команд измеряет только выполнение

Длительность в `SLOWLOG` — время работы команды в Redis. Задержка, которую видит клиент, включает сеть и ожидание в очереди, и может быть заметно больше.

### 11. Большой RSS после удаления данных

Пик памяти 645 МБ при текущих 7 МБ: `used_memory_rss` остаётся высоким, `mem_fragmentation_ratio` — 4,47. `MEMORY PURGE` просит аллокатор вернуть память, но гарантий нет.

### 12. `SCAN` медленнее `KEYS`, но не блокирует

На 100 000 ключей `KEYS` с шаблоном — 5,7 мс одним блоком, полный `SCAN` — 52 мс суммарно. Выбирайте `SCAN`, если сервер нельзя замораживать.

### 13. Пропускная способность и задержка расходятся

С конвейером из 16 команд `redis-benchmark` дал до 1,7 млн запросов в секунду, но p50 вырос (с 0,15 до 0,57 мс для `SET`). Конвейер повышает пропускную способность, а не задержку одной команды.

## Компромиссы и альтернативы

| Решение | Выигрыш | Цена |
|---|---|---|
| Конвейер | меньше сетевых кругов | ответы приходят пачкой; нет атомарности без `MULTI` |
| Хэши-корзины | в 4 раза меньше памяти в замере | сложнее код, TTL на корзину, порог `listpack` |
| Повышение порогов `listpack` | меньше памяти | дороже операции над крупными структурами |
| `allkeys-lru` / `allkeys-lfu` | вытеснение при заполнении | приблизительность, возможна потеря нужных данных |
| `UNLINK`, `lazyfree-*` | нет пауз при удалении | память освобождается позже, пик выше |
| Кэш на клиенте | меньше обращений | согласованность (см. [модуль 05](../05-caching/advanced.ru.md#клиентское-кеширование)) |

## Вопросы с собеседований

<details>
<summary>1. Почему 2000 отдельных `SET` в 46 раз медленнее конвейера?</summary>

Каждая команда ждёт сетевого круга (запрос–ответ), а конвейер отправляет их пачкой и читает ответы разом. Сервер выполняет команду за микросекунды, основное время — ожидание сети.
</details>

<details>
<summary>2. Чем конвейер отличается от транзакции?</summary>

Конвейер лишь группирует отправку команд: между ними могут выполняться команды других клиентов. Транзакция (`MULTI`/`EXEC`) выполняет их без вклинивания. В redis-py `pipeline(transaction=False)` — конвейер без `MULTI`.
</details>

<details>
<summary>3. Почему `KEYS *` опасна и чем её заменить?</summary>

Она в одном потоке проходит по всем ключам и блокирует остальных (30 мс на 300 000 ключей и запись в `SLOWLOG`). Замена — `SCAN` с курсором.
</details>

<details>
<summary>4. Как найти медленные команды?</summary>

`SLOWLOG GET` (порог `slowlog-log-slower-than`, по умолчанию 10 мс), монитор задержек `LATENCY`, статистика `INFO commandstats`.
</details>

<details>
<summary>5. Что делает `OBJECT ENCODING` и зачем он нужен?</summary>

Показывает внутреннее представление значения (`int`, `embstr`, `raw`, `listpack`, `intset`, `hashtable`, `quicklist`, `btree`). Помогает понять, почему структура занимает много памяти и не перешла ли она за порог компактной кодировки.
</details>

<details>
<summary>6. Хэш в `hashtable` — как вернуть его в `listpack`?</summary>

Автоматически он не вернётся даже после удаления больших полей. Нужно пересоздать ключ (скопировать данные в новый хэш).
</details>

<details>
<summary>7. Почему много мелких ключей дороже, чем хэши?</summary>

У каждого ключа есть накладные расходы (в замере около 64 байт на ключ против 15 байт на поле в `listpack`). Группировка в хэши-«корзины» сокращает расход примерно в четыре раза.
</details>

<details>
<summary>8. Что произойдёт при `maxmemory` и `noeviction`?</summary>

Записи, которые увеличивают память, получают ошибку `OOM command not allowed...`; чтения и удаления работают. Для кэша выбирают политику вытеснения.
</details>

<details>
<summary>9. В чём разница между `allkeys-lru` и `volatile-lru`?</summary>

`allkeys-*` выбирают среди всех ключей, `volatile-*` только среди ключей с TTL. Если TTL нет, `volatile-*` не может ничего вытеснить.
</details>

<details>
<summary>10. Чем LFU отличается от LRU и как посмотреть счётчик?</summary>

LRU опирается на время последнего обращения, LFU — на частоту. Счётчик виден через `OBJECT FREQ`, но только при выбранной LFU-политике.
</details>

<details>
<summary>11. Что такое `allkeys-lrm`?</summary>

Политика, учитывающая время последней записи ключа, а не чтения: часто читаемый, но давно не изменявшийся ключ будет вытеснен (проверено запуском).
</details>

<details>
<summary>12. Почему `UNLINK` лучше `DEL` для больших ключей?</summary>

`UNLINK` сразу убирает ключ из пространства имён, а память освобождает в фоновом потоке; `DEL` освобождает в основном потоке и блокирует его на время освобождения.
</details>

<details>
<summary>13. `used_memory_rss` много больше `used_memory`. Это утечка?</summary>

Не обязательно: после пика аллокатор не возвращает память системе, и `mem_fragmentation_ratio` остаётся высоким. Сверьтесь с `used_memory_peak` и `MEMORY DOCTOR`.
</details>

<details>
<summary>14. Почему нельзя оставлять `MONITOR` на боевом сервере?</summary>

Он выводит каждую команду клиенту и заметно замедляет сервер.
</details>

## Шпаргалка

```text
redis-benchmark -q -n 100000 -t set,get -P 16
SCAN 0 MATCH pat COUNT 1000 · UNLINK key · FLUSHALL ASYNC
SLOWLOG GET 10 · CONFIG SET slowlog-log-slower-than 10000
CONFIG SET latency-monitor-threshold 5 · LATENCY LATEST
INFO memory|stats|commandstats|clients · MEMORY USAGE key · OBJECT ENCODING key
CONFIG SET maxmemory 2gb · CONFIG SET maxmemory-policy allkeys-lru
redis-cli --bigkeys
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); проверка знаний: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [05 · Кэширование](../05-caching/overview.ru.md); [10 · Cluster](../10-cluster/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md).

## Источники

- [Memory optimization](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/memory-optimization/), [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [Latency](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/latency/), [Benchmarks](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/benchmarks/)
- [`SLOWLOG GET`](https://redis.io/docs/latest/commands/slowlog-get/), [`MEMORY USAGE`](https://redis.io/docs/latest/commands/memory-usage/), [`CLIENT LIST`](https://redis.io/docs/latest/commands/client-list/)
