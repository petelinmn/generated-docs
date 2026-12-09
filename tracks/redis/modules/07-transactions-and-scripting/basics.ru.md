---
title: "Транзакции и скрипты: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, multi-exec, watch, lua, eval]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Транзакции и скрипты: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Одна команда атомарна сама по себе, поэтому `INCR` никогда не теряет обновление. Но «снять деньги, только если баланса хватает» — два шага: прочитать, затем записать. Между ними может вклиниться другой клиент, и вы оба потратите одни и те же деньги. Redis даёт способы сделать группу шагов неделимой.

## `MULTI` и `EXEC`

`MULTI` начинает транзакцию. Каждая следующая команда не выполняется, а ставится в очередь (ответ `QUEUED`). `EXEC` выполняет их все по порядку, без команд других клиентов между ними, и возвращает по одному ответу на команду:

```text
> MULTI
OK
> SET a 1
QUEUED
> INCR a
QUEUED
> GET a
QUEUED
> EXEC
1) OK
2) (integer) 2
3) "2"
```

`DISCARD` выбрасывает очередь:

```text
> MULTI
OK
> SET f 1
QUEUED
> DISCARD
OK
> EXEC
(error) ERR EXEC without MULTI
```

`MULTI` нельзя вкладывать:

```text
> MULTI
OK
> MULTI
(error) ERR MULTI calls can not be nested
```

## Ошибки: отката нет

Могут пойти не так две разные вещи. Команда, **отвергнутая при постановке в очередь** (неизвестная команда, неверное число аргументов), приводит к провалу всей транзакции на `EXEC`:

```text
> MULTI
OK
> SET d 1
QUEUED
> FOOBAR
(error) ERR unknown command 'FOOBAR'
> SET e 2
QUEUED
> EXEC
(error) EXECABORT Transaction discarded because of previous errors.
> GET d
(nil)
```

Команда, которая **падает при выполнении** (например, неверный тип), не останавливает остальные, и ничего не отменяется:

```text
> SET b 1
OK
> MULTI
OK
> SET c 3
QUEUED
> LPUSH b x
QUEUED
> SET g 4
QUEUED
> EXEC
1) OK
2) (error) WRONGTYPE Operation against a key holding the wrong kind of value
3) OK
```

`c` и `g` установлены, хотя `LPUSH` упал. Отката в Redis нет сознательно: ошибки внутри транзакции происходят из ошибок программирования, а откат усложнил бы и замедлил каждую команду.

Транзакция также не может использовать результат одной команды в следующей: внутри `MULTI` каждый `GET` просто возвращает `QUEUED`. Когда следующий шаг зависит от чтения, используйте `WATCH` или скрипт.

## `WATCH`: оптимистичная блокировка

`WATCH key` помечает ключи для наблюдения. Если любой наблюдаемый ключ изменён другим клиентом до `EXEC`, `EXEC` ничего не делает и возвращает `(nil)`:

```text
> SET balance 100
OK
> WATCH balance
OK
> GET balance
"100"
              (another client runs: SET balance 50)
> MULTI
OK
> SET balance 150
QUEUED
> EXEC
(nil)
> GET balance
"50"
```

Транзакция отклонена, потому что `balance` изменился после `WATCH`. Обычный ответ — повторить: снова наблюдать, прочитать новое значение, вычислить и снова попробовать `EXEC`.

```text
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

`EXEC` или `DISCARD` снимают наблюдение; `UNWATCH` снимает его вручную. Блокировка называется «оптимистичной», потому что ничто не блокируется: вы предполагаете, что никто не мешает, и проверяете в конце.

## Первый скрипт Lua

`EVAL script numkeys key ... arg ...` выполняет скрипт Lua на сервере, атомарно. Внутри `KEYS[1]`, `ARGV[1]` содержат имена ключей и остальные аргументы, а `redis.call` выполняет команду Redis:

```text
> EVAL "return {KEYS[1], ARGV[1], ARGV[2]}" 1 mykey a1 a2
1) "mykey"
2) "a1"
3) "a2"
> EVAL "return redis.call('SET', KEYS[1], ARGV[1])" 1 k v
OK
> EVAL "return redis.call('GET', KEYS[1])" 1 k
"v"
```

Вот скрипт «снять блокировку, только если она моя», который читает, сравнивает и удаляет одним шагом:

```text
> SET lock owner1
OK
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner2
(integer) 0
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner1
(integer) 1
```

Первый вызов отклонён (`0`), потому что `owner2` не владелец; второй удаляет блокировку. Между `GET` и `DEL` другой клиент действовать не может. Скрипты разобраны в [продвинутой теории](advanced.ru.md).

## Какой инструмент выбрать

| Нужно | Что взять |
|---|---|
| Фиксированная группа записей, которая не должна перемешиваться | `MULTI`/`EXEC` |
| Прочитать, затем записать по прочитанному, редкая конкуренция | `WATCH` + `MULTI`/`EXEC`, повтор при `nil` |
| Прочитать, решить, записать; высокая конкуренция; переиспользуемая операция | скрипт Lua или функция |

## Частые ошибки новичков

- ❌ Ждать, что `EXEC` откатится при падении одной команды → ✅ остальные всё равно выполнятся.
- ❌ Использовать результат `GET` внутри `MULTI` → ✅ это `QUEUED`; читайте заранее, с `WATCH`, или используйте скрипт.
- ❌ Не повторять после `nil` от `EXEC` → ✅ цикл до успеха (с ограничением).
- ❌ Трогать в скрипте ключи, которых нет в `KEYS` → ✅ передавайте каждый ключ в `KEYS`.
- ❌ Писать длинные циклы на Lua → ✅ скрипты блокируют весь сервер.

## Связанные материалы

- Назад: [06 · Персистентность](../06-persistence/overview.ru.md). Дальше: [продвинутая теория](advanced.ru.md).
- [Рецепт: распределённая блокировка](../../recipes/distributed-lock/overview.ru.md).

## Источники

- [Transactions](https://redis.io/docs/latest/develop/using-commands/transactions/)
- [Scripting with Lua](https://redis.io/docs/latest/develop/programmability/eval-intro/)
- [`MULTI`](https://redis.io/docs/latest/commands/multi/), [`WATCH`](https://redis.io/docs/latest/commands/watch/), [`EVAL`](https://redis.io/docs/latest/commands/eval/)
