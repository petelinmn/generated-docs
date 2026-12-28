---
title: "Redis Cluster: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 10-cluster
part: 2
tags: [redis, cluster, redis-py, resharding, ask, atomic-slot-migration, failover, readonly]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Redis Cluster: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 (`redis:8`) и redis-py 8.2.0 в кластере из шести узлов (позже — семи) в сети Docker; адреса в ваших выводах будут другими.

## Клиент redis-py

В redis-py кластерный клиент — `redis.cluster.RedisCluster`. Ему достаточно одного узла: остальные он находит сам и строит карту слотов.

```python
from redis.cluster import RedisCluster, ClusterNode

rc = RedisCluster(startup_nodes=[ClusterNode("10.77.0.21", 6379)], decode_responses=True)
print("nodes:", sorted((n.host, n.server_type) for n in rc.get_nodes()))
for k in ["foo", "bar", "user:1", "{user:1}.name"]:
    print(k, "slot", rc.keyslot(k), "->", rc.get_node_from_key(k).name)
```

```text
nodes: [('10.77.0.21', 'primary'), ('10.77.0.22', 'replica'), ('10.77.0.23', 'primary'), ('10.77.0.24', 'replica'), ('10.77.0.25', 'replica'), ('10.77.0.26', 'primary')]
foo slot 12182 -> 10.77.0.23:6379
bar slot 5061 -> 10.77.0.26:6379
user:1 slot 10778 -> 10.77.0.26:6379
{user:1}.name slot 10778 -> 10.77.0.26:6379
```

Клиент вычисляет слот и сразу обращается к нужному узлу, а при `MOVED` обновляет карту. Операции над ключами одного слота работают как обычно, а над разными слотами клиент отвергает сам, ещё до отправки:

```python
rc.set("{u}.a", 1); rc.set("{u}.b", 2)
print("mget same slot:", rc.mget("{u}.a", "{u}.b"))
try:
    rc.mset({"a": 1, "b": 2})
except Exception as e:
    print("mset cross-slot:", type(e).__name__, e)
pipe = rc.pipeline()
pipe.set("{u}.c", 3); pipe.incr("{u}.c")
print("pipeline:", pipe.execute())
```

```text
mget same slot: ['1', '2']
mset cross-slot: RedisClusterException MSET - all keys must map to the same key slot
pipeline: [True, 4]
```

Конвейер (`pipeline`) в кластере работает для команд над ключами одного слота (в запуске: `[True, 4]`). Скрипты тоже требуют одного слота для всех ключей из `KEYS`:

```python
print(rc.eval("return redis.call('GET', KEYS[1])", 1, "{u}.a"))
try:
    rc.eval("return 1", 2, "a", "b")
except Exception as e:
    print("eval cross-slot:", type(e).__name__)
```

```text
1
eval cross-slot: RedisClusterException
```

`scan_iter` у `RedisCluster` обходит узлы и собирает ключи со всех мастеров; команды вроде `KEYS`, `DBSIZE`, `FLUSHALL` и `SCAN` у голого `redis-cli` действуют на **один** узел. Чтобы выполнить команду на всех, у `redis-cli` есть `--cluster call`:

```text
$ redis-cli --cluster call 10.77.0.21:6379 DBSIZE
>>> Calling DBSIZE
10.77.0.21:6379: 9
10.77.0.26:6379: 8
10.77.0.23:6379: 10
...
```

## Чтение с реплик

По умолчанию узел-реплика перенаправляет и чтения (`MOVED`) на мастера. Клиент может разрешить чтение с реплики командой `READONLY` на соединении:

```text
> GET foo                (на реплике 10.77.0.24 шарда слотов 10923–16383)
(error) MOVED 12182 10.77.0.23:6379
> READONLY
OK
> GET foo
"42"
> SET foo 1
(error) MOVED 12182 10.77.0.23:6379
```

После `READONLY` реплика отвечает на чтения собственных слотов, но запись по-прежнему перенаправляет на мастера. Чтение с реплик может отдавать устаревшие данные, как и в обычной репликации. В redis-py это включают стратегией балансировки:

```python
from redis.cluster import LoadBalancingStrategy
rr = RedisCluster(startup_nodes=[ClusterNode("10.77.0.21", 6379)], decode_responses=True,
                  load_balancing_strategy=LoadBalancingStrategy.ROUND_ROBIN)
rr.set("foo", "x"); print("replica-balanced read:", rr.get("foo"))
```

