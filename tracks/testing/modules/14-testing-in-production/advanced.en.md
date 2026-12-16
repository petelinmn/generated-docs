---
title: "Testing in production: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing in production: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Shadow run

```python
def old_price(total):
    return total - total // 10 if total >= 100 else total


def new_price(total):
    return int(total * 0.9) if total > 100 else total  # rewrite with two differences


mismatches = []


def price(total):
    result = old_price(total)
    try:
        candidate = new_price(total)  # computed but never returned to the user
        if candidate != result:
            mismatches.append((total, result, candidate))
    except Exception as error:
        mismatches.append((total, result, repr(error)))
    return result


for total in (50, 100, 105, 200):
    price(total)
print(mismatches)
```

```text
[(100, 90, 100), (105, 95, 94)]
```

The new code computes in parallel, the user gets the old result. Differences on real inputs are found. Shadow operations must not write data, send mail or charge money.

## Synthetic checks

```python
import threading
import urllib.request
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


class Health(BaseHTTPRequestHandler):
    def do_GET(self):
        self.send_response(200 if self.path == "/health" else 404)
        self.end_headers()

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Health)
threading.Thread(target=server.serve_forever, daemon=True).start()

url = f"http://127.0.0.1:{server.server_port}/health"
with urllib.request.urlopen(url, timeout=2) as response:  # what a probe does every minute
    print("probe", response.status)
server.shutdown()
```

```text
probe 200
```

A regular scenario from outside finds a failure before users do. Test accounts and data are marked so as not to spoil reports.

## Chaos engineering

1. Describe the steady state with metrics.
2. State a hypothesis: "errors do not grow when a replica dies".
3. Inject a failure on a small part.
4. Have a stop button and an abort threshold.
5. Fix what was found.

## A/B is not the same

An A/B test picks the better variant by product metrics; a canary checks that the new version is not broken.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Martin Fowler: Canary Release](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Principles of Chaos Engineering](https://principlesofchaos.org/)
- [Google SRE Workbook: Canarying Releases](https://sre.google/workbook/canarying-releases/)
