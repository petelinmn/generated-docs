---
title: "Quiz: Redis Cluster"
lang: en
track: redis
kind: module
doc: quiz
slug: 10-cluster
part: 2
tags: [redis, cluster, sharding, hash-slots]
status: draft
updated: 2026-12-09
---

# Quiz: Redis Cluster

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The label shows the question's level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How is it decided which node stores a key?

- A) By the key name alphabetically
- B) Slot = `CRC16(key) mod 16384`, and each slot belongs to one master
- C) Randomly on write
- D) By creation time

<details><summary>Answer</summary>

**B.** A key's slot is computed deterministically, and the cluster stores the distribution of slots among masters.
→ [Basic theory](basics.en.md#slots-and-keys)

</details>

## 2. 🟢 A client sent `SET foo 1` to the wrong node. What is returned?

- A) The node forwards the request itself
- B) `MOVED 12182 address`: the slot belongs to another node
- C) `OK`, and the data is lost
- D) `CROSSSLOT`

<details><summary>Answer</summary>

**B.** A node does not proxy requests, it suggests the address. A cluster client remembers and updates the slot map.
→ [Basic theory](basics.en.md#the-moved-redirect)

</details>

## 3. 🟢 Why does `MSET a 1 b 2` fail in a cluster while `MSET {u}.a 1 {u}.b 2` does not?

- A) `MSET` is forbidden in a cluster
- B) The keys `a` and `b` are in different slots, while `{u}.a` and `{u}.b` are in one (a hash tag)
- C) Braces enable transaction mode
- D) It is about key length

<details><summary>Answer</summary>

**B.** A multi-key command needs one slot; the hash tag `{u}` makes only `u` hashed.
→ [Basic theory](basics.en.md#several-keys-and-hash-tags)

</details>

## 4. 🟢 How many masters does Redis Cluster need at minimum, and why?

- A) One
- B) Two
- C) Three: failure is determined and a replica elected by a majority of masters
- D) Six

<details><summary>Answer</summary>

**C.** With two masters there is no majority when one fails.
→ [Basic theory](basics.en.md#how-to-create-a-cluster)

</details>

## 5. 🟢 What happens on `SELECT 1` in a cluster?

- A) Database 1 is selected
- B) An error: only database 0 exists in a cluster
- C) A new database is created
- D) Nothing

<details><summary>Answer</summary>

**B.** `ERR SELECT is not allowed in cluster mode`; separate data with prefixes.
→ [Basic theory](basics.en.md#several-keys-and-hash-tags)

</details>

## 6. 🟡 What does `READONLY` do on a connection to a replica?

- A) Forbids all commands
- B) Allows the replica to answer reads of its own slots; writes are still redirected
- C) Enables writes on the replica
- D) Turns the replica into a master

<details><summary>Answer</summary>

**B.** Without `READONLY` the replica answers reads with `MOVED`. You can read from it, remembering the lag.
→ [Advanced theory](advanced.en.md#reading-from-replicas)

</details>

## 7. 🟡 How does `ASK` differ from `MOVED`?

- A) It does not
- B) `ASK` is a one-off pointer while a slot is moving (after `ASKING`), the map is not updated; `MOVED` is permanent, the map is updated
- C) `ASK` is permanent, `MOVED` is one-off
- D) `ASK` arrives on a master's failure

<details><summary>Answer</summary>

**B.** After the migration finishes the source answers `MOVED`.
→ [Advanced theory](advanced.en.md#moving-a-slot-and-ask)

</details>

## 8. 🟡 You added a node with `add-node`. What about data?

- A) It appears on the new node at once
- B) The node is a master without slots until `rebalance`/`reshard` runs
- C) The node becomes a replica of the first master
- D) The cluster restarts

<details><summary>Answer</summary>

**B.** Data arrives together with slots. A replica for the new master must be added separately.
→ [Advanced theory](advanced.en.md#adding-a-node-and-rebalancing)

</details>

## 9. 🟡 How does atomic slot migration (8.4+) differ from key-by-key migration?

- A) It does not
- B) The destination pulls slots itself with `CLUSTER MIGRATION IMPORT`, and the slot is switched over whole at the end
- C) It deletes data
- D) It works only on replicas

<details><summary>Answer</summary>

**B.** Progress is visible in `CLUSTER MIGRATION STATUS`. Key-by-key migration goes through `MIGRATE` and `ASK`.
→ [Advanced theory](advanced.en.md#atomic-slot-migration-redis-84)

</details>

## 10. 🟡 Which statements about a manual `CLUSTER FAILOVER` are true? (several)

- A) It is run on the replica
- B) With no parameters the master and replica coordinate and lose no writes
- C) `TAKEOVER` is safe in a network partition
- D) Afterwards the roles of replica and master swap

<details><summary>Answer</summary>

**A, B, D.** `TAKEOVER` bypasses the masters' consent and is dangerous in a network partition.
→ [Advanced theory](advanced.en.md#failure-and-recovery)

</details>

## 11. 🔴 A whole shard disappeared (master and replica), `cluster-require-full-coverage yes`. What about requests for keys of live shards?

- A) They work
- B) Still `CLUSTERDOWN The cluster is down`
- C) They are redirected to replicas
- D) They block without a reply

<details><summary>Answer</summary>

**B.** The cluster goes into the `fail` state. With `cluster-require-full-coverage no` live slots work, but keys of the lost ones send clients to an unreachable node.
→ [Expert theory](expert.en.md#4-losing-a-slot-stops-the-whole-cluster)

</details>

## 12. 🔴 A Redis 8.12 node with `cluster-enabled yes` crashes at startup with an error about `cluster-bus-port-protected-mode`. What to do?

- A) Nothing, it is a bug
- B) Enable `tls-cluster yes` or, in a closed network, explicitly set `cluster-bus-port-protected-mode no`
- C) Increase `cluster-node-timeout`
- D) Delete `nodes.conf`

<details><summary>Answer</summary>

**B.** Otherwise the cluster bus port would remain unauthenticated.
→ [Expert theory](expert.en.md#1-a-node-does-not-start-because-of-the-cluster-bus-port)

</details>
