---
title: "13 · Production: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# 13 · Production: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [ASGI internals](../12-asgi-internals/advanced.en.md) · **Time:** ~1.5 h

## Timeouts and the body size

```python
import asyncio

from fastapi import FastAPI, HTTPException
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI(max_body_size=200)  # bytes


class Order(BaseModel):
    tea: str


async def supplier() -> int:
    await asyncio.sleep(5)  # the supplier hung
    return 100


@app.get("/price")
async def price():
    try:
        async with asyncio.timeout(0.2):
            return {"price": await supplier()}
    except TimeoutError:
        raise HTTPException(504, "the supplier did not answer in time")


@app.post("/orders")
async def place(order: Order):
    return {"accepted": order.tea}


client = TestClient(app)
answer = client.get("/price")
print(answer.status_code, answer.json(), "in", round(answer.elapsed.total_seconds(), 1), "s")
print(client.post("/orders", json={"tea": "Sencha"}).status_code)
print(client.post("/orders", json={"tea": "S" * 1000}).status_code)
```

```bash
python limits.py
```

```text
504 {'detail': 'the supplier did not answer in time'} in 0.3 s
200
413
```

FastAPI has no common timeout for a handler, so one is set on every external wait. `asyncio.timeout` cancels a coroutine; a function in a thread cannot be cancelled, there the library itself sets a timeout. `max_body_size` answers `413` without reading the body to the end; by default there is no limit.

## Overload

```bash
uvicorn main:app --port 8133 --log-level critical --limit-concurrency 4 &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8133/health/ready; do sleep 0.2; done  # wait until it is ready
pids=()
for i in $(seq 8); do curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8133/slow >> codes.txt & pids+=($!); done
wait "${pids[@]}"
sort codes.txt | uniq -c
kill $server
```

```text
      3 200
      5 503
```

`--limit-concurrency` counts open connections including the current one and answers `503` as soon as their number reaches the limit: with the limit 4 three requests passed. A quick refusal is better than an endless queue: a balancer sends the request to another process, and the client retries later.

## Logs with a request number

```python
import json
import logging
import sys
import time
import uuid
from contextvars import ContextVar

from fastapi import FastAPI
from fastapi.testclient import TestClient

request_id: ContextVar[str] = ContextVar("request_id", default="-")


class JsonFormatter(logging.Formatter):
    def format(self, record):
        line = {"level": record.levelname, "message": record.getMessage(), "request_id": request_id.get()}
        line |= getattr(record, "fields", {})
        if record.exc_info:
            line["error"] = self.formatException(record.exc_info).splitlines()[-1]
        return json.dumps(line, ensure_ascii=False)


handler = logging.StreamHandler(sys.stdout)
handler.setFormatter(JsonFormatter())
log = logging.getLogger("shop")
log.setLevel(logging.INFO)
log.addHandler(handler)


class AccessLog:
    """Pure ASGI: it does not break streams."""

    def __init__(self, app):
        self.app = app

    async def __call__(self, scope, receive, send):
        if scope["type"] != "http":
            return await self.app(scope, receive, send)
        incoming = dict(scope["headers"]).get(b"x-request-id", b"").decode()
        request_id.set(incoming or uuid.uuid4().hex)
        started, status = time.perf_counter(), 500

        async def send_with_id(message):
            nonlocal status
            if message["type"] == "http.response.start":
                status = message["status"]
                message["headers"] = [*message["headers"], (b"x-request-id", request_id.get().encode())]
            await send(message)

        try:
            await self.app(scope, receive, send_with_id)
        finally:
            spent = round((time.perf_counter() - started) * 1000)
            fields = {"method": scope["method"], "path": scope["path"], "status": status}
            log.info("request", extra={"fields": fields | {"slow": spent > 500}})


app = FastAPI()
app.add_middleware(AccessLog)


@app.post("/orders/{order_id}/pay")
def pay(order_id: int):
    log.info("payment started", extra={"fields": {"order_id": order_id}})
    if order_id == 13:
        raise RuntimeError("the bank refused")
    return {"paid": order_id}


client = TestClient(app, raise_server_exceptions=False)
print(client.post("/orders/7/pay", headers={"x-request-id": "abc-1"}).headers["x-request-id"])
print(client.post("/orders/13/pay", headers={"x-request-id": "abc-2"}).status_code)
```

```bash
python logs.py
```

