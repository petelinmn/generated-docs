---
title: "Строки и ключи: экспертная теория"
lang: ru
track: redis
kind: module
doc: expert
slug: 02-strings-and-keys
part: 1
tags: [redis, string, scan, digest, incrbyfloat, limits, lcs]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Строки и ключи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~2 ч

Ответы, помеченные «наблюдалось», получены на Redis 8.12.2.

## Справочник

### Команды для строк

| Команда | С версии | Что делает | Сложность |
|---|---|---|---|
| `SET key value [NX\|XX\|IFEQ v\|IFNE v\|IFDEQ d\|IFDNE d] [GET] [EX\|PX\|EXAT\|PXAT\|KEEPTTL]` | 1.0 (параметры позже) | записать значение; условия по значению — с 8.4 | O(1) |
| `GET key` | 1.0 | прочитать | O(1) |
| `GETDEL key` | 6.2 | прочитать и удалить | O(1) |
| `GETEX key [EX\|PX\|EXAT\|PXAT\|PERSIST]` | 6.2 | прочитать и изменить истечение | O(1) |
| `MSET` / `MGET` | 1.0 | записать / прочитать много ключей | O(N) |
| `MSETNX` | 1.0.1 | записать много ключей, только если ни одного нет | O(N) |
| `MSETEX numkeys k v ... [NX\|XX] [EX\|PX\|EXAT\|PXAT\|KEEPTTL]` | 8.4 | записать много ключей с общим истечением | O(N) |
| `APPEND`, `STRLEN` | 2.0, 2.2 | дописать, длина в байтах | O(1) |
| `GETRANGE key s e` | 2.4 | подстрока, индексы включительно (`SUBSTR` — устаревший псевдоним) | O(N) от результата |
| `SETRANGE key offset value` | 2.2 | перезаписать с позиции, дополнить нулевыми байтами | O(1) амортизированно |
| `INCR`, `DECR`, `INCRBY`, `DECRBY` | 1.0 | арифметика 64-битных целых | O(1) |
| `INCRBYFLOAT` | 2.6 | арифметика с плавающей точкой, ответ — строка | O(1) |
| `LCS k1 k2 [LEN] [IDX] [MINMATCHLEN n] [WITHMATCHLEN]` | 7.0 | наибольшая общая подпоследовательность | O(N*M) |
| `DIGEST key` | 8.4 | хеш XXH3 значения в виде 16 шестнадцатеричных цифр | O(N) |
| `DELEX key [IFEQ\|IFNE\|IFDEQ\|IFDNE ...]` | 8.4 | условное удаление | O(1) для `IFEQ`/`IFNE`, O(N) для форм с дайджестом |
| `SETNX`, `SETEX`, `PSETEX`, `GETSET` | 1.0–2.6 | старые формы, заменены параметрами `SET` | O(1) |

Столбец «с версии» взят из `COMMAND DOCS` работающего сервера; у параметров `SET` такая история: `EX`, `PX`, `NX`, `XX` — 2.6.12, `KEEPTTL` — 6.0, `GET`, `EXAT`, `PXAT` — 6.2, `NX` вместе с `GET` — 7.0, `IFEQ`, `IFNE`, `IFDEQ`, `IFDNE` — 8.4.

### Пределы

| Предел | Значение |
|---|---|
| Максимальный размер строки | 512 МБ (`proto-max-bulk-len`) |
| Диапазон целых для `INCR` | −2^63 … 2^63−1 |
| Размер ключа | тоже до 512 МБ, но ключи держите короткими |
| `SETRANGE` за пределом | ошибка `string exceeds maximum allowed size (proto-max-bulk-len)` |

### Шаблоны glob для `KEYS` и `SCAN MATCH`

| Шаблон | Что совпадает |
|---|---|
| `*` | любая последовательность символов |
| `?` | ровно один символ |
| `[ab]`, `[a-c]` | один из перечисленных символов / диапазон |
| `[^a]` | любой символ, кроме `a` |
| `\*` | буквальная `*` |

## Внутреннее устройство

