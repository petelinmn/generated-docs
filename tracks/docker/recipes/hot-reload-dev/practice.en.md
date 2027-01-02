---
title: "Practicum: Development with hot reload"
lang: en
track: docker
kind: recipe
doc: practice
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2027-01-02
---

# Practicum: Development with hot reload

🌐 [Русский](practice.ru.md) · **English**

An edit on the computer shows up in the running container at once. First with a mounted file, then with Compose Watch, which can also rebuild the image.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and Compose 2.22 or later are needed: `watch` appeared in that version. Port 18131 must be free.

```bash
mkdir -p /tmp/dr-hot && cd /tmp/dr-hot
cat > app.py <<'EOT'
from flask import Flask

app = Flask(__name__)


@app.get("/")
def index():
    return {"version": "v1"}
EOT
echo 'flask==3.1.*' > requirements.txt
cat > Dockerfile <<'EOT'
FROM python:3.12-slim
WORKDIR /app
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt
COPY app.py .
CMD ["flask", "--app", "app", "run", "--host", "0.0.0.0", "--port", "8000"]
EOT
ask() { curl -s --retry 20 --retry-all-errors --retry-delay 1 localhost:18131/ | tr -d ' \n'; echo; }
ls
```

```text
Dockerfile
app.py
requirements.txt
```

## Part 1. Without reload the edit is not visible

```bash
docker build -q -t learn/hot:1 .
docker run -d --name learn-hot -p 18131:8000 learn/hot:1 >/dev/null
ask
sed -i 's/v1/v2/' app.py
ask                                                          # still v1: the file was copied at build time
docker rm -f learn-hot >/dev/null
sed -i 's/v2/v1/' app.py
```

```text
sha256:<id>
{"version":"v1"}
{"version":"v1"}
```

**Check:** the answer did not change: the container holds a copy of the file made during the build.

## Part 2. Mounting the file

Two things are needed: the container must see the file on the computer (`volumes`), and the application must reread it (`--debug`).

```bash
cat > compose.yaml <<'EOT'
name: learn-hot
services:
  web:
    build: .
    command: flask --app app run --host 0.0.0.0 --port 8000 --debug
    volumes:
      - ./app.py:/app/app.py
    ports:
      - "18131:8000"
EOT
docker compose --progress quiet up -d --build
ask
sed 's/v1/v2/' app.py > new.py && cat new.py > app.py        # write in place: the inode stays the same
sleep 4; ask
docker compose logs web --no-log-prefix 2>&1 | grep -m1 'Detected change'
```

```text
{"version":"v1"}
{"version":"v2"}
 * Detected change in '/app/app.py', reloading
```

**Check:** the answer became `v2` with no rebuild, and the log has a line about the detected change.

A mount of a single file is tied to that file itself. An editor that saves through a new file and a rename may "detach" it on Linux: the container keeps seeing the old version. Mounting a directory does not have this problem.

```bash
docker compose --progress quiet down
```

## Part 3. Compose Watch: copying on an event

The `develop.watch` section replaces the mount: `sync` copies a changed file into the container, `rebuild` builds the image again.

```bash
cat > compose.yaml <<'EOT'
name: learn-hot
services:
  web:
    build: .
    command: flask --app app run --host 0.0.0.0 --port 8000 --debug
    ports:
      - "18131:8000"
    develop:
      watch:
        - action: sync
          path: ./app.py
          target: /app/app.py
        - action: rebuild
          path: requirements.txt
EOT
docker compose --progress quiet up -d --build
ask
```

```text
{"version":"v2"}
```

Watching lasts as long as its terminal is open, so it needs a second one. Go to the same folder there and leave the command running:

```bash
cd /tmp/dr-hot && docker compose watch --no-up               # second terminal
```

Change the file in the first terminal:

```bash
sed -i 's/v2/v3/' app.py
sleep 6; ask
```

```text
{"version":"v3"}
```

**Check:** the answer became `v3`: the file was copied into the container, and Flask reloaded.

## Part 4. A new dependency

A new package cannot be dropped in as a file, it has to be installed. The `rebuild` rule does that by itself.

```bash
docker compose exec -T web pip show humanize 2>&1 | head -1
echo 'humanize==4.*' >> requirements.txt
for i in $(seq 1 40); do docker compose exec -T web pip show humanize >/dev/null 2>&1 && break; sleep 2; done
docker compose exec -T web pip show humanize 2>&1 | head -1
ask
```

```text
WARNING: Package(s) not found: humanize
Name: humanize
{"version":"v3"}
```

**Check:** the package is in the container, although nobody typed a build command.

## Cleaning up

Stop `watch` in the second terminal with `Ctrl+C`, then in the first one:

```bash
docker compose --progress quiet down --rmi local
docker image rm learn/hot:1 >/dev/null && echo "image removed"
cd ~ && rm -rf /tmp/dr-hot
```

```text
image removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
