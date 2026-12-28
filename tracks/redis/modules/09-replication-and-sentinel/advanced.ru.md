---
title: "Репликация и Sentinel: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, sentinel, psync, wait, min-replicas, failover, redis-py, backlog]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Репликация и Sentinel: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 (`redis:8`) и redis-py 8.2.0 в сети Docker из трёх узлов и одного Sentinel (адреса у вас будут другими).

## Как идёт синхронизация

1. Реплика соединяется с мастером и договаривается о возможностях.
2. Реплика отправляет `PSYNC` с идентификатором репликации и смещением, до которого дошла. Если мастер помнит нужный участок в буфере, начинается **частичная** синхронизация.
3. Иначе — **полная**: мастер делает снимок RDB, передаёт его, а записи, пришедшие за это время, копит в буфере.
4. Реплика загружает снимок (старые данные стираются), затем применяет накопленные записи.
5. Дальше мастер пересылает реплике каждую запись потока, а реплика раз в секунду сообщает, до какого смещения дошла.

Во время первой синхронизации в `INFO replication` мастера реплика числится как `state=wait_bgsave`, затем `online`:

```text
slave0:ip=172.20.0.3,port=6379,state=wait_bgsave,offset=0,lag=0,io-thread=0
slave0:ip=172.20.0.3,port=6379,state=online,offset=50,lag=1,io-thread=0
```

### Передача снимка: на диск или напрямую

Параметр `repl-diskless-sync` (по умолчанию `yes`) задаёт, пишет ли мастер снимок на диск перед отправкой или шлёт его реплике напрямую из памяти. Бездисковая передача выгодна при медленном диске. Мастер выжидает `repl-diskless-sync-delay` секунд (по умолчанию 5), чтобы собрать несколько реплик в одну передачу; поэтому первое подключение реплики к простаивающему мастеру занимает несколько секунд, как и было в проверках. Реплика по умолчанию сначала сохраняет полученное на диск (`repl-diskless-load disabled`) и лишь потом загружает.

## Буфер репликации

Буфер хранит последние записи потока, чтобы вернувшаяся реплика могла продолжить, а не пересинхронизироваться целиком. Его размер — `repl-backlog-size` (по умолчанию 1 МБ), а время хранения без реплик — `repl-backlog-ttl` (3600 с). Поток записей мастера в байтах, умноженный на ожидаемое время разрыва, и есть нужный размер: если реплика отсутствовала дольше и записей накопилось больше, начнётся полная синхронизация.

В проверке соединение реплики оборвали командой `CLIENT KILL TYPE replica`, и она вернулась частичной синхронизацией:

```text
# на мастере, INFO stats
sync_full:1
sync_partial_ok:1
sync_partial_err:0
```

Поля `sync_full`, `sync_partial_ok` и `sync_partial_err` считают полные синхронизации, успешные и неудачные попытки частичных. Если растёт `sync_full`, а реплики часто отключаются, увеличьте буфер.

## `WAIT` и защита от потери записей

`WAIT` ждёт подтверждения записей репликами:

```text
> SET a 1
OK
> WAIT 2 500
(integer) 2
```

Первое число — сколько реплик нужно, второе — сколько миллисекунд ждать (0 — бесконечно). Ответ — число реплик, подтвердивших **все предыдущие записи этого клиента**. С замороженными репликами:

```text
WAIT 2 500 with both replicas frozen: 0 after 0.6s
WAIT 1 500: 0
```

`WAIT` не откатывает запись и не делает репликацию синхронной: на мастере запись уже применена, `WAIT` лишь сообщает, сколько реплик её получили. Так клиент может решить, повторять ли запись или сообщить об ошибке.

`WAITAOF число-локальных число-реплик таймаут` (7.2) дополнительно ждёт, пока записи попадут в файл AOF ([модуль 06](../06-persistence/overview.ru.md)) на мастере и репликах. Когда AOF у мастера выключен, команда отвечает ошибкой:

```text
> WAITAOF 1 0 100
ERR WAITAOF cannot be used when numlocal is set but appendonly is disabled.
```

На реплике `WAITAOF` не работает: `ERR WAITAOF cannot be used with replica instances`.

### Мастер, отказывающийся писать без реплик

Параметры `min-replicas-to-write` (по умолчанию 0, выключено) и `min-replicas-max-lag` (10 с) заставляют мастер **отвергать записи**, если живых реплик с отставанием не больше `max-lag` меньше заданного числа:

```text
> CONFIG SET min-replicas-to-write 2
OK
> SET z 1
(error) NOREPLICAS Not enough good replicas to write.
```

