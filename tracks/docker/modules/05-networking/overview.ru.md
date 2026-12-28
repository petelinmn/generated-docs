---
title: "Сети Docker"
lang: ru
track: docker
kind: module
doc: overview
slug: 05-networking
part: 1
levels: [1, 2, 3, 4]
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Сети Docker

🌐 **Русский** · [English](overview.en.md)

> Контейнеры общаются через виртуальные сети Docker: в пользовательской сети они находят друг друга по имени, а наружу порты открываются явно.

## Коротко

У каждого контейнера свой сетевой стек (пространство имён `net`). Docker соединяет контейнеры виртуальными сетями. Главный тип — **bridge**: в пользовательской bridge-сети работает DNS по именам контейнеров, в сети по умолчанию — нет. Наружу порт открывает флаг `-p`. Режим `--network none` оставляет только loopback.

## Ключевые идеи

- **Пользовательская bridge-сеть:** `docker network create` и `--network имя` — контейнеры видят друг друга по имени.
- **Сеть bridge по умолчанию:** без DNS по именам; для новых проектов не подходит.
- **`none`:** только `lo`, полная сетевая изоляция.
- **Публикация портов:** `-p хост:контейнер` открывает порт контейнера на хосте.
- **Внутри сети порты не публикуют:** контейнеры обращаются друг к другу по имени и порту контейнера.
- **Псевдонимы:** `--network-alias` даёт дополнительное имя.

## Минимальный пример

```console
$ docker network create learn-net
<network id>
$ docker run -d --name learn-w1 --network learn-net nginx:1.27-alpine
<container id>
$ docker run --rm --network learn-net alpine:3.20 wget -qO- http://learn-w1 | head -4   # DNS by name
<!DOCTYPE html>
<html>
<head>
<title>Welcome to nginx!</title>
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что использовать |
|---|---|
| Несколько контейнеров одного приложения | пользовательская bridge-сеть |
| Доступ с хоста | `-p` |
| Задача без сети | `--network none` |
| Контейнеры на разных хостах | overlay (Swarm) или Kubernetes |

- ❌ Не обращайтесь к контейнерам по IP-адресам: они меняются.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | bridge, DNS по имени, `-p`, `none` |
| [2. Продвинутая теория](advanced.ru.md) | псевдонимы, несколько сетей, привязка порта к интерфейсу |
| [3. Экспертная теория](expert.ru.md) | драйверы, справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 05-networking level 5` |
| 6. Тесты | пока не создан — `/learn docker 05-networking level 6` |

## Связанные материалы

- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/overview.ru.md), [04 · Тома и данные](../04-volumes-and-data/overview.ru.md)
- Дальше: [06 · Docker Compose](../06-compose/overview.ru.md)
- В Kubernetes: [Сервисы](../../../kubernetes/modules/06-services/overview.ru.md)
- Основа: [Linux: сеть](../../../linux/modules/10-networking/overview.ru.md)
