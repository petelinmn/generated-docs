---
title: "Microservices anti-patterns: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Microservices anti-patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Every anti-pattern in this module is someone's real failure. It is useful to know them in advance: most repeat. By the end the reader can:

- recognise a distributed monolith by concrete signs;
- assess the price of splitting services;
- explain why chattiness and call chains lower availability;
- tell a symptom from a cause.

The module relies on the definition of microservices ([01 · What microservices are](../01-what-are-microservices/overview.en.md)), boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)), data ([04 · Data in microservices](../04-data-management/overview.en.md)) and organisation ([16 · Organization and ownership](../16-organization/overview.en.md)).

## The distributed monolith

The main anti-pattern: the system is split into services over the network, but the services **cannot be deployed independently**: they share a database, have cyclic dependencies or a common release. The result is a monolith with the costs of a network.

```python
# Distributed monolith detector: a dependency cycle or a shared database means services deploy together.
deps = {"orders": {"payment", "stock"}, "payment": {"customers"}, "customers": {"orders"}, "stock": set()}
shared_db = {"orders": "db1", "payment": "db1", "stock": "db2", "customers": "db3"}

def cycles(deps):
    found = set()
    def dfs(node, path):
        for nxt in deps.get(node, ()):
            if nxt in path:
                cyc = path[path.index(nxt):] + [nxt]
                found.add(tuple(cyc))
            else:
                dfs(nxt, path + [nxt])
    for n in deps:
        dfs(n, [n])
    return {tuple(sorted(set(c))) for c in found}

print("cycles:", [" ".join(c) for c in cycles(deps)])
by_db = {}
for svc, db in shared_db.items():
    by_db.setdefault(db, []).append(svc)
print("shared databases:", {db: s for db, s in by_db.items() if len(s) > 1})
```

Output:

```text
cycles: ['customers orders payment']
shared databases: {'db1': ['orders', 'payment']}
```

### Walkthrough

- A cycle `orders → payment → customers → orders` is found: one service cannot be released without the others because each depends on the rest.
- The `orders` and `payment` services use one database (`db1`): a schema change affects both and requires a coordinated release.
- Signs of a distributed monolith: coordinated releases, a shared data schema, dependency cycles. They are cured by revising boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)) and data ([04 · Data in microservices](../04-data-management/overview.en.md)), not by adding infrastructure.

## Chattiness

If a single scenario needs many small calls, latency and the probability of failure accumulate.

```python
# Chatty services: one screen needs many small calls; latency adds up and availability drops.
CALL_MS = 15          # assumed round-trip per call
AVAIL = 0.999         # availability of each service

def screen(calls_in_sequence, parallel_groups=1):
    latency = calls_in_sequence * CALL_MS / parallel_groups
    availability = AVAIL ** calls_in_sequence
    return latency, availability

for label, calls, groups in (("nano services, sequential", 12, 1), ("nano services, parallel", 12, 4), ("coarser services", 3, 1)):
    ms, av = screen(calls, groups)
    print(f"{label:27} calls={calls:2} latency={ms:5.1f} ms availability={av:.4%}")
```

Output:

```text
nano services, sequential   calls=12 latency=180.0 ms availability=98.8066%
nano services, parallel     calls=12 latency= 45.0 ms availability=98.8066%
coarser services            calls= 3 latency= 45.0 ms availability=99.7003%
```

### Walkthrough

- Twelve sequential calls give 180 ms of latency and 98.81 % availability (each dependency 99.9 %), as in the chain calculation of module [01 · What microservices are](../01-what-are-microservices/overview.en.md).
- Parallel calls (4 groups) bring the latency back to 45 ms, but availability stays the same: all 12 dependencies are still needed.
- Merging services to 3 calls improves both latency (45 ms) and availability (99.70 %). The latency per call is an assumption (15 ms): in a real system it is measured ([09 · Observability](../09-observability/overview.en.md)).
- Treatment: merge services that are always called together, use aggregation ([04 · Data in microservices](../04-data-management/overview.en.md)) or asynchronous data replication.

## Services that are too small

The extreme: a service per entity or function ("nanoservices"). Each service means deployment, observability, on-call, security and fixed resources.

```python
# Cost of splitting: the same useful work, split into more services, pays the fixed overhead more times.
OVERHEAD_MB = 150          # assumed per instance: runtime + sidecar + agents
USEFUL_MB = 2000           # memory the actual business logic needs in total
INSTANCES = 2              # replicas per service

for services in (5, 20, 100):
    overhead = services * INSTANCES * OVERHEAD_MB
    total = USEFUL_MB * INSTANCES + overhead
    print(f"{services:3} services: total {total / 1024:5.1f} GB, overhead share {overhead / total:4.0%}")
```

