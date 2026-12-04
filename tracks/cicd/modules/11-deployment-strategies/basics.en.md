---
title: "Deployment strategies: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Deployment strategies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [06 · Secrets and environments](../06-secrets-and-environments/basics.en.md). The examples ran on Docker 29 with the `nginx:1.27-alpine` and `python:3.12-alpine` images; containers are named `learn-*`, the proxy listens on free port 18111. The output is from real runs.

## Deployment and release

- **Deployment** — the new version is installed and running on servers.
- **Release** — users got the change.

Usually it is one event, but they can be separated: code is rolled out disabled behind a flag or gets 10% of traffic. A deployment strategy answers three questions: will there be downtime, how many versions run at once and how fast can you roll back.

## Recreate and rolling update

| | Recreate | Rolling update |
|---|---|---|
| How | stop all old copies, start new ones | replace copies in batches |
| Downtime | yes | no |
| Two versions at once | no | yes, during the rollout |
| Rollback | a new rollout of the old version | the same rolling in reverse |

In Kubernetes this is the Deployment's `strategy.type`: `RollingUpdate` by default with `maxSurge: 25%` (how many pods above `replicas` may be created) and `maxUnavailable: 25%` (how many may be lost). A new pod gets traffic only when it passes its readiness probe. Details are in [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/advanced.en.md).

## The setup

The application responds with its version:

```python
# app.py
import os
from http.server import BaseHTTPRequestHandler, HTTPServer

VERSION = os.environ["VERSION"]


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        body = f"{VERSION}\n".encode()
        self.send_response(200)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass


HTTPServer(("", 8000), Handler).serve_forever()
```

Two copies (blue = 1.0, green = 2.0) behind nginx:

```nginx
# proxy/default.conf
upstream app {
    server learn-app-blue:8000;
}
server {
    listen 80;
    location / {
        proxy_pass http://app;
    }
}
```

```bash
docker network create learn-bg
docker run -d --name learn-app-blue  --network learn-bg -e VERSION=1.0 -v "$PWD/app.py:/app.py:ro" python:3.12-alpine python /app.py
docker run -d --name learn-app-green --network learn-bg -e VERSION=2.0 -v "$PWD/app.py:/app.py:ro" python:3.12-alpine python /app.py
docker run -d --name learn-proxy --network learn-bg -p 18111:80 -v "$PWD/proxy:/etc/nginx/conf.d" nginx:1.27-alpine
curl -s localhost:18111        # 1.0
```

The load script counts responses by body, `ERR` is a failed request:

```bash
# load.sh
#!/usr/bin/env bash
# Send N requests and count answers by body; "ERR" means a failed request.
n=${1:-300}
for _ in $(seq "$n"); do
  curl -s --max-time 2 localhost:18111/ || echo ERR
done | sort | uniq -c
```

## Blue-green

Two identical environments: one (blue) serves users, the new version goes into the other (green). When green is checked, the proxy or load balancer switches all traffic to it.

```bash
# switch.sh
#!/usr/bin/env bash
# Blue-green switch: smoke-test the idle color, then point the proxy at it.
set -euo pipefail
target=$1                                   # blue | green
conf=proxy/default.conf

docker exec learn-proxy wget -qO- "http://learn-app-$target:8000/" >/dev/null \
  || { echo "smoke test failed for $target, proxy unchanged"; exit 1; }

sed -i -E "s/learn-app-(blue|green)/learn-app-$target/" "$conf"
docker exec learn-proxy nginx -t -q
docker exec learn-proxy nginx -s reload
echo "proxy -> $target"
```

Switching under load — 400 requests, with `switch.sh green` in the middle:

```console
$ (./load.sh 400 > load.out) & sleep 1; ./switch.sh green; wait; cat load.out
2026/12/04 07:57:16 [notice] 53#53: signal process started
proxy -> green
     62 1.0
    338 2.0
```

- Not a single `ERR`: `nginx -s reload` starts new worker processes, and the old ones finish the current requests.
- The smoke test goes directly to the idle color, not through the proxy — otherwise it would check the old version.
- `nginx -t` checks the configuration before reload: a broken config is not applied.

Rollback is the same switch back. If the new color does not respond, there is no switch:

```console
$ ./switch.sh blue                       # rollback is the same switch
proxy -> blue
$ docker stop learn-app-green && ./switch.sh green; echo "exit=$?"
wget: bad address 'learn-app-green:8000'
smoke test failed for green, proxy unchanged
exit=1
$ curl -s localhost:18111
1.0
```

## Canary release

A canary — the new version gets a small share of traffic; if metrics are fine, the share grows to 100%. In nginx the share is set by weights:

```nginx
upstream app {
    server learn-app-blue:8000 weight=9;
    server learn-app-green:8000 weight=1;
}
server {
    listen 80;
    location / {
        proxy_pass http://app;
    }
}
```

```console
$ docker exec learn-proxy nginx -s reload && ./load.sh 1000
    901 1.0
     99 2.0
```

About 10% of requests went to 2.0. If errors grow on the canary, a tenth of requests suffered, and rollback means returning the weight. The "promote or roll back" decision is made from metrics — this is automated in CI ([advanced theory](advanced.en.md#automated-canary-analysis)).

## Rollback

- Blue-green — switch back; the old environment is still alive.
- Canary — remove the new version's weight.
- Rolling update — `kubectl rollout undo deployment/<name>`: the Deployment returns to the previous ReplicaSet (10 old ones are kept by default).
- In all cases a code rollback **does not roll back the database** — see [migrations](advanced.en.md#db-migrations-expand-and-contract).

## Common mistakes

- A smoke test through the proxy that still points at the old version.
- A canary without metrics: "we waited 10 minutes, looks fine".
- A manual rollback from memory in the middle of an incident.
- An incompatible DB migration in the same rollout as the code.
- Sessions and caches in the memory of one environment: after the switch users are logged out.

## Related materials

- [Advanced theory](advanced.en.md): canary analysis in CI, feature flags, migrations
- [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Docker: networking](../../../docker/modules/05-networking/overview.en.md) — how containers find each other by name

## Sources

- [Martin Fowler: BlueGreenDeployment](https://martinfowler.com/bliki/BlueGreenDeployment.html)
- [Martin Fowler: CanaryRelease](https://martinfowler.com/bliki/CanaryRelease.html)
- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [nginx: Controlling nginx](https://nginx.org/en/docs/control.html)
- [nginx: ngx_http_upstream_module — server weight](https://nginx.org/en/docs/http/ngx_http_upstream_module.html#server)
