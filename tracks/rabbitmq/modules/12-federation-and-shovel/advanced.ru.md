---
title: "Federation и Shovel: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, reconnect, shovel-status, federation-status, policy]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Federation и Shovel: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) (тот же стенд из двух брокеров). Код запускался на RabbitMQ 4.4.1 с pika 1.5.0.

## Сбой источника

Что делает shovel, когда источник недоступен? Брокер `rmqa` останавливают и запускают снова, в первый раз с настройкой по умолчанию, во второй — с `reconnect-delay` 20 секунд:

```python
def shovel_line():
    return [l.replace("\t", " | ")[:140] for l in run("rmqb", "rabbitmqctl", "shovel_status").splitlines() if l.startswith("s1")]

def wait_until_running(limit=90):
    start = time.time()
    while time.time() - start < limit and not any(" | running | " in l for l in shovel_line()):
        time.sleep(1)
    return time.time() - start

def outage(label):
    subprocess.run(["docker", "stop", "rmqa"], capture_output=True)
    time.sleep(3)
    print(label, "source down:", shovel_line())
    subprocess.run(["docker", "start", "rmqa"], capture_output=True)
    time.sleep(8)                                      # wait for the broker to boot
    print("   seconds until running again: %.0f" % wait_until_running())

outage("default reconnect-delay (1 s):")
shovel = {**shovel, "reconnect-delay": 20}             # the shovel from the basics, now with a long pause
run("rmqb", "rabbitmqctl", "set_parameter", "shovel", "s1", json.dumps(shovel))
time.sleep(3)
outage("reconnect-delay 20 s:")
```

```text
default reconnect-delay (1 s): source down: ['s1 | dynamic | terminated |  |  | / | 2026-12-02 12:08:34 | "failed to connect to source"']
   seconds until running again: 1
reconnect-delay 20 s: source down: ['s1 | dynamic | terminated |  |  | / | 2026-12-02 12:08:51 | "failed to connect to source"']
   seconds until running again: 8
```

Shovel сам восстанавливает связь. За время простоя состояние — `terminated` с причиной `"failed to connect to source"` или `starting` (в разных прогонах мы видели оба варианта при одной и той же настройке), поэтому по самому слову `terminated` простой не отличить от окончательной остановки. Надёжнее смотреть, как долго shovel не `running`: он вернулся примерно через секунду после запуска источника при `reconnect-delay` по умолчанию (1 с), а при длинной паузе — в пределах заданных 20 секунд.

