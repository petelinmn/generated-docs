---
title: "Docker Compose"
lang: ru
track: docker
kind: module
doc: overview
slug: 06-compose
part: 1
levels: [1, 2, 3, 4]
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker Compose

🌐 **Русский** · [English](overview.en.md)

> Compose описывает многоконтейнерное приложение одним файлом: сервисы, сети и тома поднимаются и удаляются одной командой.

## Коротко

**Docker Compose** читает файл `compose.yaml` и создаёт по нему **проект**: контейнеры (сервисы), общую сеть и тома. Вместо длинных `docker run` с десятком флагов вы пишете декларативное описание и выполняете `docker compose up -d` и `docker compose down`.

## Ключевые идеи

- **Сервис:** описание контейнера (образ или сборка, порты, тома, переменные, зависимости).
- **Проект:** набор сервисов с общим именем; все ресурсы получают префикс проекта.
- **Сеть по умолчанию:** Compose создаёт пользовательскую сеть проекта — сервисы видят друг друга по имени сервиса.
- **Тома верхнего уровня:** объявляются в `volumes:` и подключаются к сервисам.
- **`depends_on`:** порядок запуска; готовность сервиса сам по себе не проверяет.
- **Команды:** `up`, `down`, `ps`, `logs`, `exec`, `config`.

## Минимальный пример

```yaml
name: learn-compose
services:
  web:
    image: nginx:1.27-alpine
    ports:
      - "18082:80"
    volumes:
      - data:/usr/share/nginx/html
    depends_on:
      - writer
  writer:
    image: alpine:3.20
    command: sh -c "echo 'hello from compose' > /data/index.html && sleep 300"
    volumes:
      - data:/data
volumes:
  data:
```

```console
$ docker compose up -d
$ curl -s http://localhost:18082
hello from compose
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что использовать |
|---|---|
| Приложение из нескольких контейнеров на одном хосте | Compose |
| Локальная разработка с базой данных | Compose |
| Один контейнер | `docker run` |
| Кластер из многих узлов | Kubernetes |

- ❌ Compose не заменяет оркестратор: он работает на одном хосте.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | файл, `up`/`down`, сеть и тома проекта |
| [2. Продвинутая теория](advanced.ru.md) | переменные, `healthcheck` и `depends_on`, профили, override-файлы |
| [3. Экспертная теория](expert.ru.md) | справочник ключей, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 06-compose level 5` |
| 6. Тесты | пока не создан — `/learn docker 06-compose level 6` |

## Связанные материалы

- Раньше: [04 · Тома и данные](../04-volumes-and-data/overview.ru.md), [05 · Сети](../05-networking/overview.ru.md), [03 · Dockerfile](../03-dockerfile/overview.ru.md)
- Оркестрация: [Kubernetes · Deployments](../../../kubernetes/modules/05-deployments/overview.ru.md)
- Дальше: [09 · Compose на практике](../09-compose-in-practice/overview.ru.md)
- [Приложение с базой данных в Compose](../../recipes/compose-app-with-db/overview.ru.md) — рецепт: том, healthcheck, порядок запуска
- [Разработка с горячей перезагрузкой](../../recipes/hot-reload-dev/overview.ru.md)
- [lazydocker](../../tools/lazydocker/overview.ru.md)
