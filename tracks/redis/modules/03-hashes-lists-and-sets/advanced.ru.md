---
title: "Хеши, списки и множества: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, reliable-queue, field-expiration, set-algebra]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Хеши, списки и множества: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Поля хеша со своим временем жизни

С Redis 7.4 (а в 8.0 — с новыми командами) каждое поле хеша может истекать само по себе. `HEXPIRE` принимает секунды и список полей (сначала число полей), а `HTTL` показывает остаток времени по каждому полю:

```text
> HSET sess:1 user alice otp 123456
(integer) 2
> HEXPIRE sess:1 30 FIELDS 1 otp
1) (integer) 1
> HTTL sess:1 FIELDS 2 otp user
1) (integer) 30
2) (integer) -1
```

Ответ — по одному коду на поле: `1` срок задан, `-2` нет такого поля или ключа, `0` условие (`NX`, `XX`, `GT`, `LT`) не выполнено, `2` время было 0 и поле удалено. `HTTL` даёт `-1` для поля без TTL и `-2` для отсутствующего. `HPERSIST` снимает срок; `HGETEX` читает поля и меняет их время жизни за один вызов, а `HSETEX` записывает поля со сроком:

```text
> HGETEX sess:1 PERSIST FIELDS 1 otp
1) "123456"
> HTTL sess:1 FIELDS 1 otp
1) (integer) -1
```

Два поведения, которые стоит запомнить. Перезапись поля через `HSET` **сбрасывает его TTL**; а TTL всего ключа (`EXPIRE`) не зависит от TTL полей:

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

Это инструмент для одноразовых кодов, токенов отдельных устройств и корзин ограничения частоты внутри одного объекта, где один `EXPIRE` на весь ключ был бы слишком грубым.

## Надёжная очередь на `LMOVE`

`RPUSH` + `LPOP` теряет задачу, если рабочий упал после извлечения. `LMOVE` забирает задачу и откладывает её во второй список одним атомарным шагом; закончив, рабочий удаляет её оттуда:

```text
> RPUSH jobs j1 j2
(integer) 2
> LMOVE jobs processing LEFT RIGHT
"j1"
> LRANGE processing 0 -1
1) "j1"
> LREM processing 1 j1
(integer) 1
> LLEN jobs
(integer) 1
```

Если рабочий умер, «уборщик» возвращает зависшие элементы командой `LMOVE processing jobs RIGHT LEFT`. `BLMOVE` — блокирующая версия: рабочий ждёт задачу без опроса. Этот паттерн даёт доставку «хотя бы один раз» (at-least-once), поэтому задачи должны быть идемпотентными. Когда нужны ещё подтверждения, повторы и несколько потребителей, берите [потоки](../08-pubsub-and-streams/overview.ru.md).

Блокирующие извлечения ждут данные в одном или нескольких списках и возвращают имя сработавшего списка; таймаут задаётся в секундах, `0` — ждать вечно:

```text
> BLPOP hi lo 1
(nil)
(1.06s)
> RPUSH lo x
(integer) 1
> BLPOP hi lo 1
1) "lo"
2) "x"
```

Заблокированный клиент не блокирует сервер, но занимает соединение, поэтому рабочим нужны собственные соединения, а не общий пул для запросов.

## Ограниченная история

`LPUSH`, а следом `LTRIM` оставляют только последние N записей:

```text
> LPUSH recent a
(integer) 1
> LPUSH recent b
(integer) 2
> LPUSH recent c
(integer) 3
> LTRIM recent 0 1
OK
> LRANGE recent 0 -1
1) "c"
2) "b"
```

Отправляйте обе команды одним конвейером или транзакцией, чтобы список не разрастался сильно за предел; об этом — модуль 07.

## Алгебра множеств для настоящих задач

Уникальные посетители по дням и пересечение двух дней:

```text
> SADD visitors:mon u1 u2 u3
(integer) 3
> SADD visitors:tue u2 u3 u4
(integer) 3
> SINTERCARD 2 visitors:mon visitors:tue
(integer) 2
> SUNIONSTORE visitors:week visitors:mon visitors:tue
(integer) 4
> SDIFF visitors:mon visitors:tue
1) "u1"
```

`SINTERCARD` возвращает только размер пересечения (и принимает `LIMIT`, чтобы остановиться раньше), так что элементы не передаются. Варианты `…STORE` записывают результат под новым ключом — удобно кешировать дорогую комбинацию.

Поиск по нескольким тегам — пересечение множеств, по одному на тег:

```text
> SADD tag:redis post:1 post:2 post:3
(integer) 3
> SADD tag:cache post:2 post:3 post:4
(integer) 3
> SINTER tag:redis tag:cache
1) "post:2"
2) "post:3"
```

Стоимость `SINTER` ограничена наименьшим множеством, умноженным на число множеств: пересечение крошечного множества с огромным дёшево, а объединение огромных — дорого.

## Хеш или строка JSON

| Вопрос | Хеш | Строка JSON |
|---|---|---|
| Обновить одно поле | `HSET`, атомарно | прочитать, изменить, записать |
| Прочитать несколько полей | `HMGET` | прочитать всё, разобрать |
| Вложенные объекты, массивы | не поддерживаются (значения — строки) | естественно; или тип JSON из модуля 12 |
| TTL на поле | да (7.4+) | нет |
| Весь объект одним вызовом | `HGETALL` | `GET` |
| Память для малых объектов | компактно (`listpack`) | одна строка плюс стоимость разбора |

## Лучшие практики

- Держите хеши ограниченного размера; хеш с миллионами полей — большой ключ (модуль 13).
- Предпочитайте `HMGET` и `HSET` с несколькими полями циклам из одиночных команд.
- Для работы, которую нельзя потерять, берите `LMOVE`/`BLMOVE`, а не `LPOP`.
- Большие коллекции обходите `SSCAN`/`HSCAN`; они ведут себя как [`SCAN`](../02-strings-and-keys/advanced.ru.md#как-ведёт-себя-scan).
- Потребителю очереди дайте отдельное соединение.

## Частые ошибки

- ❌ Читать и писать весь объект ради одного поля → ✅ `HSET`/`HINCRBY` по этому полю.
- ❌ Ждать, что `HSET` сохранит TTL истекающего поля → ✅ он его сбрасывает; задайте TTL заново через `HEXPIRE` или пишите через `HSETEX`.
- ❌ `LPOP` для задач, которые должны пережить сбой → ✅ `LMOVE` в список обработки и «уборщик».
- ❌ Блокироваться на соединении из общего пула → ✅ отдельное соединение.
- ❌ Объединение или разность огромных множеств в пути запроса → ✅ предвычислять через `…STORE` или вести индекс.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [08 · Pub/Sub и потоки](../08-pubsub-and-streams/overview.ru.md); [07 · Транзакции и скрипты](../07-transactions-and-scripting/overview.ru.md); [04 · Упорядоченные множества](../04-sorted-sets/overview.ru.md).

## Источники

- [`HEXPIRE`](https://redis.io/docs/latest/commands/hexpire/), [`HGETEX`](https://redis.io/docs/latest/commands/hgetex/), [`HSETEX`](https://redis.io/docs/latest/commands/hsetex/)
- [`LMOVE`](https://redis.io/docs/latest/commands/lmove/), [`BLMOVE`](https://redis.io/docs/latest/commands/blmove/), [`BLPOP`](https://redis.io/docs/latest/commands/blpop/)
- [`SINTERCARD`](https://redis.io/docs/latest/commands/sintercard/)
