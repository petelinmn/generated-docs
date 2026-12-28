---
title: "Compose на практике: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Compose на практике: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Фрагменты этого раздела не запускались как отдельные проекты; синтаксис — по Compose Specification.

## Приоритет переменных

От высшего к низшему (для подстановки `${VAR}` в файле): переменные оболочки; значения из `--env-file`/`.env`; значение по умолчанию в самом выражении (`:-`). В запуске выше `GREETING=shell` перекрыл `.env`. Подробный порядок — в документации.

## Несколько файлов и include

- `-f compose.yaml -f compose.prod.yaml` — слияние в заданном порядке; поздние файлы перекрывают ранние.
- `include:` подключает другие compose-файлы как часть проекта (полезно для общих сервисов).
- `extends:` повторно использует описание сервиса.

## Секреты и конфигурации

```yaml
services:
  app:
    image: learn/app:1
    secrets:
      - db_password
secrets:
  db_password:
    file: ./db_password.txt
```

Секрет монтируется в контейнер как файл `/run/secrets/db_password`: он не попадает в переменные окружения и в образ. Файл с секретом не коммитят.

## Ресурсы и перезапуск

```yaml
services:
  app:
    restart: unless-stopped
    deploy:
      resources:
        limits:
          cpus: "0.5"
          memory: 256M
```

`restart` задаёт политику ([модуль 01](../01-containers-and-docker/advanced.ru.md#политики-перезапуска)), `deploy.resources` — лимиты.

## Лучшие практики

- `healthcheck` у каждого сервиса, от которого кто-то зависит.
- Профили для отладки, override-файл для dev, отдельный файл для prod.
- Секреты — через `secrets`, не через переменные окружения.
- `docker compose config` в CI для проверки файла.

## Частые ошибки

- ❌ Слишком частая проверка здоровья, нагружающая сервис → ✅ разумные `interval` и `retries`.
- ❌ Имя проекта по умолчанию совпадает у разных папок → ✅ `name:`.
- ❌ Секрет в `environment` → ✅ `secrets`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Secrets in Compose — Docker Docs](https://docs.docker.com/compose/how-tos/use-secrets/)
- [Include — Docker Docs](https://docs.docker.com/compose/how-tos/multiple-compose-files/include/)
- [Extend — Docker Docs](https://docs.docker.com/compose/how-tos/multiple-compose-files/extends/)
