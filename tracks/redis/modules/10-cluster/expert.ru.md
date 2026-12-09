---
title: "Redis Cluster: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 10-cluster
part: 2
tags: [redis, cluster, gossip, hash-slots, failover, epochs, atomic-slot-migration, crossslot, moved, ask]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Redis Cluster: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 (`redis:8`), если не указано иное.

## Справочник

### Команды `CLUSTER` и связанные

| Команда | Что делает |
|---|---|
| `CLUSTER INFO`, `NODES`, `SHARDS`, `SLOTS` | состояние кластера и узлов (`SLOTS` — устаревший вид, лучше `SHARDS`) |
| `CLUSTER MYID`, `MYSHARDID` | идентификатор узла и его шарда |
| `CLUSTER KEYSLOT ключ` | слот ключа |
| `CLUSTER COUNTKEYSINSLOT слот`, `GETKEYSINSLOT слот n` | число ключей слота и сами ключи |
| `CLUSTER MEET ip порт` | пригласить узел в кластер |
| `CLUSTER FORGET id` | убрать узел из таблицы (на каждом узле) |
| `CLUSTER REPLICATE id` | сделать узел репликой другого |
| `CLUSTER REPLICAS id` (`SLAVES`) | реплики мастера |
| `CLUSTER FAILOVER [FORCE\|TAKEOVER]` | ручной failover, выполняется на реплике |
| `CLUSTER ADDSLOTS`, `ADDSLOTSRANGE`, `DELSLOTS`, `DELSLOTSRANGE`, `FLUSHSLOTS` | назначить и снять слоты у этого узла |
| `CLUSTER SETSLOT слот IMPORTING\|MIGRATING\|NODE\|STABLE` | управление переездом слота |
| `CLUSTER MIGRATION IMPORT\|STATUS\|CANCEL` | атомарный перенос слотов (с 8.4.0) |
| `CLUSTER SLOT-STATS` | статистика по слотам (с 8.2.0; учёт памяти включается параметром `cluster-slot-stats-enabled` при старте) |
| `CLUSTER LINKS` | TCP-соединения шины с другими узлами |
| `CLUSTER RESET [HARD\|SOFT]`, `SAVECONFIG`, `SET-CONFIG-EPOCH`, `BUMPEPOCH`, `COUNT-FAILURE-REPORTS` | служебные и отладочные |
| `READONLY` / `READWRITE` | разрешить / запретить чтение с реплики на соединении |
| `ASKING` | разрешить следующую команду для слота в состоянии `IMPORTING` |

### Ответы-редиректы и ошибки

| Ответ | Когда |
|---|---|
| `MOVED слот адрес` | слот принадлежит другому узлу; карту нужно обновить |
| `ASK слот адрес` | слот сейчас переезжает, ключа на этом узле уже нет; разовое обращение с `ASKING` |
| `CROSSSLOT Keys in request don't hash to the same slot` | ключи команды в разных слотах |
| `CLUSTERDOWN The cluster is down` | кластер в состоянии `fail` или слот не покрыт |
| `TRYAGAIN` | во время переезда слота часть ключей многоключевой команды уже перенесена, часть нет; повторить позже |
| `ERR SELECT is not allowed in cluster mode` | `SELECT` не на базу 0 |

### Параметры (значения по умолчанию из запуска)

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `cluster-enabled` | `no` | включить режим кластера |
| `cluster-config-file` | `nodes.conf` | файл состояния кластера узла |
| `cluster-node-timeout` | `15000` | миллисекунд без связи, после которых узел считается подозрительным |
| `cluster-port` | `0` | порт шины (0 — порт сервера + 10000) |
| `cluster-bus-port-protected-mode` | включён | без `tls-cluster` узел не стартует, если не отключить |
| `cluster-require-full-coverage` | `yes` | при потере слота кластер недоступен целиком |
| `cluster-allow-reads-when-down` | `no` | чтения при недоступном кластере |
| `cluster-allow-pubsubshard-when-down` | `yes` | шардированный Pub/Sub при недоступном кластере |
| `cluster-replica-validity-factor` | `10` | насколько давно может быть оторвана реплика, чтобы участвовать в выборах |
| `cluster-replica-no-failover` | `no` | реплика не выдвигается в мастера |
| `cluster-migration-barrier` | `1` | сколько реплик должно остаться у мастера, чтобы отдать лишнюю другому |
| `cluster-allow-replica-migration` | `yes` | автоматический перенос реплик |
| `cluster-preferred-endpoint-type` | `ip` | как объявлять адрес в ответах (`ip`, `hostname`, `unknown-endpoint`) |
| `cluster-announce-ip`, `-port`, `-bus-port`, `-hostname` | пусто / `0` | адреса, которые узел объявляет за NAT |
| `cluster-slot-stats-enabled` | `no` | учёт памяти по слотам; во время работы не включается (`CONFIG SET` отвечает ошибкой `memory tracking cannot be enabled at runtime`) |
| `cluster-slot-migration-write-pause-timeout` | `10000` | миллисекунд, на которые допустима пауза записи при атомарном переносе |
| `cluster-slot-migration-handoff-max-lag-bytes` | `1048576` | допустимый хвост данных перед передачей слота |