- **Кодировки.** Строка хранится как `int` (64-битное целое), `embstr` (короткая, в одной аллокации с заголовком) или `raw` (длинная или изменённая). `INCR` работает с любой строкой, которая разбирается как каноническое 64-битное целое.
- **`SCAN` и хеш-таблица.** Пространство ключей — хеш-таблица, меняющая размер во время обхода. `SCAN` идёт по корзинам с курсором в обратном двоичном порядке, поэтому рост или сжатие во время обхода не заставляет пропустить ключи, которые были всё время; поэтому ключ может вернуться больше одного раза, но не ноль раз.
- **`INCRBYFLOAT`** сохраняет результат строкой в кратчайшей десятичной записи, поэтому `0.1 + 0.2` даёт `"0.3"` (наблюдалось), а не артефакт двоичных чисел `0.30000000000000004`; научная запись на входе принимается (`1e2` сработало).
- **`DIGEST`** возвращает хеш XXH3 значения; формы с дайджестом у `SET`/`DELEX` сравнивают его вместо самого значения.

## Подвохи

### 1. `MSETNX` — всё или ничего

```text
> MSET x 1 y 2
OK
> MSETNX y 3 z 4
(integer) 0
> EXISTS z
(integer) 0
```

Один существующий ключ останавливает всю запись; `z` не создан. Ответ `0` не говорит, какой ключ помешал.

### 2. `INCR` отвергает странные на вид числа

```text
> SET n -0
OK
> INCR n
(error) ERR value is not an integer or out of range
> SET z 007
OK
> INCR z
(error) ERR value is not an integer or out of range
```

Принимается только каноническая запись целого: без ведущих нулей, без `-0`, без пробелов. Переполнение — тоже ошибка:

```text
> SET i 5
OK
> INCRBY i 9223372036854775807
(error) ERR increment or decrement would overflow
> DECRBY i -9223372036854775808
(error) ERR decrement would overflow
```

### 3. `INCRBYFLOAT` отказывается от бесконечности

```text
> INCRBYFLOAT f inf
(error) ERR increment would produce NaN or Infinity
```

### 4. `GETRANGE` обрезает; `STRLEN` считает байты

```text
> GETRANGE s 100 200
""
> GETRANGE s 5 2
""
> GETRANGE s -100 3
"Hell"
> SET u "héllo"
OK
> STRLEN u
(integer) 6
> GETRANGE u 0 1
"h\xc3"
```

Индексы за пределами обрезаются, перевёрнутый диапазон пуст, а индексы считают байты, а не символы: срез строки UTF-8 может разрезать символ пополам.

### 5. `SETRANGE` с пустым значением не создаёт ключ

```text
> SETRANGE nokey 0 ""
(integer) 0
> EXISTS nokey
(integer) 0
```

### 6. Условие для неверного типа — ошибка, для отсутствующего ключа — `nil`

```text
> LPUSH lst a
(integer) 1
> SET lst v IFEQ a
(error) WRONGTYPE Operation against a key holding the wrong kind of value
> SET missing x IFEQ abc
(nil)
```

`IFEQ` никогда не создаёт ключ: отсутствующий ключ просто не совпадает.

### 7. Форма с дайджестом требует ровно 16 шестнадцатеричных цифр

```text
> SET token2 v2 IFDEQ 00000000
(error) ERR must be exactly 16 hexadecimal characters
```

### 8. `GETDEL` дважды

```text
> GETDEL tmp
"v"
> GETDEL tmp
(nil)
```

Так делают одноразовый токен: кто удалит первым, тот и получит значение.

## Компромиссы и альтернативы

| Задача | Команда для строк | Альтернатива |
|---|---|---|
| Атомарный счётчик | `INCR` | поле хеша и `HINCRBY`, когда много счётчиков относятся друг к другу |
| Блокировка с проверкой владельца | `SET NX EX` + `DELEX IFEQ` (8.4) | скрипт Lua на старых версиях (модуль 07) |
| Сравнение с обменом | `SET IFEQ` (8.4) | `WATCH` + `MULTI` (модуль 07) |
| Много ключей, один срок | `MSETEX` (8.4) | `MULTI` с несколькими `SET ... EX` |
| Поиск ключей | `SCAN` | индекс в множестве или упорядоченном множестве |

## Вопросы с собеседований

