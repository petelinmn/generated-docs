---
title: "Контейнеры в CI: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Контейнеры в CI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Справочник

### Docker actions (актуальные мажорные версии)

| Action | Версия | Назначение |
|---|---|---|
| `docker/setup-buildx-action` | v4 | настроить Buildx и сборщик (`driver`: `docker-container` по умолчанию, `docker`, `kubernetes`, `remote`) |
| `docker/setup-qemu-action` | v4 | эмуляция других архитектур |
| `docker/login-action` | v4 | вход в реестр (`registry`, `username`, `password`) |
| `docker/metadata-action` | v6 | теги и OCI-метки из события |
| `docker/build-push-action` | v7 | сборка и публикация |

### Входы `build-push-action`

| Вход | Смысл |
|---|---|
| `context` | по умолчанию Git context; `.` — путь |
| `file` | путь к Dockerfile |
| `push`, `load` | отправить в реестр / загрузить в Docker; оба `false` по умолчанию |
| `tags`, `labels` | теги и метки (обычно из metadata-action) |
| `platforms` | список платформ |
| `build-args`, `target` | аргументы сборки, целевая стадия |
| `secrets`, `secret-files`, `ssh` | секреты сборки BuildKit (не попадают в слои) |
| `cache-from`, `cache-to` | кэш (`type=gha`, `type=registry`, `type=local`) |
| `provenance`, `sbom` | аттестации происхождения и состава ([15 · Цепочка поставок](../15-supply-chain/advanced.ru.md)) |
| выходы `imageid`, `digest`, `metadata` | результат сборки |

### `services` и `container`

| Ключ | Смысл |
|---|---|
| `image` | образ сервиса |
| `env` | переменные контейнера |
| `ports` | проброс портов на хост раннера (нужен, когда job не в контейнере) |
| `volumes` | тома |
| `options` | флаги `docker create` (`--health-cmd`, `--health-interval`, …) |
| `credentials` | `username`/`password` для приватного реестра |
| `command`, `entrypoint` | переопределение команды и точки входа |
| Платформа | только Linux-раннеры |

### Имя хоста сервиса

| Job | Адрес сервиса |
|---|---|
| в контейнере (`container:`) | метка сервиса (`postgres:5432`), порты не нужны |
| прямо на раннере | `localhost:<порт из ports>` |

## Внутреннее устройство

1. **Buildx** — клиент BuildKit. Драйвер `docker` собирает внутри демона Docker раннера (как в примере), `docker-container` запускает отдельный контейнер BuildKit — он поддерживает все экспортёры кэша и мультиплатформенные сборки.
2. **Git context:** BuildKit получает исходники по URL репозитория и SHA коммита; токен для приватного репозитория action передаёт сам.
3. **`type=gha`** обращается к сервису кэша GitHub Actions по URL и токену, которые action берёт из окружения раннера; каждый слой — отдельная запись кэша.
4. **Service containers:** раннер создаёт сеть Docker, запускает сервисы с метками как сетевыми алиасами, ждёт health checks, затем запускает шаги (в job-контейнере в той же сети). После job контейнеры и сеть удаляются.
5. Отчёт о сборке (build record) action выгружает как артефакт и показывает в сводке запуска — в логе act это строки `Uploading … .dockerbuild as an artifact`.

## Подвохи

### Изменения перед сборкой не попали в образ

Шаг записал `version.txt`, а образ собран со старой версией: action по умолчанию использует Git context, который игнорирует изменения в рабочей папке. Решение — `context: .`.

### Один scope на несколько образов

Два `build-push-action` в одном репозитории с `cache-to: type=gha` без `scope` пишут в один ключ `buildkit` и вытесняют кэш друг друга: каждая сборка снова холодная. Задайте `scope=<имя образа>`.

### Регистр в имени образа

`ghcr.io/${{ github.repository }}` для репозитория `Acme/Shop` даёт имя с заглавными буквами, и push падает: имена в реестре только в нижнем регистре. Используйте `docker/metadata-action` (приводит имя к нижнему регистру) или `${GITHUB_REPOSITORY,,}` в bash.

### `latest` на каждой ветке

Тег `latest`, проставляемый на каждый push в любую ветку, указывает на случайный последний собранный образ. metadata-action по умолчанию ставит `latest` только для тегов и semver.

### Порт сервиса занят на self-hosted раннере

`ports: - 5432:5432` на self-hosted раннере конфликтует с уже запущенной базой. Используйте job-контейнер (порты не нужны) или динамический порт: `- 5432` и адрес из `job.services.postgres.ports['5432']`.

### `localhost` в job-контейнере

Внутри `container:` `localhost` — это сам job-контейнер. Сервис доступен по имени метки.

## Компромиссы и альтернативы