### Подкоманды `redis-cli --cluster`

`create`, `check`, `fix`, `info`, `reshard`, `rebalance`, `add-node`, `del-node`, `call`, `set-timeout`, `import`, `backup`, `help`. `check` проверяет согласованность слотов и покрытие, `fix` чинит открытые слоты после сбоя переноса, `call` выполняет команду на всех узлах.

## Внутреннее устройство

**Слоты и теги.** Слот — `CRC16(ключ) mod 16384`. Если в ключе есть `{`, а после него — `}` с непустым содержимым между ними, хешируется только это содержимое (первое такое вхождение). Поэтому `{user:1}.name` и `user:1` имеют один слот (10778), что и показала проверка.

**Шина кластера и gossip.** Каждый узел слушает второй порт (по умолчанию порт сервера + 10000, в выводе `CLUSTER NODES` — `@16379`) и постоянно обменивается с другими сообщениями `PING`/`PONG`; в них включена информация о нескольких случайно выбранных узлах. Так состояние кластера распространяется без центрального координатора. Из таких сообщений узлы узнают о новых узлах, конфигурации слотов и отказах.

**Обнаружение отказа.** Узел, не получивший ответа на `PING` дольше `cluster-node-timeout`, помечает другой как `PFAIL` (подозрение, `fail?` в `CLUSTER NODES`). Когда большинство **мастеров** сообщит, что считает узел недоступным, он получает `FAIL`, и это рассылается всему кластеру. Поэтому кластеру нужно **не меньше трёх мастеров**: с двумя большинства при отказе одного не набрать.

**Выборы реплики.** После `FAIL` мастера его реплики запрашивают голоса мастеров. У реплики с самым большим смещением репликации задержка перед запросом наименьшая. Побеждает получившая голоса большинства мастеров; она берёт слоты прежнего мастера и новую **эпоху конфигурации** (config epoch). Эпохи разрешают конфликты: при расхождении слотов побеждает узел с большей эпохой. Реплика, оторванная от мастера дольше, чем `cluster-node-timeout × cluster-replica-validity-factor`, в выборах не участвует.

**Миграция реплик.** Если у какого-то мастера реплик нет, а у другого больше `cluster-migration-barrier`, избыточная реплика переезжает к осиротевшему мастеру (`cluster-allow-replica-migration`).

**Файл `nodes.conf`.** Узел сохраняет таблицу узлов, слотов и эпох в `cluster-config-file` и перечитывает при перезапуске; поэтому вернувшийся узел знает свою роль.

**Pub/Sub в кластере.** Обычный `PUBLISH` рассылается по шине всем узлам, а шардированный (`SPUBLISH`, [модуль 08](../08-pubsub-and-streams/overview.ru.md)) остаётся внутри шарда слота канала.

**Атомарный перенос слотов (8.4+).** Узел-получатель командой `CLUSTER MIGRATION IMPORT` запускает задачу переноса; `CLUSTER MIGRATION STATUS ALL` показывает её поля: `phase` (в запуске: `incremental`), `snapshot_progress_perc` и `incremental_progress_perc` (прогресс передачи снимка слотов и догона изменений), `incremental_lag_bytes`, `write_pause_ms`, `state`, `retries`. Параметры `cluster-slot-migration-write-pause-timeout` и `cluster-slot-migration-handoff-max-lag-bytes` ограничивают паузу записи и допустимый хвост при передаче слота новому владельцу.

> ⚠️ Проверить: точная последовательность фаз атомарного переноса (снимок, догон, пауза записи, переключение) и смысл параметров `handoff-max-lag-bytes` и `write-pause-timeout` описаны по названиям полей `STATUS` и параметров, а не по документации; сверьте с описанием `CLUSTER MIGRATION` перед использованием в эксплуатации.

## Подвохи

### 1. Узел не стартует из-за порта шины кластера

