---
title: "Конфигурация во время выполнения: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Конфигурация во время выполнения: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6.

## Справочник

| Флаг | Назначение |
|---|---|
| `-e`, `--env-file` | переменные окружения |
| `--health-cmd`, `--health-interval`, `--health-timeout`, `--health-retries`, `--health-start-period`, `--no-healthcheck` | проверка здоровья |
| `--log-driver`, `--log-opt` | драйвер и параметры логов |
| `--memory`, `--memory-swap`, `--cpus`, `--cpu-shares`, `--pids-limit` | ресурсы |
| `--ulimit` | пределы процесса |
| `--sysctl` | параметры ядра в пространстве имён контейнера |
| `--label`, `--label-file` | метки |
| `--stop-signal`, `--stop-timeout` | остановка |
| `--restart` | политика перезапуска |
| `--init` | init-процесс |

Драйверы логов: `json-file` (по умолчанию), `local`, `syslog`, `journald`, `gelf`, `fluentd`, `none` и др.

## Внутреннее устройство

- **Конфигурация контейнера** хранится в Engine (`docker inspect`): `Config` (из образа и флагов) и `HostConfig` (ресурсы, сеть, логи).
- **Лимиты** превращаются в cgroup-параметры; `docker update` меняет их у работающего контейнера.
- **Проверка здоровья** выполняется Engine через `exec` в контейнере с заданным интервалом; результаты сохраняются в `State.Health`.
- **Логи:** Engine читает stdout/stderr главного процесса и передаёт драйверу; `json-file` пишет JSON-строки в файлы на хосте.

## Подвохи

### 1. Кавычки в `--env-file`

Значение берётся как есть; кавычки остаются частью значения.

### 2. Здоровье до готовности

Если `--health-retries` мал, а сервис стартует долго, статус временно `unhealthy`, как в нашем запуске; используйте `--health-start-period`.

### 3. Логи и `docker logs`

Возможность читать логи через `docker logs` зависит от драйвера: для внешних драйверов сверяйтесь с документацией драйвера.

### 4. `docker update` не всё

Нельзя изменить образ, переменные окружения и порты работающего контейнера.

### 5. `-e` против значения в `ENV`

`-e` перекрывает `ENV` из образа.

## Компромиссы и альтернативы

- **Переменные или файлы конфигурации:** простота против структурированности.
- **`json-file` или внешний сборщик логов:** простота против централизованного поиска.
- **`docker update` или пересоздание контейнера:** скорость против воспроизводимости.

## Вопросы с собеседований

<details><summary>1. Как передать конфигурацию, не пересобирая образ?</summary>

Переменные окружения (`-e`, `--env-file`), смонтированные файлы и тома, аргументы команды.

→ [Основы](basics.ru.md#переменные-окружения)

</details>

<details><summary>2. Что приоритетнее: `--env-file` или `-e`?</summary>

`-e`: в примере `B=override` перекрыло `B=two` из файла.

→ [Основы](basics.ru.md#переменные-окружения)

</details>

<details><summary>3. Что делает `-e NAME` без значения?</summary>

Берёт значение переменной из окружения оболочки, запустившей `docker`.

→ [Основы](basics.ru.md#переменные-окружения)

</details>

<details><summary>4. Как работает проверка здоровья?</summary>

Docker периодически выполняет команду внутри контейнера: успех → `healthy`, серия неудач → `unhealthy`; до первых результатов — `starting`.

→ [Основы](basics.ru.md#проверка-здоровья-при-запуске)

</details>

<details><summary>5. Перезапускает ли Docker `unhealthy` контейнер?</summary>

Нет, это статус; реакцию задаёт оркестратор или внешний скрипт.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

<details><summary>6. Чем опасны логи по умолчанию?</summary>

Драйвер `json-file` без `max-size` растёт без ограничения и может заполнить диск.

→ [Продвинутый](advanced.ru.md#логи-и-их-ротация)

</details>

<details><summary>7. Как изменить лимит памяти у работающего контейнера?</summary>

`docker update --memory … --memory-swap …`.

→ [Продвинутый](advanced.ru.md#лимиты-и-изменение-на-лету)

</details>

<details><summary>8. Что такое `--ulimit`?</summary>

Ограничения ресурсов процесса (открытые файлы, процессы и т. п.), например `nofile=256:256`.

→ [Продвинутый](advanced.ru.md#лимиты-и-изменение-на-лету)

</details>

<details><summary>9. Зачем метки?</summary>

Поиск и фильтрация (`--filter label=…`), мониторинг, автоматизация; Compose метит ими ресурсы проекта.

→ [Продвинутый](advanced.ru.md#метки)

</details>

<details><summary>10. Почему секреты не стоит класть в `ENV` образа?</summary>

Значение сохраняется в метаданных образа и читается через `docker inspect`/`history`.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Конфигурация и секреты](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md), [Пробы и ресурсы](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [docker container run — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/)
- [Logging — Docker Docs](https://docs.docker.com/engine/logging/)
- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
