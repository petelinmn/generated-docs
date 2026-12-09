---
title: "Упражнения: Pub/Sub и потоки"
lang: ru
track: redis
kind: module
doc: exercises
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, consumer-groups]
status: draft
updated: 2026-12-09
---

# Упражнения: Pub/Sub и потоки

🌐 **Русский** · [English](exercises.en.md)

> Выполняйте команды в `redis-cli` в контейнере `redis:8` (см. [обзор трека](../../overview.ru.md)); в упражнениях 1 и 3 нужны два окна `redis-cli`. Сначала попробуйте сами; подсказки и решения — под спойлерами. Начинайте с `FLUSHALL` в одноразовом экземпляре.

## 1. Канал и шаблон

В окне 1 подпишитесь на канал `news` и на шаблон `news.*`. В окне 2 опубликуйте сообщения в `news`, `news.sport` и `other`. Какие ответы вернул `PUBLISH` и что получил подписчик?

<details><summary>Подсказка</summary>

`SUBSCRIBE`, `PSUBSCRIBE`, `PUBLISH`. См. [подписка по шаблону](basics.ru.md#подписка-по-шаблону).

</details>

<details><summary>Решение</summary>

```text
# окно 1
> SUBSCRIBE news
> PSUBSCRIBE news.*

# окно 2
> PUBLISH news "a"
(integer) 1
> PUBLISH news.sport "b"
(integer) 1
> PUBLISH other "c"
(integer) 0
```

`news` доходит как `message`, `news.sport` — как `pmessage` (шаблон `news.*`), а `other` не слушает никто, и сообщение пропадает (ответ 0).

</details>

## 2. Журнал заказов

Добавьте три записи в поток `orders`, прочитайте последнюю, затем все записи после второй. Попробуйте добавить запись со слишком маленьким идентификатором.

<details><summary>Подсказка</summary>

`XADD`, `XREVRANGE ... COUNT 1`, `XRANGE` с `(`.

</details>

<details><summary>Решение</summary>

```text
> XADD orders 1-0 item apple
"1-0"
> XADD orders 2-0 item pear
"2-0"
> XADD orders 3-0 item plum
"3-0"
> XREVRANGE orders + - COUNT 1
1) 1) "3-0"
   2) 1) "item"
      2) "plum"
> XRANGE orders (2-0 +
1) 1) "3-0"
   2) 1) "item"
      2) "plum"
> XADD orders 1-5 item old
(error) ERR The ID specified in XADD is equal or smaller than the target stream top item
```

</details>

## 3. Очередь с двумя работниками

Создайте поток `jobs` с четырьмя записями и группу `workers`. Alice читает две записи, Bob — одну. Подтвердите первую запись Alice и покажите, что осталось в PEL.

<details><summary>Подсказка</summary>

`XGROUP CREATE ... 0`, `XREADGROUP ... COUNT n STREAMS jobs >`, `XACK`, `XPENDING`.

</details>

<details><summary>Решение</summary>

```text
> XADD jobs 1-0 task a
> XADD jobs 2-0 task b
> XADD jobs 3-0 task c
> XADD jobs 4-0 task d
> XGROUP CREATE jobs workers 0
OK
> XREADGROUP GROUP workers alice COUNT 2 STREAMS jobs >
> XREADGROUP GROUP workers bob COUNT 1 STREAMS jobs >
> XACK jobs workers 1-0
(integer) 1
> XPENDING jobs workers
1) (integer) 2
2) "2-0"
3) "3-0"
4) 1) 1) "alice"
      2) "1"
   2) 1) "bob"
      2) "1"
```

Осталось две ожидающие записи: `2-0` у Alice и `3-0` у Bob; `4-0` пока никому не выдана.

</details>

## 4. Восстановление после сбоя

Продолжая упражнение 3: Alice «упала». Передайте её запись потребителю `carol`, как только та простаивает не менее секунды, и подтвердите. Что показывает счётчик доставок?

<details><summary>Подсказка</summary>

Подождите секунду, затем `XAUTOCLAIM jobs workers carol 1000 0`. Счётчик — последнее поле подробного `XPENDING`. См. [восстановление после сбоя](advanced.ru.md#восстановление-после-сбоя).

</details>

<details><summary>Решение</summary>

```text
> XAUTOCLAIM jobs workers carol 1000 0 COUNT 10
1) "0-0"
2) 1) 1) "2-0"
      2) 1) "task"
         2) "b"
   2) 1) "3-0"
      2) 1) "task"
         2) "c"
3) (empty array)
> XACK jobs workers 2-0 3-0
(integer) 2
```

`XAUTOCLAIM` передал Carol обе простаивающие записи (в том числе Bob, если он тоже простаивал); курсор `0-0` значит, что весь PEL просмотрен. Счётчик доставок каждой забранной записи вырос на 1; когда он превышает порог, запись стоит отправить в поток «мёртвых писем».

</details>

## 5. Скрипт-«санитар» на Python

Напишите функцию, которая забирает простаивающие больше `idle_ms` записи группы и возвращает их число; записи с числом доставок больше 3 переносит в поток `jobs:dead` и подтверждает.

<details><summary>Подсказка</summary>

`xautoclaim`, затем `xpending_range(..., idle=...)` или подробный `XPENDING` для счётчика доставок; `xadd` в `jobs:dead`, `xack`.

</details>

<details><summary>Решение</summary>

```python
import redis

def reap(r: redis.Redis, stream: str, group: str, consumer: str, idle_ms: int, max_deliveries: int = 3) -> int:
    nxt, claimed, _deleted = r.xautoclaim(stream, group, consumer, min_idle_time=idle_ms, start_id="0")
    if not claimed:
        return 0
    counts = {p["message_id"]: p["times_delivered"] for p in r.xpending_range(stream, group, "-", "+", len(claimed) + 100)}
    for msg_id, fields in claimed:
        if counts.get(msg_id, 0) > max_deliveries:
            r.xadd(stream + ":dead", fields)  # keep the payload for inspection
            r.xack(stream, group, msg_id)
    return len(claimed)
```

Проверка на «ядовитой» записи, которую никто не подтверждает (вызов каждые 120 мс при `idle_ms=100`; столбцы: итерация, забрано, осталось в PEL, длина `jobs:dead`):

```text
0 1 1 0
1 1 1 0
2 1 0 1
3 0 0 1
4 0 0 1
```

На третьем вызове счётчик доставок превысил 3, и запись ушла в `jobs:dead`. `idle_ms` должен быть больше обычного времени обработки, иначе вы заберёте запись у работника, который ещё работает.

</details>