В Redis 8.12 `cluster-bus-port-protected-mode` включён по умолчанию. Узел с `cluster-enabled yes`, у которого нет `tls-cluster yes`, не запускается:

```text
*** FATAL CONFIG FILE ERROR (Redis 8.12.2) ***
cluster-bus-port-protected-mode is enabled but tls-cluster is disabled, which leaves the cluster bus port of this node unauthenticated: any host able to reach the port can join the cluster and speak the cluster protocol, and threaten the whole cluster. Either set 'tls-cluster yes', which makes every cluster bus peer present a certificate verified against your CA, or set 'cluster-bus-port-protected-mode no' to acknowledge that the cluster bus port is reachable by trusted hosts only, for instance because a firewall blocks it.
```

Включайте TLS на шине либо, в доверенной сети, явно подтверждайте `cluster-bus-port-protected-mode no`.

### 2. Все ключи многоключевой команды должны быть в одном слоте

Это относится не только к `MSET`, но и к `WATCH`, `EVAL` и транзакциям:

```text
> MSET a 1 b 2
(error) CROSSSLOT Keys in request don't hash to the same slot
> WATCH a b
(error) CROSSSLOT Keys in request don't hash to the same slot
> EVAL "return 1" 2 a b
(error) CROSSSLOT Keys in request don't hash to the same slot
```

С общим хеш-тегом те же команды проходят: `MSET {u}.a 1 {u}.b 2` — `OK`.

### 3. `MOVED` и `ASK` — разные вещи

`MOVED` обновляет карту слотов, `ASK` — нет. Клиент, превративший `ASK` в постоянное правило, будет посылать запросы не тому узлу после завершения переноса, а получатель без `ASKING` ответит `MOVED` обратно:

```text
> GET bar                    (получатель без ASKING)
(error) MOVED 5061 10.77.0.21:6379
```

### 4. Потеря слота останавливает кластер целиком

При `cluster-require-full-coverage yes` потеря одного шарда превращает **весь** кластер в `cluster_state:fail`, и даже ключи живых слотов отвечают `CLUSTERDOWN`:

```text
cluster_state:fail
cluster_slots_ok:10923
cluster_slots_fail:5461
> GET bar
(error) CLUSTERDOWN The cluster is down
```

### 5. Без полного покрытия клиента отправляют на мёртвый узел

С `cluster-require-full-coverage no` живые слоты работают, но запрос к ключу потерянного шарда получает `MOVED` на недоступный узел, и клиент повисает в попытках соединиться.

### 6. `KEYS`, `DBSIZE`, `FLUSHALL` и `SCAN` действуют на один узел

`DBSIZE` вернёт число ключей узла, к которому вы подключены. Для всех узлов — `redis-cli --cluster call` (в запуске у разных узлов 8, 9, 10 и 10 ключей) или клиентская обёртка.

### 7. Чтение с реплики без `READONLY` перенаправляется

```text
> GET foo                    (на реплике)
(error) MOVED 12182 10.77.0.23:6379
```

Только после `READONLY` реплика отвечает на чтения своих слотов; запись она перенаправляет всегда.

### 8. Хеш-тег — не бесплатно

Тег `{all}` для всех ключей даёт один слот и один узел под нагрузкой. Слот делится только целиком, поэтому «горячий» слот не решить добавлением узлов.

### 9. Только база 0

```text
> SELECT 1
(error) ERR SELECT is not allowed in cluster mode
```

Разделяйте данные префиксами ключей, а не базами.

## Компромиссы и альтернативы

| | Репликация + Sentinel | Cluster | Шардирование на клиенте | Прокси над узлами |
|---|---|---|---|---|
| Масштабирование записи и объёма | нет | да | да | да |
| Автоматический failover | да (Sentinel) | да, встроенный | нет | зависит от прокси |
| Многоключевые операции | любые | только в одном слоте | только на одном узле | зависит от прокси |
| Перераспределение данных | нет | слоты, онлайн | ручное, обычно с простоем | зависит от прокси |
| Сложность | средняя | высокая | высокая у приложения | средняя |

Cluster — стандартный путь горизонтального масштабирования Redis; он требует проектировать ключи заранее. Для данных, помещающихся в один узел, проще и надёжнее [репликация с Sentinel](../09-replication-and-sentinel/overview.ru.md).

## Вопросы с собеседований

<details><summary>1. Как Redis Cluster распределяет ключи?</summary>

Пространство делится на 16384 слота; слот ключа — `CRC16(ключ) mod 16384`. Каждый слот принадлежит ровно одному мастеру; при хешировании учитывается хеш-тег `{...}`.

