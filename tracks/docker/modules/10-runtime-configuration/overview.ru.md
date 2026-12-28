---
title: "Конфигурация во время выполнения"
lang: ru
track: docker
kind: module
doc: overview
slug: 10-runtime-configuration
part: 2
levels: [1, 2, 3, 4]
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Конфигурация во время выполнения

🌐 **Русский** · [English](overview.en.md)

> Один и тот же образ ведёт себя по-разному в разных средах: переменные, проверки здоровья, логи и лимиты задают при запуске, а не при сборке.

## Коротко

Образ собирают один раз, а конфигурацию подают при запуске: переменные окружения (`-e`, `--env-file`), проверки здоровья (`--health-cmd`), параметры логирования (`--log-opt`), лимиты (`--memory`, `--ulimit`), метки (`--label`). Часть параметров можно менять у работающего контейнера (`docker update`).

## Ключевые идеи

- **Конфигурация вне образа:** переменные и файлы при запуске, а не `ENV` с секретами.
- **`--env-file` и `-e`:** `-e` перекрывает файл; `-e ИМЯ` берёт значение из оболочки.
- **Проверка здоровья:** статус `starting` → `healthy`/`unhealthy`.
- **Ротация логов:** `max-size` и `max-file` у драйвера `json-file`.
- **Лимиты:** память, CPU, дескрипторы (`--ulimit`).
- **Метки:** произвольные пары ключ-значение для поиска и автоматизации.

## Минимальный пример

```console
$ docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B|$C"'
1|override|three words
$ docker run --rm -e A alpine:3.20 sh -c 'echo "A=[$A]"'   # -e NAME copies from the host shell
A=[fromhost]
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что использовать |
|---|---|
| Разные настройки в dev/prod | переменные и `--env-file` |
| Контейнер должен сообщать о здоровье | `HEALTHCHECK` / `--health-cmd` |
| Логи заполняют диск | `--log-opt max-size`, `max-file` |
| Не хватает ресурса «на лету» | `docker update` |

- ❌ Не зашивайте среду в образ: один образ — много конфигураций.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | переменные, `--env-file`, проверка здоровья |
| [2. Продвинутая теория](advanced.ru.md) | логи, лимиты, `docker update`, метки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 10-runtime-configuration level 5` |
| 6. Тесты | пока не создан — `/learn docker 10-runtime-configuration level 6` |

## Связанные материалы

- Раньше: [09 · Compose на практике](../09-compose-in-practice/overview.ru.md), [01 · Контейнеры и Docker](../01-containers-and-docker/overview.ru.md)
- Дальше: [11 · Реестры и CI](../11-registries-and-ci/overview.ru.md)
- В Kubernetes: [Конфигурация и секреты](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)
- Основа: [Linux: процессы и сигналы](../../../linux/modules/06-processes/overview.ru.md)
- Службы на хосте: [Linux: systemd](../../../linux/modules/11-systemd/overview.ru.md)
- Секреты в CI: [CI/CD · 06 Секреты и окружения](../../../cicd/modules/06-secrets-and-environments/overview.ru.md)
