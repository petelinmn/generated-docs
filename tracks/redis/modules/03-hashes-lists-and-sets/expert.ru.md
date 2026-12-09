---
title: "Хеши, списки и множества: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, listpack, quicklist, intset, encoding]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Хеши, списки и множества: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~3 ч

Все выводы ниже получены на Redis 8.12.2 (`redis:8`) в `redis-cli`. Команды с пометкой версии существуют только начиная с неё; проверяйте свою версию через `COMMAND DOCS <name>`.

## Справочник

### Команды хешей

| Команда | Что делает | Примечания |
|---|---|---|
| `HSET key f v [f v ...]` | записывает поля | отвечает числом **новых** полей; перезапись сбрасывает TTL поля |
| `HSETNX key f v` | пишет, если поля нет | `1`/`0` |
| `HGET`, `HMGET` | читает одно / несколько полей | отсутствующее → `nil` |
| `HGETALL`, `HKEYS`, `HVALS` | читают всё | O(N), блокируют на время копирования; порядок полей не гарантирован |
| `HDEL key f [f ...]` | удаляет поля | число удалённых; ключ исчезает с последним полем |
| `HEXISTS`, `HLEN`, `HSTRLEN` | проверка / счёт / длина значения | |
| `HINCRBY`, `HINCRBYFLOAT` | атомарное изменение числа | на тексте ошибка `hash value is not an integer` |
| `HRANDFIELD key [count [WITHVALUES]]` | случайные поля | отрицательный `count` допускает повторы |
| `HSCAN key cursor [MATCH] [COUNT] [NOVALUES]` | обход | гарантии как у `SCAN` |
| `HEXPIRE`, `HPEXPIRE`, `HEXPIREAT`, `HPEXPIREAT` (7.4) | TTL поля | параметры `NX XX GT LT`; `FIELDS n f ...` |
| `HTTL`, `HPTTL`, `HEXPIRETIME`, `HPEXPIRETIME` (7.4) | читают TTL поля | `-1` нет TTL, `-2` нет поля |
| `HPERSIST` (7.4) | снимает TTL поля | |
| `HGETEX`, `HSETEX`, `HGETDEL` (8.0) | читают или пишут поля и меняют их время жизни; читают и удаляют | у `HSETEX` есть условия `FNX`/`FXX` |
| `HMSET` | устаревший псевдоним `HSET` | отвечает `OK` |

### Команды списков

| Команда | Что делает | Примечания |
|---|---|---|
| `LPUSH`, `RPUSH key e [e ...]` | добавляют в голову / хвост | возвращают новую длину; несколько элементов вставляются по одному |
| `LPUSHX`, `RPUSHX` | добавляют, только если список существует | иначе `0`, ключ не создаётся |
| `LPOP`, `RPOP key [count]` | удаляют и возвращают | с числом — массив |
| `LRANGE key s e` | читает диапазон | включительно; за пределами — пусто |
| `LINDEX`, `LSET`, `LINSERT`, `LREM`, `LTRIM`, `LLEN` | доступ и правка | `LSET` вне диапазона — ошибка; знак `count` в `LREM key count e` задаёт направление |
| `LPOS key e [RANK r] [COUNT n] [MAXLEN m]` | ищет позиции | `RANK 0` — ошибка; `COUNT 0` вернёт все |
| `LMOVE src dst LEFT\|RIGHT LEFT\|RIGHT` | атомарный перенос | заменяет `RPOPLPUSH` |
| `BLPOP`, `BRPOP`, `BLMOVE` | блокирующие формы | таймаут в секундах, `0` = вечно; `BRPOPLPUSH` устарела |
| `LMPOP`, `BLMPOP numkeys key ... LEFT\|RIGHT [COUNT n]` | извлекают из первого непустого списка | возвращают ключ и элементы |
| `LMOVEM`, `BLMOVEM` (8.10) | переносят несколько элементов сразу | `COUNT n` или `EXACTLY n`, затем `OBO` или `BULK` |

