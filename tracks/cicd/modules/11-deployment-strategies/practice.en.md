---
title: "Practicum: deployment strategies"
lang: en
track: cicd
kind: module
doc: practice
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Practicum: deployment strategies

🌐 [Русский](practice.ru.md) · **English**

Blue-green and canary on one computer: two versions of an application behind an nginx proxy, switching under load and rolling back. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: the application and the proxy

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
mkdir -p learn-ci11/proxy && cd learn-ci11
HERE=$(pwd -W 2>/dev/null || pwd)
cat > app.py <<'EOF'
import http.server, os

class Handler(http.server.BaseHTTPRequestHandler):
    def do_GET(self):
        body = os.environ["VERSION"].encode() + b"\n"
        self.send_response(200)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass

http.server.ThreadingHTTPServer(("", 8000), Handler).serve_forever()
EOF
cat > proxy/default.conf <<'EOF'
upstream app {
    server learn-app-blue:8000;
}
server {
    listen 80;
    location / {
        proxy_pass http://app;
    }
}
EOF
docker network create learn-bg > /dev/null
docker run -d --name learn-app-blue  --network learn-bg -e VERSION=1.0 -v "$HERE/app.py:/app.py:ro" python:3.12-alpine python /app.py > /dev/null
docker run -d --name learn-app-green --network learn-bg -e VERSION=2.0 -v "$HERE/app.py:/app.py:ro" python:3.12-alpine python /app.py > /dev/null
docker run -d --name learn-proxy --network learn-bg -p 127.0.0.1:18111:80 -v "$HERE/proxy:/etc/nginx/conf.d" nginx:1.27-alpine > /dev/null
sleep 2; curl -s localhost:18111
```

```text
1.0
```

## Part 1. Blue-green: switching under load

```bash
cat > load.sh <<'EOF'
#!/usr/bin/env bash
# Send N requests and count answers by body; "ERR" means a failed request.
for _ in $(seq "${1:-300}"); do
  curl -s --max-time 2 localhost:18111/ || echo ERR
done | sort | uniq -c
EOF
cat > switch.sh <<'EOF'
#!/usr/bin/env bash
# Blue-green switch: smoke-test the idle color, then point the proxy at it.
set -euo pipefail
target=$1                                   # blue | green
docker exec learn-proxy wget -qO- "http://learn-app-$target:8000/" > /dev/null \
  || { echo "smoke test failed for $target, proxy unchanged"; exit 1; }
sed -i -E "s/learn-app-(blue|green)/learn-app-$target/" proxy/default.conf
docker exec learn-proxy nginx -t -q
docker exec learn-proxy nginx -s reload
echo "proxy -> $target"
EOF
bash load.sh 400 > load.out & sleep 1; bash switch.sh green; wait; cat load.out
```

```text
2026/12/28 17:29:01 [notice] 61#61: signal process started
proxy -> green
      9 1.0
    391 2.0
```

**Check:** both versions are counted and there is no `ERR`.

## Part 2. Rollback and a failed smoke test

```bash
bash switch.sh blue                        # rollback is the same switch
docker stop -t 1 learn-app-green > /dev/null
bash switch.sh green 2>/dev/null; echo "exit=$?"
curl -s localhost:18111
docker start learn-app-green > /dev/null; sleep 1
```

```text
2026/12/28 17:31:12 [notice] 99#99: signal process started
proxy -> blue
smoke test failed for green, proxy unchanged
exit=1
1.0
```

## Part 3. Canary: a share of the traffic

```bash
sed -i 's/server learn-app-blue:8000;/server learn-app-blue:8000 weight=9;\n    server learn-app-green:8000 weight=1;/' proxy/default.conf
docker exec learn-proxy nginx -s reload; sleep 1
bash load.sh 200
```

```text
2026/12/28 17:31:22 [notice] 131#131: signal process started
    178 1.0
     22 2.0
```

## Cleaning up

```bash
docker rm -f learn-proxy learn-app-blue learn-app-green
docker network rm learn-bg
cd .. && rm -rf learn-ci11
```

```text
learn-proxy
learn-app-blue
learn-app-green
learn-bg
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
