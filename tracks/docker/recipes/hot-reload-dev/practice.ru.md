---
title: "Практикум: Разработка с горячей перезагрузкой"
lang: ru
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

# Практикум: Разработка с горячей перезагрузкой

🌐 **Русский** · [English](practice.en.md)

Правка файла на компьютере сразу видна в работающем контейнере. Сначала это делается монтированием файла, затем — через Compose Watch, который умеет ещё и пересобирать образ.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker и Compose 2.22 или новее: с этой версии есть `watch`. Порт 18131 должен быть свободен.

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

## Часть 1. Без перезагрузки: правка не видна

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

**Проверка:** ответ не изменился: в контейнере лежит копия файла, сделанная при сборке.

## Часть 2. Монтирование файла

Нужны две вещи: контейнер должен видеть файл с компьютера (`volumes`), а приложение — перечитывать его (`--debug`).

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

**Проверка:** ответ стал `v2` без пересборки, в логе есть строка о замеченном изменении.

Монтирование одного файла привязано к самому файлу. Редактор, который сохраняет через новый файл и переименование, на Linux может «отвязать» его: контейнер продолжит видеть старую версию. Монтирование каталога от этого не зависит.

```bash
docker compose --progress quiet down
```

## Часть 3. Compose Watch: копирование по событию

Раздел `develop.watch` заменяет монтирование: `sync` копирует изменённый файл в контейнер, `rebuild` пересобирает образ.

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

Наблюдение работает, пока открыт терминал, поэтому для него нужен второй. Перейдите в нём в ту же папку и оставьте команду работать:

```bash
cd /tmp/dr-hot && docker compose watch --no-up               # second terminal
```

В первом терминале измените файл:

```bash
sed -i 's/v2/v3/' app.py
sleep 6; ask
```

```text
{"version":"v3"}
```

**Проверка:** ответ стал `v3`: файл скопирован в контейнер, Flask перезагрузился.

## Часть 4. Новая зависимость

Новый пакет нельзя «подложить» файлом, его нужно установить. Правило `rebuild` делает это само.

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

**Проверка:** пакет появился в контейнере, хотя команду сборки никто не вводил.

## Убрать за собой

Остановите `watch` во втором терминале клавишами `Ctrl+C`, затем в первом:

```bash
docker compose --progress quiet down --rmi local
docker image rm learn/hot:1 >/dev/null && echo "image removed"
cd ~ && rm -rf /tmp/dr-hot
```

```text
image removed
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
