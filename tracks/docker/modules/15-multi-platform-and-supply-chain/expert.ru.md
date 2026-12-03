---
title: "Мультиплатформенность: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Мультиплатформенность: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6, buildx.

## Справочник

| Что | Как |
|---|---|
| Платформы сборки | `--platform linux/amd64,linux/arm64` |
| Публикация | `--push` |
| Загрузка в локальное хранилище | `--load` (одна платформа; с containerd image store — шире) |
| SBOM | `--sbom=true` |
| Provenance | `--provenance=mode=min\|max` |
| Инспекция индекса | `docker buildx imagetools inspect` |
| Запуск под платформу | `docker run --platform …` |
| Драйвер builder | `docker buildx create --driver docker-container` |
| Автоаргументы Dockerfile | `BUILDPLATFORM`, `TARGETPLATFORM`, `TARGETARCH`, `TARGETOS` |

## Внутреннее устройство

- **Индекс (OCI image index)** — список манифестов с полем `platform`.
- **Аттестации** — манифесты с `vnd.docker.reference.type: attestation-manifest`, ссылающиеся на манифест образа; платформа `unknown/unknown`.
- **Эмуляция** — `binfmt_misc` и QEMU транслируют инструкции чужой архитектуры.
- **Кросс-компиляция** — сборка на `$BUILDPLATFORM` под `$TARGETPLATFORM` быстрее эмуляции.

## Подвохи

### 1. `--load` для нескольких платформ

Классическое хранилище не поддерживает индексы; используйте `--push` либо containerd image store.

### 2. Платформы в списке показываются не все

`imagetools inspect` показывает и аттестации как отдельные записи (`unknown/unknown`).

### 3. Эмуляция и производительность

Сборка тяжёлых языков под QEMU может быть в разы медленнее.

### 4. Дрейф базового образа

Тег базового образа может поменяться; для воспроизводимости используйте digest.

### 5. Подпись и аттестации — разные вещи

Аттестация описывает сборку; подпись подтверждает автора. Они дополняют друг друга.

## Компромиссы и альтернативы

- **Эмуляция или нативные узлы:** простота против скорости.
- **Кросс-компиляция в Dockerfile:** быстро, но требует поддержки языка.
- **Provenance `min` или `max`:** объём метаданных против полноты сведений.

## Вопросы с собеседований

<details><summary>1. Что такое мультиплатформенный образ?</summary>

Тег, указывающий на индекс манифестов с отдельными образами для разных платформ; клиент получает подходящий.

→ [Обзор](overview.ru.md)

</details>

<details><summary>2. Как собрать образ для amd64 и arm64?</summary>

`docker buildx build --platform linux/amd64,linux/arm64 --push …`.

→ [Продвинутый](advanced.ru.md#сборка-и-публикация)

</details>

<details><summary>3. Что означает `exec format error`?</summary>

Бинарный файл собран под другую архитектуру, чем у хоста.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

<details><summary>4. Как работает запуск чужой архитектуры?</summary>

Через эмуляцию QEMU; медленнее нативного.

→ [Основы](basics.ru.md#платформы-и-эмуляция)

</details>

<details><summary>5. Что такое `unknown/unknown` в `imagetools inspect`?</summary>

Аттестации (provenance/SBOM), хранящиеся как манифесты индекса.

→ [Продвинутый](advanced.ru.md#сборка-и-публикация)

</details>

<details><summary>6. Чем SBOM отличается от provenance?</summary>

SBOM — состав образа; provenance — как, где и из чего он собран.

→ [Продвинутый](advanced.ru.md#sbom-и-provenance)

</details>

<details><summary>7. Как включить SBOM и provenance?</summary>

`--sbom=true` и `--provenance=mode=max` (или `min`) в `buildx build`.

→ [Продвинутый](advanced.ru.md#sbom-и-provenance)

</details>

<details><summary>8. Почему `--load` не работает для нескольких платформ?</summary>

Классическое локальное хранилище не хранит индекс; нужен `--push` или containerd image store.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>9. Как проверить опубликованный индекс?</summary>

`docker buildx imagetools inspect образ`.

→ [Продвинутый](advanced.ru.md#сборка-и-публикация)

</details>

<details><summary>10. Как ускорить мультиплатформенную сборку?</summary>

Нативные узлы под каждую архитектуру вместо эмуляции, кэш сборки.

→ [Экспертный](expert.ru.md#компромиссы-и-альтернативы)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Рядом: [13 · Безопасность](../13-security-deep-dive/expert.ru.md)

## Источники

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [Build attestations — Docker Docs](https://docs.docker.com/build/metadata/attestations/)
- [Dockerfile reference: automatic platform ARGs — Docker Docs](https://docs.docker.com/reference/dockerfile/#automatic-platform-args-in-the-global-scope)