`LMOVEM` берёт не больше `COUNT` элементов или, с `EXACTLY`, всё или ничего (`nil`, если элементов меньше); `OBO` переносит их по одному, как повторные `LMOVE`, `BULK` сохраняет порядок блока:

```text
> RPUSH s1 1 2 3
(integer) 3
> LMOVEM s1 d1 LEFT LEFT COUNT 3 OBO
1) "3"
2) "2"
3) "1"
> RPUSH s2 1 2 3
(integer) 3
> LMOVEM s2 d2 LEFT LEFT COUNT 3 BULK
1) "1"
2) "2"
3) "3"
```

### Команды множеств

| Команда | Что делает | Примечания |
|---|---|---|
| `SADD`, `SREM key m [m ...]` | добавляют / удаляют | число изменений |
| `SISMEMBER`, `SMISMEMBER` | принадлежность одного / нескольких | `0`/`1` на элемент |
| `SCARD`, `SMEMBERS`, `SSCAN` | размер, все элементы, обход | |
| `SPOP key [count]`, `SRANDMEMBER key [count]` | берут случайные элементы | `SPOP` удаляет; отрицательный `count` у `SRANDMEMBER` допускает повторы |
| `SMOVE src dst m` | переносит элемент | `1` перенесён, `0` нет в `src` |
| `SINTER`, `SUNION`, `SDIFF` | алгебра | отсутствующий ключ — пустое множество |
| `SINTERSTORE`, `SUNIONSTORE`, `SDIFFSTORE` | алгебра в ключ | возвращают размер |
| `SINTERCARD numkeys key ... [LIMIT n]` | размер пересечения | |
| `SUNIONCARD`, `SDIFFCARD` (8.10) | размер объединения / разности | `LIMIT` у разности |
| `SADDEX`, `SEXPIRE`, `SPEXPIRE`, `SEXPIREAT`, `SPEXPIREAT`, `STTL`, `SPTTL`, `SEXPIRETIME`, `SPEXPIRETIME`, `SPERSIST` (8.12) | срок жизни элементов | повторяют команды полей хеша, с `MEMBERS n m ...` |

Срок жизни элементов множества появился в 8.12 и работает как срок жизни полей хеша:

```text
> SADDEX online EX 30 MEMBERS 2 u1 u2
(integer) 1
> STTL online MEMBERS 3 u1 u2 u3
1) (integer) 30
2) (integer) 30
3) (integer) -2
> SADD online u3
(integer) 1
> STTL online MEMBERS 1 u3
1) (integer) -1
> SEXPIRE online 100 MEMBERS 1 u3
1) (integer) 1
> SPERSIST online MEMBERS 2 u3 u1
1) (integer) 1
2) (integer) 1
```

`SADDEX` отвечает `1`, когда записал элементы, и `0`, когда его условие (`MNX`: ни одного из элементов нет, `MXX`: все уже есть) не выполнено; тогда он не пишет ничего, даже элементы, которые прошли бы. Это естественный способ вести «кто в сети» с heartbeat.

## Внутреннее устройство

Redis выбирает внутреннюю кодировку для каждого ключа и меняет её при росте коллекции. `OBJECT ENCODING key` показывает её.

| Тип | Малая кодировка | Большая кодировка | Переключение |
|---|---|---|---|
| хеш | `listpack` (`listpackex` при TTL полей) | `hashtable` | больше `hash-max-listpack-entries` (512) полей или значение длиннее `hash-max-listpack-value` (64 байта) |
| список | `listpack` | `quicklist` | узел превысит `list-max-listpack-size` (`-2` = 8 КБ) |
| множество | `intset` (только целые) | `listpack`, затем `hashtable` | `set-max-intset-entries` (512), `set-max-listpack-entries` (128), `set-max-listpack-value` (64) |

Измерено на этом сервере:

