---
title: "Practicum: Containerizing a Python application"
lang: en
track: docker
kind: recipe
doc: practice
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2027-01-02
---

# Practicum: Containerizing a Python application

🌐 [Русский](practice.ru.md) · **English**

A Flask application is packaged the naive way first, then its flaws are fixed one by one: the cache, the user, extra files, the health check, the shutdown.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

A running Docker is needed; Python on the computer is not. Port 18101 must be free.

```bash
mkdir -p /tmp/dr-python && cd /tmp/dr-python
cat > app.py <<'EOT'
import os
from flask import Flask, jsonify

app = Flask(__name__)


@app.get("/")
def index():
    return jsonify(message="hello", uid=os.getuid())


@app.get("/health")
def health():
    return "ok"
EOT
printf 'flask==3.1.*\ngunicorn==23.*\n' > requirements.txt
echo 'SECRET=dev-only' > .env                                # must not get into the image
ls -A
```

```text
.env
app.py
requirements.txt
```

The function waits until the application answers: right after `docker run` the port is still closed.

```bash
wait_up() { for i in $(seq 1 40); do curl -sf "$1" >/dev/null && return 0; sleep 0.5; done; echo "no answer from $1"; return 1; }
```

## Part 1. The naive image

```bash
cat > Dockerfile <<'EOT'
FROM python:3.12-slim
WORKDIR /app
COPY . .
RUN pip install -r requirements.txt
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
EOT
docker build -q -t learn/rpy:1 .
docker run -d --name learn-rpy -p 18101:8000 learn/rpy:1 >/dev/null
wait_up localhost:18101/health && curl -s localhost:18101/
docker exec learn-rpy ls -A /app
```

```text
sha256:<id>
{"message":"hello","uid":0}
.env
Dockerfile
__pycache__
app.py
requirements.txt
```

**Check:** the application answers, but it runs as root (`"uid":0`), and `.env` got into the image.

## Part 2. The dependency cache

Editing the code changes the `COPY . .` layer, and every layer after it is rebuilt, `pip install` included.

```bash
echo '# edited' >> app.py
docker build --progress=plain -t learn/rpy:1 . 2>&1 | grep -cE 'Collecting|Downloading'      # packages are downloaded again
```

```text
27
```

```bash
cat > .dockerignore <<'EOT'
.git
__pycache__/
*.pyc
.venv/
.env
EOT
cat > Dockerfile <<'EOT'
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
RUN useradd --uid 10001 --create-home app
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
USER app
EXPOSE 8000
HEALTHCHECK --interval=2s --timeout=2s --start-period=3s --retries=3 \
  CMD python -c "import urllib.request as u; u.urlopen('http://127.0.0.1:8000/health')"
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
EOT
docker build -q -t learn/rpy:2 .
echo '# edited again' >> app.py
docker build --progress=plain -t learn/rpy:2 . 2>&1 | grep -E 'CACHED|\[[0-9]/[0-9]\]'
```

```text
sha256:<id>
#5 [1/6] FROM docker.io/library/python:3.12-slim@sha256:<id>
#6 [2/6] RUN useradd --uid 10001 --create-home app
#6 CACHED
#7 [3/6] WORKDIR /app
#7 CACHED
#8 [4/6] COPY requirements.txt .
#8 CACHED
#9 [5/6] RUN pip install -r requirements.txt
#9 CACHED
#10 [6/6] COPY app.py .
```

**Check:** `COPY requirements.txt` and `RUN pip install` are `CACHED`: after a code edit the dependencies are not downloaded.

## Part 3. The user and the extra files

```bash
docker rm -f learn-rpy >/dev/null
docker run -d --name learn-rpy -p 18101:8000 learn/rpy:2 >/dev/null
wait_up localhost:18101/health && curl -s localhost:18101/
docker exec learn-rpy ls -A /app                             # no .env
docker exec learn-rpy sh -c 'touch /app/x' 2>&1              # the process cannot change its own code
```

```text
{"message":"hello","uid":10001}
app.py
requirements.txt
touch: cannot touch '/app/x': Permission denied
```

**Check:** `uid` is 10001, `.env` is not in the image, and writing to `/app` is denied.

## Part 4. The health check

```bash
for i in $(seq 1 20); do s=$(docker inspect -f '{{.State.Health.Status}}' learn-rpy); [ "$s" = healthy ] && break; sleep 1; done; echo "$s"
docker ps --filter name=learn-rpy --format '{{.Names}}: {{.Status}}' | sed 's/Up [0-9]* seconds/Up N seconds/'
```

```text
healthy
learn-rpy: Up N seconds (healthy)
```

Docker only reports the `unhealthy` state and does not restart the container itself: an orchestrator does that.

## Part 5. A graceful stop

`docker stop` sends `SIGTERM` to PID 1. In the exec form that is gunicorn, which exits by itself; in the shell form the signal may stay with `/bin/sh`.

```bash
docker exec learn-rpy python -c "print(open('/proc/1/cmdline').read().replace(chr(0), ' '))"
docker stop learn-rpy >/dev/null
docker logs learn-rpy 2>&1 | tail -3 | sed -E 's/^\[[^]]*\] //'
docker inspect -f 'exit code {{.State.ExitCode}}' learn-rpy
```

```text
/usr/local/bin/python3.12 /usr/local/bin/gunicorn -b 0.0.0.0:8000 app:app
[1] [INFO] Handling signal: term
[7] [INFO] Worker exiting (pid: 7)
[1] [INFO] Shutting down: Master
exit code 0
```

**Check:** the log has `Handling signal: term` and the exit code is 0. Code 137 would mean the process was killed on timeout.

## Cleaning up

```bash
docker rm -f learn-rpy
docker image rm learn/rpy:1 learn/rpy:2 >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dr-python
```

```text
learn-rpy
images removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
