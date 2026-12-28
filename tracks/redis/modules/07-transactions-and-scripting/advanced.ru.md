---
title: "Транзакции и скрипты: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, watch, lua, evalsha, functions, redis-py, atomicity]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Транзакции и скрипты: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~2 ч

## Транзакции в redis-py

Конвейер, созданный через `r.pipeline()`, по умолчанию транзакционный: он оборачивает свои команды в `MULTI`/`EXEC` и отправляет их за один обмен.

```python
pipe = r.pipeline()            # transaction=True by default
pipe.set("a", 1).incr("a").get("a")
print(pipe.execute())          # [True, 2, '2']
```

`r.pipeline(transaction=False)` лишь группирует команды ради экономии обменов, без атомарности:

```python
p = r.pipeline(transaction=False)
for i in range(3): p.incr("n")
print(p.execute())             # [1, 2, 3]
```

## Оптимистичная блокировка с циклом повтора

Транзакция с `WATCH` может завершиться `nil` и должна повторяться. В redis-py `r.transaction(func, *watched_keys)` делает цикл: наблюдает за ключами, вызывает `func(pipe)` (где `pipe` выполняет команды немедленно, пока вы не вызовете `pipe.multi()`) и повторяет при `WatchError`.

```python
r.set("balance", 100)

def withdraw(pipe):
    balance = int(pipe.get("balance"))   # immediate mode after WATCH
    pipe.multi()                          # switch to buffered mode
    pipe.set("balance", balance - 30)

r.transaction(withdraw, "balance")        # -> [True]; balance is now 70
```

Когда другой клиент меняет ключ между `WATCH` и `EXEC`, библиотека выбрасывает `redis.WatchError`:

```python
with r.pipeline() as p:
    p.watch("balance")
    bal = int(p.get("balance"))
    other.set("balance", 1000)            # a concurrent write
    p.multi()
    p.set("balance", bal - 30)
    try:
        p.execute()
    except redis.WatchError:
        print("WatchError: balance now", r.get("balance"))   # 1000
```

Оптимистичная блокировка лучше всего работает при редких конфликтах. При высокой конкуренции много повторов тратится впустую, и дешевле скрипт. Всегда ограничивайте число повторов.

## Зачем скрипты

Скрипт читает, решает и пишет без других клиентов между шагами, за один обмен. Для команд используйте `redis.call(...)`. Скрипт получает имена ключей в `KEYS`, а всё остальное — в `ARGV`:

```lua
local current = redis.call('INCR', KEYS[1])
if current == 1 then
  redis.call('EXPIRE', KEYS[1], ARGV[1])
end
if current > tonumber(ARGV[2]) then
  return 0
end
return 1
```

Это ограничитель частоты с фиксированным окном, делающий `INCR` и `EXPIRE` атомарными. Зарегистрированный в redis-py и вызванный пять раз с лимитом 3:

```python
limit = r.register_script(LIMIT_LUA)
print([limit(keys=["rl:u1"], args=[60, 3]) for _ in range(5)], r.ttl("rl:u1"))
# [1, 1, 1, 0, 0] 60
```

Первые три вызова разрешены, следующие два отклонены, а ключ получил окно в 60 секунд. «Сравнить и записать»:

```python
cas = r.register_script("""
local cur = redis.call('GET', KEYS[1])
if cur == ARGV[1] then
  redis.call('SET', KEYS[1], ARGV[2])
  return 1
end
return 0
""")
r.set("cfg", "v1")
print(cas(keys=["cfg"], args=["v0", "v2"]), cas(keys=["cfg"], args=["v1", "v2"]), r.get("cfg"))
# 0 1 v2
```

