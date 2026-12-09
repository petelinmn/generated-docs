---
title: "Хеши, списки и множества: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, queue]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Хеши, списки и множества: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Строка хранит одно значение. У реальных данных есть структура: у пользователя есть поля, у очереди задач — порядок, у публикации — теги. Redis даёт тип под каждую форму, а его команды меняют структуру на месте и атомарно. Не нужно читать весь объект, менять его в коде и записывать обратно: вы говорите «увеличь это поле» или «добавь этот элемент», и Redis делает это за один шаг.

## Хеши

Хеш отображает имена полей в строковые значения и лежит под одним ключом. `HSET` записывает одно или несколько полей и возвращает, сколько полей было **новыми**, а не сколько записано:

```text
> HSET user:1 name Alice age 30 city Paris
(integer) 3
> HSET user:1 age 31 email a@x.io
(integer) 1
> HGET user:1 name
"Alice"
> HMGET user:1 name zip age
1) "Alice"
2) (nil)
3) "31"
> HGETALL user:1
1) "name"
2) "Alice"
3) "age"
4) "31"
5) "city"
6) "Paris"
7) "email"
8) "a@x.io"
```

Второй `HSET` изменил `age` и добавил `email`, поэтому вернул 1. Отсутствующее поле показывается как `(nil)`. `HGETALL` возвращает поле и значение поочерёдно (клиенты RESP3 получают его как словарь).

Другие повседневные команды:

```text
> HLEN user:1
(integer) 4
> HEXISTS user:1 city
(integer) 1
> HDEL user:1 city zip
(integer) 1
> HINCRBY user:1 age 1
(integer) 32
> HINCRBYFLOAT user:1 score 1.5
"1.5"
> HSETNX user:1 name Bob
(integer) 0
> HSETNX user:1 zip 75001
(integer) 1
> HSTRLEN user:1 email
(integer) 6
```

`HDEL` возвращает число реально удалённых полей, `HINCRBY` создаёт отсутствующее поле с нуля, а `HSETNX` пишет поле, только если его нет. `HKEYS` и `HVALS` возвращают только имена полей или только значения.

## Списки

Список хранит элементы в порядке вставки. `LPUSH` добавляет в голову (слева), `RPUSH` — в хвост (справа); обе возвращают новую длину. `LRANGE` читает диапазон с включёнными границами, а `-1` — последний элемент:

```text
> RPUSH q a b c
(integer) 3
> LPUSH q z
(integer) 4
> LRANGE q 0 -1
1) "z"
2) "a"
3) "b"
4) "c"
> LLEN q
(integer) 4
> LINDEX q 1
"a"
> LINDEX q -1
"c"
> LINDEX q 99
(nil)
```

`LPOP` и `RPOP` удаляют и возвращают элемент из головы или хвоста; с числом они возвращают несколько. Для отсутствующего ключа вернётся `(nil)`:

```text
> LPOP q
"z"
> RPOP q 2
1) "c"
2) "b"
> LPOP nolist
(nil)
```

Список на `RPUSH` + `LPOP` — это **очередь** (первым пришёл — первым ушёл); на `LPUSH` + `LPOP` — **стек**.

`LRANGE` за пределами списка — не ошибка, а пустой результат, тогда как `LSET` по несуществующему индексу — ошибка:

```text
> RPUSH l 1 2 3 4 5 6
(integer) 6
> LRANGE l 1 3
1) "2"
2) "3"
3) "4"
> LRANGE l 10 20
(empty array)
> LSET l 0 one
OK
> LSET l 99 x
(error) ERR index out of range
```

Доступ по индексу (`LINDEX`, `LSET`, `LINSERT`) идёт от одного из концов, поэтому быстр у краёв и медленен в середине длинного списка. Списки предназначены для работы с концами.

## Множества

Множество хранит уникальные элементы без порядка. `SADD` возвращает, сколько элементов были новыми:

```text
> SADD tags redis cache db
(integer) 3
> SADD tags redis fast
(integer) 1
> SCARD tags
(integer) 4
> SISMEMBER tags redis
(integer) 1
> SMISMEMBER tags redis nope cache
1) (integer) 1
2) (integer) 0
3) (integer) 1
> SREM tags db nothere
(integer) 1
```

`SCARD` — размер, `SISMEMBER` проверяет один элемент, `SMISMEMBER` — сразу несколько. `SMEMBERS` возвращает все элементы; на большом множестве используйте `SSCAN`, потому что `HGETALL` и `SMEMBERS` блокируют сервер на всё время копирования.

Алгебра множеств выполняется на сервере:

```text
> SADD a 1 2 3 4
(integer) 4
> SADD b 3 4 5
(integer) 3
> SINTER a b
1) "3"
2) "4"
> SUNION a b
1) "1"
2) "2"
3) "3"
4) "4"
5) "5"
> SDIFF a b
1) "1"
2) "2"
> SDIFF b a
1) "5"
```

Порядок элементов в ответе не определён: не полагайтесь на него.

## Какой тип выбрать

| Что нужно | Что взять |
|---|---|
| Объект с отдельно обновляемыми полями | хеш |
| Очередь, стек, последние N событий | список |
| Уникальные элементы, проверка членства, пересечения | множество |
| Элементы, упорядоченные по оценке | упорядоченное множество (модуль 04) |
| Одно непрозрачное значение | строка ([модуль 02](../02-strings-and-keys/overview.ru.md)) |

## Частые ошибки новичков

- ❌ Читать `HGETALL`, менять объект в коде и писать обратно → ✅ `HSET` или `HINCRBY` по полям.
- ❌ Ждать от `HSET` числа записанных полей → ✅ он возвращает число новых.
- ❌ Использовать список как массив с произвольным доступом → ✅ списки — для концов; берите хеш или упорядоченное множество.
- ❌ `SMEMBERS` или `HGETALL` на большой коллекции в горячем пути → ✅ `SSCAN`/`HSCAN` или структура поменьше.
- ❌ Команда не того семейства: `HGET` по строке отвечает `WRONGTYPE Operation against a key holding the wrong kind of value`.

## Связанные материалы

- Назад: [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md). Дальше: [продвинутая теория](advanced.ru.md).
- [04 · Упорядоченные множества](../04-sorted-sets/overview.ru.md); [08 · Pub/Sub и потоки](../08-pubsub-and-streams/overview.ru.md).

## Источники

- [Redis hashes](https://redis.io/docs/latest/develop/data-types/hashes/)
- [Redis lists](https://redis.io/docs/latest/develop/data-types/lists/)
- [Redis sets](https://redis.io/docs/latest/develop/data-types/sets/)