<details><summary>1. Почему `SCAN` может вернуть один ключ дважды, но не пропустит ключ, бывший всё время?</summary>

Пространство ключей — хеш-таблица, которая может менять размер во время обхода. `SCAN` использует курсор с обратным двоичным порядком, чтобы корзины, пройденные до изменения размера, оставались покрытыми и после; разделение корзины может заставить некоторые ключи появиться снова.

</details>

<details><summary>2. Что значит `COUNT` в `SCAN`?</summary>

Подсказка, сколько записей просмотреть за вызов, а не сколько вернуть. С `MATCH` фильтрация происходит после просмотра, поэтому порция может быть пустой.

</details>

<details><summary>3. Как реализовать «записать ключ, только если в нём всё ещё лежит прочитанное мной значение»?</summary>

`SET key new IFEQ old` на Redis 8.4+, а на старых версиях — `WATCH`/`MULTI`/`EXEC` или скрипт Lua.

</details>

<details><summary>4. Что не так с `SETNX lock 1` и затем `EXPIRE lock 10`?</summary>

Это две отдельные команды: сбой между ними оставит блокировку без истечения. Используйте `SET lock 1 NX EX 10`.

</details>

<details><summary>5. Каков максимальный размер значения-строки?</summary>

512 МБ (`proto-max-bulk-len`).

</details>

<details><summary>6. Работает ли `INCR` со значением `"007"`? А с `"1.5"`?</summary>

Нет в обоих случаях: `ERR value is not an integer or out of range`. Для дробей — `INCRBYFLOAT`; ведущие нули не каноничны.

</details>

<details><summary>7. Чем `MSET` и `MSETNX` различаются по атомарности?</summary>

Обе атомарны. `MSET` всегда пишет всё; `MSETNX` пишет всё, только если ни одного ключа нет, иначе не пишет ничего и возвращает `0`.

</details>

<details><summary>8. Почему `STRLEN` от `"héllo"` равен 6?</summary>

Он считает байты; `é` занимает два байта в UTF-8.

</details>

<details><summary>9. Когда хранить объект одной строкой, а когда хешем?</summary>

Строкой — когда объект читают и пишут целиком и он истекает как единое целое; хешем — когда поля меняются независимо или читаются не все.

</details>

<details><summary>10. Что делает `GETEX key PERSIST`?</summary>

Возвращает значение и снимает истечение одной атомарной командой.

</details>

<details><summary>11. Почему `SCAN ... MATCH foo*` на огромной базе всё равно медленный?</summary>

`MATCH` фильтрует после просмотра записей, поэтому сервер всё равно обходит всё пространство ключей; уменьшается только объём возвращаемых данных.

</details>

## Шпаргалка

```text
MSET k v [k v ...]  MGET k...  MSETNX k v ...  MSETEX n k v ... EX s     (8.4)
APPEND k s   STRLEN k   GETRANGE k s e   SETRANGE k off s   GETDEL k   GETEX k PERSIST
INCR/DECR k   INCRBY/DECRBY k n   INCRBYFLOAT k f
SET k v NX|XX|IFEQ v|IFNE v  [GET] [EX s|KEEPTTL]      DELEX k IFEQ v    DIGEST k
SCAN cursor [MATCH p] [COUNT n] [TYPE t]      redis-cli --scan --pattern p
```

## Связанные материалы

- Предыдущий уровень: [продвинутая теория](advanced.ru.md). Дальше: [03 · Хеши, списки и множества](../03-hashes-lists-and-sets/overview.ru.md).
- [13 · Производительность и память](../13-performance-and-memory/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md).

## Источники

- [`SET`](https://redis.io/docs/latest/commands/set/), [`MSETEX`](https://redis.io/docs/latest/commands/msetex/), [`DELEX`](https://redis.io/docs/latest/commands/delex/), [`DIGEST`](https://redis.io/docs/latest/commands/digest/), [`LCS`](https://redis.io/docs/latest/commands/lcs/)
- [`SCAN`](https://redis.io/docs/latest/commands/scan/) и [`INCRBYFLOAT`](https://redis.io/docs/latest/commands/incrbyfloat/)
- [Строки Redis](https://redis.io/docs/latest/develop/data-types/strings/)