(В Redis 8.4 и новее `SET ... IFEQ` делает этот единичный случай без скрипта; см. [строки и ключи](../02-strings-and-keys/advanced.ru.md#сравнение-с-обменом-через-ifeq).)

## Правила для скриптов

- **Объявляйте ключи.** Передавайте в `KEYS` каждый ключ, который затрагивает скрипт, а в `ARGV` — только значения. В Redis Cluster ключи нужно объявлять, чтобы сервер мог маршрутизировать вызов, и все они должны лежать в одном слоте (модуль 10).
- **Делайте короткими.** Redis однопоточный: скрипт выполняется до конца, прежде чем что-то ещё, поэтому он должен быть быстрым.
- **Без глобальных переменных.** Используйте `local`. Присваивание глобальной переменной — ошибка:

```text
> EVAL "x = 5; return 1" 0
(error) ERR user_script:1: Attempt to modify a readonly table script: 44b4d049..., on @user_script:1.
```

- **Детерминированность по эффекту.** С Redis 7.0 команды, выполненные скриптом, реплицируются дословно, поэтому использовать время (`TIME`) или случайные ключи можно, но не полагайтесь на порядок обхода таблиц через `pairs`.

## Возвращаемые значения и преобразование

То, что возвращает скрипт, преобразуется в ответ Redis:

| Значение Lua | Ответ Redis |
|---|---|
| число | целое, **усечённое** (`3.99` → `3`, `10/4` → `2`) |
| строка | bulk-строка |
| `true` | целое `1` |
| `false` | `nil` |
| `nil` | `nil` |
| таблица (массив) | массив; **обрывается на первом `nil`** |
| `{err='X y'}` | ошибка `X y` |
| `{ok='X'}` | статус `X` |

```text
> EVAL "return 3.99" 0
(integer) 3
> EVAL "return {1, 2, 'three', 4.7, true, false, nil, 5}" 0
1) (integer) 1
2) (integer) 2
3) "three"
4) (integer) 4
5) (integer) 1
6) (nil)
```

`5` после `nil` потеряна. Чтобы вернуть десятичное число, верните его строкой через `tostring(x)`. Ответы `redis.call` преобразуются в обратную сторону: целое → число, bulk → строка, **nil bulk → `false`**, статус → таблица с `ok`, массив → таблица:

```text
> EVAL "return type(redis.call('GET','nokey'))" 0
"boolean"
> EVAL "return type(redis.call('INCR','n'))" 0
"number"
```

## Ошибки в скриптах

`redis.call` выбрасывает ошибку и останавливает скрипт; `redis.pcall` возвращает ошибку как значение, чтобы скрипт мог её обработать:

```text
> EVAL "return redis.call('INCR', KEYS[1])" 1 k
(error) ERR value is not an integer or out of range script: 61636018..., on @user_script:1.
> EVAL "return redis.pcall('INCR', KEYS[1])" 1 k
(error) ERR value is not an integer or out of range
```

Сообщение об ошибке `redis.call` включает SHA1 скрипта и строку. Записи, сделанные до ошибки, **не откатываются**.

## `EVALSHA` и кеш скриптов

Отправлять весь скрипт каждый раз — расточительно. `SCRIPT LOAD` сохраняет его и возвращает дайджест SHA1; `EVALSHA` выполняет по дайджесту:

```text
> SCRIPT LOAD "return redis.call('GET', KEYS[1])"
"d3c21d0c2b9ca22f82737626a27bcaf5d288f99f"
> EVALSHA d3c21d0c2b9ca22f82737626a27bcaf5d288f99f 1 k
"v"
> SCRIPT FLUSH
OK
> EVALSHA d3c21d0c2b9ca22f82737626a27bcaf5d288f99f 1 k
(error) NOSCRIPT No matching script. Please use EVAL.
```

Кеш только в памяти: перезапуск или `SCRIPT FLUSH` его опустошает, а `EVAL` тоже кеширует выполняемый скрипт. Клиент должен быть готов к `NOSCRIPT` и откатываться на `EVAL` (`register_script` в redis-py делает это за вас).

## Функции

Функции (Redis 7.0+) — скрипты, хранящиеся на сервере в **библиотеке**, с именами, сохраняемые в RDB/AOF и реплицируемые, так что клиентам не нужно присылать код:

```text
> FUNCTION LOAD "#!lua name=mylib\nredis.register_function('hello', function(keys, args) return 'hello ' .. args[1] end)"
"mylib"
> FCALL hello 0 world
"hello world"
```

В redis-py:

```python
r.function_load(lib, replace=True)
r.fcall("addone", 1, "cnt")          # 1, then 2 on the next call
r.function_delete("mylib")
```

Функции подходят для логики, общей для многих сервисов: развернуть библиотеку один раз, вызывать по имени. Флаги и управление — в [экспертной теории](expert.ru.md#функции).

## Скрипт, ушедший в бесконечность

Скрипт, который не заканчивается, блокирует сервер. После `busy-reply-threshold` (по умолчанию 5000 мс) остальные клиенты получают `BUSY`, и принимаются только `SCRIPT KILL` и `SHUTDOWN NOSAVE`:

```text
[client 2] > PING
(error) BUSY Redis is busy running a script. You can only call SCRIPT KILL or SHUTDOWN NOSAVE.
[client 2] > SCRIPT KILL
OK
[client 1] (error) ERR Script killed by user with SCRIPT KILL...
```

`SCRIPT KILL` работает только для скрипта, который ещё ничего не записал; после записи единственный выход — `SHUTDOWN NOSAVE`, теряющий данные после последнего сохранения.

## Лучшие практики

- Предпочитайте одну атомарную команду (`SET NX EX`, `INCR`, `SET IFEQ`) скрипту, когда она существует.
- `WATCH` — для редких конфликтов, скрипты — для горячих ключей.
- Держите скрипты крошечными; переносите работу в приложение.
- Регистрируйте скрипты один раз (`register_script`, `SCRIPT LOAD`) и вызывайте по SHA.
- Проверяйте скрипты в `redis-cli` до выпуска; логируйте через `redis.log`.
- Задавайте транзакциям предел повторов.

## Частые ошибки

- ❌ Читать внутри `MULTI` и ждать значение → ✅ `WATCH` или скрипт.
- ❌ Необъявленные ключи в скрипте → ✅ всё в `KEYS`.
- ❌ Возвращать float → ✅ возвращайте `tostring(x)`.
- ❌ Строить массив с возможными дырами `nil` → ✅ он обрезается на первом `nil`.
- ❌ Бесконечный цикл → ✅ `BUSY`; держите скрипты ограниченными.
- ❌ Считать, что `EVALSHA` работает всегда → ✅ обрабатывайте `NOSCRIPT`.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [Рецепт: ограничитель частоты](../../recipes/rate-limiter/overview.ru.md); [Рецепт: распределённая блокировка](../../recipes/distributed-lock/overview.ru.md); [10 · Cluster](../10-cluster/overview.ru.md).

## Источники

- [Scripting with Lua](https://redis.io/docs/latest/develop/programmability/eval-intro/), [Redis Lua API reference](https://redis.io/docs/latest/develop/programmability/lua-api/)
- [Redis functions](https://redis.io/docs/latest/develop/programmability/functions-intro/)
- [Transactions](https://redis.io/docs/latest/develop/using-commands/transactions/)
- [redis-py: конвейеры и транзакции](https://redis.readthedocs.io/en/stable/advanced_features.html)