В проверке была одна реплика, поэтому запись отвергнута. Это сужает окно потери данных: изолированный мастер перестаёт принимать записи, которые заведомо никто не получит.

## Цепочки и продвижение реплики

Реплика может сама иметь реплики. Это снижает нагрузку на мастера при большом числе копий.

```text
> REPLICAOF 10.77.0.11 6379       (на третьем узле; 10.77.0.11 — сам реплика)
> ROLE
1) "slave"
2) "learn-redis-r1"
3) (integer) 6379
4) "connected"
5) (integer) 260
```

Чтобы **продвинуть** реплику, выполните на ней `REPLICAOF NO ONE`. Redis при этом меняет идентификатор репликации, но помнит прежний как `master_replid2` и смещение момента смены (`second_repl_offset`). Остальные реплики, подключённые к ней, продолжают без полной синхронизации (PSYNC2):

```text
> REPLICAOF NO ONE
OK
> INFO replication
role:master
master_replid:61299593ec87403e170c824d48ccd9bb8f718b63
master_replid2:6e8f70269984eaf923a395bc94bd0d48d96b1df1
second_repl_offset:298
```

В проверке цепочка с третьим узлом осталась подключённой после продвижения среднего узла.

### Плановое переключение: `FAILOVER`

Команда `FAILOVER [TO host port [FORCE]] [ABORT] [TIMEOUT мс]` (6.2) переключает роли **без потери записей**: мастер приостанавливает клиентов, ждёт, пока целевая реплика догонит, и передаёт ей роль.

```text
> FAILOVER TO 10.77.0.10 6379
OK
> INFO replication        (через секунду)
role:slave
```

Бывший мастер стал репликой. Ошибки: `ERR FAILOVER is not valid when server is a replica.` (команда только для мастера) и `ERR FAILOVER target replica is not online.` (целевая реплика не в состоянии `online`). `FAILOVER ABORT` без переключения отвечает `ERR No failover in progress.`

## Настройка Sentinel

Минимальный файл `sentinel.conf` (порт 26379):

```text
port 26379
sentinel monitor mymaster 10.77.0.10 6379 1
sentinel down-after-milliseconds mymaster 3000
sentinel failover-timeout mymaster 10000
sentinel parallel-syncs mymaster 1
```

Строка `sentinel monitor имя адрес порт кворум` задаёт мастера и **кворум** — число Sentinel, которые должны согласиться, что мастер недоступен. Остальные параметры:

| Параметр | Смысл |
|---|---|
| `down-after-milliseconds` | сколько мастер молчит, прежде чем Sentinel сочтёт его недоступным (по умолчанию 30000) |
| `failover-timeout` | предельное время одной попытки failover и интервал перед повтором |
| `parallel-syncs` | сколько реплик одновременно переключаются на нового мастера |

Адрес мастера Sentinel узнаёт сам, а реплики и других Sentinel находит автоматически: через `INFO` мастера и канал Pub/Sub ([модуль 08](../08-pubsub-and-streams/overview.ru.md)) `__sentinel__:hello`. Поэтому в конфигурации перечисляется только мастер.

Проверка конфигурации:

```text
> SENTINEL CKQUORUM mymaster
OK 1 usable Sentinels. Quorum and failover authorization can be reached
> INFO sentinel
master0:name=mymaster,status=ok,address=10.77.0.10:6379,slaves=2,sentinels=1
```

### Ход failover

В проверке мастер был остановлен командой `docker stop`; журнал Sentinel (время и порядок событий — реальные):

```text
05:34:44.001 # +sdown master mymaster 10.77.0.10 6379
05:34:44.001 # +odown master mymaster 10.77.0.10 6379 #quorum 1/1
05:34:44.001 # +try-failover master mymaster 10.77.0.10 6379
05:34:44.006 # +vote-for-leader 88daf431805e62a26a84f68677ad72418b02086f 1
05:34:44.006 # +elected-leader master mymaster 10.77.0.10 6379
05:34:44.072 # +selected-slave slave 10.77.0.12:6379 ...
05:34:44.429 # +promoted-slave slave 10.77.0.12:6379 ...
05:34:44.506 * +slave-reconf-sent slave 10.77.0.11:6379 ...
05:34:45.434 * +slave-reconf-done slave 10.77.0.11:6379 ...
05:34:45.505 # +failover-end master mymaster 10.77.0.10 6379
05:34:45.505 # +switch-master mymaster 10.77.0.10 6379 10.77.0.12 6379
```

