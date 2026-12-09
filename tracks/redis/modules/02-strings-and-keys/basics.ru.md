---
title: "Строки и ключи: базовая теория"
lang: ru
track: redis
kind: module
doc: basics
slug: 02-strings-and-keys
part: 1
tags: [redis, string, counter, scan, conditional-write, mset]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Строки и ключи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы Redis](../01-redis-basics/overview.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Строки — самый используемый тип Redis. Кешированная HTML-страница, токен входа и счётчик просмотров — всё это строки, и их покрывает горстка команд. Знать, какая команда делает обновление атомарно, — разница между корректной системой и той, что теряет записи под нагрузкой.

## Несколько ключей сразу

`MSET` записывает много ключей, а `MGET` читает их за одно обращение; отсутствующий ключ на своей позиции показывается как `(nil)`:

```text
> MSET x 1 y 2
OK
> MGET x y nothing
1) "1"
2) "2"
3) (nil)
```

`MSETNX` записывает все ключи, только если ни один из них не существует, и иначе сообщает `0`, ничего не записав:

```text
> MSETNX y 3 z 4
(integer) 0
> EXISTS z
(integer) 0
> MSETNX p 3 q 4
(integer) 1
```

Начиная с Redis 8.4, `MSETEX` записывает несколько ключей и задаёт им одно общее истечение. Первый аргумент — число ключей:

```text
> MSETEX 2 a 1 b 2 EX 100
(integer) 1
> TTL a
(integer) 100
> TTL b
(integer) 100
```

## Работа с текстом

`APPEND` дописывает в конец и возвращает новую длину, `STRLEN` возвращает длину в байтах. `GETRANGE` возвращает часть (индексы включительно; отрицательные считаются с конца), а `SETRANGE` перезаписывает часть:

```text
> APPEND log "a"
(integer) 1
> APPEND log "b"
(integer) 2
> GET log
"ab"
> SET s "Hello, Redis"
OK
> GETRANGE s 0 4
"Hello"
> GETRANGE s -5 -1
"Redis"
> SETRANGE s 7 "World"
(integer) 12
> GET s
"Hello, World"
```

## Счётчики

`INCR`/`DECR` меняют значение на единицу, `INCRBY`/`DECRBY` — на заданную величину (она может быть отрицательной). Для дробных чисел есть `INCRBYFLOAT`; отсутствующий ключ начинает с нуля:

```text
> SET i 5
OK
> INCRBY i -2
(integer) 3
> DECRBY i 10
(integer) -7
> INCRBYFLOAT price 10.50
"10.5"
> INCRBYFLOAT price -0.25
"10.25"
```

`INCR` для ключа со списком завершится `WRONGTYPE`; для строки, не являющейся целым числом, — ошибкой `value is not an integer or out of range`.

## Условная запись

`SET ... NX` записывает, только когда ключа нет; `XX` — только когда он есть. В Redis 8.4 появились ещё два условия, сравнивающие текущее значение: `IFEQ` записывает, только если значение равно заданному, `IFNE` — только если отличается. Условная запись, которая не состоялась, возвращает `(nil)`:

```text
> SET token abc
OK
> SET token new IFEQ wrong
(nil)
> SET token new IFEQ abc
OK
> GET token
"new"
```

Парное условное удаление — `DELEX key IFEQ value` (8.4): оно удаляет ключ, только если значение совпало, и возвращает `1` или `0`:

```text
> DELEX token IFEQ wrong
(integer) 0
> DELEX token IFEQ new
(integer) 1
> EXISTS token
(integer) 0
```

`SETNX` (записать, если нет) и `GETSET` (записать и вернуть старое значение) — старые команды. Их заменяют `SET ... NX` и `SET ... GET`.

## Поиск ключей: `SCAN`

`KEYS pattern` возвращает все подходящие ключи одной командой. На большой базе это останавливает сервер. `SCAN` возвращает несколько ключей и курсор, с которого продолжать; вызывать нужно, пока курсор не станет `0`:

```text
> SCAN 0 COUNT 3
1) "12"
2) 1) "p"
   2) "y"
   3) "q"
```

Первый элемент — следующий курсор (`"12"`), второй — порция ключей; ваши курсор и ключи будут другими. Повторяйте с полученным курсором, пока не придёт `"0"`. Из командной строки цикл за вас делает `redis-cli --scan --pattern 'user:*'`. В шаблонах `*` — любые символы, `?` — один символ, `[ab]` — один из перечисленных.

## Ошибки новичка

- ❌ `GET`, затем `SET`, чтобы изменить счётчик → ✅ `INCR`/`INCRBY`.
- ❌ `KEYS *` в коде приложения → ✅ `SCAN`, а лучше не искать вовсе: храните индекс (множество) нужных ключей.
- ❌ Считать `MSETNX` командой «записать недостающие» → ✅ она записывает все ключи или ни одного.
- ❌ `SETNX` и отдельный `EXPIRE` для блокировки → ✅ одна команда: `SET key value NX EX seconds`.
- ❌ Хранить огромные значения (мегабайты) в одном ключе → ✅ держите значения небольшими; большие блокируют сервер, пока их копируют.

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md).
- [03 · Хеши, списки и множества](../03-hashes-lists-and-sets/overview.ru.md) — для объектов и коллекций.

## Источники

- [Строки Redis](https://redis.io/docs/latest/develop/data-types/strings/)
- [`SET`](https://redis.io/docs/latest/commands/set/), [`MSETEX`](https://redis.io/docs/latest/commands/msetex/), [`DELEX`](https://redis.io/docs/latest/commands/delex/), [`SCAN`](https://redis.io/docs/latest/commands/scan/)
