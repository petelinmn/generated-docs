---
title: "13 · Production"
lang: en
track: fastapi
kind: module
doc: overview
slug: 13-production
part: 3
levels: [1, 2, 3, 4]
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# 13 · Production

🌐 [Русский](overview.ru.md) · **English**

> In production an application needs several processes, health checks, a graceful stop, timeouts and observability. The code of the handlers hardly changes.

## In short

The module runs an application in two processes, stops it in the middle of a request without losses, limits overload and adds logs and tracing.

## Key ideas

- One Uvicorn process uses one core; processes do not share memory.
- Liveness and readiness are different checks.
- On `SIGTERM` the server finishes what it started and closes resources.
- Every wait has a timeout, every queue has a limit.
- A request number links the log, the trace and a client's complaint.

## Minimal example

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

## When to use it and when not

| Task | Solution |
|---|---|
| Kubernetes | one process per container, many pods |
| one machine | `--workers` and a proxy in front |
| development | `fastapi dev` |
| long tasks | a queue and not a web process |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | processes, health checks, a graceful stop |
| [2. Advanced](advanced.en.md) | timeouts, limits, logs, tracing, a Docker image |
| [3. Expert](expert.en.md) | how many processes, a proxy, a settings reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 13-production level 5` |
| 6. Tests | not created yet — `/learn fastapi 13-production level 6` |

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Application structure](../10-project-structure/overview.en.md)
- [Django deployment](../../../django/modules/13-deployment/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Delivering a Rust service](../../../rust-web/modules/12-delivery/overview.en.md)