Output:

```text
  5 services: total   5.4 GB, overhead share  27%
 20 services: total   9.8 GB, overhead share  60%
100 services: total  33.2 GB, overhead share  88%
```

### Walkthrough

- The useful work (2 GB per replica) is the same. Five services spend 27 % of resources on fixed costs, twenty spend 60 %, a hundred 88 %.
- The overhead values (150 MB per instance) are conventional, but the pattern is general: the more services, the larger the share that goes into overhead.
- Besides resources, organisational costs grow: more interfaces, agreements and on-call duties ([16 · Organization and ownership](../16-organization/overview.en.md)).

## A catalogue of typical mistakes

| Anti-pattern | Sign | Treatment |
|---|---|---|
| distributed monolith | coordinated releases, shared schema, cycles | revise boundaries and data |
| nanoservices | many services, little logic, chattiness | merge by capability ([02 · Decomposition](../02-decomposition/overview.en.md)) |
| a shared database | a schema change needs several teams | database per service, events ([04 · Data in microservices](../04-data-management/overview.en.md)) |
| chains of synchronous calls | low availability, high latency tail | asynchrony, cache, merging ([03 · Service communication](../03-communication/overview.en.md)) |
| services without an owner | nobody is on call or updates | an owner and a catalogue ([16 · Organization and ownership](../16-organization/overview.en.md)) |
| a shared library with business logic | updating it needs a release of all | libraries only for technical tasks |
| moving "by fashion" | the problem being solved is not named | state a goal and metrics ([01 · What microservices are](../01-what-are-microservices/overview.en.md)) |
| no observability | the cause of a failure cannot be found | logs, metrics, tracing ([09 · Observability](../09-observability/overview.en.md)) |

## A scenario: auditing a system for anti-patterns

A manager asks to assess whether the shop's system has turned into a distributed monolith. Let us run the audit step by step.

### Step 1. Asking the teams

We ask each team short questions:

- Can you release your service today without warning others?
- How many services did your last feature touch?
- Which services read or write your database?
- Who is on call for your service at night?

Answers "no", "four", "three services" and "we do not know" are warning signs.

### Step 2. Data from repositories and releases

From the release history we count the share of releases touching several services. From the change history we look for services that change together ([02 · Decomposition](../02-decomposition/overview.en.md)). If orders and payment change together in most cases, the boundary is probably drawn wrongly.

### Step 3. Data from traces

From traces ([09 · Observability](../09-observability/overview.en.md)) we look at how many calls a typical scenario has and how deep the chain is. A checkout scenario with fourteen calls and a chain of six services is a candidate for revision: the availability of a chain is the product of the availabilities of its links ([01 · What microservices are](../01-what-are-microservices/overview.en.md)).

### Step 4. Data from infrastructure

We check for shared databases, shared queues without an owner and shared libraries with business logic. We build a dependency graph and look for cycles. We count resources per service: many small services with little useful work are a sign of nanoservices.

### Step 5. Priorities

Not every problem found is worth fixing. Priority criteria:

| Criterion | Question |
|---|---|
| pain | how much the problem slows teams and harms users |
| frequency | how often it shows up |
| cost of the fix | how much revising boundaries and data costs |
| risk | whether it can be fixed gradually |

Expensive problems with little pain are postponed, cheap and painful ones are fixed at once.

### Step 6. A plan

For example: merge two nanoservices into one; replace a shared database with events and a data replica; extract the common functionality that creates a cycle; remove a shared business-logic library by turning it into a service.

### What not to do

Do not add infrastructure instead of fixing boundaries: a service mesh, extra caches and retries do not solve coupling. Do not rewrite everything at once: the revision goes in small steps with measurement of the result ([13 · Migration from a monolith](../13-migration/overview.en.md)). Do not look for the guilty: anti-patterns arise from reasonable decisions made under other conditions.

### How not to return to the problems

Fix the principles automatically: a dependency cycle check in the build, a ban on direct access to other services' databases, a limit on call chain length in architecture review, a regular review of joint release metrics. Control at the process level is more reliable than appeals to "remember the boundaries".

## A scenario: how to tell an anti-pattern from a reasonable compromise

