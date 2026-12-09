---
title: "Транзакции и скрипты: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, lua, functions, script-flags, replication, watch]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Транзакции и скрипты: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~2,5 ч

Все выводы получены на Redis 8.12.2 (`redis:8`), если не указано иное.

## Справочник

### Команды транзакций

| Команда | Что делает | Примечания |
|---|---|---|
| `MULTI` | начать накопление | вложение — ошибка |
| `EXEC` | выполнить очередь атомарно | `nil`, если наблюдаемый ключ изменился; `EXECABORT`, если поставленная команда отвергнута |
| `DISCARD` | сбросить очередь и наблюдение | |
| `WATCH key ...` | следить за ключами до следующего `EXEC` | внутри `MULTI` не разрешён |
| `UNWATCH` | забыть всё наблюдение | |

### Команды скриптов и функций

| Команда | Что делает |
|---|---|
| `EVAL script numkeys key ... arg ...` | выполнить скрипт Lua (и закешировать) |
| `EVAL_RO`, `EVALSHA`, `EVALSHA_RO` | вариант только для чтения / по дайджесту / оба |
| `SCRIPT LOAD`, `EXISTS`, `FLUSH [ASYNC\|SYNC]`, `KILL` | управление кешем скриптов и выполняющимся скриптом |
| `FUNCTION LOAD [REPLACE] code` | загрузить библиотеку (`#!lua name=lib`) |
| `FUNCTION LIST [LIBRARYNAME pattern] [WITHCODE]`, `STATS`, `DELETE lib`, `FLUSH`, `KILL` | управление библиотеками |
| `FUNCTION DUMP`, `RESTORE` | экспорт и импорт библиотек |
| `FCALL`, `FCALL_RO function numkeys key ... arg ...` | вызвать функцию (`_RO` — только чтение) |

Варианты только для чтения отказывают в записи:

```text
> EVAL_RO "return redis.call('SET','a','b')" 0
(error) ERR Write commands are not allowed from read-only scripts. script: 0a9f75e9..., on @user_script:1.
> FCALL_RO getset2 1 k v4
(error) ERR Can not execute a script with write flag using *_ro command.
```

### Флаги скриптов

Скрипт может начинаться с шебанга `#!lua flags=...`; функция задаёт `flags={...}` в `register_function`. Флаги сообщают серверу, как ведёт себя скрипт, чтобы выполнять его в большем числе ситуаций.

| Флаг | Смысл |
|---|---|
| `no-writes` | скрипт только читает; может выполняться на репликах и через `EVAL_RO`/`FCALL_RO` |
| `allow-oom` | может выполняться при превышении `maxmemory` (только если не добавляет данные) |
| `allow-stale` | может выполняться на реплике с устаревшими данными |
| `no-cluster` | отказываться выполняться в Redis Cluster |
| `allow-cross-slot-keys` | может обращаться к ключам из разных слотов (в Cluster) |

Скрипт без шебанга ведёт себя по-старому. Флаг `no-writes` делает запись ошибкой:

```text
> EVAL "#!lua flags=no-writes\nreturn redis.call('SET','a','b')" 0
(error) ERR Write commands are not allowed from read-only scripts. script: 04a8c636..., on @user_script:2.
```

### Среда Lua

| Элемент | Доступно |
|---|---|
| Команды | `redis.call`, `redis.pcall` |
| Ответы | `redis.error_reply`, `redis.status_reply`, `{err=...}`, `{ok=...}` |
| Утилиты | `redis.sha1hex`, `redis.log`, `redis.setresp(2\|3)`, `redis.REDIS_VERSION` |
| Библиотеки | `cjson`, `cmsgpack`, `struct`, `bit`, а также стандартные `string`, `table`, `math` |
| Недоступно | доступ к файлам и сети, `os` (кроме `os.clock`), новые глобальные переменные |

```text
> EVAL "return cjson.encode({a=1,b={1,2}})" 0
"{\"a\":1,\"b\":[1,2]}"
> EVAL "return redis.sha1hex('abc')" 0
"a9993e364706816aba3e25717850c26c9cd0d89d"
> EVAL "return redis.REDIS_VERSION" 0
"8.12.2"
```

### Функции

Библиотека функций загружается один раз и переживает перезапуски (хранится в RDB/AOF и реплицируется). `FUNCTION LOAD` падает, если библиотека существует, если не указан `REPLACE`:

```text
> FUNCTION LOAD "#!lua name=mylib\nredis.register_function('x', function() return 1 end)"
(error) ERR Library 'mylib' already exists
> FUNCTION LOAD REPLACE "#!lua name=mylib\nredis.register_function('x', function() return 1 end)"
"mylib"
> FUNCTION STATS
1) "running_script"
2) (nil)
3) "engines"
4) 1) "LUA"
   2) 1) "libraries_count"
      2) (integer) 1
      3) "functions_count"
      4) (integer) 1
```

Флаги функции задаются в `redis.register_function{function_name=..., callback=..., flags={'no-writes'}}`; `FUNCTION LIST` их показывает. Имена функций глобальны для сервера, поэтому конфликт между библиотеками — ошибка при загрузке.