```text
replica-balanced read: x
```

Прежний параметр `read_from_replicas=True` в redis-py 8.2 помечен устаревшим (предупреждение `DeprecationWarning`): используйте `load_balancing_strategy`.

## Добавление узла и ребалансировка

Новый узел запускают так же, как остальные, и подключают командой `add-node`:

```text
$ redis-cli --cluster add-node 10.77.0.27:6379 10.77.0.21:6379
...
[OK] New node added correctly.
```

Он становится мастером **без слотов**: данных у него нет, пока не перенесены слоты. `rebalance` распределяет слоты поровну:

```text
$ redis-cli --cluster rebalance 10.77.0.21:6379 --cluster-use-empty-masters
>>> Rebalancing across 4 nodes. Total weight = 4.00
Moving 1367 slots from 10.77.0.26:6379 to 10.77.0.27:6379
Moving 1365 slots from 10.77.0.23:6379 to 10.77.0.27:6379
Moving 1364 slots from 10.77.0.21:6379 to 10.77.0.27:6379
```

Результат (`redis-cli --cluster check`): по 4096 слотов у каждого из четырёх мастеров, все 16384 слота покрыты, ключи доступны на новых местах:

```text
10.77.0.21:6379 -> 8 keys | 4096 slots | 1 slaves.
10.77.0.26:6379 -> 8 keys | 4096 slots | 1 slaves.
10.77.0.23:6379 -> 7 keys | 4096 slots | 1 slaves.
10.77.0.27:6379 -> 15 keys | 4096 slots | 0 slaves.
```

Чтобы у нового мастера появилась реплика, добавьте ещё один узел с ключом `--cluster-slave` (`--cluster-master-id` указывает мастера). Узел удаляют командой `redis-cli --cluster del-node`, предварительно вынеся из него слоты (`reshard`).

## Переезд слота и `ASK`

Перенос слота между живыми узлами идёт по ключам, и пока слот переезжает, часть его ключей уже на новом узле, а часть ещё на старом. Для этого есть второй редирект, `ASK`. Вручную это выглядит так (слот `5061` с ключом `bar` переезжает с узла 21 на узел 22):

```text
# на узле-получателе
> CLUSTER SETSLOT 5061 IMPORTING <id узла 21>
# на узле-источнике
> CLUSTER SETSLOT 5061 MIGRATING <id узла 22>
> MIGRATE 10.77.0.22 6379 bar 0 5000
OK
> GET bar                    (на узле-источнике: ключ уже уехал)
(error) ASK 5061 10.77.0.22:6379
> GET {bar}1                 (этот ключ ещё на месте)
"x"
```

`ASK` говорит: «ключа здесь нет, спроси узел-получатель, **но только на этот запрос**». Спрашивать надо с предварительной командой `ASKING`, иначе получатель отвергнет запрос, ведь слот пока не его:

```text
> GET bar                    (на узле-получателе, без ASKING)
(error) MOVED 5061 10.77.0.21:6379
> ASKING
OK
> GET bar
"v"
```

Когда все ключи перенесены, перенос завершают, назначив слот новому владельцу на обоих узлах, и `ASK` сменяется `MOVED`:

```text
> CLUSTER SETSLOT 5061 NODE <id узла 22>
> GET bar
(error) MOVED 5061 10.77.0.22:6379
```

Разница: **`MOVED` — постоянная** смена владельца (клиент обновляет карту), **`ASK` — разовая** (карту не меняют). `redis-cli --cluster reshard` и `rebalance` выполняют эти шаги автоматически.

## Атомарный перенос слотов (Redis 8.4+)

Перенос по ключам с `ASK` хрупок: операции над несколькими ключами слота в момент переезда могут не пройти, а большие ключи блокируют узел. Redis 8.4 добавил **атомарный перенос слотов**: узел-получатель сам забирает слоты у владельца командой `CLUSTER MIGRATION IMPORT`, а слот переключается целиком в конце.

```text
> CLUSTER MIGRATION IMPORT 0 100          (на узле-получателе; диапазон слотов)
> CLUSTER MIGRATION STATUS ALL
id        59ddb5261c4647a98a79f5b61d5af46647307041
slots     0-100
source    fda06c7ee0f67251c87f4d821871d25db3b9eb8d
dest      1abc0c0929d9de65190db447bd87a1dfe890be95
operation import
state     completed
retries   0
write_pause_ms 0
phase     incremental
snapshot_progress_perc 100
incremental_progress_perc 100
...
```

