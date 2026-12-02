---
title: "Federation и Shovel: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, upstream, downstream, multi-datacenter]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Federation и Shovel: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Кластеризация](../08-clustering/basics.ru.md), [11 · Безопасность](../11-security/basics.ru.md) · **Время:** ~1,5 ч

## Как проверялся код

Два **независимых** (не объединённых в кластер) брокера RabbitMQ 4.4.1 в Docker: `rmqa` (порт 5691) и `rmqb` (порт 5692) в одной сети; на обоих включены плагины Shovel и Federation. Клиент — pika 1.5.0. Выводы скопированы из запусков; **это учебный стенд на одной машине** — реальная глобальная сеть с задержками и разрывами не воспроизводилась.

```bash
docker network create rmqnet
docker run -d --name rmqa --hostname rmqa --network rmqnet -p 5691:5672 rabbitmq:4-management
docker run -d --name rmqb --hostname rmqb --network rmqnet -p 5692:5672 rabbitmq:4-management
docker exec rmqa rabbitmq-plugins enable rabbitmq_shovel rabbitmq_shovel_management rabbitmq_federation rabbitmq_federation_management
docker exec rmqb rabbitmq-plugins enable rabbitmq_shovel rabbitmq_shovel_management rabbitmq_federation rabbitmq_federation_management
```

Учётные данные в URI указаны явно: URI без них использует `guest`, а он разрешён только с `localhost` (по документации). В образе `guest` доступен по сети, но в рабочей системе заведите отдельного пользователя с минимальными правами и TLS ([модуль 11](../11-security/basics.ru.md)). Общая заготовка с помощниками:

```python
import json, subprocess, time
import pika

def run(node, *cmd):                             # run a command inside a broker container
    r = subprocess.run(["docker", "exec", node, *cmd], capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def conn(port):
    return pika.Connection(pika.ConnectionParameters("localhost", port))

def depth(port, queue):
    c = conn(port)
    try:
        return c.channel().queue_declare(queue, passive=True).method.message_count
    finally:
        c.close()

def drain(port, queue):
    c = conn(port); ch = c.channel(); got = []
    while True:
        m, p, b = ch.basic_get(queue, auto_ack=True)
        if m is None:
            break
        got.append(b.decode())
    c.close()
    return got

def publish(port, exchange, key, *bodies):
    c = conn(port); ch = c.channel()
    for body in bodies:
        ch.basic_publish(exchange, key, body.encode(), pika.BasicProperties(delivery_mode=2))
    time.sleep(0.3)
    c.close()

A, B = 5691, 5692                                # rmqa and rmqb are NOT clustered
```

## Зачем соединять брокеры

Кластер ([модуль 08](../08-clustering/basics.ru.md)) рассчитан на быструю надёжную сеть внутри одного дата-центра. Когда брокеры стоят в разных дата-центрах, принадлежат разным командам или нужно перенести сообщения между системами, их связывают плагинами:

| Плагин | Что делает |
|---|---|
| **Shovel** | «лопата»: читает сообщения из источника (очередь или обменник) и записывает в приёмник на другом брокере |
| **Federation** | «федерация»: нижестоящий (downstream) обменник или очередь получает копии сообщений вышестоящего (upstream) брокера |

Оба плагина работают между **независимыми** брокерами: у каждого свои пользователи, vhost-ы и очереди.

## Shovel: из очереди в очередь

Динамический shovel задаётся параметром среды выполнения. На брокере `rmqb` он перекладывает сообщения из очереди `q.src` брокера `rmqa` в очередь `q.dst` брокера `rmqb`:

```python
for port in (A, B):                              # topology on both sides, created in advance
    c = conn(port); ch = c.channel()
    ch.queue_declare("q.src", durable=True); ch.queue_declare("q.dst", durable=True)
    c.close()
publish(A, "", "q.src", *[f"m{i}" for i in range(5)])      # five messages wait before the shovel exists

shovel = {"src-protocol": "amqp091", "src-uri": "amqp://guest:guest@rmqa", "src-queue": "q.src",
          "dest-protocol": "amqp091", "dest-uri": "amqp://guest:guest@rmqb", "dest-queue": "q.dst"}
print(run("rmqb", "rabbitmqctl", "set_parameter", "shovel", "s1", json.dumps(shovel)))
time.sleep(5)
print("A q.src:", depth(A, "q.src"), "B q.dst:", depth(B, "q.dst"))
print(run("rmqb", "rabbitmqctl", "shovel_status"))
```