Последовательность: `+sdown` (субъективная недоступность: этот Sentinel не получает ответов дольше `down-after-milliseconds`), `+odown` (объективная: кворум Sentinel согласен), `+elected-leader` (выбран лидер, который проведёт failover), `+selected-slave` и `+promoted-slave` (выбрана и продвинута реплика), `+slave-reconf-*` (остальные переключаются), `+switch-master` (новый адрес принят). От `+sdown` до `+switch-master` прошло полторы секунды, а `+sdown` пришёл через 3 секунды после остановки, как и задано.

Остановленный мастер после возврата Sentinel превращает в реплику нового (`+convert-to-slave`), а конфигурацию Sentinel переписывает сам, добавляя известные реплики и эпохи:

```text
sentinel monitor mymaster 10.77.0.12 6379 1
...
sentinel known-replica mymaster 10.77.0.10 6379
sentinel known-replica mymaster 10.77.0.11 6379
```

Команда `SENTINEL FAILOVER mymaster` запускает переключение вручную, не спрашивая согласия остальных Sentinel.

## Клиент redis-py

redis-py умеет спрашивать Sentinel сам:

```python
from redis.sentinel import Sentinel

sentinel = Sentinel([("10.77.0.20", 26379)], socket_timeout=0.5)
print("master:", sentinel.discover_master("mymaster"))
print("replicas:", sentinel.discover_slaves("mymaster"))
master = sentinel.master_for("mymaster", socket_timeout=0.5, decode_responses=True)
replica = sentinel.slave_for("mymaster", socket_timeout=0.5, decode_responses=True)
master.set("k", "v1")
print("read from replica:", replica.get("k"))
try:
    replica.set("k", "x")
except redis.ReadOnlyError as e:
    print("write to replica:", type(e).__name__)
```

```text
master: ('10.77.0.10', 6379)
replicas: [('10.77.0.12', 6379), ('10.77.0.11', 6379)]
read from replica: v1
write to replica: ReadOnlyError
```

`master_for` возвращает клиент, который при каждом новом соединении заново спрашивает Sentinel, кто сейчас мастер; `slave_for` выбирает реплику. После `SENTINEL FAILOVER mymaster` запись через `master` продолжалась, а `discover_master` сменил адрес на `('10.77.0.11', 6379)` примерно через шесть секунд:

```text
5 master: ('10.77.0.10', 6379) write: True
6 master: ('10.77.0.11', 6379) write: True
```

В производственной конфигурации в список передают **все** Sentinel; клиент опрашивает их по очереди.

## Лучшие практики

- Запускайте минимум **три** Sentinel на разных хостах, кворум 2.
- Включайте персистентность на мастере и репликах; без неё упавший и вернувшийся мастер вернётся пустым, и реплики скопируют пустоту ([подвох в экспертном уровне](expert.ru.md#2-мастер-без-персистентности-и-автоперезапуск)).
- Используйте `min-replicas-to-write` и `WAIT` там, где потеря последних записей недопустима.
- Задавайте `down-after-milliseconds` по реальным паузам сети и GC: слишком малое значение даёт ложные переключения.
- Для плановых работ переключайте через `FAILOVER`, а не гасите мастер.
- Указывайте в Sentinel **IP-адреса**, если нет надёжной службы имён (подробности в [подвохах](expert.ru.md#1-имя-хоста-останавливает-sentinel)).

## Частые ошибки

- ❌ Один Sentinel или два на одном хосте → ✅ три на разных хостах.
- ❌ Кворум, равный числу Sentinel (3 из 3) → ✅ при падении одного Sentinel failover станет невозможен; берите большинство (2 из 3).
- ❌ Ставить `down-after-milliseconds` в 1 секунду на нагруженной сети → ✅ значение больше типичных пауз.
- ❌ Читать с реплики и ждать, что запись уже видна → ✅ читайте с мастера или используйте `WAIT`.
- ❌ Хранить адрес мастера в конфигурации приложения → ✅ спрашивать Sentinel.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [06 · Персистентность](../06-persistence/overview.ru.md); [08 · Pub/Sub и потоки](../08-pubsub-and-streams/overview.ru.md); [10 · Cluster](../10-cluster/overview.ru.md).
- [Kubernetes StatefulSet](../../../kubernetes/overview.ru.md); [PostgreSQL](../../../postgresql/overview.ru.md).

## Источники

- [Redis replication](https://redis.io/docs/latest/operate/oss_and_stack/management/replication/)
- [High availability with Redis Sentinel](https://redis.io/docs/latest/operate/oss_and_stack/management/sentinel/)
- [`FAILOVER`](https://redis.io/docs/latest/commands/failover/), [`WAITAOF`](https://redis.io/docs/latest/commands/waitaof/), [`SENTINEL CKQUORUM`](https://redis.io/docs/latest/commands/sentinel-ckquorum/)
- [redis-py: Sentinel](https://redis.readthedocs.io/en/stable/)
