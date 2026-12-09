---
title: "Quiz: replication and Sentinel"
lang: en
track: redis
kind: module
doc: quiz
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, sentinel, failover]
status: draft
updated: 2026-12-09
---

# Quiz: replication and Sentinel

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The label shows the question's level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens on `SET x 1` on a replica with default settings?

- A) The write succeeds and reaches the master
- B) A `READONLY` error
- C) The write succeeds only on the replica
- D) The replica switches to master

<details><summary>Answer</summary>

**B.** `replica-read-only yes` is the default. Option C is true for `replica-read-only no`, but such a write is local and vanishes on synchronization.
→ [Basic theory](basics.en.md#a-read-only-replica)

</details>

## 2. 🟢 Is Redis replication synchronous or asynchronous?

- A) Synchronous: the master waits for all replicas
- B) Asynchronous: the master replies to the client without waiting for replicas
- C) Synchronous only for `WAIT`
- D) Depends on `appendfsync`

<details><summary>Answer</summary>

**B.** That is why the latest writes may be lost in a crash. `WAIT` does not change the mode, it only reports how many replicas acknowledged.
→ [Basic theory](basics.en.md#replication-is-asynchronous)

</details>

## 3. 🟢 What does the number `151` in a replica's `ROLE` mean?

- A) The port number
- B) The replication offset: how many bytes of the stream the replica has received
- C) The number of keys
- D) Seconds of lag

<details><summary>Answer</summary>

**B.** If it equals the master's offset, the replica has caught up.
→ [Basic theory](basics.en.md#what-you-see-on-the-master-and-the-replica)

</details>

## 4. 🟢 A replica lost its link to the master for a minute. How does it catch up?

- A) Only by a full synchronization
- B) By a partial synchronization from the replication backlog, if the needed stretch is still in it
- C) The data is lost forever
- D) The master restarts itself

<details><summary>Answer</summary>

**B.** If the replica fell behind by more than the backlog holds, a full synchronization remains.
→ [Basic theory](basics.en.md#full-and-partial-synchronization)

</details>

## 5. 🟢 What does Sentinel do when the master fails?

- A) Only sends a notification
- B) Picks a replica, promotes it, reconfigures the others and tells clients the address
- C) Redistributes slots
- D) Copies data to disk

<details><summary>Answer</summary>

**B.** Slots belong to Cluster. Notification is only one of Sentinel's functions.
→ [Basic theory](basics.en.md#sentinel-automatic-failover)

</details>

## 6. 🟡 `WAIT 2 500` returned `0`. What does it mean?

- A) The write was cancelled
- B) No replica acknowledged the previous writes within 500 ms; on the master the write stays applied
- C) There are no replicas in the configuration
- D) The master died

<details><summary>Answer</summary>

**B.** `WAIT` does not roll back the write. The client decides whether to retry it.
→ [Advanced theory](advanced.en.md#wait-and-protection-against-lost-writes)

</details>

## 7. 🟡 What does `min-replicas-to-write 2` do when only one replica is alive?

- A) Nothing
- B) The master rejects writes with a `NOREPLICAS` error
- C) The master becomes a replica
- D) The write goes to disk

<details><summary>Answer</summary>

**B.** This narrows the data-loss window: an isolated master does not accept writes nobody will receive.
→ [Advanced theory](advanced.en.md#wait-and-protection-against-lost-writes)

</details>

## 8. 🟡 How does `FAILOVER TO host port` differ from stopping the master and letting Sentinel react?

- A) No difference
- B) It is a planned switchover: the master waits for the target replica to catch up and hands the role over without losing writes
- C) It deletes the master's data
- D) It works only on a replica

<details><summary>Answer</summary>

**B.** The command runs on the master; on a replica it replies `FAILOVER is not valid when server is a replica`.
→ [Advanced theory](advanced.en.md#planned-switchover-failover)

</details>

## 9. 🟡 Which statements about replication chains are true? (several)

- A) A replica can have replicas of its own
- B) This reduces the master's load
- C) A chain is impossible
- D) After the middle replica is promoted, the replica attached to it can continue without a full synchronization

<details><summary>Answer</summary>

**A, B, D.** Thanks to PSYNC2 the new master remembers the previous replication ID.
→ [Advanced theory](advanced.en.md#chains-and-promoting-a-replica)

</details>

## 10. 🟡 What does the quorum set in `sentinel monitor mymaster ip 6379 2`?

- A) The number of replicas
- B) The number of Sentinels that must agree the master is unreachable
- C) The number of votes needed to win an election
- D) A timeout

<details><summary>Answer</summary>

**B.** The failover itself also needs the majority of votes of all Sentinels.
→ [Advanced theory](advanced.en.md#configuring-sentinel)

</details>

## 11. 🔴 An orchestrator restarted a master with neither RDB nor AOF faster than Sentinel declared it unreachable. What happens to the data?

- A) The replicas keep the data and give it back to the master
- B) The master comes back empty and the replicas copy the empty dataset
- C) Sentinel restores the data from logs
- D) The master loads the data from a replica on its own

<details><summary>Answer</summary>

**B.** Enable persistence or disable auto-restart of the master.
→ [Expert theory](expert.en.md#2-a-master-without-persistence-and-auto-restart)

</details>

## 12. 🔴 Sentinel with `resolve-hostnames yes` did not run a failover although the replicas are alive. The log repeats `+tilt` and `Failed to resolve hostname`. What is the cause?

- A) Replicas with priority 0
- B) Resolving the stopped master's name blocks Sentinel's event loop, and it keeps entering TILT
- C) The quorum is not met
- D) Persistence is enabled

<details><summary>Answer</summary>

**B.** Docker removes a dead container's name from DNS, and Sentinel resolves names synchronously. Use IP addresses or a stable name service.
→ [Expert theory](expert.en.md#1-a-hostname-stalls-sentinel)

</details>