- **`type=gha` или кэш в реестре:** `gha` не требует реестра, но ограничен 10 ГБ кэша репозитория и правилами веток; реестр масштабируется и общий для всех веток и машин, но требует прав записи.
- **QEMU или нативные arm-раннеры:** QEMU — один job и простота, нативные раннеры — в разы быстрее для компиляции.
- **services или Docker Compose в шаге:** services проще и видны в YAML workflow; Compose повторяет локальное окружение разработчика.
- **GHCR или Docker Hub / облачный реестр:** GHCR интегрирован с правами GitHub и `GITHUB_TOKEN`; облачный реестр ближе к месту развёртывания.

## Вопросы с собеседований

<details><summary>1. Почему образы в CI собирают через `docker/build-push-action`, а не `docker build`?</summary>

Action даёт BuildKit через Buildx: кэш (`type=gha`, реестр), несколько платформ, метки и аттестации, единые входы `push`/`load`/`tags`. `docker build` в `run` тоже работает, но всё это придётся настраивать вручную.

→ [basics](basics.ru.md#сборка-образа)

</details>

<details><summary>2. Что значат `push` и `load` и каково их значение по умолчанию?</summary>

`push: true` — отправить образ в реестр, `load: true` — загрузить в локальный Docker раннера (для `docker run` в следующих шагах). По умолчанию оба `false`: образ только собирается.

→ [basics](basics.ru.md#сборка-образа)

</details>

<details><summary>3. Какие права нужны, чтобы публиковать в GHCR через `GITHUB_TOKEN`?</summary>

`packages: write` (и `contents: read` для checkout). Вход — `docker/login-action` с `registry: ghcr.io`, `username: ${{ github.actor }}`, `password: ${{ secrets.GITHUB_TOKEN }}`.

→ [basics](basics.ru.md#публикация-в-ghcr)

</details>

<details><summary>4. Почему образ на PR собирают, но не публикуют?</summary>

PR из форков не имеют секретов и прав на запись, а непроверенный код не должен попадать в реестр. Сборка на PR проверяет Dockerfile, публикация — на `main` и тегах.

→ [basics](basics.ru.md#публикация-в-ghcr)

</details>

<details><summary>5. Чем `mode=min` отличается от `mode=max` у кэша?</summary>

`min` (по умолчанию) кэширует только слои итогового образа, `max` — все слои, включая промежуточные стадии multi-stage. `max` больше, но чаще даёт попадания.

→ [advanced](advanced.ru.md#кэш-сборки-typegha)

</details>

<details><summary>6. Зачем `scope` у `type=gha`?</summary>

Это ключ записи кэша, по умолчанию `buildkit`. Несколько образов в одном репозитории без разных `scope` перезаписывают кэш друг друга.

→ [expert](expert.ru.md#один-scope-на-несколько-образов)

</details>

<details><summary>7. Что такое Git context у `build-push-action`?</summary>

По умолчанию action сам получает код из Git по ссылке на коммит, checkout не нужен. Изменения файлов в предыдущих шагах при этом игнорируются; для них нужен `context: .` и checkout.

→ [advanced](advanced.ru.md#git-context-и-путь)

</details>

<details><summary>8. Как обратиться к service container из job?</summary>

Если job выполняется в контейнере (`container:`), имя хоста — метка сервиса (`postgres`), порты публиковать не нужно. Если job идёт прямо на раннере — `localhost` и проброс `ports`.

→ [basics](basics.ru.md#service-containers-для-тестов)

</details>

<details><summary>9. Как дождаться готовности базы в service container?</summary>

Через health check в `options` (`--health-cmd pg_isready` и интервалы): раннер ждёт, пока сервис станет healthy, прежде чем запускать шаги.

→ [basics](basics.ru.md#service-containers-для-тестов)

</details>

<details><summary>10. Можно ли использовать service containers на Windows или macOS раннерах?</summary>

Нет: service containers, job-контейнеры и Docker actions требуют Linux-раннер.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>11. Как собрать образ для arm64 на x64-раннере?</summary>

`docker/setup-qemu-action` для эмуляции и `platforms: linux/amd64,linux/arm64`; быстрее — отдельные jobs на `ubuntu-24.04-arm` и объединение манифестов.

→ [advanced](advanced.ru.md#несколько-платформ)

</details>

<details><summary>12. Почему `ghcr.io/${{ github.repository }}` может не сработать?</summary>

Имя образа в реестре должно быть в нижнем регистре, а `github.repository` сохраняет регистр владельца и репозитория (`Acme/Shop`). `docker/metadata-action` приводит имя к нижнему регистру.

→ [expert](expert.ru.md#регистр-в-имени-образа)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Кэш и его правила: [04 · Сборка и тесты в CI](../04-build-and-test/expert.ru.md)
- Безопасность образов: [Docker: оптимизация и безопасность образа](../../../docker/modules/08-image-optimization-and-security/overview.ru.md)

## Источники

- [docker/build-push-action — inputs](https://github.com/docker/build-push-action#inputs)
- [docker/metadata-action — tags input](https://github.com/docker/metadata-action#tags-input)
- [Docker Docs: GitHub Actions cache backend](https://docs.docker.com/build/cache/backends/gha/)
- [GitHub Docs: Use Docker service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/use-docker-service-containers)
- [GitHub Docs: Working with the Container registry](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
