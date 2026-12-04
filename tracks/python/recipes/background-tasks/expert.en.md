---
title: "Background tasks: scale and edges"
lang: en
track: python
kind: recipe
doc: expert
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-04
---

# Background tasks: scale and edges

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) and [production](advanced.en.md). The examples were run on Python 3.15.2.

## Delivery guarantees

- **At-most-once**: a message is delivered at most once and can be lost (sent and forgotten).
- **At-least-once**: delivery is acknowledged; on a failure the message comes again — repeats are possible. This is the usual broker mode.
- **Exactly-once** "for real" is unattainable in the general case; in practice you get "at-least-once + an idempotent handler" (effectively once).

The consequence: a task handler is designed to be idempotent (an idempotency key, unique constraints in the database, "upsert") rather than hoping for a single run.

## Outbox

A typical mistake: write to the database and send a message to the broker as two separate actions — a failure between them loses the message or sends a message about a rolled-back operation. An outbox writes the message into a table in the same transaction, and a separate process (a relay) delivers it to the broker:

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE outbox (id INTEGER PRIMARY KEY, payload TEXT, sent INTEGER DEFAULT 0)")
with db:                                                   # the business change and the message commit together
    db.execute("INSERT INTO outbox (payload) VALUES ('order-1'), ('order-2')")

delivered: list[str] = []


def relay(crash_after_send: bool = False) -> None:
    for row_id, payload in db.execute("SELECT id, payload FROM outbox WHERE sent = 0 ORDER BY id").fetchall():
        delivered.append(payload)                          # 1. send to the broker
        if crash_after_send:
            raise SystemExit("crashed before marking as sent")
        with db:
            db.execute("UPDATE outbox SET sent = 1 WHERE id = ?", (row_id,))   # 2. remember it


try:
    relay(crash_after_send=True)
except SystemExit as e:
    print("relay:", e)
relay()                                                    # a restart sends the unsent rows again
print("delivered:", delivered)                              # order-1 twice: at-least-once


processed: set[str] = set()
for message in delivered:                                  # the consumer must be idempotent
    if message in processed:
        continue
    processed.add(message)
print("processed once each:", sorted(processed))
```

```text
relay: crashed before marking as sent
delivered: ['order-1', 'order-1', 'order-2']
processed once each: ['order-1', 'order-2']
```

A failure after sending but before marking gives a repeat (`order-1` twice): at-least-once. The consumer protects itself with idempotency.

## Ready-made queues

| Tool | Broker | Notes |
|---|---|---|
| Celery | Redis, RabbitMQ, etc. | mature, scheduling, chains, many features and settings |
| RQ | Redis | simple, synchronous tasks, process workers |
| arq | Redis | asynchronous tasks on asyncio |
| Dramatiq | Redis, RabbitMQ | a simple API, reliable defaults |
| Your own in-process queue | none | simple, but not restart-resilient |

What they give beyond your own queue: restart resilience (the task lives in the broker), several worker machines, scheduling (cron), retries with waits, priorities, monitoring, acknowledgements (ack) and visibility timeouts.

> ⚠️ Проверить: the versions and exact parameters of Celery/RQ/arq/Dramatiq were not run in this material; check their documentation before use.

## Edges and gotchas

- **Loss on restart.** `BackgroundTasks` and an in-memory queue die with the process; for critical tasks use an external broker.
- **Several processes.** An in-memory queue and status dict are not shared: `uvicorn --workers 4` gives four independent queues.
- **A poison message.** A task that always fails is retried forever; an attempt limit and a dead-letter queue are mandatory.
- **Long tasks and the acknowledgement timeout.** If the broker decides the worker died, it hands the task to another — the work runs twice.
- **Order.** Parallel workers do not guarantee execution order; if it matters — partitions/keys.
- **Load.** Background work shares CPU and memory with request handling; heavy work goes to separate processes.
- **Graceful shutdown.** SIGTERM must let workers finish the current task rather than cut it off.
- **Secrets and personal data in task arguments** are stored in the broker and logs.

## Alternatives

- **Cron/a scheduler** (systemd timers, Kubernetes CronJob): regular work without a queue.
- **Streaming systems** (Kafka, RabbitMQ): when messages are the main way services communicate.
- **Workflow engines** (Temporal, Airflow, Prefect): multi-step, long, recoverable processes.
- **Event-driven functions** (cloud serverless): invocation on an event with no workers of your own.

## Interview questions

<details><summary>1. What is a background task and why is it dangerous?</summary>

Work that runs after the response to the client. It lives in the application process: it is lost on restart, the client does not see errors, and the load shares resources with requests.

→ [basics](basics.en.md#fastapi-background-tasks)

</details>

<details><summary>2. When is `BackgroundTasks` enough?</summary>

For short non-critical work: an email, a cache refresh, a log write. If losing the task on a restart is unacceptable — you need a queue.

→ [basics](basics.en.md#fastapi-background-tasks)

</details>

<details><summary>3. Why keep a reference to a task from `create_task`?</summary>

The event loop holds only weak references to tasks: without a strong reference the garbage collector may delete a task before it finishes.

→ [basics](basics.en.md#asyncio-create-task)

</details>

<details><summary>4. How do you run a blocking function from async code?</summary>

`await asyncio.to_thread(func, ...)` (or `run_in_executor`); otherwise it freezes the event loop.

→ [basics](basics.en.md#blocking-code)

</details>

<details><summary>5. How do a 202 response and status polling work?</summary>

The server queues the work and answers `202 Accepted` with an identifier at once; the client polls `GET /jobs/{id}` until `done`/`failed` or gets a notification.

→ [advanced](advanced.en.md#a-queue-and-task-status)

</details>

<details><summary>6. Why limit the queue size?</summary>

An unbounded queue piles up memory under overload; a bounded one gives backpressure: on overflow return 503 (`Retry-After`) instead of crashing.

→ [advanced](advanced.en.md#queue-overflow)

</details>

<details><summary>7. What should a worker do when a task fails?</summary>

Catch it, record the reason in the status and continue: an exception must not kill the worker; for temporary errors — retry with a wait, then send to a dead-letter queue.

→ [advanced](advanced.en.md#a-queue-and-task-status)

</details>

<details><summary>8. What is at-least-once and why is idempotency needed?</summary>

A message is guaranteed to be delivered but possibly more than once (a failure between processing and acknowledgement). The handler must give the same result on a repeat — by an idempotency key.

→ [expert](expert.en.md#delivery-guarantees)

</details>

<details><summary>9. What does the outbox pattern solve?</summary>

The message and the business change are written in one transaction, and a separate process delivers the messages to the broker: a message cannot be lost or sent for a rolled-back operation.

→ [expert](expert.en.md#outbox)

</details>

<details><summary>10. When do you need Celery, RQ or arq instead of your own queue?</summary>

When tasks must survive a restart, scale across machines, have a schedule, retries and monitoring: you need an external broker (Redis, RabbitMQ) and separate worker processes.

→ [expert](expert.en.md#ready-made-queues)

</details>


## Related materials

- [Production](advanced.en.md)
- [15 · Concurrency](../../modules/15-concurrency/overview.en.md)
- [20 · Databases](../../modules/20-databases/overview.en.md)

## Sources

- [Celery: First Steps](https://docs.celeryq.dev/en/stable/getting-started/first-steps-with-celery.html)
- [RQ: documentation](https://python-rq.org/docs/)
- [arq: documentation](https://arq-docs.helpmanual.io/)
- [Dramatiq: documentation](https://dramatiq.io/)
- [microservices.io: Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [asyncio: create_task (reference to tasks)](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
