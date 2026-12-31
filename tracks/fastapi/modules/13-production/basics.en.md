---
title: "13 · Production: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# 13 · Production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [application structure](../10-project-structure/basics.en.md), [asynchrony](../06-async-and-concurrency/basics.en.md) · **Time:** ~1 h

## What this module is about

On a laptop `fastapi dev` restarts itself and shows errors in full. Production needs something else: to use all cores, not to lose requests during an update and to report its state to the platform. By the end of the module the reader can:

- run several processes and understand what they do not share;
- tell liveness from readiness;
- stop a server without lost responses.

## Model: a shift in a tea shop

A process is a seller at the counter. Two sellers serve twice as many customers, but only the owner sees the notes in a personal notebook. Shared things are kept in a shared book, the database. Before closing a seller does not drop a started order: they hang a "closed" sign, finish the tea and only then leave.

```mermaid
flowchart LR
  C[clients] --> P[proxy or balancer]
  P --> W1[process 1]
  P --> W2[process 2]
  W1 --> D[(database)]
  W2 --> D
```

## Setup

Linux or WSL, Python 3.12+ and `curl` are needed:

```bash
python -m pip install "fastapi" "uvicorn[standard]"
```

The file `main.py` is an application with state checks, a counter and a slow address:

```python
import asyncio
import os
from contextlib import asynccontextmanager

from fastapi import FastAPI, Response

orders = 0  # lives in the memory of one process


@asynccontextmanager
async def lifespan(app: FastAPI):
    app.state.ready = True  # here: open the pool, warm the cache
    yield
    print(f"process closed its resources, orders accepted: {orders}", flush=True)


app = FastAPI(lifespan=lifespan)


@app.get("/health/live")
async def live():
    return {"status": "alive"}


@app.get("/health/ready")
async def ready(response: Response):
    if not app.state.ready:
        response.status_code = 503
    return {"ready": app.state.ready}


@app.post("/orders")
async def place():
    global orders
    orders += 1
    return {"process": os.getpid(), "orders": orders}


@app.get("/slow")
async def slow():
    await asyncio.sleep(2)
    return {"tea": "brewed"}
```

## Several processes

```bash
uvicorn main:app --port 8131 --workers 2 --log-level warning &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8131/health/ready; do sleep 0.2; done  # wait until it is ready
for i in $(seq 40); do curl -s -X POST http://127.0.0.1:8131/orders; echo; done > answers.txt
echo "processes that answered: $(grep -o '"process":[0-9]*' answers.txt | sort -u | wc -l)"
echo "sent 40 orders, the counters reached:" $(sed 's/[{}"]//g; s/process://; s/orders://' answers.txt | sort -t, -k1,1 -k2,2n | awk -F, '{last[$1]=$2} END {for (p in last) {sum+=last[p]; print last[p]} print "in total", sum}')
kill $server; wait $server; echo "exit code $?"
```

```text
processes that answered: 2
sent 40 orders, the counters reached: 18 22 in total 40
process closed its resources, orders accepted: 18
process closed its resources, orders accepted: 22
exit code 0
```

Walkthrough:

- `--workers 2` starts two independent processes. The kernel of the system distributes connections between them.
- Each has its own `orders` counter: neither reached forty, only the sum is right. So counters, sessions and a cache in Python variables are wrong in production. Their place is a database or [Redis](../../../redis/overview.en.md).
- At the stop every process ran its part of `lifespan`.

## Liveness and readiness

| Check | Question | What the platform does on failure |
|---|---|---|
| `/health/live` | has the process hung? | restarts it |
| `/health/ready` | may requests be sent? | removes it from balancing |

Liveness does not check the database: if the database is down, restarting all processes fixes nothing.

## A graceful stop

```bash
uvicorn main:app --port 8132 --log-level warning --timeout-graceful-shutdown 10 &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8132/health/ready; do sleep 0.2; done  # wait until it is ready
curl -s http://127.0.0.1:8132/slow &
client=$!
sleep 0.5
kill -TERM $server  # the platform asks the server to stop in the middle of a request
sleep 0.5
curl -s http://127.0.0.1:8132/health/live || echo "new requests are refused"
wait $client; echo  # the answer to the first request
wait $server || echo "exit code $?"
```

```text
new requests are refused
{"tea":"brewed"}
process closed its resources, orders accepted: 0
exit code 143
```

Walkthrough: the signal came in the middle of a slow request. A new connection was refused, the started request got its response, then the code after `yield` ran. The code 143 means "finished by the TERM signal", which is normal for a stop. `--timeout-graceful-shutdown` limits the wait: without it an endless stream does not let the server finish.

## When to use

| Criterion | `--workers N` | Many containers | Gunicorn with `uvicorn-worker` |
|---|---|---|---|
| where | one machine | Kubernetes and clouds | one machine |
| restarting a crashed one | yes | yes, by the platform | yes |
| restart after N requests | `--limit-max-requests` | the same | `--max-requests` |

## Try it yourself

<details>
<summary>Remove `--timeout-graceful-shutdown` and stop the server during a one-minute request.</summary>


The server waits for the whole minute. The platform waits less (Kubernetes 30 seconds) and kills the process.


</details>

<details>
<summary>Run `--workers 2` together with `--reload`.</summary>


Uvicorn warns that `--workers` has no effect: reloading is for development.


</details>

## Beginner mistakes

- ❌ A counter or a cache in a global variable → ✅ shared storage.
- ❌ `--reload` on a server → ✅ only during development.
- ❌ Checking the database in liveness → ✅ in readiness.
- ❌ `CMD uvicorn …` as a string in a Dockerfile → ✅ as a list, otherwise the shell gets the signal.

## Summary

- Processes give cores and do not share memory.
- Readiness controls traffic, liveness controls restarts.
- A graceful stop finishes what was started.

**Next:** the track is complete; it continues in [observability](../../../observability/overview.en.md) and [Kubernetes](../../../kubernetes/overview.en.md).

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Application structure](../10-project-structure/overview.en.md)
- [Django deployment](../../../django/modules/13-deployment/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Delivering a Rust service](../../../rust-web/modules/12-delivery/overview.en.md)

## Sources

- [FastAPI: deployment concepts](https://fastapi.tiangolo.com/deployment/concepts/)
- [Uvicorn: settings](https://www.uvicorn.org/settings/)
