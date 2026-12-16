---
title: "Load testing: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
versions: "k6 2.4, Python 3.15, Docker"
status: draft
updated: 2026-12-16
---

# Load testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Integration tests](../06-integration-tests/overview.en.md) · **Time:** ~3 h

The module is about metrics, kinds of load tests and the k6 tool. The output is copied from a run: k6 2.4.0 and the server in containers on one Docker network, Python 3.15. The numbers depend on the machine.

## Why not the mean

```python
import statistics

# 98 requests take 10 ms, 2 take 2 seconds
latencies = [10] * 98 + [2000] * 2
q = statistics.quantiles(latencies, n=100, method="inclusive")
print("mean", statistics.mean(latencies))
print("p50", q[49], "p95", q[94], "p99", q[98], "max", max(latencies))
```

```text
mean 49.8
p50 10.0 p95 10.0 p99 2000.0 max 2000
```

A mean of 49.8 ms describes nobody: most get 10 ms and every fiftieth 2 seconds. p99 shows it.

## The first k6 test

A server with a "slow tail":

```python
import random
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        time.sleep(0.2 if random.random() < 0.02 else 0.01)  # a slow tail: 2% of requests
        self.send_response(200)
        self.end_headers()
        self.wfile.write(b"ok")

    def log_message(self, *args):
        pass


random.seed(1)
ThreadingHTTPServer.request_queue_size = 128  # the default backlog is 5
ThreadingHTTPServer(("0.0.0.0", 8765), Handler).serve_forever()
```

`load.js`:

```javascript
import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  stages: [
    { duration: '5s', target: 10 }, // ramp up
    { duration: '10s', target: 10 }, // hold
    { duration: '2s', target: 0 },
  ],
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<100'],
  },
};

export default function () {
  const res = http.get('http://learn-load-server:8765/');
  check(res, { 'status is 200': (r) => r.status === 200 });
  sleep(0.1);
}
```

Running in Docker:

```bash
docker network create learn-load
docker run -d --rm --name learn-load-server --network learn-load python:3.13-slim python -c "$(cat server.py)"
docker run --rm -i --network learn-load grafana/k6 run --quiet --summary-mode=compact - < load.js
docker stop learn-load-server && docker network rm learn-load
```

```text
  █ THRESHOLDS

    http_req_duration
    ✓ 'p(95)<100' p(95)=12.42ms

    http_req_failed
    ✓ 'rate<0.01' rate=0.00%

  █ TOTAL RESULTS

    checks_total.......: 1182    69.236609/s
    checks_succeeded...: 100.00% 1182 out of 1182
    checks_failed......: 0.00%   0 out of 1182

    ✓ status is 200

    HTTP
    http_req_duration..............: avg=14.55ms min=10.37ms  med=10.87ms  max=202.11ms p(90)=11.68ms  p(95)=12.42ms
    http_req_failed................: 0.00%  0 out of 1182
    http_reqs......................: 1182   69.236609/s

    EXECUTION
    vus_max........................: 10     min=10        max=10
```

The thresholds passed; note `max=202ms` with a p95 of 12 ms.

## What to remember

- Look at percentiles
- Criteria in advance
- The load model matters
- Watch the generator
- Only agreed targets

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [k6: Running k6](https://grafana.com/docs/k6/latest/get-started/running-k6/)
- [k6: Thresholds](https://grafana.com/docs/k6/latest/using-k6/thresholds/)
- [k6: Scenarios and executors](https://grafana.com/docs/k6/latest/using-k6/scenarios/)
- [k6: Test types](https://grafana.com/docs/k6/latest/testing-guides/test-types/)
