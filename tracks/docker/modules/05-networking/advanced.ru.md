---
title: "Сети Docker: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Сети Docker: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md).

## Псевдонимы

```console
$ docker run -d --name learn-bn --network learn-net --network-alias site nginx:1.27-alpine
$ docker run --rm --network learn-net alpine:3.20 wget -qO- http://site | head -1
<!DOCTYPE html>
```

`--network-alias site` даёт контейнеру второе имя в этой сети. Несколько контейнеров с одним псевдонимом образуют простую балансировку по DNS (ответ содержит несколько адресов).

## Несколько сетей

Контейнер можно подключить к нескольким сетям (`docker network connect сеть контейнер`) и тем самым разделить трафик: например, веб-сервер видит и «внешнюю», и «внутреннюю» сеть, а база данных — только внутреннюю.

## Привязка порта к интерфейсу

`-p 127.0.0.1:18081:80` открывает порт только на loopback хоста: снаружи он недоступен. Без адреса порт слушает на всех интерфейсах. Для локальной разработки лучше привязывать к `127.0.0.1`.

## Лучшие практики

- Своя сеть на приложение; имена сервисов вместо IP.
- Порты наружу — только для точек входа (веб-сервер, API), не для баз данных.
- Привязка к `127.0.0.1`, если доступ нужен только с этого хоста.
- Проверяйте связность изнутри: `docker exec … wget`/`nslookup`.

## Частые ошибки

- ❌ Приложение слушает `127.0.0.1` внутри контейнера и недоступно снаружи → ✅ слушайте `0.0.0.0`.
- ❌ Порт опубликован, но запрос идёт на другой порт хоста → ✅ проверьте `docker port имя`.
- ❌ Контейнер в сети по умолчанию ищет соседа по имени → ✅ пользовательская сеть.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Container networking — Docker Docs](https://docs.docker.com/engine/network/)
- [docker network connect — Docker Docs](https://docs.docker.com/reference/cli/docker/network/connect/)