## Внутреннее устройство

**Атомарность.** Redis выполняет команды в одном потоке. `EXEC` выполняет всю очередь за один проход, а скрипт идёт до конца, так что команды других клиентов не вклиниваются. Это **изоляция через сериализацию**, а не откат: эффекты выполненных команд остаются.

**`WATCH`.** Сервер запоминает по каждому наблюдающему клиенту, какие ключи он наблюдает, и помечает клиента, когда любой из них изменён командой записи (включая `EXPIRE`, `DEL`, `FLUSHALL` и `RENAME`). Тогда `EXEC` возвращает `nil` и сбрасывает пометку. Наблюдаемый ключ, который просто **истёк** сам, транзакцию не прерывает; явный `EXPIRE`, задающий TTL, прерывает:

```text
> SET k 1 PX 100
> WATCH k            (after 300 ms the key has expired)
> MULTI
> SET z 1
> EXEC
1) OK

> SET m 1
> WATCH m
> EXPIRE m 100
(integer) 1
> MULTI
> SET z 2
> EXEC
(nil)
```

**Репликация и AOF.** Транзакция записывается в AOF и отправляется репликам, обёрнутая в `MULTI`/`EXEC`, так что и там остаётся атомарной. С Redis 7.0 скрипты и функции реплицируются по **эффектам**: фактически выполненные команды, а не текст скрипта. Поэтому недетерминированные скрипты (случайные числа, время) безопасны, а реплики применяют их, не выполняя Lua.

**Кеш скриптов.** `EVAL` вычисляет SHA1 текста, один раз компилирует и кеширует скомпилированный код. Кеш живёт в памяти каждого сервера и не передаётся репликам, поэтому `NOSCRIPT` может появиться после переключения.

**Блокировка.** Пока скрипт работает, сервер не может обслуживать остальных. После `busy-reply-threshold` (по умолчанию 5000 мс; старое имя `lua-time-limit` тоже работает) он начинает отвечать остальным клиентам `BUSY`.

## Подвохи

### 1. Ошибки при постановке и при выполнении различаются

Команда, отвергнутая при постановке → `EXECABORT`, ничего не выполняется. Команда, упавшая при выполнении → своя ошибка в массиве ответов, остальные выполняются.

```text
> MULTI
> SET d 1
> FOOBAR
(error) ERR unknown command 'FOOBAR'
> EXEC
(error) EXECABORT Transaction discarded because of previous errors.
```

### 2. `WATCH` внутри `MULTI` — ошибка

```text
> MULTI
OK
> WATCH k
(error) ERR WATCH inside MULTI is not allowed
```

Вызывайте `WATCH` до `MULTI`.

### 3. Числа и массивы Lua теряют информацию

```text
> EVAL "return 10/4" 0
(integer) 2
> EVAL "return tostring(10/4)" 0
"2.5"
> EVAL "return {1, 2, 'three', 4.7, true, false, nil, 5}" 0
1) (integer) 1
2) (integer) 2
3) "three"
4) (integer) 4
5) (integer) 1
6) (nil)
```

Число становится целым (усечённым), а массив кончается на первом `nil`. `false` становится `nil`, `true` — `1`.

### 4. `nil` Redis — это `false` в Lua

```text
> EVAL "return type(redis.call('GET','nokey'))" 0
"boolean"
```

Проверяйте через `if not value then`, а не `value == nil`.

### 5. Ошибки `redis.call` и `redis.pcall`

`redis.call` прерывает скрипт, и текст его ошибки содержит SHA1 и строку; `redis.pcall` возвращает ошибку как таблицу, которую можно разобрать. Обычный Lua `error()` ловится Lua-вым `pcall`:

```text
> EVAL "local ok, err = pcall(function() error('oops') end); return tostring(err)" 0
"user_script:1: oops"
```

### 6. Неверные аргументы проверяются при выполнении

```text
> EVAL "return redis.call('NOPE')" 0
(error) ERR Unknown Redis command called from script script: 19965f96..., on @user_script:1.
> EVAL "return redis.call('GET')" 0
(error) ERR Wrong number of args calling Redis command from script script: 72273adc..., on @user_script:1.
```

### 7. Записи до ошибки остаются

Скрипт, сделавший `SET` и затем упавший, сохраняет `SET`. Продумайте порядок операций или проверяйте условия до записи.

### 8. Кеш скриптов не долговечен

После `SCRIPT FLUSH` или перезапуска `EVALSHA` даёт `NOSCRIPT`. У функций этой проблемы нет.

## Компромиссы и альтернативы

| Подход | Сильная сторона | Слабая сторона |
|---|---|---|
| Одна атомарная команда (`SET NX`, `INCR`, `SET IFEQ`) | проще и быстрее всего | ограничена тем, что делает команда |
| `MULTI`/`EXEC` | фиксированная пачка, без перемешивания | не может ветвиться по чтениям |
| `WATCH` + `MULTI` | «прочитать-изменить-записать» | повторы при конкуренции |
| Скрипт Lua | произвольная атомарная логика, один обмен | блокирует сервер; код надо поставлять и версионировать |
| Функция | то же, плюс постоянство и имя | нужен Redis 7+; управление библиотеками |
| Блокировка в приложении | работает для не-Redis ресурсов | медленно, хрупко (см. рецепт блокировки) |

