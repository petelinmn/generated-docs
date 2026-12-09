---
title: "Внутреннее устройство Redis: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 15-internals
part: 3
tags: [redis, internals, resp, event-loop, expiry, eviction, io-threads, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Внутреннее устройство Redis: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0.

## Справочник

### Параметры (значения по умолчанию на 8.12.2)

| Параметр | Значение | Назначение |
|---|---|---|
| `hz` | `10` | частота фоновых задач |
| `dynamic-hz` | `yes` | `hz` растёт при большом числе клиентов |
| `io-threads` | `1` | потоки ввода-вывода (неизменяемый) |
| `maxmemory-samples` | `5` | размер выборки приближённого LRU/LFU |
| `maxmemory-eviction-tenacity` | `10` | усердие вытеснения |
| `active-expire-effort` | `1` | усердие активного истечения |
| `lazyfree-lazy-expire` | `no` | асинхронное удаление истёкших |
| `proto-max-bulk-len` | `536870912` | максимум одного блока |
| `client-query-buffer-limit` | `1073741824` | предел входного буфера |
| `client-output-buffer-limit` | `normal 0 0 0 slave 268435456 67108864 60 pubsub 33554432 8388608 60` | пределы выходных буферов |
| `lfu-log-factor`, `lfu-decay-time` | `10`, `1` | параметры LFU |
| `activedefrag` | `no` | фоновая дефрагментация |

### Поля `INFO stats` цикла и потоков

`eventloop_cycles`, `eventloop_duration_sum`, `eventloop_duration_cmd_sum`, `instantaneous_eventloop_cycles_per_sec`, `instantaneous_eventloop_duration_usec`, `eventloop_cycles_with_clients_processing`, `eventloop_off_cpu_events`, `total_reads_processed`, `total_writes_processed`, `io_threaded_reads_processed`, `io_threaded_writes_processed`, `io_threaded_total_prefetch_batches`, `io_threaded_total_prefetch_entries`. Поля истечения и вытеснения: `expired_keys`, `expired_keys_active`, `expired_subkeys`, `expired_subkeys_active`, `expired_stale_perc`, `expired_time_cap_reached_count`, `expire_cycle_cpu_milliseconds`, `evicted_keys`, `evicted_clients`, `evicted_scripts`, `slave_expires_tracked_keys`.

### Типы RESP

| Префикс | RESP | Тип |
|---|---|---|
| `+` `-` `:` `$` `*` | 2 и 3 | простая строка, ошибка, целое, блок, массив |
| `%` | 3 | словарь |
| `~` | 3 | множество |
| `_` | 3 | null |
| `,` | 3 | дробное |

> ⚠️ Проверить: типы RESP3 `#` (логическое), `(` (большое число), `=` (подробная строка), `!` (подробная ошибка), `|` (атрибуты), `>` (push) перечислены по спецификации и здесь не запускались.

### Команды-самоописания

`COMMAND`, `COMMAND COUNT` (461), `COMMAND INFO`, `COMMAND DOCS`, `COMMAND GETKEYS`, `COMMAND GETKEYSANDFLAGS`, `COMMAND LIST [FILTERBY MODULE|ACLCAT|PATTERN]`. `COMMAND INFO GET` возвращает арность (`2`), флаги (`readonly`, `fast`), категории ACL и описание позиций ключей (`begin_search`, `find_keys`).

## Внутреннее устройство

### Один поток и мультиплексор

Мультиплексор — `epoll` (`multiplexing_api`). Основной поток читает готовые сокеты, исполняет команды и пишет ответы. Поля `eventloop_duration_cmd_sum` и `eventloop_duration_sum` позволяют отделить время выполнения команд от остального времени цикла.

### Кодировка и ключ

Опыт показал, что `embstr` определяется суммой длин ключа и значения (≤ 41 байта для коротких ключей), поэтому одна и та же строка может быть `embstr` под коротким ключом и `raw` под длинным.

### Истечение

Два механизма (ленивый и активный) дают гарантию: после TTL ключ **не возвращается** клиенту, а память освобождается позже. Активный цикл вызывается `hz` раз в секунду и ограничен по времени; если ключей больше, чем успевает обработать, растёт `expired_time_cap_reached_count`.

> ⚠️ Проверить: детали выборки активного цикла (число ключей в выборке и пороги повторного прохода) — по документации и исходному коду; здесь подтверждено только поведение (200 000 ключей за ~1,5 с) и счётчики.

### Вытеснение

Приближённый LRU: выборка из `maxmemory-samples` ключей, удаляется самый давний. Поле давности имеет ограниченную точность; чем больше выборка, тем ближе результат к точному LRU.

## Подвохи

### 1. Размер `embstr` зависит от ключа

Строка из 40 байт — `embstr` под ключом `k` и `raw` под ключом из 22 символов. Не закладывайтесь на «44 байта».

### 2. `OBJECT REFCOUNT` целого

Для `100` и `100000` команда вернула `1`.

> ⚠️ Проверить: в версиях с общими малыми целыми счётчик считали «разделяемым»; на 8.12.2 такого поведения в замере нет — причина не выяснена.

### 3. Ответ `HELLO` съедает начало вывода

При отправке `HELLO 3` вместе с командами в одном запросе первым в ответе идёт большой словарь `%7`, а ваши ответы следуют за ним. Клиенту нужно разбирать поток по одному ответу.

### 4. `*2000000000` не даёт ошибки

Сервер ждёт заявленные аргументы, и соединение зависает без ответа.

### 5. Закрытие вместо ошибки

При превышении `client-query-buffer-limit` соединение закрывается без `-ERR`; клиент видит конец потока.

### 6. `io-threads` неизменяем

`CONFIG SET io-threads` даёт ошибку; нужен перезапуск.

### 7. Нет `io-threads-do-reads`

Параметр из старых руководств в 8.12.2 отсутствует: `CONFIG GET io-threads-do-reads` пустой.

### 8. `evicted_keys` накопительный

Счётчик не сбрасывается между опытами: сравнивайте разницу или `CONFIG RESETSTAT`.

### 9. `maxmemory-samples 1`

Вытеснение почти случайно: в опыте 337 из 712 удалённых были «горячими».

### 10. Истёкший ключ уже не виден

Даже при `hz 1` ключ с `PX 100` через 0,3 с не существует для `EXISTS`: ленивое истечение не зависит от `hz`.

### 11. `HGETALL` зависит от протокола

В RESP2 плоский список, в RESP3 словарь; код, разбирающий ответ руками, ломается при смене протокола.

### 12. `ZSCORE` в RESP2 — строка

`$3\r\n1.5` против `,1.5` в RESP3.

### 13. `localhost` и IPv6

В скриптах на Windows `localhost` может обращаться к `::1`; используйте `127.0.0.1`.

## Компромиссы и альтернативы

| Решение | Выигрыш | Цена |
|---|---|---|
| Один поток исполнения | простота, нет блокировок | долгая команда блокирует всех |
| `io-threads` > 1 | выше пропускная способность сети | усложнение, не ускоряет сами команды |
| Приближённый LRU | дёшево по памяти и CPU | не точный порядок |
| Активное + ленивое истечение | быстрый доступ, фоновая очистка | память освобождается с задержкой |
| RESP3 | богатые типы | код клиента должен знать протокол |
| Большая выборка | точнее вытеснение | больше CPU |

## Вопросы с собеседований

<details><summary>1. Почему Redis быстрый при одном потоке исполнения?</summary>

Данные в памяти, структуры простые, нет блокировок и переключений контекста; сеть обслуживает мультиплексор. Узкое место — долгие команды.
</details>

<details><summary>2. Что делает `io-threads`?</summary>

Распределяет чтение и запись сокетов по потокам, но не параллелит выполнение команд. Неизменяем в рантайме.
</details>

<details><summary>3. Из каких частей состоит запрос `SET k hi` в RESP?</summary>

`*3\r\n$3\r\nSET\r\n$1\r\nk\r\n$2\r\nhi\r\n`: массив из трёх блоков с длинами.
</details>

<details><summary>4. Что значит `$-1` и `_`?</summary>

Отсутствие значения: `$-1` в RESP2, `_` в RESP3.
</details>

<details><summary>5. Как выбрать версию протокола?</summary>

`HELLO 2` или `HELLO 3`; неизвестная версия — `-NOPROTO`.
</details>

<details><summary>6. Как истекают ключи?</summary>

Лениво при обращении и активно периодическим циклом `hz` раз в секунду.
</details>

<details><summary>7. Что показывает `expired_time_cap_reached_count`?</summary>

Сколько раз активный цикл прервался из-за лимита времени: ключей на удаление слишком много.
</details>

<details><summary>8. Почему вытеснение называют приближённым?</summary>

Оно выбирает лучшего из `maxmemory-samples` случайных ключей, а не из всех.
</details>

<details><summary>9. Чем кодировки `int`, `embstr`, `raw` отличаются?</summary>

`int` — целое число; `embstr` — короткая строка вместе с ключом; `raw` — остальное. Граница `embstr` зависит от длины ключа.
</details>

<details><summary>10. Что произойдёт с клиентом, превысившим предел выходного буфера?</summary>

Он отключается; растёт `client_output_buffer_limit_disconnections`.
</details>

<details><summary>11. Как клиенту узнать, какие аргументы команды — ключи?</summary>

`COMMAND GETKEYS` или `COMMAND INFO` (описание позиций ключей).
</details>

<details><summary>12. Почему `GET` не вернёт ключ после TTL, хотя память ещё не освобождена?</summary>

Ленивое истечение проверяет срок при обращении.
</details>

## Шпаргалка

```text
RESP: + - : $ * (RESP3: % ~ _ ,)   HELLO 2|3
INFO stats → eventloop_*, expired_*, evicted_keys, io_threaded_*
hz 10 · maxmemory-samples 5 · active-expire-effort 1 · io-threads 1 (immutable)
COMMAND GETKEYS cmd args · COMMAND INFO cmd · COMMAND COUNT
client-query-buffer-limit · client-output-buffer-limit · proto-max-bulk-len
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [13 · Производительность и память](../13-performance-and-memory/overview.ru.md); [14 · Безопасность и эксплуатация](../14-security-and-operations/overview.ru.md).

## Источники

- [RESP spec](https://redis.io/docs/latest/develop/reference/protocol-spec/), [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [`INFO`](https://redis.io/docs/latest/commands/info/), [`COMMAND INFO`](https://redis.io/docs/latest/commands/command-info/), [Client handling](https://redis.io/docs/latest/develop/reference/clients/)
