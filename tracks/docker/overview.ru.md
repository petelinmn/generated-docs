---
title: "Docker"
lang: ru
track: docker
kind: track
doc: overview
slug: docker
tags: [docker, containers, images, dockerfile, compose]
versions: "Docker Engine 29.6, Docker Compose 5.3, Docker Desktop (Windows, WSL2)"
default_level: 4
status: draft
updated: 2026-12-03
---

# Docker

🌐 **Русский** · [English](overview.en.md)

## Коротко

Docker — платформа для сборки и запуска приложений в контейнерах. Контейнер — это обычный процесс Linux, изолированный средствами ядра (пространства имён и cgroups) и запущенный из **образа**: неизменяемого набора слоёв с файловой системой и метаданными. Образ собирают из `Dockerfile`, хранят в реестре и запускают одинаково на ноутбуке, в CI и на сервере. Для нескольких связанных контейнеров используют Docker Compose.

**Пререквизиты:** модули 01–03 [трека Linux](../linux/overview.ru.md) (shell, файлы, права). Краткое введение в контейнеры есть и в [модуле Kubernetes «Контейнеры и Docker»](../kubernetes/modules/01-containers/overview.ru.md); этот трек разбирает тему глубже.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Где работать | Docker Desktop (Windows, бэкенд WSL2) или Docker Engine в Linux |
| CLI | `docker`, `docker compose`, `docker buildx` |
| Проверка Dockerfile | hadolint |
| Код модуля | `code/` — `examples/NN-name/` (Dockerfile, `compose.yaml`, исходники), `solutions/`, `tests/*.bats` |
| Запустить все тесты модуля | `bats tests` в папке `code/`: сборка образов и проверка запуска; контейнеры и образы тестов называются `learn-*` |
| Убрать за модулем | `docker rm -f $(docker ps -aq --filter name=learn-)`, `docker rmi` по образам `learn/*` |

> ⚠️ Примеры запускают контейнеры и публикуют порты. Используйте имена с префиксом `learn-`, свободные порты и не трогайте чужие контейнеры.

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Контейнеры и Docker](modules/01-containers-and-docker/overview.ru.md) — что такое контейнер, `run`, `ps`, `exec`, `logs`, жизненный цикл, порты
- [02 · Образы и реестры](modules/02-images-and-registries/overview.ru.md) — слои, теги и дайджесты, pull и push, локальный реестр
- [03 · Dockerfile](modules/03-dockerfile/overview.ru.md) — инструкции, кэш слоёв, ENTRYPOINT и CMD, `.dockerignore`, PID 1
- [04 · Тома и данные](modules/04-volumes-and-data/overview.ru.md) — тома, bind mount, tmpfs, сохранность данных
- [05 · Сети](modules/05-networking/overview.ru.md) — bridge, DNS между контейнерами, публикация портов, host и none
- [06 · Docker Compose](modules/06-compose/overview.ru.md) — многоконтейнерные приложения, сервисы, сети и тома

### Часть 2. Продвинутые темы

- [07 · Multi-stage сборка и BuildKit](modules/07-multi-stage-and-buildkit/overview.ru.md) — этапы, кэш-маунты, секреты сборки
- [08 · Оптимизация и безопасность образов](modules/08-image-optimization-and-security/overview.ru.md) — размер, базовые образы, не-root, сканирование
- [09 · Compose на практике](modules/09-compose-in-practice/overview.ru.md) — профили, healthcheck, зависимости, переопределения
- [10 · Настройка запуска](modules/10-runtime-configuration/overview.ru.md) — лимиты ресурсов, политики перезапуска, логи, переменные окружения
- [11 · Реестры и CI](modules/11-registries-and-ci/overview.ru.md) — стратегия тегов, кэш сборки в CI, публикация образов

### Часть 3. Темы для опытных

- [12 · Внутреннее устройство](modules/12-internals/overview.ru.md) — namespaces, cgroups, overlayfs, containerd и runc, OCI
- [13 · Безопасность: углублённо](modules/13-security-deep-dive/overview.ru.md) — capabilities, seccomp, rootless, read-only, секреты
- [14 · Диагностика](modules/14-troubleshooting/overview.ru.md) — упавшие контейнеры, сеть, место на диске, `docker events` и `inspect`
- [15 · Мультиплатформенность и цепочка поставок](modules/15-multi-platform-and-supply-chain/overview.ru.md) — buildx, SBOM, подпись образов

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Инструменты

- [dive](tools/dive/overview.ru.md) — анализ слоёв образа
- [hadolint](tools/hadolint/overview.ru.md) — линтер Dockerfile
- [lazydocker](tools/lazydocker/overview.ru.md) — терминальный интерфейс для Docker

## Рецепты

- [Контейнеризация приложения на Python](recipes/containerize-python-app/overview.ru.md) — Dockerfile, зависимости, не-root
- [Контейнеризация приложения на .NET](recipes/containerize-dotnet-app/overview.ru.md) — multi-stage сборка и минимальный образ
- [Приложение с базой данных в Compose](recipes/compose-app-with-db/overview.ru.md) — приложение, БД, тома и healthcheck
- [Минимальный образ](recipes/minimal-image/overview.ru.md) — от сотен мегабайт к десяткам
- [Разработка с горячей перезагрузкой](recipes/hot-reload-dev/overview.ru.md) — bind mount и Compose Watch

## Проекты

- [Контейнеризация многосервисного приложения](projects/containerize-multi-service-app/overview.ru.md) — три сервиса, Compose, healthcheck, тома
- [Сократить образ](projects/shrink-an-image/overview.ru.md) — пошаговое уменьшение и укрепление образа

## Связанные треки

- [Linux](../linux/overview.ru.md) — фундамент: процессы, права, сеть, namespaces и cgroups
- [Kubernetes](../kubernetes/overview.ru.md) — оркестрация контейнеров; образы из этого трека запускаются там
- [Python](../python/overview.ru.md), [C# / .NET](../csharp/overview.ru.md) — приложения для контейнеризации
- [CI/CD](../cicd/overview.ru.md) — конвейеры, которые собирают и публикуют образы
- на каких механизмах ядра стоят контейнеры: [Виртуализация и контейнеры](../operating-systems/modules/10-virtualization/overview.ru.md)
- [Безопасность инфраструктуры: безопасность контейнеров](../infrastructure-security/modules/05-container-security/overview.ru.md)
- [Тестирование](../testing/overview.ru.md)
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)

## Источники

- [Документация Docker](https://docs.docker.com/)
- [Dockerfile reference](https://docs.docker.com/reference/dockerfile/)
- [Open Container Initiative](https://opencontainers.org/)