Вывод `STATUS` перечисляет задачи переноса: идентификатор, диапазон слотов, источник и получатель, состояние (`completed`), фазу (`snapshot` — передача существующих данных, `incremental` — догон изменений), прогресс и паузу записи. Команда `CLUSTER MIGRATION CANCEL ID задача` или `CANCEL ALL` отменяет перенос. Слот меняет владельца целиком в конце переноса, и клиенты узнают об этом обычным `MOVED`.

## Отказ и восстановление

Реплику, ставшую мастером после отказа, вернувшийся бывший мастер принимает как своего мастера и сам становится его репликой. Время обнаружения отказа определяет `cluster-node-timeout` (по умолчанию 15000 мс; в проверках 3000). В запуске с 3000: подозрение `fail?` через ~3 секунды, подтверждение `fail` через ~4 и роль мастера у реплики через ~5.

```text
$ docker start learn-redis-c2
10.77.0.26:6379 master
10.77.0.22:6379 slave 2e7ddb04...
```

Для плановых работ мастер можно передать реплике без потери записей командой `CLUSTER FAILOVER`, выполненной **на реплике**:

```text
> ROLE                     (на реплике)
1) "slave"
> CLUSTER FAILOVER
OK
> ROLE
1) "master"
```

Роли поменялись: реплика стала мастером, прежний мастер — её репликой. Режимы: по умолчанию мастер и реплика договариваются и не теряют записей; `FORCE` — без согласия мастера; `TAKEOVER` — без согласия остальных мастеров (опасно: при разделении сети возможен конфликт).

### Потеря слотов

Если пропал шард целиком, а `cluster-require-full-coverage yes` (по умолчанию), весь кластер отвечает `CLUSTERDOWN The cluster is down`, даже на ключи живых слотов. Отключив параметр, можно оставить работающими слоты живых шардов:

```text
> CONFIG SET cluster-require-full-coverage no
OK
> CLUSTER INFO
cluster_state:ok
> GET foo                  (слот потерянного шарда)
(error) MOVED 12182 10.77.0.23:6379
```

Запросы к живым слотам работают, а ключи потерянного шарда отправляют клиента на недоступный узел. Выбор между «всё или ничего» и частичной работой зависит от приложения.

## Лучшие практики

- Минимум **три мастера** и по реплике на каждый, реплики на других хостах.
- Хеш-теги — по сущности (`{order:42}`), не по приложению.
- Не рассчитывайте на многоключевые операции между слотами; проектируйте ключи заранее.
- Используйте клиент кластера и обновляйте карту узлов при `MOVED`.
- Для переноса слотов в 8.4+ предпочитайте `CLUSTER MIGRATION`.
- Плановые работы — через `CLUSTER FAILOVER`.
- Мониторьте `cluster_state`, `cluster_slots_fail` и `cluster_known_nodes`.

## Частые ошибки

- ❌ Использовать клиент без поддержки кластера → ✅ `RedisCluster` или `-c`.
- ❌ `KEYS *` в кластере → ✅ `scan_iter` клиента или `--cluster call`.
- ❌ Ждать, что новый узел сразу получит данные → ✅ перенесите слоты (`rebalance`).
- ❌ `CLUSTER FAILOVER TAKEOVER` в обычной ситуации → ✅ по умолчанию без `FORCE` и `TAKEOVER`.
- ❌ Считать `ASK` постоянным → ✅ после `ASK` карту слотов не обновляют, после `MOVED` обновляют.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md); [07 · Транзакции и скрипты](../07-transactions-and-scripting/overview.ru.md); [14 · Безопасность и эксплуатация](../14-security-and-operations/overview.ru.md).

## Источники

- [Scale with Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/management/scaling/)
- [Redis cluster specification](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/)
- [`CLUSTER MIGRATION`](https://redis.io/docs/latest/commands/cluster-migration/), [`CLUSTER FAILOVER`](https://redis.io/docs/latest/commands/cluster-failover/), [`CLUSTER SETSLOT`](https://redis.io/docs/latest/commands/cluster-setslot/), [`READONLY`](https://redis.io/docs/latest/commands/readonly/)
- [redis-py: cluster](https://redis.readthedocs.io/en/stable/clustering.html)