Not every shared database and not every synchronous call is a mistake. An anti-pattern is defined not by appearance but by consequences. Let us see how to tell one from the other with examples from the shop.

### Example 1. Two services write to one table

It looks like a shared database. Let us check the consequences: can the table structure be changed without coordinating with the other team? Must the services be released together? Who is responsible for the write rules? If the answer to all questions is "no, approvals are needed", it is an anti-pattern. If the table belongs to one service and the second only reads its view fixed by a contract, it is an acceptable compromise for the duration of a migration.

### Example 2. A chain of four synchronous calls

Four alone is not a diagnosis. We look: what happens when the last link fails? Are there timeouts and fallback behaviour? What share of requests goes through this chain? A rare internal report can tolerate a chain, checkout cannot.

### Example 3. Many small services

Twenty services are not necessarily nanoservices. The sign of trouble is not the number but the ratio of useful work to overhead: every service requires a release, monitoring, on-call, a place in the documentation. If a service does almost nothing and always changes together with a neighbour, it should be merged.

### Diagnostic questions

| Question | Warning answer |
|---|---|
| can the service be released independently | no, it must be coordinated with several teams |
| who owns the data | several services write to one place |
| what happens when a dependency fails | this service fails too with no fallback behaviour |
| how many services does a typical change touch | more than two or three |
| can the service be tested separately | no, a full environment is needed |

### How to make the decision

One warning answer is a reason to look closer, several are a reason to plan a fix. The decision is recorded: what was found, how it harms, what a fix costs, when we return to the question. An acceptable compromise is recorded with a condition for review: this way it does not turn into a permanent problem unnoticed. A missing record is also a signal: if nobody remembers why it was done this way, most likely it is not a decision but an accumulated accident.

## When to use

| Situation | What to do |
|---|---|
| releases have to be coordinated | look for shared databases, cycles, shared libraries |
| a scenario needs a dozen calls | merge services or aggregate |
| more resources go to overhead than to useful work | merge small services |
| the team is small | consider a modular monolith |
| not suitable: treating boundaries with infrastructure | the problem remains |

Comparison of approaches:

| Criterion | A distributed monolith | A modular monolith | Well-made microservices |
|---|---|---|---|
| independent releases | no | no (one release) | yes |
| network costs | yes | no | yes |
| operational complexity | high | low | high |
| benefit | none | simplicity | team independence |

## Try it yourself

1. In the chattiness model raise each dependency's availability to 99.99 %. What is the availability of 12 calls?
2. In the distributed monolith model remove the `customers → orders` dependency. What does the cycle check show?
3. In the cost model set one replica instead of two. Does the overhead share change?

<details><summary>Answers</summary>

1. 99.88 %: with 12 dependencies losses accumulate, although less than at 99.9 %.
2. `cycles: []`: the cycle is gone, but the shared database `db1` of `orders` and `payment` remains a sign of coupling.
3. The overhead share does not change (27 %, 60 %, 88 %), the total halves: overhead is proportional to the number of instances, like the useful work.

</details>

## Common beginner mistakes

- ❌ Taking any set of services for a microservice architecture.
- ❌ Splitting by entity instead of by capability.
- ❌ Leaving a shared database "temporarily".
- ❌ Curing coupling with a service mesh and other infrastructure.
- ❌ Not measuring the cost per service.

## Summary

- A distributed monolith: services cannot be released independently.
- Chattiness and call chains lower availability and raise latency.
- Services that are too small drown in fixed costs.
- The cure is revising boundaries and data, not infrastructure.
- Every splitting step must be backed by a benefit.

**Next:** how to scale a system across several regions and count the cost is in module [18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md).

## Related materials

- [Previous module: organisation and Conway's law](../16-organization/overview.en.md)
- Next module: [18 · Multi-region and cost](../18-multi-region-and-cost/overview.en.md)
- [What microservices are](../01-what-are-microservices/overview.en.md)
- [Decomposition](../02-decomposition/overview.en.md)
- [Data](../04-data-management/overview.en.md)

## Sources

- [Microsoft. Microservices antipatterns](https://learn.microsoft.com/azure/architecture/antipatterns/)
- [Martin Fowler. MonolithFirst](https://martinfowler.com/bliki/MonolithFirst.html)
- [Martin Fowler. Microservice Premium](https://martinfowler.com/bliki/MicroservicePremium.html)
- [Chris Richardson. Microservices anti-patterns](https://microservices.io/post/architecture/2023/03/28/microservice-architecture-essentials-microservices-anti-patterns.html)
