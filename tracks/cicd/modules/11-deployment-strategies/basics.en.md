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
updated: 2026-12-28
---

# Deployment strategies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [06 · Secrets and environments](../06-secrets-and-environments/basics.en.md). The examples ran on Docker 29 with the `nginx:1.27-alpine` and `python:3.12-alpine` images; containers are named `learn-*`, the proxy listens on free port 18111. The output is from real runs.

## What this module is about

A built and checked version must be delivered to users so that the service does not stop and a bad release can be cancelled quickly. The way of delivery is called a deployment strategy. The module distinguishes deployment and release and analyzes recreate, rolling update, blue-green, canary and rollback; the through scenario in Python compares them by downtime, the number of simultaneous versions and the reach of an error. It builds on [module 10](../10-releases-and-versioning/basics.en.md) (a version and a release tag) and [module 08](../08-containers-in-ci/basics.en.md) (the image being deployed); how Kubernetes does this is in the [module on Deployments](../../../kubernetes/modules/05-deployments/advanced.en.md).

By the end of the module the reader can:

- tell deployment from release;
- name the pros and cons of recreate, rolling, blue-green and canary;
- choose a strategy by requirements for downtime and risk;
- explain how automatic rollback uses metrics.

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

## An analogy: replacing lamps in a hall

Recreate is to turn off the light in the whole hall and replace all lamps. Rolling is to replace lamps row by row while the hall remains lit. Blue-green is to build a second hall next to it with new lamps and move people in one transition leaving the old one in case of complaints. Canary is to first let ten people into a new row and ask whether it hurts the eyes.

```mermaid
flowchart LR
  subgraph rolling
    R1[v1 v1 v1 v1] --> R2[v2 v2 v1 v1] --> R3[v2 v2 v2 v2]
  end
  subgraph canary
    C1[10% v2] --> C2[25% v2] --> C3[100% v2]
    C2 -.errors high.-> CB[roll back to v1]
  end
```

## A scenario: four strategies in a model

`recreate` shows a window with zero capacity. `rolling` replaces copies in batches and prints the number of old and new copies after each batch. `blue_green` switches the router as a whole and stays on the old environment if a check fails. `canary` raises the share of traffic in steps and rolls back if the error rate of the new version is above a limit. At the end the number of users affected by the error is compared. The script `strategies.py` uses only the standard library (Python 3.13):

```python
import random

def recreate(replicas):
    """Stop all, start all: a window with zero capacity."""
    return [("old stopped", 0), ("new started", replicas)]

def rolling(replicas, batch=2):
    """Replace copies in batches; capacity never drops to zero."""
    pods, steps = ["v1"] * replicas, []
    for i in range(0, replicas, batch):
        for j in range(i, min(i + batch, replicas)):
            pods[j] = "v2"
        steps.append((pods.count("v1"), pods.count("v2")))
    return steps

def blue_green(live, new_ok):
    """Switch the router in one step; the old environment stays for instant rollback."""
    router = "green" if new_ok else live
    return router

def canary(observed, limit=0.05, steps=(10, 25, 50, 100)):
    """Raise the share of traffic step by step; abort when the new version exceeds the error limit."""
    for share, rate in zip(steps, observed):
        if rate > limit:
            return f"rolled back at {share}% (error rate {rate:.0%} > {limit:.0%})"
    return "promoted to 100%"

print("recreate:", recreate(4))
print("rolling (v1, v2) after each batch:", rolling(6))
print("blue-green ok :", blue_green("blue", True), "| failed check:", blue_green("blue", False))
print("canary healthy:", canary([0.01, 0.01, 0.02, 0.01]))
print("canary broken :", canary([0.01, 0.20, 0.20, 0.20]))

# How many users would see the bad version?
random.seed(7)
def users_hit(strategy_share, n=1000):
    return sum(random.random() < strategy_share for _ in range(n))
print("users hitting a bug: all-at-once", users_hit(1.0), "| canary 10%", users_hit(0.10))
```

```text
recreate: [('old stopped', 0), ('new started', 4)]
rolling (v1, v2) after each batch: [(4, 2), (2, 4), (0, 6)]
blue-green ok : green | failed check: blue
canary healthy: promoted to 100%
canary broken : rolled back at 25% (error rate 20% > 5%)
users hitting a bug: all-at-once 1000 | canary 10% 104
```

### Walkthrough

- Recreate: between stopping the old ones and starting the new ones the capacity is zero (`old stopped`, 0) — this is downtime. Rolling: after each batch both versions work (`(4, 2)`, `(2, 4)` then `(0, 6)`) but capacity does not fall to zero; while the release goes on the code must work next to the old version (compatibility of API and data schema).
- Blue-green: if the check succeeds the router switches to `green` and on failure stays on `blue` — rollback equals the reverse switch. The price is twice the resources for the time of the release.
- Canary: the healthy version reached 100% and when errors grew to 20% the rollback happened at the step of 25% (`rolled back at 25%`). For 1000 requests all at once would affect 1000 users and a 10% canary about 100 (`104`): the reach of a bad release is limited.

## When to use what

| Strategy | Suits | Does not suit, better |
|---|---|---|
| recreate | downtime is acceptable, versions are incompatible | a service without maintenance windows |
| rolling update | most services, versions are compatible | an incompatible data schema: blue-green |
| blue-green | instant rollback is needed, resources exist | expensive infrastructure, a shared storage with migrations |
| canary | large traffic, metrics and alerts exist | little traffic: conclusions are statistically weak |

Comparison: feature flags separate release from deployment: code is rolled out disabled and is switched on gradually. Automatic rollback by metrics relies on observability ([the Observability track](../../../observability/overview.en.md)). Declarative management of deployment is in [GitOps](../13-gitops/basics.en.md).

## Try it yourself

1. Call `rolling(6, batch=3)`. Which steps result?
2. Call `canary([0.01, 0.01, 0.01, 0.2])`. At which step will the rollback occur?
3. Why is backward compatibility needed for a rolling update?

<details>
<summary>Answers</summary>

1. `[(3, 3), (0, 6)]`: a larger batch speeds up the release but reduces the capacity reserve more.
2. At the step 100%: errors grew only on the last one and the bad version had already served half of the traffic. The rarer the checks the later the problem is found.
3. During the release old and new copies work simultaneously with one database and one API; if the new version breaks the data format the old copies will begin to give errors.

</details>

## Summary

- Deployment is installing a version and release is its availability to users; they can be separated.
- Recreate is simple but with downtime; rolling does not stop the service but two versions work together.
- Blue-green gives an instant rollback at the cost of doubled resources.
- Canary limits the reach of an error and relies on metrics for automatic rollback.

**Next:** the question of how to store the description of the desired state of environments and apply it automatically is solved by the next approach — in the module [GitOps](../13-gitops/basics.en.md); first — [GitLab CI/CD](../12-gitlab-ci/basics.en.md) as a second pipeline system.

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
