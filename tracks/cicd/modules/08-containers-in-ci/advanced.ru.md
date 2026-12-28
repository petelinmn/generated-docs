---
title: "Контейнеры в CI: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Контейнеры в CI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Кэш сборки type=gha

```yaml
cache-from: type=gha
cache-to: type=gha,mode=max
```

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `mode` | `min` | `min` — только слои итогового образа; `max` — все слои, включая промежуточные стадии |
| `scope` | `buildkit` | ключ записи кэша; разным образам — разные значения |
| `ignore-error` | `false` | не валить сборку, если экспорт кэша не удался |
| `timeout` | `10m` | тайм-аут операций с кэшем |

- Кэш живёт в том же хранилище, что и `actions/cache`: те же правила доступа по веткам и вытеснения ([04 · Сборка и тесты в CI](../04-build-and-test/expert.ru.md#справочник)).
- Работает только через API кэша v2; нужны Buildx ≥ 0.21 и BuildKit ≥ 0.20 — свежие версии actions это обеспечивают.
- На недоверенных триггерах кэш только для чтения: экспорт падает с `failed to reserve cache`; `ignore-error=true` делает его необязательным.
- С драйвером `docker` кэш `gha` работает, только если в Docker включено хранилище образов containerd.
- Альтернатива — кэш в реестре (`type=registry,ref=…:buildcache`), см. [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/advanced.ru.md#кэш-сборки-в-реестре).

## Git context и путь

| | Git context (по умолчанию) | Путь (`context: .`) |
|---|---|---|
| Откуда код | BuildKit сам получает репозиторий по ссылке на коммит | рабочая папка после `actions/checkout` |
| Нужен checkout | нет | да |
| Изменения файлов в предыдущих шагах | **игнорируются** | учитываются |
| `.dockerignore` | применяется | применяется |

Если перед сборкой генерируется код, версия или собирается фронтенд — нужен путь `context: .`, иначе в образ попадёт содержимое коммита без этих изменений.

## Несколько платформ

```yaml
- uses: docker/setup-qemu-action@v4
- uses: docker/setup-buildx-action@v4
- uses: docker/build-push-action@v7
  with:
    context: .
    platforms: linux/amd64,linux/arm64
    push: true
    tags: ghcr.io/acme/shop:1.2.3
    cache-from: type=gha,scope=shop
    cache-to: type=gha,scope=shop,mode=max
```

- QEMU эмулирует arm64 на x64: просто, но медленно для компиляции.
- Быстрее — нативные раннеры (`ubuntu-24.04-arm`) в матрице и объединение образов в один манифест (`docker buildx imagetools create`).
- Мультиплатформенный образ нельзя загрузить `load: true` в классическое хранилище Docker: его публикуют в реестр.

## Job-контейнер

`jobs.<id>.container` запускает все шаги job внутри образа:

- воспроизводимое окружение с нужными инструментами (`psql` в примере [основ](basics.ru.md#service-containers-для-тестов));
- сервисы доступны по именам меток в общей сети Docker;
- JavaScript actions требуют Node.js в образе или запускаются через раннер; в минимальных образах (Alpine) часть actions может не работать;
- `credentials` — вход в приватный реестр для образа job и сервисов.

## Compose вместо services

Если тестам нужна связка из нескольких сервисов со своим `compose.yaml`, удобнее поднять её в шаге:

```yaml
- run: docker compose up -d --wait
- run: pytest -q tests/integration
- if: always()
  run: docker compose down -v
```

`--wait` ждёт health checks, `down -v` в `always()` убирает контейнеры и тома даже при падении.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- Многоэтапная сборка: [Docker: многоэтапная сборка и BuildKit](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- Compose: [Docker: Compose на практике](../../../docker/modules/09-compose-in-practice/overview.ru.md)

## Источники

- [Docker Docs: GitHub Actions cache backend](https://docs.docker.com/build/cache/backends/gha/)
- [Docker Docs: Cache storage backends — cache mode](https://docs.docker.com/build/cache/backends/)
- [Docker Docs: Cache management with GitHub Actions](https://docs.docker.com/build/ci/github-actions/cache/)
- [docker/build-push-action: Git context](https://github.com/docker/build-push-action#git-context)
