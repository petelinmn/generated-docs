---
title: "Управление потоком и производительность: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [rabbitmq, performance, flow-control, credit-flow, disk-alarm, multiple-ack, queue-types]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Управление потоком и производительность: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) (те же оговорки об измерениях). Код запускался на одном узле RabbitMQ 4.4.1 с pika 1.5.0.

## Групповое подтверждение

`basic_ack(tag, multiple=True)` подтверждает все сообщения до тега включительно одним кадром. Опыт: prefetch 1000, подтверждение каждой сотни:

```python
ch.queue_purge("bench")
publish_confirmed_pipeline(conn.channel(), "bench", N)
print(f"consume prefetch 1000, multiple ack/100: {rate(N, consume(1000, ack_every=100))}")
```

```text
consume prefetch 1000, ack each: 31,525 msg/s
consume prefetch 1000, multiple ack/100: 65,555 msg/s
```

Групповые подтверждения ускорили чтение больше чем вдвое. Цена — повторная обработка до 100 сообщений при падении потребителя между подтверждениями (все неподтверждённые вернутся в очередь), поэтому обработчик должен быть идемпотентным ([модуль 05](../05-reliability/advanced.ru.md#идемпотентный-потребитель)).

## Тип очереди и скорость

5000 persistent-сообщений с конвейерными подтверждениями, durable-очередь каждого типа:

```python
N = 5000
persistent = pika.BasicProperties(delivery_mode=2)
for kind in ("classic", "quorum", "stream"):
    fresh("bench-" + kind, **{"x-queue-type": kind})
    seconds = publish_confirmed_pipeline(conn.channel(), "bench-" + kind, N, persistent)
    print(f"{kind:<7} {N} persistent pipelined confirms: {rate(N, seconds)}")
```

```text
classic 5000 persistent pipelined confirms: 24,506 msg/s
quorum  5000 persistent pipelined confirms: 19,579 msg/s
stream  5000 persistent pipelined confirms: 26,740 msg/s
```

Quorum-очередь медленнее classic (примерно на пятую часть в этом тесте): запись реплицируется и подтверждается большинством. Платите за сохранность осознанно ([модуль 07](../07-queue-types/basics.ru.md)). Выборка маленькая и на одном узле; для кластера из трёх узлов документация указывает, что пропускная способность quorum-очередей падает с ростом числа реплик и заметно слабеет за пределами пяти узлов.

## Управление потоком

Брокер не даёт издателю бесконечно обгонять потребителей. Механизмы:

1. **Credit flow (кредитное управление)** — внутри брокера процессы передают друг другу сообщения, пока у получателя есть «кредит»; если очередь не успевает, давление передаётся назад вплоть до соединения издателя, которое переводится в состояние `flow` и притормаживается.
2. **Оповещения** по памяти и диску — блокируют издателей полностью ([модуль 09](../09-monitoring/advanced.ru.md#оповещения-памяти-и-диска)).
3. **Подтверждения и prefetch** — ограничивают клиента со своей стороны.

Параметры по умолчанию, считанные командой `rabbitmqctl environment`:

```python
for line in sh("rabbitmqctl", "environment").splitlines():
    if any(k in line for k in ("credit_flow_default_credit", "disk_free_limit,", "vm_memory_high_watermark,", "heartbeat,", "frame_max", "channel_max")):
        print(line.strip())
```

```text
{credit_flow_default_credit,{400,200}},
{disk_free_limit,50000000},
{vm_memory_high_watermark,0.6},
```

Опыт с 300 000 persistent-публикаций с конвейерными confirms, при опросе `/api/connections` каждые 0,2 с:

```python
import base64, json, urllib.request

def states():
    req = urllib.request.Request("http://localhost:15672/api/connections",
                                 headers={"Authorization": "Basic " + base64.b64encode(b"guest:guest").decode()})
    return {c["state"] for c in json.load(urllib.request.urlopen(req))}

fresh("bench")
seen, stop = set(), threading.Event()
def watch():
    while not stop.is_set():
        seen.update(states())
        time.sleep(0.2)
threading.Thread(target=watch, daemon=True).start()
seconds = publish_confirmed_pipeline(conn.channel(), "bench", 300_000, pika.BasicProperties(delivery_mode=2))
stop.set()
print(f"published 300k in {seconds:.2f} s")
print("connection states seen:", sorted(seen))
print("queued:", ch.queue_declare("bench", passive=True).method.message_count)
```

```text
published 300k in 12.42 s
connection states seen: ['running']
queued: 300000
```

Состояние `flow` поймать не удалось: ни с одним издателем, ни с шестью параллельными (по 60 000 сообщений в quorum-очередь). Документация: перегруженное соединение показывает состояние `flow` в `rabbitmqctl`, интерфейсе управления и API; клиент разницы не видит, кроме замедления.

Механизм credit flow документация описывает как обратное давление: брокер замедляет соединения, публикующие быстрее, чем очереди успевают принимать; настройка не требуется. Смысл пары `{400,200}` в параметре `credit_flow_default_credit` документация не раскрывает.

## Оповещение о диске

Если свободного места меньше `disk_free_limit`, брокер блокирует издателей. Опыт: лимит задан больше доступного (`rabbitmqctl set_disk_free_limit 2000GB`).

```python
def sh(*cmd):
    r = subprocess.run(["docker", "exec", "learn-rmq", *cmd], capture_output=True, text=True)
    return r.stdout.strip()

reasons = []
pub = pika.Connection(pika.ConnectionParameters("localhost"))
pub.add_on_connection_blocked_callback(lambda c, frame: reasons.append(frame.method.reason))
pch = pub.channel()
sh("rabbitmqctl", "set_disk_free_limit", "2000GB")
try:
    time.sleep(12)                                       # the disk check runs periodically
    pch.basic_publish("", "bench", b"x")
    time.sleep(3)
    print("blocked reasons:", reasons)
    print([l for l in sh("rabbitmq-diagnostics", "alarms").splitlines() if "alarm on" in l.lower()][:1])
finally:
    sh("rabbitmqctl", "set_disk_free_limit", "50000000")
time.sleep(12)
print(sh("rabbitmq-diagnostics", "alarms").splitlines()[-1])
pub.close()
```

```text
blocked reasons: ['low on disk']
['Free disk space alarm on node rabbit@9bbe5d6d6805']
Node rabbit@9bbe5d6d6805 reported no alarms, local or clusterwide
```

Клиент получил `Connection.Blocked` с причиной `low on disk`; `rabbitmq-diagnostics alarms` показала тревогу. После возврата лимита (`50000000`) тревога ушла: `reported no alarms, local or clusterwide`. Лимит срабатывает только когда свободного места меньше него: при значении по умолчанию (50 МБ) тревоги нет.

## Лучшие практики

- Конвейерные подтверждения издателя, групповые ack потребителя.
- Prefetch по задаче: десятки–сотни для быстрых задач, 1–несколько для долгих.
- Крупные данные — в хранилище, в сообщении ссылка.
- Следить за глубиной очередей и тревогами; запас по диску и памяти.
- Quorum — для важных данных, classic — для быстрых простых очередей.
- Нагрузочное тестирование на целевом железе перед запуском.

## Частые ошибки

- ❌ Групповой ack без идемпотентности → ✅ идемпотентный обработчик.
- ❌ Сравнивать типы очередей по одному запуску на ноутбуке → ✅ мерить в целевой среде.
- ❌ Считать, что тревога по диску сработает при любом лимите → ✅ она срабатывает, когда свободно меньше лимита.
- ❌ Не реагировать на `Connection.Blocked` → ✅ приостанавливать публикацию.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [07 · Типы очередей](../07-queue-types/advanced.ru.md), [09 · Мониторинг](../09-monitoring/advanced.ru.md)
- Следующий модуль: [11 · Безопасность](../11-security/overview.ru.md)

## Источники

- [Flow Control](https://www.rabbitmq.com/docs/flow-control)
- [Alarms](https://www.rabbitmq.com/docs/alarms)
- [Disk Alarms](https://www.rabbitmq.com/docs/disk-alarms)
- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
