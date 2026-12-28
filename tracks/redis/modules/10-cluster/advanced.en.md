---
title: "Redis Cluster: advanced"
lang: en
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

# Redis Cluster: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) and redis-py 8.2.0 in a cluster of six nodes (later seven) in a Docker network; the addresses in your outputs will differ.

## The redis-py client

In redis-py the cluster client is `redis.cluster.RedisCluster`. One node is enough for it: it finds the others itself and builds the slot map.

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

The client computes the slot and goes straight to the right node, and on `MOVED` it updates the map. Operations on keys of one slot work as usual, while the client rejects ones across different slots by itself, before sending:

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

A pipeline works in a cluster for commands over keys of one slot (in the run: `[True, 4]`). Scripts also need one slot for all the keys in `KEYS`:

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

`scan_iter` of `RedisCluster` walks the nodes and collects keys from all masters; commands like `KEYS`, `DBSIZE`, `FLUSHALL` and `SCAN` in a bare `redis-cli` act on **one** node. To run a command on all of them `redis-cli` has `--cluster call`:

```text
$ redis-cli --cluster call 10.77.0.21:6379 DBSIZE
>>> Calling DBSIZE
10.77.0.21:6379: 9
10.77.0.26:6379: 8
10.77.0.23:6379: 10
...
```

## Reading from replicas

By default a replica node redirects reads too (`MOVED`) to the master. A client can allow reads from a replica with the `READONLY` command on the connection:

```text
> GET foo                (on replica 10.77.0.24 of the shard with slots 10923–16383)
(error) MOVED 12182 10.77.0.23:6379
> READONLY
OK
> GET foo
"42"
> SET foo 1
(error) MOVED 12182 10.77.0.23:6379
```

After `READONLY` the replica answers reads of its own slots, but still redirects writes to the master. Reads from replicas can return stale data, as in ordinary replication. In redis-py you enable this with a load-balancing strategy:

```python
from redis.cluster import LoadBalancingStrategy
rr = RedisCluster(startup_nodes=[ClusterNode("10.77.0.21", 6379)], decode_responses=True,
                  load_balancing_strategy=LoadBalancingStrategy.ROUND_ROBIN)
rr.set("foo", "x"); print("replica-balanced read:", rr.get("foo"))
```

```text
replica-balanced read: x
```

The former `read_from_replicas=True` parameter is deprecated in redis-py 8.2 (a `DeprecationWarning`): use `load_balancing_strategy`.

## Adding a node and rebalancing

A new node is started like the others and joined with `add-node`:

```text
$ redis-cli --cluster add-node 10.77.0.27:6379 10.77.0.21:6379
...
[OK] New node added correctly.
```

It becomes a master **without slots**: it has no data until slots are moved. `rebalance` spreads slots evenly:

```text
$ redis-cli --cluster rebalance 10.77.0.21:6379 --cluster-use-empty-masters
>>> Rebalancing across 4 nodes. Total weight = 4.00
Moving 1367 slots from 10.77.0.26:6379 to 10.77.0.27:6379
Moving 1365 slots from 10.77.0.23:6379 to 10.77.0.27:6379
Moving 1364 slots from 10.77.0.21:6379 to 10.77.0.27:6379
```

The result (`redis-cli --cluster check`): 4096 slots on each of the four masters, all 16384 slots covered, the keys available at their new places:

```text
10.77.0.21:6379 -> 8 keys | 4096 slots | 1 slaves.
10.77.0.26:6379 -> 8 keys | 4096 slots | 1 slaves.
10.77.0.23:6379 -> 7 keys | 4096 slots | 1 slaves.
10.77.0.27:6379 -> 15 keys | 4096 slots | 0 slaves.
```

To give the new master a replica, add one more node with the `--cluster-slave` flag (`--cluster-master-id` names the master). A node is removed with `redis-cli --cluster del-node`, after first moving its slots away (`reshard`).

## Moving a slot and `ASK`

Moving a slot between live nodes goes key by key, and while the slot is moving, some of its keys are already on the new node and some still on the old one. A second redirect, `ASK`, exists for this. By hand it looks like this (slot `5061` with the key `bar` moves from node 21 to node 22):

```text
# on the destination node
> CLUSTER SETSLOT 5061 IMPORTING <id of node 21>
# on the source node
> CLUSTER SETSLOT 5061 MIGRATING <id of node 22>
> MIGRATE 10.77.0.22 6379 bar 0 5000
OK
> GET bar                    (on the source node: the key already left)
(error) ASK 5061 10.77.0.22:6379
> GET {bar}1                 (this key is still here)
"x"
```

`ASK` says: "the key is not here, ask the destination node, **but only for this request**". You must ask with a preceding `ASKING`, otherwise the destination rejects the request, since the slot is not yet its own:

```text
> GET bar                    (on the destination node, without ASKING)
(error) MOVED 5061 10.77.0.21:6379
> ASKING
OK
> GET bar
"v"
```

Once all keys are moved, the migration is finished by assigning the slot to the new owner on both nodes, and `ASK` gives way to `MOVED`:

```text
> CLUSTER SETSLOT 5061 NODE <id of node 22>
> GET bar
(error) MOVED 5061 10.77.0.22:6379
```

The difference: **`MOVED` is permanent** (the client updates its map), **`ASK` is one-off** (the map is not changed). `redis-cli --cluster reshard` and `rebalance` perform these steps automatically.

## Atomic slot migration (Redis 8.4+)

Key-by-key migration with `ASK` is brittle: multi-key operations on a slot's keys at the moment of the move may fail, and big keys block a node. Redis 8.4 added **atomic slot migration**: the destination node pulls the slots from the owner itself with `CLUSTER MIGRATION IMPORT`, and the slot is switched over whole at the end.

```text
> CLUSTER MIGRATION IMPORT 0 100          (on the destination node; a slot range)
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

The `STATUS` output lists migration tasks: the ID, the slot range, the source and destination, the state (`completed`), the phase (`snapshot` — transferring existing data, `incremental` — catching up on changes), the progress and the write pause. The command `CLUSTER MIGRATION CANCEL ID task` or `CANCEL ALL` cancels a migration. The slot changes owner whole at the end of the migration, and clients learn of it through the ordinary `MOVED`.

## Failure and recovery

A former master that returns after a replica took over accepts the new master as its master and becomes its replica. The failure detection time is set by `cluster-node-timeout` (default 15000 ms; 3000 in the checks). In the run with 3000: suspicion `fail?` after ~3 seconds, confirmation `fail` after ~4, and the replica's master role after ~5.

```text
$ docker start learn-redis-c2
10.77.0.26:6379 master
10.77.0.22:6379 slave 2e7ddb04...
```

For planned work a master can be handed to its replica without losing writes with `CLUSTER FAILOVER`, run **on the replica**:

```text
> ROLE                     (on the replica)
1) "slave"
> CLUSTER FAILOVER
OK
> ROLE
1) "master"
```

The roles swapped: the replica became the master, the former master its replica. The modes: by default the master and replica coordinate and lose no writes; `FORCE` — without the master's consent; `TAKEOVER` — without the consent of the other masters (dangerous: a conflict is possible in a network partition).

### Losing slots

If a whole shard disappears and `cluster-require-full-coverage yes` (the default), the entire cluster answers `CLUSTERDOWN The cluster is down`, even for keys of live slots. By turning the parameter off you can keep the slots of the live shards working:

```text
> CONFIG SET cluster-require-full-coverage no
OK
> CLUSTER INFO
cluster_state:ok
> GET foo                  (a slot of the lost shard)
(error) MOVED 12182 10.77.0.23:6379
```

Requests to live slots work, while keys of the lost shard send the client to an unreachable node. The choice between "all or nothing" and partial operation depends on the application.

## Best practices

- At least **three masters** and a replica for each, replicas on other hosts.
- Hash tags per entity (`{order:42}`), not per application.
- Do not count on multi-key operations across slots; design keys in advance.
- Use a cluster client and update the node map on `MOVED`.
- For moving slots in 8.4+ prefer `CLUSTER MIGRATION`.
- Planned work goes through `CLUSTER FAILOVER`.
- Monitor `cluster_state`, `cluster_slots_fail` and `cluster_known_nodes`.

## Common mistakes

- ❌ Using a client without cluster support → ✅ `RedisCluster` or `-c`.
- ❌ `KEYS *` in a cluster → ✅ the client's `scan_iter` or `--cluster call`.
- ❌ Expecting a new node to get data at once → ✅ move slots (`rebalance`).
- ❌ `CLUSTER FAILOVER TAKEOVER` in an ordinary situation → ✅ by default without `FORCE` and `TAKEOVER`.
- ❌ Treating `ASK` as permanent → ✅ after `ASK` you do not update the slot map, after `MOVED` you do.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md).

## Sources

- [Scale with Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/management/scaling/)
- [Redis cluster specification](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/)
- [`CLUSTER MIGRATION`](https://redis.io/docs/latest/commands/cluster-migration/), [`CLUSTER FAILOVER`](https://redis.io/docs/latest/commands/cluster-failover/), [`CLUSTER SETSLOT`](https://redis.io/docs/latest/commands/cluster-setslot/), [`READONLY`](https://redis.io/docs/latest/commands/readonly/)
- [redis-py: cluster](https://redis.readthedocs.io/en/stable/clustering.html)
