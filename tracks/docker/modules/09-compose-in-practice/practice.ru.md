---
title: "Практикум: Compose на практике"
lang: ru
track: docker
kind: module
doc: practice
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Практикум: Compose на практике

🌐 **Русский** · [English](practice.en.md)

Переменные и их приоритет, несколько файлов, профили, секреты и конфиги, ограничения ресурсов и перезапуск. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Порт 18090 должен быть свободен.

```bash
docker pull -q alpine:3.20
docker pull -q nginx:1.27-alpine
mkdir -p /tmp/docker09 && cd /tmp/docker09
```

```text
docker.io/library/alpine:3.20
docker.io/library/nginx:1.27-alpine
```

## Часть 1. Проект с готовностью сервиса и профилем

```bash
cat > compose.yaml <<'EOT'
name: learn-prac
services:
  api:
    image: nginx:1.27-alpine
    ports:
      - "${API_PORT:-18090}:80"
    healthcheck:
      test: ["CMD", "wget", "-q", "-O", "/dev/null", "http://127.0.0.1/"]
      interval: 1s
      retries: 10
  client:
    image: alpine:3.20
    command: sh -c "wget -qO- http://api | head -1; echo GREETING=$$GREETING"
    environment:
      GREETING: ${GREETING:-hello}
    depends_on:
      api:
        condition: service_healthy
  debug:
    image: alpine:3.20
    command: sleep 300
    profiles: [debug]
EOT
docker compose config --services                      # the debug profile is off
docker compose --profile debug config --services
docker compose --progress quiet up -d --quiet-pull client              # starts api first and waits for healthy
sleep 2
docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'
docker compose logs --no-log-prefix client
```

```text
api
client
api
client
debug
api running healthy
client exited
<!DOCTYPE html>
GREETING=hello
```

**Проверка:** `api` в состоянии `healthy`, `client` отработал и вышел.

## Часть 2. Приоритет переменных

Значение из оболочки сильнее `.env`, а `.env` сильнее значения по умолчанию в файле.

```bash
docker compose config | grep 'GREETING:'                        # the default from the file
echo "GREETING=from-env-file" > .env
docker compose config | grep 'GREETING:'                        # .env
GREETING=from-shell docker compose config | grep 'GREETING:'    # the shell wins
```

```text
      GREETING: hello
      GREETING: from-env-file
      GREETING: from-shell
```

## Часть 3. Несколько файлов

```bash
cat > compose.override.yaml <<'EOT'
services:
  api:
    environment:
      MODE: dev
EOT
cat > compose.prod.yaml <<'EOT'
services:
  api:
    environment:
      MODE: prod
    deploy:
      resources:
        limits:
          memory: 64M
    restart: unless-stopped
EOT
docker compose config | grep 'MODE:'                                             # override is merged by itself
docker compose -f compose.yaml -f compose.prod.yaml config | grep 'MODE:'        # explicit files: no override
docker compose --progress quiet -f compose.yaml -f compose.prod.yaml up -d api
docker inspect -f 'memory={{.HostConfig.Memory}} restart={{.HostConfig.RestartPolicy.Name}}' learn-prac-api-1
```

```text
      MODE: dev
      MODE: prod
memory=67108864 restart=unless-stopped
```

## Часть 4. Секреты и конфиги

```bash
echo "db-password" > db.txt
cat > compose.secret.yaml <<'EOT'
name: learn-secret
services:
  app:
    image: alpine:3.20
    command: sh -c 'ls /run/secrets; cat /run/secrets/db; cat /etc/app.conf'
    secrets: [db]
    configs:
      - source: app
        target: /etc/app.conf
secrets:
  db:
    file: ./db.txt
configs:
  app:
    content: "mode=demo"
EOT
docker compose -f compose.secret.yaml run --rm -T app
```

```text
 Network learn-secret_default  Creating
 Network learn-secret_default  Created
db
db-password
mode=demo
```

**Проверка:** секрет виден файлом в `/run/secrets`, а не переменной окружения.

## Убрать за собой

```bash
docker compose --progress quiet --profile debug down -v
docker compose --progress quiet -f compose.secret.yaml down -v
cd ~ && rm -rf /tmp/docker09
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
