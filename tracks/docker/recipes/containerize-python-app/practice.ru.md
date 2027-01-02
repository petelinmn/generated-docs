---
title: "Практикум: Контейнеризация Python-приложения"
lang: ru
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

# Практикум: Контейнеризация Python-приложения

🌐 **Русский** · [English](practice.en.md)

Flask-приложение упаковывается в образ сначала «в лоб», затем недостатки исправляются по одному: кэш, пользователь, лишние файлы, проверка здоровья, остановка.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен запущенный Docker, Python на компьютере не нужен. Порт 18101 должен быть свободен.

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

Функция ждёт, пока приложение начнёт отвечать: сразу после `docker run` порт ещё закрыт.

```bash
wait_up() { for i in $(seq 1 40); do curl -sf "$1" >/dev/null && return 0; sleep 0.5; done; echo "no answer from $1"; return 1; }
```

## Часть 1. Наивный образ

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

**Проверка:** приложение отвечает, но работает от root (`"uid":0`), а в образ попал `.env`.

## Часть 2. Кэш зависимостей

Правка кода меняет слой `COPY . .`, и все слои после него собираются заново, включая `pip install`.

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

**Проверка:** у `COPY requirements.txt` и `RUN pip install` стоит `CACHED`: после правки кода зависимости не скачиваются.

## Часть 3. Пользователь и лишние файлы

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

**Проверка:** `uid` равен 10001, `.env` в образе нет, запись в `/app` запрещена.

## Часть 4. Проверка здоровья

```bash
for i in $(seq 1 20); do s=$(docker inspect -f '{{.State.Health.Status}}' learn-rpy); [ "$s" = healthy ] && break; sleep 1; done; echo "$s"
docker ps --filter name=learn-rpy --format '{{.Names}}: {{.Status}}' | sed 's/Up [0-9]* seconds/Up N seconds/'
```

```text
healthy
learn-rpy: Up N seconds (healthy)
```

Docker только показывает состояние `unhealthy`, но сам контейнер не перезапускает: это делает оркестратор.

## Часть 5. Остановка без потерь

`docker stop` посылает `SIGTERM` процессу с PID 1. В форме exec это gunicorn, и он завершается сам; в форме shell сигнал может остаться у `/bin/sh`.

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

**Проверка:** в логе есть `Handling signal: term`, код выхода 0. Код 137 означал бы, что процесс убит по тайм-ауту.

## Убрать за собой

```bash
docker rm -f learn-rpy
docker image rm learn/rpy:1 learn/rpy:2 >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dr-python
```

```text
learn-rpy
images removed
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
