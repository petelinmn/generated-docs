---
title: "Redis Cluster: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 10-cluster
part: 2
tags: [redis, cluster, sharding, hash-slots, hash-tags, moved, crossslot]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Redis Cluster: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на Redis 8.12.2 (`redis:8`): шесть узлов (три мастера и три реплики) в отдельной сети Docker; адреса в ваших выводах будут другими.

## Зачем это нужно

Репликация копирует все данные на каждый узел, поэтому объём ограничен памятью одного сервера, а запись идёт в один мастер. Когда этого мало, данные нужно **разделить** (шардировать, sharding): каждый мастер хранит свою часть. Redis Cluster делает это встроенно: он распределяет ключи по мастерам, знает, кто чем владеет, сам переключает реплики при отказе и подсказывает клиентам, куда идти.

## Слоты и ключи

Пространство ключей делится на **16384 слота**. Слот ключа — это `CRC16(ключ) mod 16384`; команда `CLUSTER KEYSLOT` показывает его:

```text
> CLUSTER KEYSLOT foo
(integer) 12182
> CLUSTER KEYSLOT bar
(integer) 5061
> CLUSTER KEYSLOT user:1
(integer) 10778
```

Каждый слот принадлежит ровно одному мастеру. С тремя мастерами слоты делятся примерно поровну: `0–5460`, `5461–10922`, `10923–16383`. Ключ попадает к тому мастеру, у которого его слот. Слот — единица переноса данных между узлами и единица отказоустойчивости: репликация и failover идут по мастерам целиком.

## Как создать кластер

Узлы запускают с параметром `cluster-enabled yes`, затем объединяют командой `redis-cli --cluster create`, указав адреса всех узлов и число реплик на мастер:

```text
$ redis-server --port 6379 --cluster-enabled yes --cluster-node-timeout 3000 ...
$ redis-cli --cluster create 10.77.0.21:6379 10.77.0.22:6379 10.77.0.23:6379 \
    10.77.0.24:6379 10.77.0.25:6379 10.77.0.26:6379 --cluster-replicas 1 --cluster-yes
...
M: 0d885be6... 10.77.0.21:6379
   slots:[0-5460] (5461 slots) master
M: d0466727... 10.77.0.22:6379
   slots:[5461-10922] (5462 slots) master
M: 1abc0c09... 10.77.0.23:6379
   slots:[10923-16383] (5461 slots) master
S: 2d473ebb... 10.77.0.24:6379
   replicates 1abc0c09...
...
[OK] All nodes agree about slots configuration.
[OK] All 16384 slots covered.
```

