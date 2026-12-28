---
title: "Pub/Sub и потоки: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, xautoclaim, redis-py, keyspace-notifications, sharded-pubsub, maxlen]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Pub/Sub и потоки: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~2,5 ч

Все выводы получены на Redis 8.12.2 (`redis:8`) и redis-py 8.2.0.

## Pub/Sub в redis-py

Объект `pubsub()` держит собственное соединение. Сообщения можно читать вручную (`get_message`) или отдать обработку фоновому потоку.

```python
import redis, time

r = redis.Redis(decode_responses=True)
got = []
p = r.pubsub(ignore_subscribe_messages=True)
p.subscribe(**{"alerts": lambda m: got.append(m["data"])})
t = p.run_in_thread(sleep_time=0.05)
time.sleep(0.2)
for i in range(3):
    r.publish("alerts", f"msg-{i}")
time.sleep(0.3)
t.stop()
print("pubsub got:", got)
```

```text
pubsub got: ['msg-0', 'msg-1', 'msg-2']
```

`ignore_subscribe_messages=True` убирает служебные сообщения о подписке. Пауза после `subscribe` нужна, потому что подписка — асинхронна: сообщение, опубликованное до подтверждения подписки, потеряется.

Что важно помнить о подписчике:

- Если он читает медленнее, чем публикуют, Redis копит сообщения в **выходном буфере** клиента. По умолчанию для Pub/Sub действует лимит `pubsub 33554432 8388608 60`: жёсткий предел 32 МБ или более 8 МБ дольше 60 секунд — и сервер **отключит** клиента.
- Потеря соединения — потеря сообщений. После переподключения нужно подписаться заново, а пропущенное не вернуть.
- Публикация не зависит от подписчиков и не замедляется ими, пока буфер не переполнен.

## Уведомления об изменении ключей

Redis умеет сам публиковать события о ключах — через тот же Pub/Sub. Отключено по умолчанию; включается параметром `notify-keyspace-events`, значение которого — набор букв: `K` (каналы `__keyspace@<db>__:<ключ>`), `E` (каналы `__keyevent@<db>__:<событие>`), `A` (все классы событий) и отдельные классы (`x` — истечение, `g` — общие команды вроде `DEL`, `$` — строки и так далее).

```python
r.config_set("notify-keyspace-events", "KEA")
k = r.pubsub(); k.psubscribe("__keyevent@0__:*"); time.sleep(0.2)
r.set("user:1", "a"); r.expire("user:1", 1); r.hset("h", "f", 1); r.lpush("l", 1); r.delete("l")
time.sleep(2.2)
while (m := k.get_message(timeout=0.3)):
    print(m["channel"], m["data"])
```

```text
__keyevent@0__:* 1
__keyevent@0__:set user:1
__keyevent@0__:expire user:1
__keyevent@0__:hset h
__keyevent@0__:lpush l
__keyevent@0__:del l
__keyevent@0__:expired user:1
```

Первая строка — подтверждение подписки; дальше канал содержит название события, а данные — имя ключа. Событие `expired` приходит, когда Redis **реально удаляет** истёкший ключ (активной очисткой или при обращении к нему), а не точно в момент истечения TTL: [модуль 02](../02-strings-and-keys/overview.ru.md) объясняет, как работает истечение. Чтобы слушать только истечения, достаточно `Ex`:

```python
r.config_set("notify-keyspace-events", "Ex")
```

Уведомления — это обычный Pub/Sub, а значит, без гарантий: отключённый подписчик пропустит события. Включение `KEA` на нагруженном сервере создаёт заметную нагрузку, поэтому включайте только нужные классы.

## Шардированный Pub/Sub

В Cluster обычный `PUBLISH` рассылается по всем узлам, что плохо масштабируется. **Шардированный Pub/Sub** (`SPUBLISH`, `SSUBSCRIBE`) привязывает канал к слоту хеширования, как ключ: сообщение идёт только внутри шарда, владеющего слотом.

