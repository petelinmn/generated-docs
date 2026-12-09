---
title: "Упражнения: транзакции и скрипты"
lang: ru
track: redis
kind: module
doc: exercises
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, watch, lua]
status: draft
updated: 2026-12-09
---

# Упражнения: транзакции и скрипты

🌐 **Русский** · [English](exercises.en.md)

> Выполняйте команды в `redis-cli` в контейнере `redis:8` (см. [обзор трека](../../overview.ru.md)); для упражнения 2 нужны два окна `redis-cli`. Сначала попробуйте сами; подсказки и решения — под спойлерами. Начинайте с `FLUSHALL` в одноразовом экземпляре.

## 1. Атомарный перевод

У Alice 100, у Bob 0. Переведите 30 от Alice к Bob так, чтобы между двумя обновлениями не выполнялась никакая другая команда.

<details><summary>Подсказка</summary>

`MULTI`, `DECRBY`, `INCRBY`, `EXEC`. См. [`MULTI` и `EXEC`](basics.ru.md#multi-и-exec).

</details>

<details><summary>Решение</summary>

```text
> SET alice 100
OK
> SET bob 0
OK
> MULTI
OK
> DECRBY alice 30
QUEUED
> INCRBY bob 30
QUEUED
> EXEC
1) (integer) 70
2) (integer) 30
> MGET alice bob
1) "70"
2) "30"
```

Если нужно ещё и сначала проверить, что у Alice хватает денег, одной транзакции мало (она не умеет ветвиться по чтению); используйте `WATCH` или скрипт.

</details>

## 2. Конфликт и повтор

В окне 1 наблюдайте за `balance` (100), прочитайте его и начните транзакцию, ставящую 150. До `EXEC` измените его на 50 из окна 2. Покажите результат, затем корректно повторите.

<details><summary>Подсказка</summary>

`WATCH`, затем `MULTI`/`EXEC` в окне 1 и `SET` в окне 2. После `(nil)` наблюдайте снова. См. [`WATCH`](basics.ru.md#watch-оптимистичная-блокировка).

</details>

<details><summary>Решение</summary>

```text
> SET balance 100
OK
> WATCH balance
OK
> GET balance
"100"
              (window 2: SET balance 50)
> MULTI
OK
> SET balance 150
QUEUED
> EXEC
(nil)
> GET balance
"50"
> WATCH balance
OK
> GET balance
"50"
> MULTI
OK
> SET balance 60
QUEUED
> EXEC
1) OK
```

`(nil)` означает, что ничего не выполнилось, потому что наблюдаемый ключ изменился. Повтор читает новое значение (50) и считает от него.

</details>

## 3. Снять блокировку, только если она ваша

Ключ `lock` хранит `owner1`. Напишите скрипт, который удаляет его, только когда хранимое значение равно аргументу. Покажите отказ для `owner2` и успех для `owner1`.

<details><summary>Подсказка</summary>

`GET`, сравнение, `DEL` внутри одного `EVAL`; ключ в `KEYS[1]`, владелец в `ARGV[1]`.

</details>

<details><summary>Решение</summary>

```text
> SET lock owner1
OK
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner2
(integer) 0
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner1
(integer) 1
```

В Redis 8.4+ то же делает `DELEX lock IFEQ owner1` (см. [строки и ключи](../02-strings-and-keys/advanced.ru.md#сравнение-с-обменом-через-ifeq)).

</details>

## 4. Ограничитель частоты в скрипте

Разрешите не больше 2 вызовов за 60 секунд для ключа `rl:u`: считайте через `INCR`, окно задайте при первом вызове, верните `1`, если разрешено, и `0`, если нет. Вызовите три раза и прочитайте TTL.

<details><summary>Подсказка</summary>

`INCR`; если результат 1 — `EXPIRE`; сравните с лимитом. См. [зачем скрипты](advanced.ru.md#зачем-скрипты).

</details>

<details><summary>Решение</summary>

```text
> EVAL "local c = redis.call('INCR', KEYS[1]); if c == 1 then redis.call('EXPIRE', KEYS[1], ARGV[1]) end; if c > tonumber(ARGV[2]) then return 0 end; return 1" 1 rl:u 60 2
(integer) 1
> EVAL "local c = redis.call('INCR', KEYS[1]); if c == 1 then redis.call('EXPIRE', KEYS[1], ARGV[1]) end; if c > tonumber(ARGV[2]) then return 0 end; return 1" 1 rl:u 60 2
(integer) 1
> EVAL "local c = redis.call('INCR', KEYS[1]); if c == 1 then redis.call('EXPIRE', KEYS[1], ARGV[1]) end; if c > tonumber(ARGV[2]) then return 0 end; return 1" 1 rl:u 60 2
(integer) 0
> TTL rl:u
(integer) 59
```

`INCR` и `EXPIRE` выполняются одним шагом, поэтому сбой не оставит счётчик без TTL (проблема из [строк и ключей](../02-strings-and-keys/advanced.ru.md#счётчик-с-окном-времени)).

</details>