Режимы подтверждения (`ack-mode`) определяют, что произойдёт с сообщениями при сбое (по документации): `on-confirm` (по умолчанию) подтверждает источнику только после подтверждения приёмника, поэтому потерь нет, но возможны дубликаты; `on-publish` подтверждает сразу после публикации, и при сбое сообщения могут пропасть; `no-ack` теряет сообщения при сбоях. Если приёмник отклонил сообщение, shovel AMQP 0-9-1 возвращает его в очередь, shovel AMQP 1.0 — отбрасывает. Приёмник должен переносить дубликаты ([модуль 05](../05-reliability/advanced.ru.md#идемпотентный-потребитель)).

## Другие настройки shovel

Что проверялось запуском на двух брокерах:

```python
base = {"src-protocol": "amqp091", "src-uri": "amqp://guest:guest@rmqa",
        "dest-protocol": "amqp091", "dest-uri": "amqp://guest:guest@rmqb"}

def parameter(name, **extra):
    run("rmqb", "rabbitmqctl", "set_parameter", "shovel", name, json.dumps({**base, **extra}))

# a source that is an exchange; the shovel adds headers and sets publish properties
c = conn(A); c.channel().exchange_declare("x.src", "direct", durable=True); c.close()
c = conn(B); c.channel().queue_declare("q.x", durable=True); c.close()
parameter("s2", **{"src-exchange": "x.src", "src-exchange-key": "k", "dest-queue": "q.x",
                   "dest-add-forward-headers": True, "dest-add-timestamp-header": True,
                   "dest-publish-properties": {"delivery_mode": 2}})
time.sleep(4)
publish(A, "x.src", "k", "via-exchange")
time.sleep(2)
c = conn(B); m, p, b = c.channel().basic_get("q.x", auto_ack=True); c.close()
print("exchange source:", b, "| headers:", sorted(p.headers), "| delivery_mode:", p.delivery_mode)
run("rmqb", "rabbitmqctl", "clear_parameter", "shovel", "s2")

# the three acknowledgement modes
for mode in ("on-confirm", "on-publish", "no-ack"):
    for port in (A, B):
        c = conn(port); c.channel().queue_declare("q.m" if port == A else "q.mdst", durable=True); c.close()
    parameter("sm", **{"src-queue": "q.m", "dest-queue": "q.mdst", "ack-mode": mode})
    time.sleep(3)
    publish(A, "", "q.m", "x")
    time.sleep(1.5)
    print("ack-mode", mode, "-> moved:", depth(B, "q.mdst") >= 1)
    drain(B, "q.mdst")
    run("rmqb", "rabbitmqctl", "clear_parameter", "shovel", "sm")
```

```text
exchange source: b'via-exchange' | headers: ['x-shovelled', 'x-shovelled-timestamp'] | delivery_mode: 2
ack-mode on-confirm -> moved: True
ack-mode on-publish -> moved: True
ack-mode no-ack -> moved: True
```

- Источник может быть обменником (`src-exchange` и `src-exchange-key`): shovel объявляет для него собственную очередь.
- `dest-add-forward-headers` и `dest-add-timestamp-header` добавляют заголовки `x-shovelled` и `x-shovelled-timestamp`; `dest-publish-properties` задаёт свойства публикации.
- Все три режима `ack-mode` переносят сообщение.
- Другие ключи по документации: `src-prefetch-count` (по умолчанию 1000), `src-delete-after` (`never`, `queue-length` или число; с `queue-length` shovel удаляется после переноса накопившегося — проверено), `dest-exchange`, `dest-exchange-key`, `reconnect-delay`.
- Между разными протоколами shovel тоже работает: перенос из AMQP 0-9-1 в AMQP 1.0 (`dest-protocol: amqp10`, `dest-address: /queues/…`) сработал (проверено, shovel в состоянии `flow`, сообщение в приёмнике).

### Что делает shovel с отсутствующими очередями

```python
def shovel_state(name):
    return [l.replace("\t", " | ")[:150] for l in run("rmqb", "rabbitmqctl", "shovel_status").splitlines() if l.startswith(name)]

# the destination queue does not exist
c = conn(A); c.channel().queue_declare("q.nodst", durable=True); c.close()
parameter("sn", **{"src-queue": "q.nodst", "dest-queue": "q.ghost"})
time.sleep(4)
print("missing destination queue ->", "q.ghost" in run("rmqb", "rabbitmqctl", "-q", "list_queues", "name"), "(created by the shovel)")

# the source queue does not exist
parameter("so", **{"src-queue": "q.nosrc2", "dest-queue": "q.x"})
time.sleep(4)
print("missing source queue ->", "q.nosrc2" in run("rmqa", "rabbitmqctl", "-q", "list_queues", "name"), "(created on the source broker)")

# the same, but the topology must exist already
parameter("sp", **{"src-queue": "q.nosrc3", "dest-queue": "q.x", "src-predeclared": True})
time.sleep(4)
print(shovel_state("sp"))
```

```text
missing destination queue -> True (created by the shovel)
missing source queue -> True (created on the source broker)
['sp | dynamic | terminated |  |  | / | 2026-12-02 12:03:01 | "failed to set up topology"']
```

По умолчанию shovel сам объявляет недостающие очереди на обоих концах; с `src-predeclared` или `dest-predeclared` он требует готовой топологии и останавливается с причиной `"failed to set up topology"`.

## Управление shovel

| Действие | Команда |
|---|---|
| создать | `rabbitmqctl set_parameter shovel <имя> '<json>'` |
| состояние | `rabbitmqctl shovel_status` |
| удалить | `rabbitmqctl clear_parameter shovel <имя>` |

После `clear_parameter` shovel остановлен и удалён:

```text
Clearing runtime parameter "s1" for component "shovel" on vhost "/" ...
```

Shovel хранится как параметр в брокере-хозяине и переживает его перезапуск (проверено: после `docker restart rmqb` он снова `running` и перенёс новое сообщение). Перезапустить зависший shovel можно командой `rabbitmqctl restart_shovel <имя>` (по документации). Динамический shovel работает на одном узле кластера-хозяина и после его отказа запускается на другом (по документации).

## Федерация: связь и состояние

Состояние связей показывает `federation_status` (вывод выше): связь создаётся для обменника, подходящего под шаблон политики (`^fed\.`), и показывает `status => running`; URI в выводе без учётных данных. Федерация по умолчанию однонаправленная: от вышестоящего брокера к нижестоящему.

```python
for port in (A, B):                              # an exchange and a queue bound to it on both brokers
    c = conn(port); ch = c.channel()
    ch.exchange_declare("fed.one", "fanout", durable=True)
    ch.queue_declare(f"fed.one.q{port}", durable=True); ch.queue_bind(f"fed.one.q{port}", "fed.one")
    c.close()

publish(B, "fed.one", "", "from-b")              # B is the downstream broker
time.sleep(2)
print("publish on B -> A queue:", depth(A, f"fed.one.q{A}"), "B queue:", depth(B, f"fed.one.q{B}"))
publish(A, "fed.one", "", "from-a")
time.sleep(2)
print("publish on A -> A queue:", depth(A, f"fed.one.q{A}"), "B queue:", depth(B, f"fed.one.q{B}"))
```

```text
publish on B -> A queue: 0 B queue: 1
publish on A -> A queue: 1 B queue: 2
```

Сообщение, опубликованное на нижестоящем брокере (`rmqb`), осталось только в его очереди; сообщение с `rmqa` дошло до обеих (проверено).

## Двунаправленная федерация

Чтобы сообщения шли в обе стороны, upstream и политику задают на обоих брокерах, каждый ссылается на другой, а `max-hops` равен 1 (по умолчанию тоже 1):

```python
up_b = {"uri": "amqp://guest:guest@rmqb", "max-hops": 1}
up_a = {"uri": "amqp://guest:guest@rmqa", "max-hops": 1}
run("rmqa", "rabbitmqctl", "set_parameter", "federation-upstream", "up-b", json.dumps(up_b))
run("rmqb", "rabbitmqctl", "set_parameter", "federation-upstream", "up-a", json.dumps(up_a))
run("rmqa", "rabbitmqctl", "set_policy", "fed", r"^fed\.", json.dumps({"federation-upstream-set": "all"}), "--apply-to", "exchanges")
time.sleep(6)
for port in (A, B):
    c = conn(port); c.channel().queue_purge(f"fed.one.q{port}"); c.close()
publish(A, "fed.one", "", "pair-a")
publish(B, "fed.one", "", "pair-b")
time.sleep(3)
print("A queue:", sorted(drain(A, f"fed.one.q{A}")), "B queue:", sorted(drain(B, f"fed.one.q{B}")))
```

```text
A queue: ['pair-a', 'pair-b'] B queue: ['pair-a', 'pair-b']
```

Каждая очередь получила по одному экземпляру каждого сообщения: петли нет, дубликатов нет (проверено). Документация: сообщение никогда не проходит один узел дважды, но дубликаты возможны, если до приёмника есть несколько путей.

## Федеративные очереди

Федерация очередей двигает сообщения туда, где есть потребители: очередь забирает сообщения у вышестоящей, только когда она сама пуста, локальные потребители ждут, а у вышестоящей есть что отдать:

```python
for port in (A, B):
    c = conn(port); c.channel().queue_declare("fedq.work", durable=True); c.close()
publish(A, "", "fedq.work", *[f"w{i}" for i in range(4)])     # work waits on A
run("rmqb", "rabbitmqctl", "set_policy", "fedq", r"^fedq\.", json.dumps({"federation-upstream-set": "all"}), "--apply-to", "queues")
time.sleep(3)
print("before a consumer: A", depth(A, "fedq.work"), "B", depth(B, "fedq.work"))

c = conn(B); ch = c.channel(); got = []
ch.basic_consume("fedq.work", lambda chn, m, p, body: (got.append(body.decode()), chn.basic_ack(m.delivery_tag)))
time.sleep(5)
print("consumer on B got:", sorted(got), "| A depth", depth(A, "fedq.work"))
c.close()
```

```text
before a consumer: A 4 B 0
consumer on B got: ['w0', 'w1', 'w2', 'w3'] | A depth 0
```

Особенности (по документации): обмен сообщениями возможен в обе стороны между равноправными очередями, но ограничения `max-hops` для очередей нет; порядок сообщений может нарушаться; `basic_get` не вытягивает сообщения из вышестоящей очереди, если локальная пуста (проверено: вернулось `None`); привязки не передаются.

## Наборы upstream

`federation-upstream-set` перечисляет несколько upstream (`[{"upstream": "up-a"}, {"upstream": "up-self"}]`, параметр принят и виден в `list_parameters`); неявный набор `all` включает все upstream виртуального хоста. В политике указывают либо `federation-upstream`, либо `federation-upstream-set`, но не оба. Параметры upstream по документации: `prefetch-count` (1000), `reconnect-delay` (1), `ack-mode` (`on-confirm`), `trust-user-id`, `max-hops` (1), `expires`, `message-ttl`, `queue-type`.

## Что выбрать для дата-центров

| Сценарий | Подход |
|---|---|
| Перенести накопившуюся очередь в другой брокер | Shovel (с последующим удалением) |
| Постоянная доставка из одного дата-центра в другой | Shovel из очереди в очередь или Federation |
| События, которые нужны нескольким дата-центрам | Federation обменника |
| Один дата-центр | кластер |

## Лучшие практики

- Отдельный пользователь с минимальными правами для связи; TLS между брокерами.
- Приёмник идемпотентен: возможны дубликаты.
- Мониторьте `shovel_status` и `federation_status` и глубину очередей на обоих концах ([модуль 09](../09-monitoring/advanced.ru.md)).
- Топология (обменники, очереди, привязки) создаётся заранее на обоих концах.
- Не растягивайте кластер между дата-центрами.

## Частые ошибки

- ❌ `guest` в URI связи → ✅ отдельный пользователь.
- ❌ Считать shovel «репликацией» → ✅ он перемещает сообщения.
- ❌ Игнорировать состояние `terminated` → ✅ тревога по `shovel_status`.
- ❌ Ждать двунаправленности от одной связи federation → ✅ upstream и политика на обоих брокерах (проверено).
- ❌ Забыть про дубликаты → ✅ идемпотентный приёмник.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [05 · Надёжность](../05-reliability/advanced.ru.md), [09 · Мониторинг](../09-monitoring/advanced.ru.md)
- Следующий модуль: [13 · Внутреннее устройство](../13-internals/overview.ru.md)

## Источники

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Federated Exchanges](https://www.rabbitmq.com/docs/federated-exchanges)