```text
hash 512 fields     listpack        hash 513 fields     hashtable
hash value 64 bytes listpack        hash value 65 bytes hashtable
set  512 integers   intset          set  513 integers   hashtable
set  1,2 then "abc" listpack        set  129 strings    hashtable
list 100 x 100 B    quicklist (10 KB, over 8 KB)
```

`listpack` — один непрерывный блок памяти с записями, у которых есть префикс длины: очень компактно, но поиск сканирует блок, что нормально для нескольких сотен записей и плохо для тысяч. `intset` — отсортированный массив целых, поиск делением пополам. `hashtable` — хеш-таблица с открытой адресацией и отдельной аллокацией на запись. `quicklist` — связный список узлов-`listpack`, внутренние узлы можно сжимать (`list-compress-depth`, по умолчанию `0`: выключено). Хеши и множества переключаются в одну сторону: став `hashtable`, они не возвращаются, даже если почти всё удалить (хеш, сократившийся с 600 до 10 полей, остался `hashtable`). Списки возвращаются: `quicklist` из 200 элементов после обрезки до 3 снова стал `listpack`.

Каждая команда над этими типами выполняется в главном потоке и атомарна; сложность указана в документации команды. `LPUSH`/`RPUSH`/`LPOP`/`RPOP` и `SADD`/`SISMEMBER`/`HGET` — O(1); `LINDEX`/`LINSERT`/`LREM` — O(N); `SINTER` — O(N·M) для наименьшего множества размера N и M множеств; `HGETALL`, `SMEMBERS`, `LRANGE` — O(N) по числу возвращаемых элементов.

## Подвохи

### 1. `HSET` считает новые поля, а не записанные

```text
> HSET user:1 name Alice age 30 city Paris
(integer) 3
> HSET user:1 age 31 email a@x.io
(integer) 1
```

Обновление существующего поля ничего не добавляет к ответу. Не используйте его, чтобы проверить, что запись удалась.

### 2. `HSET` по истекающему полю отменяет его TTL

```text
> HSET h a 1 b 2
(integer) 2
> HEXPIRE h 100 FIELDS 1 a
1) (integer) 1
> HSET h a 5
(integer) 0
> HTTL h FIELDS 1 a
1) (integer) -1
```

`EXPIRE` на весь ключ тоже не меняет TTL полей: после `EXPIRE h 10` поле по-прежнему показывало `200`. Для записи значения вместе со сроком используйте `HSETEX`, а для условных обновлений — `HEXPIRE` с `GT`/`LT`/`NX`/`XX`:

```text
> HEXPIRE h 100 NX FIELDS 1 a
1) (integer) 0
> HEXPIRE h 200 GT FIELDS 1 a
1) (integer) 1
> HEXPIRE h 50 GT FIELDS 1 a
1) (integer) 0
> HEXPIRE h 100 FIELDS 3 a
(error) ERR wrong number of arguments
```

### 3. Пустая коллекция исчезает вместе с TTL

```text
> RPUSH t a
(integer) 1
> EXPIRE t 100
(integer) 1
> RPUSH t b
(integer) 2
> TTL t
(integer) 100
> LPOP t
"a"
> LPOP t
"b"
> RPUSH t c
(integer) 1
> TTL t
(integer) -1
```

Добавление в существующий список сохраняет его TTL, но когда извлечён последний элемент, ключ пропадает, а следующая вставка создаёт новый ключ без срока. То же верно для `SREM`, `HDEL` и `LTRIM`, после которых ничего не осталось.

### 4. Отсутствующий ключ и пустой результат выглядят по-разному

```text
> LPOP nolist
(nil)
> LPOP nolist 2
(nil)
> LRANGE l 10 20
(empty array)
> SINTER a nokey
(empty array)
> SUNION a nokey
1) "1"
2) "2"
3) "3"
4) "4"
```

`LPOP key count` по отсутствующему ключу возвращает null, а не пустой массив (в RESP2). `SINTER` с отсутствующим ключом пуст, потому что пересечение с пустым множеством пусто; `SUNION` его игнорирует.

