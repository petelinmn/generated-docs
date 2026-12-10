---
title: "Контейнеры и Docker"
lang: ru
track: kubernetes
kind: module
doc: overview
slug: 01-containers
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [container, docker, image, dockerfile, multi-stage-build, registry, oci, layers]
versions: "Docker Engine 29.6.1 (BuildKit), Go 1.24 для примеров"
status: draft
updated: 2026-12-10
---

# Контейнеры и Docker

🌐 **Русский** · [English](overview.en.md)

## Коротко

Контейнер — обычный процесс Linux, который ядро изолирует от остальных (namespaces) и ограничивает по ресурсам (cgroups). Это не виртуальная машина: ядро общее с хостом. Образ (image) — неизменяемый набор слоёв с файлами приложения и метаданными запуска; из одного образа запускают сколько угодно контейнеров. Kubernetes запускает именно образы, поэтому без понимания Dockerfile, слоёв и реестров дальше не продвинуться.

## Ключевые идеи

- **Образ ≠ контейнер.** Образ — шаблон только для чтения, контейнер — его запущенный экземпляр с тонким слоем для записи. Всё, что контейнер записал, исчезает вместе с ним, если не вынесено в volume.
- **Образ состоит из слоёв.** Каждая инструкция `RUN`, `COPY`, `ADD` создаёт слой. Слои кэшируются и переиспользуются, поэтому порядок инструкций в Dockerfile влияет на скорость сборки.
- **Слой нельзя «удалить».** `RUN rm` в следующем слое лишь скрывает файл: образ с удалённым файлом в 20 МБ весит на 20 МБ больше базового.
- **Multi-stage сборка** отделяет инструменты сборки от рантайма: образ приложения на Go уменьшился с 516 МБ до 12.8 МБ.
- **Тег изменяем, digest — нет.** `app:1.0` может сегодня указывать на один образ, а завтра на другой; `app@sha256:…` — всегда на один и тот же.
- **Реестр** хранит образы; имя образа — `реестр/репозиторий:тег`. Kubernetes скачивает образы из реестра на ноды.
- **Приложение для контейнера** — один процесс в foreground, логи в stdout/stderr, конфигурация через переменные окружения, корректная реакция на `SIGTERM`.

## Минимальный пример

```dockerfile
# syntax=docker/dockerfile:1
FROM golang:1.24-alpine AS build
WORKDIR /src
COPY go.mod ./
COPY *.go ./
RUN CGO_ENABLED=0 go build -o /hello .

FROM scratch
COPY --from=build /hello /hello
EXPOSE 8080
ENTRYPOINT ["/hello"]
```

```text
$ docker build -t hello:multi .
$ docker run -d --name h1 -p 18080:8080 hello:multi
$ curl -s localhost:18080
Hello from 74d74856967e
```

Подробно, с исходным кодом приложения, — в [базовой теории](basics.ru.md).

## Когда применять, а когда нет

- ✅ Любое серверное приложение, которое должно одинаково запускаться на ноутбуке, в CI и в кластере.
- ✅ Изоляция зависимостей: разные версии рантаймов на одном хосте.
- ❌ Приложению нужно своё ядро или драйверы ядра: контейнер использует ядро хоста.
- ❌ Хранение данных «внутри» контейнера: после удаления контейнера они пропадут.
- ❌ Контейнер как граница безопасности для недоверенного кода: изоляция слабее, чем у виртуальной машины.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | образ и контейнер, Dockerfile, сборка и запуск, порты и переменные, слои и кэш, volume, реестры |
| [2. Продвинутая теория](advanced.ru.md) | multi-stage, `.dockerignore`, не-root пользователь, `ENTRYPOINT` и `CMD`, PID 1 и `SIGTERM`, теги и digest, выбор базового образа |
| [3. Экспертная теория](expert.ru.md) | устройство образа (OCI), цепочка dockerd → containerd → runc, справочник Dockerfile и `docker run`, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) с решениями |
| [5. Запускаемые примеры](code/examples/) | приложение на Go, Dockerfile примеров и подвохов, манифесты для kind и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | `bats tests` в папке `code/`: kubeconform и проверка в кластере kind |

## Связанные материалы

- Пререквизиты: [трек Linux](../../../linux/overview.ru.md) — процессы, namespaces и cgroups, на которых построены контейнеры
- Дальше: [02 · Архитектура Kubernetes](../02-architecture/overview.ru.md)
- То же в других треках: [Testcontainers для C#](../../../csharp/libraries/testcontainers/overview.ru.md) — запуск контейнеров из тестов
- [Linux 01 · Подготовка окружения](../../../linux/modules/01-setup/overview.ru.md)
- Практика Docker: [Docker · 01 Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md), [03 · Dockerfile](../../../docker/modules/03-dockerfile/overview.ru.md)
- Docker: [Docker · 12 Внутреннее устройство](../../../docker/modules/12-internals/overview.ru.md)