</details>

<details><summary>2. Чем `MOVED` отличается от `ASK`?</summary>

`MOVED` — слот постоянно у другого узла, клиент обновляет карту. `ASK` — слот переезжает сейчас; ключа здесь уже нет; один запрос нужно отправить получателю с предварительным `ASKING`, карту не меняют.

</details>

<details><summary>3. Зачем нужны хеш-теги?</summary>

Чтобы положить связанные ключи в один слот: только так работают многоключевые команды, транзакции и скрипты. Тег по сущности (`{user:1}`) сохраняет равномерность; общий тег (`{all}`) сводит нагрузку на один узел.

</details>

<details><summary>4. Что такое `CROSSSLOT`?</summary>

Ошибка многоключевой команды, ключи которой в разных слотах.

</details>

<details><summary>5. Как кластер обнаруживает отказ мастера?</summary>

Узел без ответа дольше `cluster-node-timeout` помечается `PFAIL`; когда большинство мастеров согласно, что он недоступен, он получает `FAIL`, после чего реплики запрашивают голоса мастеров.

</details>

<details><summary>6. Почему нужно не меньше трёх мастеров?</summary>

Отказ определяет и реплику выбирает большинство мастеров. С двумя мастерами после отказа одного большинства нет.

</details>

<details><summary>7. Что будет, если потерян шард без реплик?</summary>

При `cluster-require-full-coverage yes` весь кластер недоступен (`CLUSTERDOWN`). При `no` живые слоты работают, а ключи потерянных слотов недоступны.

</details>

<details><summary>8. Как выполнить плановое переключение мастера?</summary>

`CLUSTER FAILOVER` на реплике: она и мастер договариваются без потери записей, роли меняются. `FORCE` и `TAKEOVER` — для аварий и с рисками.

</details>

<details><summary>9. Как добавить узел и перераспределить данные?</summary>

`redis-cli --cluster add-node`, затем `rebalance` или `reshard` переносят слоты; в 8.4+ можно применять атомарный `CLUSTER MIGRATION IMPORT`.

</details>

<details><summary>10. Что такое эпоха конфигурации?</summary>

Номер версии конфигурации слотов. При расхождении побеждает узел с большей эпохой; новая эпоха выдаётся при выборах реплики.

</details>

<details><summary>11. Можно ли читать с реплик в Cluster?</summary>

Да, после `READONLY` на соединении; данные могут отставать. Записи реплика перенаправляет на мастера.

</details>

<details><summary>12. Какие ограничения у Cluster по сравнению с одним узлом?</summary>

Многоключевые операции, транзакции и скрипты только в одном слоте; одна база данных; `KEYS` и `DBSIZE` действуют на один узел; нужен клиент с поддержкой кластера.

</details>

<details><summary>13. Почему узел 8.12 не запускается с `cluster-enabled yes`?</summary>

`cluster-bus-port-protected-mode` по умолчанию включён и требует `tls-cluster yes`; в доверенной сети его отключают явно.

</details>

## Шпаргалка

```text
redis-cli --cluster create host:port... --cluster-replicas 1 | check | fix | reshard | rebalance | add-node | del-node | call
CLUSTER INFO | NODES | SHARDS | KEYSLOT k | COUNTKEYSINSLOT s | GETKEYSINSLOT s n | MYID
CLUSTER FAILOVER [FORCE|TAKEOVER]   (на реплике)     READONLY / READWRITE     ASKING
CLUSTER SETSLOT s IMPORTING id | MIGRATING id | NODE id     MIGRATE host port key db timeout [KEYS k...]
CLUSTER MIGRATION IMPORT start end [...] | STATUS [ID id|ALL] | CANCEL ID id|ALL      (8.4+)
хеш-тег: {tag}.rest     слот = CRC16(key) mod 16384     MOVED = постоянно, ASK = разово
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Дальше: [11 · Вероятностные и специальные типы](../11-probabilistic-and-special-types/overview.ru.md).
- [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md); [13 · Производительность и память](../13-performance-and-memory/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md).
- [Репликация и партиционирование в системном дизайне](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md).

## Источники

- [Redis cluster specification](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/)
- [Scale with Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/management/scaling/)
- [`CLUSTER MIGRATION`](https://redis.io/docs/latest/commands/cluster-migration/), [`CLUSTER FAILOVER`](https://redis.io/docs/latest/commands/cluster-failover/)
- Вывод `COMMAND DOCS`, `CONFIG GET cluster-*` и запуски на Redis 8.12.2
