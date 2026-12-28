---
title: "Мультиплатформенность: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-28
---

# Мультиплатформенность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [модуль 02](../02-images-and-registries/basics.ru.md). Вывод — из реальных запусков (Docker Desktop, образ платформы `linux/amd64` на хосте).

## О чём этот модуль

Образы из [модуля 02](../02-images-and-registries/basics.ru.md) и [модуля 11](../11-registries-and-ci/basics.ru.md) собирались и запускались на одной архитектуре. Разработчики магазина работают на ноутбуках с процессором ARM, а серверы часто используют amd64: образ, собранный на одной архитектуре, на другой не запустится. К концу модуля читатель умеет:

- объяснить, что такое платформа и многоплатформенный образ;
- запустить образ другой архитектуры через эмуляцию;
- собрать и опубликовать один тег для нескольких архитектур;
- прочитать индекс образа и отличить платформы от служебных записей.

## Модель: один тег — индекс из вариантов

**Платформа** — пара «операционная система/архитектура», например `linux/amd64` или `linux/arm64`. Скомпилированный бинарник работает только на своей архитектуре. **Многоплатформенный образ** — это **индекс (index)**: список, где каждой платформе соответствует свой манифест. Клиент при `pull` или `run` выбирает запись по своей платформе, поэтому пользователь одного тега получает правильный вариант. **Эмуляция (QEMU)** позволяет запустить чужую архитектуру, но медленно. Кроме платформ в индекс сборщик добавляет **аттестации (attestations)**: служебные записи о происхождении образа (какой источник и какой сборкой он получен). Они нужны для проверки цепочки поставки (supply chain).

Аналогия: тег — название книги, индекс — оглавление изданий на разных языках; читатель получает издание на своём языке по одному названию.

```mermaid
flowchart TD
  T[tag shop-multi:1] --> I[(index)]
  I --> A[manifest linux/amd64]
  I --> B[manifest linux/arm64]
  I --> P[attestation: provenance for each]
  C1[amd64 server] -->|pull| A
  C2[ARM laptop] -->|pull| B
```

## Платформы и эмуляция

```console
$ docker run --rm --platform linux/arm64 alpine:3.20 uname -m   # emulated (QEMU)
aarch64
$ docker run --rm --platform linux/amd64 alpine:3.20 uname -m
x86_64
```

- `--platform` выбирает вариант образа из индекса; если хост другой архитектуры, процесс идёт под эмуляцией (QEMU), поэтому `uname -m` показывает `aarch64` на amd64-хосте.
- Эмуляция удобна для проверки, но медленнее нативного запуска.

## Зачем это нужно

- Разработчики на ARM (Apple Silicon) и серверы на amd64 используют один тег.
- Один образ для разных облачных узлов.

## Сценарий: один тег для двух архитектур

Образ при сборке записывает архитектуру в файл `/built-on`, а при запуске печатает её вместе с архитектурой исполнения. Скрипт `multi.sh` собирает образ для `linux/amd64` и `linux/arm64` и публикует в локальный реестр одним тегом (`--push`), показывает платформы индекса и запускает оба варианта. На хосте amd64 вариант arm64 работает через эмуляцию. `Dockerfile`:

```dockerfile
FROM alpine:3.20
RUN uname -m > /built-on
CMD ["sh", "-c", "echo built on $(cat /built-on), running on $(uname -m)"]
```

`multi.sh`:

```bash
#!/usr/bin/env bash
# One tag, two architectures: build for amd64 and arm64, push, inspect the index, run each variant.
set -u
export MSYS_NO_PATHCONV=1
docker rm -f learn-reg >/dev/null 2>&1
docker run -d --name learn-reg -p 15000:5000 registry:2 >/dev/null
sleep 2
IMG=localhost:15000/learn/shop-multi:1
docker build -q --platform linux/amd64,linux/arm64 -t $IMG --push ctx >/dev/null 2>&1 && echo "build and push: ok" || echo "build and push: failed"
echo "platforms in the index:"
docker buildx imagetools inspect $IMG 2>&1 | grep -E '^\s*Platform:' | sort
echo "run amd64: $(docker run --rm --platform linux/amd64 $IMG)"
echo "run arm64: $(docker run --rm --platform linux/arm64 $IMG)"
docker rm -f learn-reg >/dev/null
docker rmi $IMG >/dev/null 2>&1
```