### 5. `LPUSH` с несколькими элементами переворачивает их

```text
> LPUSH cap 1 2 3 4 5
(integer) 5
> LTRIM cap 0 2
OK
> LRANGE cap 0 -1
1) "5"
2) "4"
3) "3"
```

Элементы кладутся в голову по одному, поэтому последний аргумент оказывается первым. `RPUSH` сохраняет порядок аргументов.

### 6. `SRANDMEMBER` с отрицательным числом повторяет элементы

```text
> SRANDMEMBER a -5
1) "4"
2) "4"
3) "4"
4) "2"
5) "4"
```

Положительное число даёт различные элементы (не больше размера множества); отрицательное возвращает ровно `|count|` элементов и допускает повторы. Ваш вывод будет другим: он случаен. `HRANDFIELD` следует тому же правилу.

### 7. Ошибки `LPOS` и `HINCRBY`

```text
> LPOS l z RANK 0
(error) ERR RANK can't be zero: use 1 to start from the first match, 2 from the second ... or use negative to start from the end of the list
> HINCRBY user:1 name 1
(error) ERR hash value is not an integer
> HINCRBYFLOAT h a 1
"6"
```

`RANK` считается с 1, а отрицательный отсчитывает с конца. `HINCRBY` требует целого значения, а `HINCRBYFLOAT` принимает значение, похожее на целое, и возвращает результат строкой без хвоста `.0`.

### 8. Порядок полей `HGETALL` не гарантирован

Для обычного `listpack` поля возвращаются в порядке вставки, и многие руководства это показывают. С TTL полей кодировка становится `listpackex`, и в нашем тесте порядок изменился, а у `hashtable` он произвольный. Никогда не полагайтесь на порядок `HGETALL`, `SMEMBERS` или `HKEYS`.

## Компромиссы и альтернативы

| Нужно | Выбор | Альтернатива |
|---|---|---|
| Объект с полями | хеш | строка JSON; тип JSON (модуль 12) для вложенных данных |
| Очередь, простая | список + `LPOP` | |
| Очередь без потерь задач | список + `LMOVE`/`BLMOVE` | потоки с группами потребителей (модуль 08) |
| Уникальные идентификаторы | множество | битовая карта или HyperLogLog, когда точные элементы не нужны (модуль 11) |
| Рейтинг | упорядоченное множество (модуль 04) | список, отсортированный в приложении |
| Присутствие с таймаутом | множество со сроком элементов (8.12) | упорядоченное множество с оценкой-временем или ключ на каждого |

## Вопросы с собеседований

<details><summary>1. Что возвращает `HSET` и почему?</summary>

Число созданных полей, а не записанных. Обновление существующих полей считается как 0.

</details>

<details><summary>2. Как построить очередь, задачи которой переживают сбой рабочего?</summary>

Переносить задачу через `LMOVE`/`BLMOVE` из очереди в список обработки, удалять её оттуда по завершении, а «уборщик» возвращает зависшие элементы. Доставка — хотя бы один раз. Потоки с группами потребителей дают то же сразу с подтверждениями.

</details>

<details><summary>3. Когда хеш переключается с `listpack` на `hashtable`?</summary>

Когда в нём больше `hash-max-listpack-entries` полей (512) или есть значение длиннее `hash-max-listpack-value` байт (64). Когда хеш уменьшается, обратного преобразования нет.

</details>

<details><summary>4. Почему `LINDEX` в середине длинного списка медленный?</summary>

Список — связная последовательность узлов, поэтому доступ по индексу идёт от конца: O(N). Списки рассчитаны на операции у концов.

</details>

<details><summary>5. Что происходит с TTL ключа, если убрать его последний элемент и добавить снова?</summary>

Пустой ключ удаляется вместе с TTL; новая вставка создаёт ключ без срока.

</details>

<details><summary>6. Чем `SPOP` отличается от `SRANDMEMBER`?</summary>

