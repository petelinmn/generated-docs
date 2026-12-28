---
title: "Внутреннее устройство Redis: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 15-internals
part: 3
tags: [redis, internals, resp3, io-threads, client-buffers, lru, expiry, command]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Внутреннее устройство Redis: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0; сырой сокет — функция `raw` из [базового уровня](basics.ru.md#протокол-resp).

## RESP2 и RESP3

Версия протокола выбирается командой `HELLO`. Один и тот же набор команд (`HSET`, `HGETALL`, `GET` несуществующего ключа, `ZADD`, `ZSCORE`):

```text
RESP2:  :1  *2 $1 f $1 1  $-1  :1  $3 1.5
RESP3:  :0  %1 $1 f $1 1  _    :0  ,1.5
```

| Ответ | RESP2 | RESP3 |
|---|---|---|
| `HGETALL` | плоский массив `*2` | словарь `%1` |
| отсутствие значения | `$-1` | `_` |
| `ZSCORE` | строка `$3 1.5` | дробное `,1.5` |
| `SMEMBERS` пустого множества | `*0` | множество `~0` |

> Первая цифра в строке RESP3 — `:0`, потому что поле `f` уже было создано при RESP2-прогоне.

`HELLO` с неизвестной версией отвечает `-NOPROTO unsupported protocol version`. Версию можно сменить обратно: `HELLO 2`. Клиент redis-py 8.2.0 использует RESP3 по умолчанию; параметр `protocol=2` возвращает списки (так сделаны примеры в этом треке, где важна форма ответа).

## Ошибки протокола

| Запрос | Ответ |
|---|---|
| `*1\r\n$-5\r\n` | `-ERR Protocol error: invalid bulk length` |
| `*1\r\n$abc\r\n` | `-ERR Protocol error: invalid bulk length` |
| `*1\r\n$600000000\r\n` (больше `proto-max-bulk-len`) | `-ERR Protocol error: invalid bulk length` |
| `*2000000000\r\n` | ответа нет: сервер ждёт 2 млрд аргументов |
| `*2\r\n$3\r\nGET\r\n$3\r\nk…` (длина не совпала) | ответ зависит от того, сколько байт придёт |

Сервер читает ровно заявленную длину блока, поэтому длины считают в байтах, а не в символах (в UTF-8 символ занимает до 4 байт). Ответ на `HELLO 3` — словарь `%7` (`server`, `version`, `proto`, `id`, `mode`, `role`, `modules`).

## Потоки ввода-вывода

Выполнение команд остаётся в одном потоке; `io-threads` распределяет **чтение и запись сокетов** по дополнительным потокам. Параметр неизменяемый — задаётся при запуске:

```text
> CONFIG SET io-threads 4
(error) CONFIG SET failed (possibly related to argument 'io-threads') - can't set immutable config
```

Отдельный контейнер `redis-server --io-threads 4`, 16 клиентов с конвейерами записи:

```text
до нагрузки: io_threaded_reads_processed 4, io_threaded_writes_processed 3
после:       io_threaded_reads_processed 8104, io_threaded_writes_processed 8087
             io_threaded_total_prefetch_batches 9227, ..._entries 127987
```

Параметра `io-threads-do-reads` в 8.12.2 нет (`CONFIG GET` вернул пустой результат). В `CLIENT LIST` у каждого клиента есть поле `io-thread`. Включать потоки стоит, когда сервер упирается в сетевой ввод-вывод, а не в выполнение команд ([модуль 13](../13-performance-and-memory/advanced.ru.md)).

## Буферы клиентов

У каждого клиента есть входной буфер (`qbuf`) и выходной (`obl`, `oll`, `omem`). Пределы защищают сервер:

- `client-query-buffer-limit` (по умолчанию 1 ГБ): клиент, приславший больше, отключается. Опыт: при пределе `1mb` запрос с блоком в 3 МБ закрыл соединение без ответа (`recv` вернул пустые байты), счётчик `client_query_buffer_limit_disconnections` вырос до 1.
- `client-output-buffer-limit`: по умолчанию `normal 0 0 0`, `slave 268435456 67108864 60`, `pubsub 33554432 8388608 60`. Опыт: при `pubsub 100kb 50kb 5` подписчик, который не читает, был отключён, `client_output_buffer_limit_disconnections` = 1.
- `proto-max-bulk-len` (по умолчанию 536870912): максимальный размер одного блока.

## Вытеснение: приближённый LRU

При `maxmemory` и политике `allkeys-lru` Redis не ведёт точный порядок давности. Он берёт `maxmemory-samples` случайных ключей (по умолчанию 5) и удаляет самый давний из них. Эксперимент: 2000 ключей, первая половина «горячая» (прочитана), вторая «холодная»; память урезана, пошли записи:

| `maxmemory-samples` | удалено «горячих» | удалено «холодных» |
|---|---|---|
| 1 | 337 | 375 |
| 5 | 0 | 592 |
| 10 | 0 | 578 |

При `1` выбор почти случайный, при `5` и `10` вытеснялись только холодные ключи. Больше выборка — точнее, но дороже по CPU (см. [модуль 13](../13-performance-and-memory/advanced.ru.md)).

## Истечение: что видно в INFO

| Поле `INFO stats` | Смысл |
|---|---|
| `expired_keys` | сколько ключей истекло всего |
| `expired_keys_active` | из них удалено активным циклом |
| `expired_stale_perc` | оценка доли истёкших, но ещё не удалённых ключей среди имеющих TTL |
| `expired_time_cap_reached_count` | сколько раз цикл упёрся в лимит времени и прервался |
| `expire_cycle_cpu_milliseconds` | суммарное время цикла |

В замере с 200 000 ключей `expired_time_cap_reached_count` стал 14: цикл не успевал за один проход и продолжал на следующем. Параметры: `hz` (частота), `active-expire-effort` (по умолчанию `1`, больше — активнее и дороже), `lazyfree-lazy-expire` (по умолчанию `no`: удаление истёкшего ключа синхронное).

## Порог embstr

Короткая строка хранится вместе с ключом. Опыт показал, что **сумма длин ключа и значения** определяет кодировку:

| Длина ключа | Максимальная длина значения для `embstr` | Сумма |
|---|---|---|
| 1 | 40 | 41 |
| 10 | 31 | 41 |
| 30 | 11 | 41 |

Всё, что длиннее, — `raw`.

> ⚠️ Проверить: точная граница (41 байт суммарно) получена замерами на 8.12.2 для коротких ключей; в старых версиях документация называла порог 44 байта для одного значения.

## Справочник команд: `COMMAND`

Redis хранит таблицу команд, и её можно читать:

```text
COMMAND COUNT                                   → 461
COMMAND GETKEYS SET a 1                         → a
COMMAND GETKEYS MSET a 1 b 2                    → a b
COMMAND GETKEYS ZUNIONSTORE d 2 a b             → d a b
COMMAND GETKEYSANDFLAGS LMOVE a b LEFT RIGHT    → a [RW access delete], b [RW insert]
COMMAND INFO GET                                → arity 2, флаги readonly/fast, категории @read @string @fast
COMMAND LIST FILTERBY ACLCAT hyperloglog        → pfmerge, pfdebug, pfadd, pfcount, pfselftest
```

`COMMAND GETKEYS` нужен клиентам и прокси, чтобы понять, какие аргументы — ключи (для кластера и ACL).

## Лучшие практики

- ✅ Смотрите `INFO stats` (`eventloop_*`, `expired_*`), прежде чем менять `hz` или `io-threads`.
- ✅ При написании клиента считайте длины в байтах и используйте готовые парсеры.
- ✅ Не зависите от порога `embstr` в расчёте памяти: измеряйте `MEMORY USAGE`.
- ❌ Не ставьте `maxmemory-samples 1` ради скорости: вытеснение станет случайным.

## Частые ошибки

- ❌ Ждать `io-threads` без перезапуска → ✅ параметр неизменяемый.
- ❌ Ставить TTL на миллионы ключей одним моментом → ✅ добавляйте разброс, чтобы цикл не упирался в лимит.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [13 · Производительность и память](../13-performance-and-memory/overview.ru.md); [14 · Безопасность и эксплуатация](../14-security-and-operations/overview.ru.md); [Сети](../../../networks/overview.ru.md).

## Источники

- [RESP spec](https://redis.io/docs/latest/develop/reference/protocol-spec/), [`HELLO`](https://redis.io/docs/latest/commands/hello/)
- [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/), [`COMMAND GETKEYS`](https://redis.io/docs/latest/commands/command-getkeys/)
- [Client handling](https://redis.io/docs/latest/develop/reference/clients/)
