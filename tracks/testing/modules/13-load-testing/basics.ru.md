---
title: "Нагрузочное тестирование: базовая теория"
lang: ru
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

# Нагрузочное тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Интеграционные тесты](../06-integration-tests/overview.ru.md) · **Время:** ~3 ч

Модуль о метриках, видах нагрузочных тестов и инструменте k6. Вывод скопирован из запуска: k6 2.4.0 и сервер в контейнерах одной Docker-сети, Python 3.15. Числа зависят от машины.

## Почему не среднее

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

Среднее 49.8 мс не описывает никого: большинство получают 10 мс, а каждый пятидесятый — 2 секунды. Это видно по p99.

## Первый тест k6

Сервер с «медленным хвостом»:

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

Запуск в Docker:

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

Пороги пройдены; обратите внимание на `max=202ms` при p95 12 мс.

## Что запомнить

- Смотрите перцентили
- Критерии заранее
- Модель нагрузки важна
- Следите за генератором
- Только согласованные цели

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [k6: Running k6](https://grafana.com/docs/k6/latest/get-started/running-k6/)
- [k6: Thresholds](https://grafana.com/docs/k6/latest/using-k6/thresholds/)
- [k6: Scenarios and executors](https://grafana.com/docs/k6/latest/using-k6/scenarios/)
- [k6: Test types](https://grafana.com/docs/k6/latest/testing-guides/test-types/)
