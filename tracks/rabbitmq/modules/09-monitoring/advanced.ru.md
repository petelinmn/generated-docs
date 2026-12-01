---
title: "Мониторинг и эксплуатация: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 09-monitoring
part: 2
tags: [rabbitmq, prometheus, alarms, memory-alarm, connection-blocked, health-check, alerting]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Мониторинг и эксплуатация: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Код запускался на одном узле RabbitMQ 4.4.1 с pika 1.5.0.

## Prometheus

Плагин `rabbitmq_prometheus` отдаёт метрики в текстовом формате Prometheus на порту 15692. В образе `rabbitmq:4-management` он уже включён (`rabbitmq-plugins enable rabbitmq_prometheus` ответил «Plugin configuration unchanged»).

```python
wanted = ("rabbitmq_queue_messages_ready", "rabbitmq_queue_messages_unacked",
          "rabbitmq_queue_consumers", "rabbitmq_connections", "rabbitmq_channels")
for path in ("/metrics", "/metrics/per-object"):
    lines = get("http://localhost:15692" + path)[1].splitlines()
    print(path)
    for name in wanted[:5 if path == "/metrics" else 1]:
        print(" ", next(l for l in lines if l.startswith((name + " ", name + "{"))))
```

```text
/metrics
  rabbitmq_queue_messages_ready 7
  rabbitmq_queue_messages_unacked 3
  rabbitmq_queue_consumers 1
  rabbitmq_connections 1
  rabbitmq_channels 2
/metrics/per-object
  rabbitmq_queue_messages_ready{vhost="/",queue="mon"} 7
```

- Адрес `/metrics` по умолчанию отдаёт **сводные** значения по узлу (суммы по очередям): `rabbitmq_queue_messages_ready 7`.
- Адрес `/metrics/per-object` отдаёт значения **по каждой очереди** с метками: `rabbitmq_queue_messages_ready{vhost="/",queue="mon"} 7`. Метрик больше, поэтому на больших установках им пользуются осознанно.
- Метки `rabbitmq_node` и `rabbitmq_cluster` в `rabbitmq_identity_info` позволяют различать узлы и кластеры.
- Адрес `/metrics/detailed` по умолчанию ничего не отдаёт: группы выбирают параметром `family` (например, `queue_coarse_metrics`), префикс метрик — `rabbitmq_detailed_`. Для большого числа очередей это дешевле, чем per-object.

Prometheus собирает метрики по расписанию (scrape) и хранит историю, а тревоги и графики строят в Alertmanager и Grafana.