```text
> SSUBSCRIBE orders
1) "ssubscribe"
2) "orders"
3) (integer) 1
> SPUBLISH orders "o1"
(integer) 1
> PUBSUB SHARDCHANNELS
1) "orders"
> PUBSUB SHARDNUMSUB orders
1) "orders"
2) (integer) 1
```

На одиночном сервере он работает так же, как обычный, но в Cluster ограничения слотов применяются и к нему (подробности — в [модуле 10](../10-cluster/overview.ru.md)). Шардированные и обычные каналы — разные пространства: `SPUBLISH` не доходит до подписчиков `SUBSCRIBE` и наоборот.

## Потоки как очередь в redis-py

Типичный рабочий цикл надёжного потребителя:

```python
STREAM, GROUP = "jobs", "workers"
for i in range(1, 6):
    r.xadd(STREAM, {"n": i})
r.xgroup_create(STREAM, GROUP, id="0")

batch = r.xreadgroup(GROUP, "A", {STREAM: ">"}, count=3)[0][1]
print("A read:", [f["n"] for _, f in batch])
r.xack(STREAM, GROUP, batch[0][0])
print("pending after A:", r.xpending(STREAM, GROUP)["pending"])
```

```text
A read: ['1', '2', '3']
pending after A: 2
```

`xreadgroup` возвращает список по потокам: `[[имя, [(id, {поле: значение}), ...]]]`, поэтому `[0][1]` — записи первого потока. Работник A подтвердил только первую запись и «упал» — записи 2 и 3 остались в PEL. Блокирующее чтение с таймаутом:

```python
import threading
def producer():
    time.sleep(0.3); r.xadd(STREAM, {"n": 6})
threading.Thread(target=producer).start()
res = r.xreadgroup(GROUP, "B", {STREAM: ">"}, count=1, block=2000)
print("blocking got:", res[0][1][0][1])
res = r.xreadgroup(GROUP, "B", {STREAM: ">"}, count=1, block=200)
print("timeout result:", res)
```

```text
blocking got: {'n': '6'}
timeout result: []
```

По истечении `block` redis-py возвращает пустой список. Рабочий цикл обычно выглядит так: читать с `block`, обработать каждую запись, подтвердить, при исключении **не** подтверждать — запись останется в PEL для повторной обработки.

## Восстановление после сбоя

Записи упавшего потребителя висят в PEL. Забрать их может другой потребитель командой `XAUTOCLAIM`: она передаёт ему записи, простаивающие дольше заданного времени.

```python
batch_b = r.xreadgroup(GROUP, "B", {STREAM: ">"}, count=10)[0][1]
print("B read:", [f["n"] for _, f in batch_b])
r.xack(STREAM, GROUP, *[i for i, _ in batch_b])
print("pending after B:", r.xpending(STREAM, GROUP)["pending"])

time.sleep(0.3)
nxt, claimed, deleted = r.xautoclaim(STREAM, GROUP, "B", min_idle_time=200, start_id="0")
print("claimed:", [f["n"] for _, f in claimed], "next:", nxt, "deleted:", deleted)
r.xack(STREAM, GROUP, *[i for i, _ in claimed])
print("pending final:", r.xpending(STREAM, GROUP)["pending"])
print("lag:", r.xinfo_groups(STREAM)[0]["lag"], "consumers:", [c["name"] for c in r.xinfo_consumers(STREAM, GROUP)])
```

```text
B read: ['4', '5']
pending after B: 2
claimed: ['2', '3'] next: 0-0 deleted: []
pending final: 0
lag: 0 consumers: ['A', 'B']
```

`XAUTOCLAIM` возвращает три значения: **курсор** для следующего вызова (`0-0` — просмотрели весь PEL), забранные записи и идентификаторы тех, что уже удалены из потока. Через `min_idle_time` вы задаёте порог: короче времени обработки нельзя, иначе заберёте запись у работника, который просто ещё работает.

Каждая выдача увеличивает **счётчик доставок**, видимый в подробном `XPENDING` (последнее поле). Он помогает отловить «ядовитое» сообщение, на котором потребители падают снова и снова: когда счётчик перешёл порог, запись переносят в отдельный поток «мёртвых писем» и подтверждают в основном.