## Вопросы с собеседований

<details><summary>1. Транзакция Redis — это ACID?</summary>

Она атомарна в смысле изолированного непрерывного выполнения поставленных команд и долговечна в пределах возможностей персистентности. Отката и уровней изоляции нет, так что в смысле баз данных это не ACID.

</details>

<details><summary>2. Что будет, если одна команда в `MULTI`/`EXEC` упадёт?</summary>

Если она была отвергнута при постановке, `EXEC` прерывает всё (`EXECABORT`). Если упала при выполнении, ошибку вернёт только она; остальные выполнятся и не откатятся.

</details>

<details><summary>3. Как работает `WATCH` и когда `EXEC` возвращает `nil`?</summary>

Он помечает ключи; если любой изменён другим клиентом (или явным `EXPIRE`/`DEL`) до `EXEC`, `EXEC` ничего не выполняет и отвечает `nil`, а клиент должен повторить.

</details>

<details><summary>4. Почему нельзя делать «прочитать-изменить-записать» внутри `MULTI`?</summary>

Команды ставятся в очередь и возвращают `QUEUED`; их результаты неизвестны до `EXEC`. Читайте через `WATCH` до `MULTI` или используйте скрипт.

</details>

<details><summary>5. Почему скрипты должны объявлять ключи в `KEYS`?</summary>

Чтобы сервер (особенно Redis Cluster) мог маршрутизировать вызов и проверить, что ключи лежат в одном слоте, а инструменты и реплики знали, какие ключи затронуты.

</details>

<details><summary>6. Чем отличаются `EVAL` и `EVALSHA`?</summary>

`EVAL` отправляет текст скрипта (и кеширует его); `EVALSHA` отправляет его SHA1 и падает с `NOSCRIPT`, если сервер его не кешировал.

</details>

<details><summary>7. Что такое функция Redis и чем она отличается от скрипта?</summary>

Именованный скрипт в составе библиотеки, хранящийся на сервере, сохраняемый в RDB/AOF и реплицируемый, вызываемый через `FCALL`. Скрипты кешируются только в памяти и вызываются по тексту или SHA.

</details>

<details><summary>8. Что значит `BUSY` и как восстановиться?</summary>

Скрипт работал дольше `busy-reply-threshold`; сервер отвечает остальным клиентам `BUSY`. `SCRIPT KILL` останавливает скрипт, который ещё не писал; иначе остаётся только `SHUTDOWN NOSAVE`.

</details>

<details><summary>9. Как реплицируются скрипты?</summary>

По эффектам: фактически выполненные скриптом команды отправляются репликам и пишутся в AOF (с Redis 7.0), так что недетерминированные скрипты безопасны.

</details>

<details><summary>10. Что вернёт `return {1, nil, 3}` из скрипта?</summary>

Массив только с `1`: преобразование останавливается на первом `nil`.

</details>

<details><summary>11. Что даёт флаг `no-writes`?</summary>

Скрипт может выполняться на репликах и через `EVAL_RO`/`FCALL_RO`; любая попытка записи — ошибка.

</details>

<details><summary>12. Оптимистичная и пессимистичная блокировка в Redis?</summary>

`WATCH` оптимистичен: без блокировки, конфликты обнаруживаются в конце, затем повтор. Пессимистичный подход — ключ-блокировка (`SET NX PX`), которую остальные ждут; он медленнее и требует срока жизни и проверки владельца.

</details>

<details><summary>13. Прерывает ли транзакцию ключ, истёкший во время наблюдения?</summary>

Нет: естественное истечение наблюдение не нарушает; явный `EXPIRE` или другая запись — нарушает.

</details>

## Шпаргалка

```text
MULTI  cmd...  EXEC | DISCARD         WATCH k...  UNWATCH
EVAL "lua" numkeys KEYS... ARGV...    SCRIPT LOAD/EXISTS/FLUSH/KILL     EVALSHA sha ...
FUNCTION LOAD [REPLACE] "#!lua name=lib ..."    FCALL fn numkeys ...    FUNCTION LIST/STATS/DELETE
redis.call  redis.pcall  redis.log  redis.sha1hex  cjson  cmsgpack
return: number→integer(trunc)  false→nil  array stops at nil
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Дальше: [08 · Pub/Sub и потоки](../08-pubsub-and-streams/overview.ru.md).
- [10 · Cluster](../10-cluster/overview.ru.md); [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md).

## Источники

- [Transactions](https://redis.io/docs/latest/develop/using-commands/transactions/)
- [Redis Lua API reference](https://redis.io/docs/latest/develop/programmability/lua-api/), [Scripting](https://redis.io/docs/latest/develop/programmability/eval-intro/)
- [Functions](https://redis.io/docs/latest/develop/programmability/functions-intro/), [Флаги скриптов](https://redis.io/docs/latest/develop/programmability/lua-api/#script-flags)
- Вывод `COMMAND DOCS` и запуски на Redis 8.12.2