```text
build and push: ok
platforms in the index:
  Platform:    linux/amd64
  Platform:    linux/arm64
  Platform:    unknown/unknown
  Platform:    unknown/unknown
run amd64: built on x86_64, running on x86_64
run arm64: built on aarch64, running on aarch64
```

### Разбор

- Один `docker build --platform linux/amd64,linux/arm64 --push` создал в реестре один тег с двумя вариантами.
- Индекс содержит `linux/amd64`, `linux/arm64` и две записи `unknown/unknown`: это аттестации о происхождении (`vnd.docker.reference.type: attestation-manifest`), по одной на платформу; сборщик добавляет их по умолчанию. Это не платформы. С флагом `--provenance=false` в индексе остались бы только две платформы (проверено запуском).
- `built on x86_64, running on x86_64` и `built on aarch64, running on aarch64`: `RUN` выполнялся на целевой архитектуре, поэтому каждый вариант полностью соответствует своей платформе.
- Вариант arm64 на хосте amd64 работает через эмуляцию: результат верный, но скорость ниже, и тяжёлую сборку лучше выполнять на нативных узлах.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| команда на ARM и amd64, один образ | многоплатформенная сборка и один тег | отдельные теги по архитектурам |
| проверка чужой архитектуры | `--platform` с эмуляцией | замер производительности в эмуляции |
| большая сборка под ARM | нативный узел ARM в CI | эмуляция: медленно |
| проверка происхождения образа | аттестации (provenance, SBOM), подпись | доверять тегу без проверки |

Сравнение с аналогами: у языков с виртуальной машиной (Java, .NET) один артефакт работает на всех архитектурах, а у компилируемых (Go, Rust, C) — нет, поэтому им нужны варианты образа. Публикация в конвейере — в [модуле 11](../11-registries-and-ci/basics.ru.md) и [треке CI/CD](../../../cicd/overview.ru.md).

## Попробуйте сами

1. Добавьте `--provenance=false` к сборке. Какие записи останутся в индексе?
2. Запустите `docker run --rm --platform linux/arm64 alpine:3.20 uname -m` на хосте amd64. Что выведется и почему?
3. Что произойдёт при запуске образа arm64 на сервере amd64 без эмуляции?

<details>
<summary>Ответы</summary>

1. Только `linux/amd64` и `linux/arm64`: аттестации не создаются (проверено запуском).
2. `aarch64`: Docker выбирает вариант arm64 и запускает его под эмуляцией QEMU, поэтому ядро-эмулятор сообщает архитектуру целевого процесса.
3. Ошибка `exec format error`: бинарник другой архитектуры ядро выполнить не может.

</details>

## Типичные ошибки новичков

- ❌ Собрать образ на ARM-ноутбуке и запустить на amd64-сервере (`exec format error`) → ✅ собирайте под нужную платформу.
- ❌ Считать эмуляцию бесплатной → ✅ она медленнее.
- ❌ Забыть `--platform` при подтягивании образа другой архитектуры → ✅ указывайте явно.

## Итоги

- Платформа — пара «ОС/архитектура»; бинарник работает только на своей.
- Многоплатформенный образ — индекс из манифестов по платформам; один тег подходит всем.
- `docker build --platform a,b --push` собирает и публикует все варианты.
- Эмуляция удобна для проверки, но медленна; тяжёлые сборки выполняют на нативных узлах.
- В индексе кроме платформ есть аттестации о происхождении: они служат для проверки цепочки поставки.

**Дальше:** трек Docker пройден по основам; следующий шаг — [продвинутый уровень](advanced.ru.md) этого модуля и оркестрация в [Kubernetes](../../../kubernetes/overview.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Образы и реестры](../02-images-and-registries/basics.ru.md)

## Источники

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [docker buildx build — Docker Docs](https://docs.docker.com/reference/cli/docker/buildx/build/)