Из шести узлов `redis-cli` сделал три мастера и три реплики и разделил слоты. Минимальный кластер — три мастера; меньше нельзя, потому что отказ мастера определяют голосованием мастеров (подробности в [экспертном уровне](expert.ru.md#внутреннее-устройство)).

> **Важно.** В Redis 8.12 узел с `cluster-enabled yes` не стартует, пока не задан `cluster-bus-port-protected-mode no` (или не включён `tls-cluster yes`): иначе порт шины кластера остался бы без аутентификации. В закрытой сети (например, в Docker-сети лаборатории) используйте `--cluster-bus-port-protected-mode no`; подробности — в [подвохах](expert.ru.md#1-узел-не-стартует-из-за-порта-шины-кластера).

## Что показывает кластер

`CLUSTER INFO` — состояние кластера:

```text
> CLUSTER INFO
cluster_state:ok
cluster_slots_assigned:16384
cluster_slots_ok:16384
cluster_slots_pfail:0
cluster_slots_fail:0
cluster_known_nodes:6
cluster_size:3
cluster_current_epoch:6
cluster_my_epoch:1
```

`cluster_state:ok` значит, что все слоты покрыты работающими мастерами; `cluster_size` — число мастеров со слотами. `CLUSTER NODES` — список узлов:

```text
10.77.0.26:6379@16379 slave d04667270bbde02b... 0 1796795097524 2 connected
10.77.0.21:6379@16379 myself,master - 0 0 1 connected 0-5460
10.77.0.23:6379@16379 master - 0 1796795097524 3 connected 10923-16383
10.77.0.24:6379@16379 slave 1abc0c0929d9de65... 0 1796795097022 3 connected
```

Для каждого узла: адрес (`@16379` — порт шины кластера, на 10000 больше), роль, идентификатор его мастера для реплики, состояние связи и слоты мастера. `CLUSTER SHARDS` показывает то же сгруппированным по шардам (мастер и его реплики).

## Редирект `MOVED`

Если отправить команду не тому узлу, он не станет проксировать, а ответит, куда идти:

```text
> SET foo 1
(error) MOVED 12182 10.77.0.23:6379
```

Ответ значит: слот 12182 принадлежит узлу `10.77.0.23:6379`; **запомни это** и обращайся туда. `redis-cli -c` (режим кластера) сам следует редиректам:

```text
$ redis-cli -c SET foo 1
OK
```

Клиентские библиотеки кластера хранят карту «слот → узел» и ходят на правильный узел сразу, обновляя карту по `MOVED`; клиенты кластера описаны в [продвинутом уровне](advanced.ru.md#клиент-redis-py).

## Несколько ключей и хеш-теги

Команда над несколькими ключами работает, только если все они в **одном слоте**. Иначе узел отвечает `CROSSSLOT`:

```text
> MSET a 1 b 2
(error) CROSSSLOT Keys in request don't hash to the same slot
```

То же верно для транзакций, `WATCH` и скриптов. Чтобы положить связанные ключи в один слот, используют **хеш-тег** (hash tag): если в имени ключа есть фигурные скобки, для слота берётся только то, что внутри первых `{}`.

```text
> CLUSTER KEYSLOT {user:1}.name
(integer) 10778
> CLUSTER KEYSLOT {user:1}.email
(integer) 10778
> MSET {u}.a 1 {u}.b 2
OK
> MGET {u}.a {u}.b
1) "1"
2) "2"
```

Ключи `{user:1}.name` и `{user:1}.email` дают тот же слот, что и `user:1`. Чем больше групп ключей с общим тегом, тем неравномернее нагрузка: слишком «широкий» тег (например, `{all}`) сложит всё в один слот и сведёт на нет смысл кластера.

В Cluster доступна только база `0`:

```text
> SELECT 1
(error) ERR SELECT is not allowed in cluster mode
```

## Отказоустойчивость

Кластер сам следит за мастерами. В проверке мастер, владевший слотами `5461–10922`, был остановлен (`cluster-node-timeout 3000`); его реплика заняла место мастера примерно через пять секунд:

```text
t=3s: ... master,fail?
t=4s: ... master,fail
t=5s: 10.77.0.26:6379 master ...
```

Метка `fail?` (подозрение) сменилась на `fail` (подтверждённый отказ), и реплика стала мастером. Клиенты с обновлённой картой узлов продолжили работу.

Если пропал **весь шард** (мастер и все его реплики), его слоты остаются без владельца. По умолчанию (`cluster-require-full-coverage yes`) кластер переходит в состояние `fail` и отвечает на все запросы ошибкой:

```text
> CLUSTER INFO
cluster_state:fail
cluster_slots_ok:10923
cluster_slots_fail:5461
> SET foo 1
(error) CLUSTERDOWN The cluster is down
```

Поэтому у каждого мастера должна быть хотя бы одна реплика, лучше на другом хосте.

## Что выбрать

| Нужно | Что взять |
|---|---|
| Данные помещаются в один узел, нужна отказоустойчивость | репликация + [Sentinel](../09-replication-and-sentinel/overview.ru.md) |
| Данные или запись не помещаются в один узел | Redis Cluster |
| Много многоключевых операций, одна база | репликация + Sentinel |
| Разбиение на шарды в приложении без Cluster | шардирование на стороне клиента (сложнее, нет автоматического failover) |

## Частые ошибки новичков

- ❌ Кластер из двух мастеров или без реплик → ✅ минимум три мастера и по реплике на каждый.
- ❌ `MSET`/`MGET` по несвязанным ключам → ✅ общий хеш-тег или отдельные команды.
- ❌ Хеш-тег слишком общий (`{app}`) → ✅ тег по сущности (`{user:1}`), чтобы нагрузка делилась.
- ❌ `SELECT 1` и работа с несколькими базами → ✅ одна база, префиксы в ключах.
- ❌ Клиент без поддержки кластера → ✅ клиент кластера или `-c` в `redis-cli`.
- ❌ Считать, что `KEYS *` или `DBSIZE` видят весь кластер → ✅ они работают на одном узле.

## Связанные материалы

- Назад: [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md). Дальше: [продвинутая теория](advanced.ru.md).
- [07 · Транзакции и скрипты](../07-transactions-and-scripting/overview.ru.md) (ключи в одном слоте); [репликация и партиционирование в системном дизайне](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md).

## Источники

- [Scale with Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/management/scaling/)
- [Redis cluster specification](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/)
- [`CLUSTER KEYSLOT`](https://redis.io/docs/latest/commands/cluster-keyslot/), [`CLUSTER NODES`](https://redis.io/docs/latest/commands/cluster-nodes/), [`CLUSTER INFO`](https://redis.io/docs/latest/commands/cluster-info/)
