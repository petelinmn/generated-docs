---
title: "Цепочка поставок"
lang: ru
track: cicd
kind: module
doc: overview
slug: 15-supply-chain
part: 3
levels: [1, 2, 3, 4]
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-28
---

# Цепочка поставок

🌐 **Русский** · [English](overview.en.md)

> Как доказать, что артефакт собран из вашего кода вашим конвейером и не подменён по дороге: контрольные суммы, SBOM, provenance, подписи и уровни SLSA.

## Коротко

**Цепочка поставок ПО** — всё, через что проходит код до пользователя: зависимости, базовые образы, actions, раннер, реестр. Защита строится из трёх видов метаданных: **SBOM** (из чего состоит артефакт), **provenance** (как и где собран) и **подписи** (кто это утверждает). **SLSA** задаёт уровни зрелости сборки. В GitHub Actions это `actions/attest`, `gh attestation verify` и cosign без ключей.

## Ключевые идеи

- Контрольная сумма ловит повреждение, но не подмену вместе с файлом сумм.
- SBOM отвечает на вопрос «затронула ли нас уязвимость в библиотеке X».
- Provenance связывает артефакт с репозиторием, коммитом и workflow.
- Подпись без ключей: OIDC-личность workflow + короткоживущий сертификат + публичный журнал.
- Проверять нужно перед использованием — при выкладке, а не только создавать.
- Подписывают и проверяют по дайджесту, а не по тегу.

## Минимальный пример

```yaml
- uses: actions/attest@v4
  with:
    subject-path: dist/*.whl
```

С правами `id-token: write` и `attestations: write` это создаёт подписанное provenance для пакета. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Публикуете пакеты или образы для других | attestations + SBOM + проверка у потребителей |
| Регулируемая отрасль, требования к SBOM | SBOM на каждый релиз |
| Внутренний сервис, выкладка из своего CI | минимум — образы по дайджесту и provenance BuildKit |
| Учебный проект | контрольные суммы достаточно |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | что такое цепочка поставок, контрольные суммы, SBOM, provenance, уровни SLSA |
| [2. Продвинутая теория](advanced.ru.md) | artifact attestations GitHub, подпись cosign без ключей, SBOM в CI, проверка перед выкладкой |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 15-supply-chain level 5` |
| 6. Тесты | пока не создан — `/learn cicd 15-supply-chain level 6` |

## Связанные материалы

- Образы: [Docker: мультиплатформенность и цепочка поставок](../../../docker/modules/15-multi-platform-and-supply-chain/overview.ru.md)
- Раньше: [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md), [10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md)
- Дальше: [16 · Self-hosted раннеры](../16-self-hosted-runners/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)
- [Образ Docker в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
- Безопасность приложений: [Зависимости и цепочка поставок](../../../application-security/modules/10-supply-chain/overview.ru.md)