Команда RabbitMQ публикует готовые панели Grafana, основная — [RabbitMQ-Overview](https://grafana.com/grafana/dashboards/10991). Для продакшена документация советует интервал опроса не меньше 15 с. Конфигурация Prometheus и Alertmanager здесь не разбирается.

## Оповещения памяти и диска

Брокер защищает себя: при нехватке памяти или места на диске он включает **оповещение** (alarm) и блокирует публикующие соединения. Опыт: порог памяти опустили до 10 МБ (`rabbitmqctl set_vm_memory_high_watermark absolute 10MB`) и опубликовали сообщение.

```python
reasons, unblocked = [], []
pub = pika.Connection(pika.ConnectionParameters("localhost", client_properties={"connection_name": "publisher"}))
pub.add_on_connection_blocked_callback(lambda c, frame: reasons.append(frame.method.reason))
pub.add_on_connection_unblocked_callback(lambda c, frame: unblocked.append(type(frame.method).__name__))
pch = pub.channel()

def state():
    return [c["state"] for c in api("/connections") if c["client_properties"].get("connection_name") == "publisher"]

sh("rabbitmqctl", "set_vm_memory_high_watermark", "absolute", "10MB")
try:
    time.sleep(3)
    pch.basic_publish("", "mon", b"during-alarm")
    time.sleep(7)
    status, body = get("http://localhost:15672/api/health/checks/alarms")
    print("health alarms:", status, [a["resource"] for a in json.loads(body)["alarms"]])
    print("blocked reasons:", reasons)
    print("conn state:", state())
    print("alarms command:", [l for l in sh("rabbitmq-diagnostics", "alarms").splitlines() if "alarm on" in l.lower()][:1])
    print("check_local_alarms:", sh("rabbitmq-diagnostics", "check_local_alarms"))
finally:
    sh("rabbitmqctl", "set_vm_memory_high_watermark", "0.6")
time.sleep(7)
print("health alarms after:", get("http://localhost:15672/api/health/checks/alarms"))
print("unblocked callback:", unblocked, "conn state:", state())
pub.close()
```

```text
health alarms: 503 ['memory']
blocked reasons: ['low on memory']
conn state: ['blocked']
alarms command: ['Memory alarm on node rabbit@d6cbdc45c2da']
check_local_alarms: This command is DEPRECATED and is a no-op. It will be removed in a future version.
Node rabbit@d6cbdc45c2da reported no local alarms
```

- `GET /api/health/checks/alarms` ответил `503` и перечислил узел и ресурс (`memory`).
- Клиент получил `Connection.Blocked` с причиной `low on memory` через `add_on_connection_blocked_callback`; снятие тревоги — через `add_on_connection_unblocked_callback`. Оба обратных вызова получают `(connection, method_frame)`: функция с одним аргументом не сработает.
- Состояние соединения в API — `blocked` (уже публиковавшее соединение приостановлено). Состояние `blocking` означает, что соединение будет заблокировано, но ещё не публиковало.

После возврата порога (`set_vm_memory_high_watermark 0.6`):

```text
health alarms after: (200, '{"status":"ok"}')
unblocked callback: ['Unblocked'] conn state: ['running']
```

Клиент должен реагировать на `blocked`: не копить сообщения в памяти и повторять публикацию после `unblocked`.

По умолчанию порог памяти — доля 0,6 доступной RAM (в контейнерах документация советует абсолютное значение), а порог свободного места на диске `disk_free_limit` — всего 50 МБ, что для продакшена мало. Тревоги действуют на весь кластер: срабатывание на одном узле блокирует издателей на всех. Соединения, которые только потребляют, не блокируются (по документации).

> `rabbitmq-diagnostics check_local_alarms` в 4.4.1 печатает «This command is DEPRECATED and is a no-op» и не показывает тревогу даже при активной. При активной тревоге по памяти (проверено) HTTP-проверка отвечала `503`, а `rabbitmq-diagnostics alarms` печатала `Memory alarm on node …`. Используйте их.

## Что тревожить

Практика (из документации и опыта эксплуатации), каждое требует настройки порогов под вашу нагрузку:

| Сигнал | Причина тревоги |
|---|---|
| `messages_ready` растёт | потребители не успевают |
| `messages_unacknowledged` велик и не падает | зависший потребитель или слишком большой prefetch |
| `consumers = 0` у важной очереди | никто не читает |
| оповещения памяти/диска | брокер блокирует издателей |
| число соединений/каналов растёт | утечка в приложении |
| очередь dead-letter не пуста | проблемные сообщения ([модуль 06](../06-dead-lettering-and-retries/advanced.ru.md)) |

Числовые пороги тревог документация не задаёт: их подбирают под свою нагрузку.

## Лучшие практики

- Мониторить очереди, узлы и приложения вместе; называть соединения.
- Собирать метрики в Prometheus; для больших установок осознанно включать per-object.
- Проверять `/api/health/checks/alarms` в проверках живости и готовности.
- Реагировать в клиенте на `Connection.Blocked`.
- Тревожить по тренду (рост глубины), а не только по порогу.

## Частые ошибки

- ❌ Полагаться на `check_local_alarms` → ✅ HTTP health check (проверено: команда — no-op).
- ❌ Читать per-object метрики с огромным числом очередей без нужды → ✅ сводные.
- ❌ Игнорировать `Connection.Blocked` в клиенте → ✅ приостановить публикацию.
- ❌ Тревога только на глубину → ✅ ещё и на `consumers`, unacked, DLQ.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [05 · Надёжность](../05-reliability/advanced.ru.md) — поведение издателя при блокировке
- Следующий модуль: [10 · Управление потоком и производительность](../10-performance/overview.ru.md)

## Источники

- [Monitoring with Prometheus and Grafana](https://www.rabbitmq.com/docs/prometheus)
- [Alarms](https://www.rabbitmq.com/docs/alarms)
- [Memory Alarms / Memory Use](https://www.rabbitmq.com/docs/memory)
- [Connection Blocked notifications](https://www.rabbitmq.com/docs/connection-blocked)
