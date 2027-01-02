---
title: "Practicum: Query plans"
lang: en
track: mongodb
kind: module
doc: practice
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: Query plans

🌐 [Русский](practice.ru.md) · **English**

A query plan is read from the bottom up, a slow query is found with the profiler and fixed.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and a bash terminal (Git Bash on Windows) are needed. The server is a replica set of one node. The `m` function passes commands to the `mongosh` shell and removes its prompt, so only the result is seen. The same can be typed by hand: `docker exec -it mongo-practice mongosh shop`.

```bash
docker run -d --name mongo-practice mongo:8 --replSet rs0 --bind_ip_all >/dev/null
m() { docker exec -i mongo-practice mongosh --quiet shop | sed -E 's/^(([a-z0-9]+ \[[^]]*\] )?[a-z]+> |\.\.\. ?|\| )+//' | sed '/^$/d'; }
until docker exec mongo-practice mongosh --quiet --eval 'db.version()' 2>/dev/null; do sleep 1; done
docker exec mongo-practice mongosh --quiet --eval 'rs.initiate({_id: "rs0", members: [{_id: 0, host: "localhost:27017"}]}).ok'
until docker exec mongo-practice mongosh --quiet --eval 'db.hello().isWritablePrimary' | grep true; do sleep 1; done
```

```text
8.3.18
1
true
```

```bash
m <<'EOT'
db.orders.insertMany(Array.from({ length: 50000 }, (_, i) => ({ _id: i, customer: i % 500, status: i % 97 ? "done" : "open", city: ["Riga", "Oslo", "Bern"][i % 3], total: i % 777 }))).acknowledged
EOT
```

```text
true
```

## Part 1. Reading a plan

```bash
m <<'EOT'
e = db.orders.find({ customer: 100, status: "open" }).explain("executionStats"); e.queryPlanner.winningPlan.stage
({ found: e.executionStats.nReturned, keys: e.executionStats.totalKeysExamined, docs: e.executionStats.totalDocsExamined })
EOT
```

```text
COLLSCAN
{ found: 1, keys: 0, docs: 50000 }
```

**Check:** `COLLSCAN` read all 50,000 documents. Compare `docs` and `found`: the closer the numbers, the less wasted work.

## Part 2. Candidates

```bash
m <<'EOT'
db.orders.createIndexes([{ customer: 1 }, { status: 1 }])
e = db.orders.find({ customer: 100, status: "open" }).explain("executionStats"); e.queryPlanner.rejectedPlans.length
JSON.stringify(e.queryPlanner.winningPlan).match(/"indexName":"[^"]*"/)[0]
({ found: e.executionStats.nReturned, docs: e.executionStats.totalDocsExamined })
db.orders.createIndex({ customer: 1, status: 1 })
e = db.orders.find({ customer: 100, status: "open" }).explain("executionStats"); ({ found: e.executionStats.nReturned, docs: e.executionStats.totalDocsExamined })
EOT
```

```text
[ 'customer_1', 'status_1' ]
1
"indexName":"customer_1"
{ found: 1, docs: 100 }
customer_1_status_1
{ found: 1, docs: 1 }
```

The server tries the suitable indexes and keeps the one that gave results faster.

## Part 3. A regular expression

```bash
m <<'EOT'
db.orders.createIndex({ city: 1 })
k = f => db.orders.find(f, { _id: 0, city: 1 }).explain("executionStats").executionStats.totalKeysExamined; k({ city: /^Ri/ })
k({ city: /ga$/ })
EOT
```

```text
city_1
16667
50000
```

**Check:** with the beginning of the string a third of the keys was read, without it all of them.

## Part 4. Finding a slow query

```bash
m <<'EOT'
db.setProfilingLevel(1, { slowms: 0 }).ok
db.orders.find({ total: 5 }).itcount()
db.orders.find({ customer: 3 }).itcount()
db.setProfilingLevel(0).ok
db.system.profile.find({ ns: "shop.orders", op: "query" }, { _id: 0, "command.filter": 1, planSummary: 1, docsExamined: 1, nreturned: 1 }).sort({ docsExamined: -1 })
EOT
```

```text
1
65
100
1
[
  {
    command: { filter: { total: 5 } },
    docsExamined: 50000,
    nreturned: 65,
    planSummary: 'COLLSCAN'
  },
  {
    command: { filter: { customer: 3 } },
    docsExamined: 100,
    nreturned: 100,
    planSummary: 'IXSCAN { customer: 1 }'
  }
]
```

**Check:** the first in the list is the query by `total` with no index.

> ⚠️ Verify: `slowms: 0` records every query and loads the server: on a working system set a threshold such as 100 ms.

## Part 5. Unneeded indexes

```bash
m <<'EOT'
db.orders.aggregate([{ $indexStats: {} }, { $project: { _id: 0, name: 1, ops: "$accesses.ops" } }, { $sort: { ops: 1, name: 1 } }])
EOT
```

```text
[
  { name: '_id_', ops: Long('0') },
  { name: 'city_1', ops: Long('0') },
  { name: 'customer_1_status_1', ops: Long('0') },
  { name: 'status_1', ops: Long('0') },
  { name: 'customer_1', ops: Long('1') }
]
```

The `customer_1` index repeats the beginning of `customer_1_status_1`, so it can be dropped.

## Cleaning up

```bash
docker rm -f -v mongo-practice
```

```text
mongo-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