```text
> XPENDING jobs workers - + 10
1) 1) "2-0"
   2) "carol"
   3) (integer) 368
   4) (integer) 3
```

`XCLAIM` — старый вариант с явным списком идентификаторов; `XAUTOCLAIM` (6.2) заменил цикл «найти и передать» одной командой.

## Ограничение длины потока

Поток сам не уменьшается. Две стратегии обрезки: по числу записей (`MAXLEN`) и по возрасту (`MINID`). Выполняется при добавлении или отдельной командой.

```text
> XADD orders MAXLEN 3 * item kiwi qty 1
> XADD orders MAXLEN ~ 1000 * item lime qty 1
> XTRIM orders MAXLEN 2
(integer) 2
> XTRIM orders MINID 1700000000001
(integer) 0
```

`~` перед порогом разрешает Redis обрезать **не точно**: он удаляет только целые внутренние узлы, зато это намного дешевле (внутреннее устройство — в [экспертном уровне](expert.ru.md)). `=` требует точности. `LIMIT` ограничивает, сколько записей удалить за раз при `~`. Обрезка не учитывает группы потребителей: она может удалить записи, которые группа ещё не прочитала или не подтвердила. Если это недопустимо, используйте `ACKED` (см. [экспертный уровень](expert.ru.md#справочник)).

## Выбор: список, Pub/Sub или поток

| | Список (`LMOVE`) | Pub/Sub | Поток + группа |
|---|---|---|---|
| Хранит сообщения | да, пока не взяты | нет | да, пока не обрезаны |
| Подтверждение | вручную (`LREM`) | нет | `XACK` |
| Несколько групп читателей | нет | да, всем сразу | да |
| Перечитать историю | нет | нет | да |
| Восстановление после сбоя | вручную | нет | `XAUTOCLAIM` |
| Простота | высокая | высокая | средняя |

## Лучшие практики

- Для задач, которые нельзя терять, берите потоки с группами, а не Pub/Sub и не голый `XREAD`.
- Подтверждайте записи **после** успешной обработки, а обработчик делайте идемпотентным: при повторной доставке запись обработается ещё раз.
- Ограничивайте длину потока: `MAXLEN ~` дёшев и достаточно точен.
- Заведите процесс-«санитар», который периодически вызывает `XAUTOCLAIM` и отправляет записи с большим счётчиком доставок в отдельный поток.
- Именуйте потребителей стабильно (по имени узла), чтобы после перезапуска они находили свои ожидающие записи.
- Для сигналов инвалидации кеша ([модуль 05](../05-caching/overview.ru.md)) Pub/Sub достаточен, если у клиентов есть запасной TTL.

## Частые ошибки

- ❌ `XAUTOCLAIM` с нулевым порогом простоя → ✅ порог больше обычного времени обработки.
- ❌ Один потребитель с общим именем у разных процессов → ✅ уникальное имя на процесс.
- ❌ Ждать, что `XTRIM` пощадит неподтверждённые записи → ✅ он их не различает.
- ❌ Включить `notify-keyspace-events KEA` «на всякий случай» → ✅ только нужные классы.
- ❌ Читать PEL через `>` → ✅ `>` выдаёт только новое, своё ожидающее читается с `0`.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [02 · Строки и ключи](../02-strings-and-keys/overview.ru.md) (истечение ключей); [05 · Кеширование](../05-caching/overview.ru.md); [10 · Cluster](../10-cluster/overview.ru.md).
- Аналоги: [Kafka](../../../kafka/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md).

## Источники

- [Pub/Sub](https://redis.io/docs/latest/develop/pubsub/), [Keyspace notifications](https://redis.io/docs/latest/develop/pubsub/keyspace-notifications/)
- [Redis Streams](https://redis.io/docs/latest/develop/data-types/streams/)
- [`XAUTOCLAIM`](https://redis.io/docs/latest/commands/xautoclaim/), [`XTRIM`](https://redis.io/docs/latest/commands/xtrim/), [`SPUBLISH`](https://redis.io/docs/latest/commands/spublish/)
- [redis-py: Pub/Sub и потоки](https://redis.readthedocs.io/en/stable/)