```text
Setting runtime parameter "s1" for component "shovel" to "{"src-protocol": "amqp091", "src-uri": "amqp://rmqa", "src-queue": "q.src", "dest-protocol": "amqp091", "dest-uri": "amqp://rmqb", "dest-queue": "q.dst"}" in vhost "/" ...
A q.src: 0 B q.dst: 5
Shovel status on node rabbit@rmqb
name	pending	type	state	source	destination	vhost	last_changed	termination_reason	destination_protocol	source_protocol	source_queue	destination_queue	remaining	remaining_unacked	forwarded
s1	0	dynamic	running	amqp://rmqa	amqp://rmqb	/	2026-12-02 11:58:35		amqp091	amqp091	q.src	q.dst	unlimited	unlimited	5
```

В выводе брокера учётные данные из URI скрыты. Все пять сообщений ушли из `q.src` в `q.dst`, и shovel перешёл в состояние `running` (`forwarded` 5).

Все пять ушли из `q.src` в `q.dst` и shovel перешёл в состояние `running`. Новые сообщения переносятся непрерывно:

```python
publish(A, "", "q.src", "m5", "m6", "m7")
time.sleep(2)
print("after 3 more: A q.src:", depth(A, "q.src"), "B q.dst:", depth(B, "q.dst"))
print("B received in order:", drain(B, "q.dst"))
```

```text
after 3 more: A q.src: 0 B q.dst: 8
B received in order: ['m0', 'm1', 'm2', 'm3', 'm4', 'm5', 'm6', 'm7']
```

Порядок сохранён. Сообщения **перемещаются**, а не копируются: из источника они удаляются после подтверждения приёмником.

## Federation: общий обменник

Федерация делает так, чтобы нижестоящий обменник получал сообщения, опубликованные в вышестоящем. Настройка на нижестоящем брокере `rmqb`: верхний брокер (upstream) и политика, которая применяет федерацию к обменникам по шаблону имени:


Обменник `fed.ex` объявлен на обоих брокерах; на `rmqb` к нему привязана очередь `fed.q`. Публикация на `rmqa`:

```python
for port in (A, B):
    c = conn(port); ch = c.channel()
    ch.exchange_declare("fed.ex", "fanout", durable=True)
    c.close()
c = conn(B); ch = c.channel()
ch.queue_declare("fed.q", durable=True); ch.queue_bind("fed.q", "fed.ex")
c.close()

run("rmqb", "rabbitmqctl", "set_parameter", "federation-upstream", "up-a", json.dumps({"uri": "amqp://guest:guest@rmqa"}))
run("rmqb", "rabbitmqctl", "set_policy", "fed", r"^fed\.", json.dumps({"federation-upstream-set": "all"}), "--apply-to", "exchanges")
time.sleep(5)
publish(A, "fed.ex", "", "from-a")
time.sleep(2)
print("B fed.q after publishing on A:", depth(B, "fed.q"))
print(run("rmqb", "rabbitmqctl", "federation_status"))
```

```text
B fed.q after publishing on A: 1
Listing federation links on node rabbit@rmqb...
[#{error => <<>>,id => <<"945470fc">>,status => running,type => exchange,
   exchange => <<"fed.ex">>,queue => <<>>,uri => <<"amqp://rmqa">>,
   vhost => <<"/">>,last_changed => <<"2026-12-02 11:59:03">>,
   local_connection => <<"<rabbit@rmqb.1796212702.1475.0>">>,
   upstream_exchange => <<"fed.ex">>,upstream_queue => <<>>,
   upstream => <<"up-a">>}]
```

Сообщение, опубликованное на `rmqa`, оказалось в очереди на `rmqb`. Состояние связи видно в `federation_status` (в проверке — `status => running`, `type => exchange`).

## Shovel или federation

| Нужно | Выбор |
|---|---|
| Перекладывать сообщения из очереди в очередь (в том числе между разными системами или протоколами) | Shovel |
| Распространять опубликованные сообщения между брокерами по обменнику | Federation |
| Одна логическая система внутри дата-центра | кластер ([модуль 08](../08-clustering/basics.ru.md)) |

## Типичные ошибки новичков

- ❌ Растягивать кластер между дата-центрами → ✅ отдельные брокеры и Shovel/Federation.
- ❌ Хранить учётные данные связи в открытом виде и использовать `guest` → ✅ отдельный пользователь, TLS.
- ❌ Ждать, что Shovel скопирует сообщения → ✅ он переносит: из источника они удаляются.
- ❌ Забыть объявить обменник/очередь на обоих концах → ✅ топологию создают заранее.
- ❌ Не следить за состоянием связи → ✅ `shovel_status`, `federation_status`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — сбой связи, политика и ограничения
- Раньше: [11 · Безопасность](../11-security/basics.ru.md), [08 · Кластеризация](../08-clustering/basics.ru.md)
- Следующий модуль: [13 · Внутреннее устройство](../13-internals/overview.ru.md)

## Источники

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Dynamic Shovels](https://www.rabbitmq.com/docs/shovel-dynamic)