`SPOP` удаляет возвращаемые элементы, `SRANDMEMBER` нет. С отрицательным числом повторять элементы может только `SRANDMEMBER`.

</details>

<details><summary>7. Как посчитать пользователей, активных в оба из двух дней, не передавая их?</summary>

`SINTERCARD 2 day1 day2`. `LIMIT` останавливает подсчёт раньше, когда важен только порог.

</details>

<details><summary>8. Какова сложность `SINTER`?</summary>

O(N·M), где N — размер наименьшего множества, M — число множеств; одно маленькое множество делает пересечение дешёвым.

</details>

<details><summary>9. Почему не стоит вызывать `HGETALL` и `SMEMBERS` на больших коллекциях?</summary>

Они O(N), собирают весь ответ в памяти и блокируют единственный поток. Используйте `HSCAN`/`SSCAN`, которые возвращают порции (и могут повторять элементы).

</details>

<details><summary>10. Как поле хеша может истечь само?</summary>

С Redis 7.4: `HEXPIRE`/`HPEXPIRE` (и `HGETEX`/`HSETEX` в 8.0). Перезапись поля через `HSET` снимает его TTL.

</details>

<details><summary>11. Что делает `BLPOP q1 q2 0`?</summary>

Ждёт без ограничения времени элемент в `q1` или `q2` (проверяются в таком порядке) и возвращает имя списка и элемент. Заблокированный клиент не блокирует сервер, но занимает своё соединение.

</details>

<details><summary>12. Почему `LPUSH l 1 2 3` даёт `3 2 1`?</summary>

Каждый элемент кладётся в голову по очереди, поэтому последний аргумент оказывается первым. `RPUSH l 1 2 3` даёт `1 2 3`.

</details>

<details><summary>13. `SADD s a`, затем `SMOVE s t a` дважды: что означают ответы?</summary>

`1`, затем `0`: первый перенёс элемент, второй не нашёл, что переносить. `SMOVE` атомарна, поэтому элемент никогда не оказывается сразу в обоих множествах или ни в одном.

</details>

<details><summary>14. Когда держать элементы множества с TTL вместо упорядоченного множества с оценкой-временем?</summary>

Для простого присутствия («в сети»): Redis 8.12 сам истекает элементы, чистящая задача не нужна. Упорядоченное множество лучше, когда ещё нужны диапазоны по времени или счёт в окне.

</details>

## Шпаргалка

```text
HSET k f v ...  HGET  HMGET  HGETALL  HDEL  HINCRBY  HEXPIRE k s FIELDS n f ...  HTTL  HGETEX  HSETEX
LPUSH/RPUSH  LPOP/RPOP [n]  LRANGE k 0 -1  LTRIM  LMOVE  BLMOVE  BLPOP k... timeout  LPOS
SADD  SREM  SISMEMBER  SMISMEMBER  SINTER  SUNION  SDIFF  SINTERCARD n k... [LIMIT]  SSCAN
OBJECT ENCODING k      CONFIG GET hash-max-listpack-*  set-max-*  list-max-listpack-size
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Дальше: [04 · Упорядоченные множества](../04-sorted-sets/overview.ru.md).
- [13 · Производительность и память](../13-performance-and-memory/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md); [11 · Вероятностные и особые типы](../11-probabilistic-and-special-types/overview.ru.md).

## Источники

- [Команды Redis: хеши](https://redis.io/docs/latest/commands/?group=hash), [списки](https://redis.io/docs/latest/commands/?group=list), [множества](https://redis.io/docs/latest/commands/?group=set)
- [`HSET`](https://redis.io/docs/latest/commands/hset/), [`LPOS`](https://redis.io/docs/latest/commands/lpos/), [`SRANDMEMBER`](https://redis.io/docs/latest/commands/srandmember/)
- [Memory optimization](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/memory-optimization/)
- Вывод `COMMAND DOCS` на Redis 8.12.2 для команд 8.10 и 8.12