```text
{"level": "INFO", "message": "payment started", "request_id": "abc-1", "order_id": 7}
{"level": "INFO", "message": "request", "request_id": "abc-1", "method": "POST", "path": "/orders/7/pay", "status": 200, "slow": false}
abc-1
{"level": "INFO", "message": "payment started", "request_id": "abc-2", "order_id": 13}
{"level": "INFO", "message": "request", "request_id": "abc-2", "method": "POST", "path": "/orders/13/pay", "status": 500, "slow": false}
500
```

- Every line is JSON: a collection system searches by fields and not by a substring.
- The number comes from a proxy or is created; the client gets it in the response and can name it to support.
- A `ContextVar` is available in a `def` handler too: the context is copied into the thread.
- On an exception the line is still written with the status `500`: `finally` helped.

> ⚠️ Accept a foreign `x-request-id` only from your own proxy and limit its length: the value gets into the log.

## Tracing

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from opentelemetry import trace
from opentelemetry.sdk.resources import Resource
from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.export import SimpleSpanProcessor
from opentelemetry.sdk.trace.export.in_memory_span_exporter import InMemorySpanExporter

exporter = InMemorySpanExporter()  # in production: OTLPSpanExporter and BatchSpanProcessor
provider = TracerProvider(resource=Resource.create({"service.name": "tea-stall"}))
provider.add_span_processor(SimpleSpanProcessor(exporter))
tracer = trace.get_tracer("shop", tracer_provider=provider)

app = FastAPI(telemetry={"tracer_provider": provider})


@app.get("/teas/{tea_id}")
async def tea(tea_id: int):
    with tracer.start_as_current_span("load from warehouse") as span:
        span.set_attribute("tea.id", tea_id)
        return {"id": tea_id}


parent = "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01"  # sent by the calling service
TestClient(app).get("/teas/7", headers={"traceparent": parent})
for span in exporter.get_finished_spans():
    print(f"{span.name!r} trace {span.context.trace_id:032x} parent {span.parent.span_id:016x}")
    print("  ", {k: v for k, v in span.attributes.items() if k in ("http.route", "tea.id", "http.response.status_code")})
```

```bash
python trace.py
```

```text
'fastapi.dependencies' trace 4bf92f3577b34da6a3ce929d0e0e4736 parent b70a19772f25bdec
   {}
'load from warehouse' trace 4bf92f3577b34da6a3ce929d0e0e4736 parent a514dc488154a07d
   {'tea.id': 7}
'fastapi.endpoint' trace 4bf92f3577b34da6a3ce929d0e0e4736 parent b70a19772f25bdec
   {}
'fastapi.serialization' trace 4bf92f3577b34da6a3ce929d0e0e4736 parent b70a19772f25bdec
   {}
'GET /teas/{tea_id}' trace 4bf92f3577b34da6a3ce929d0e0e4736 parent 00f067aa0ba902b7
   {'http.route': '/teas/{tea_id}', 'http.response.status_code': 200}
```

OpenTelemetry support is built into FastAPI. The trace number matches the `traceparent` header: the request of the calling service and this one are one trace. In detail: [instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md).

## A Docker image

```dockerfile
FROM python:3.13-slim AS build
WORKDIR /app
RUN python -m venv /venv
COPY requirements.txt .
RUN /venv/bin/pip install --no-cache-dir -r requirements.txt

FROM python:3.13-slim
ENV PATH=/venv/bin:$PATH PYTHONUNBUFFERED=1 PYTHONDONTWRITEBYTECODE=1
RUN useradd --no-create-home --uid 10001 app
WORKDIR /app
COPY --from=build /venv /venv
COPY shop ./shop
USER app
EXPOSE 8000
CMD ["uvicorn", "shop.main:app", "--host", "0.0.0.0", "--port", "8000", "--timeout-graceful-shutdown", "20"]
```

> ⚠️ Verify: the image was not built. Build it and check that it runs before use.

The virtual environment is built separately, the process works without root rights, the command is written as a list, so `SIGTERM` reaches Uvicorn. In detail: [multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md).

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Application structure](../10-project-structure/overview.en.md)
- [Django deployment](../../../django/modules/13-deployment/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Delivering a Rust service](../../../rust-web/modules/12-delivery/overview.en.md)

## Sources

- [FastAPI: request body limits](https://fastapi.tiangolo.com/advanced/request-body-limits/)
- [FastAPI: OpenTelemetry](https://fastapi.tiangolo.com/advanced/opentelemetry/)
- [FastAPI: in containers](https://fastapi.tiangolo.com/deployment/docker/)
