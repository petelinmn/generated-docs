---
title: "Цепочка поставок: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-04
---

# Цепочка поставок: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

| Инструмент | Версия | Назначение |
|---|---|---|
| `actions/attest` | v4 | provenance, SBOM и произвольные attestations; входы `subject-path`, `subject-name`, `subject-digest`, `subject-checksums`, `sbom-path`, `predicate-type`, `predicate`/`predicate-path`, `push-to-registry` |
| `actions/attest-build-provenance` | v4 | обёртка над `actions/attest` |
| `gh attestation verify` | GitHub CLI | проверка файла или `oci://` образа; `-R owner/repo`, `--predicate-type` |
| cosign | v3.1 | подпись и проверка образов и blob; keyless через Fulcio и Rekor |
| `sigstore/cosign-installer` | v4 | установка cosign в workflow |
| Syft / `anchore/sbom-action` | Syft 1.57, action v0 | SBOM; форматы `spdx`, `spdx-json`, `cyclonedx`, `cyclonedx-json` |
| BuildKit attestations | `--sbom`, `--provenance=mode=min\|max` | SBOM (генератор `docker/buildkit-syft-scanner`) и SLSA provenance (схема v1 по умолчанию) |

Доступность attestations GitHub: публичные репозитории — все тарифы; частные и внутренние — GitHub Enterprise Cloud; GitHub Enterprise Server — не поддерживается.

Права workflow: `id-token: write`, `attestations: write`, `contents: read`; для образов — `packages: write`.

## Внутреннее устройство

- **Attestation** — конверт in-toto: `subject` (имя и дайджест артефакта), `predicateType` (например, `https://slsa.dev/provenance/v1` или `https://spdx.dev/Document`) и `predicate` (содержимое). Конверт подписан.
- **Подпись GitHub**: для публичных репозиториев — публичный экземпляр Sigstore (запись в Rekor), для частных — собственный экземпляр GitHub.
- **Привязка к содержимому**: проверка ищет attestation по дайджесту файла, поэтому не важно, откуда файл скачан.
- **Keyless**: сертификат Fulcio содержит личность workflow (путь файла workflow и ref) и издателя OIDC; при проверке сравнивают их с ожидаемыми значениями. Время подписи подтверждает запись в Rekor, поэтому истёкший короткоживущий сертификат не мешает проверке.

## Подвохи

### Подпись тега

`cosign sign ghcr.io/acme/shop:1.5.0` — подпись относится к образу, на который тег указывал в момент подписи; потребитель, проверяющий по тегу, может получить уже другой образ. Подписывают и проверяют `@sha256:…`.

### Provenance mode=max и секреты

`mode=max` добавляет в provenance определение сборки, Dockerfile и source maps — и значения build-args. `--build-arg TOKEN=…` окажется в метаданных образа. Секреты — только через `--secret` и `RUN --mount=type=secret`.

### Контрольная сумма из того же источника

`SHA256SUMS` рядом с файлом в том же релизе защищает от повреждения при загрузке, но не от подмены релиза. Подпись или attestation привязывают артефакт к личности.

### SBOM не видит ваш код

В SBOM образа попадают пакеты менеджеров (apk, pip, npm), а не ваши файлы: `price.py` в SBOM нет. Сканирование SBOM ищет уязвимости зависимостей; ваш код проверяют SAST и ревью.

### Широкая личность при проверке

`--certificate-identity-regexp '.*'` или проверка только издателя пропускает подпись **любого** workflow GitHub. Проверяют конкретный репозиторий, файл workflow и ветку.

### Attestation без проверки

Attestations создаются автоматически, но ни один шаг выкладки их не проверяет — защиты нет. Проверка должна быть обязательной: `gh attestation verify` в job выкладки или политика admission в кластере.

## Компромиссы и альтернативы

- **GitHub attestations** — встроены, без своей инфраструктуры; для частных репозиториев нужен Enterprise Cloud.
- **cosign keyless** — открытый стандарт, работает в любом CI с OIDC; подписи публичны в Rekor (для приватных проектов — свой экземпляр Sigstore).
- **cosign с ключом** (KMS) — без зависимости от Fulcio; цена — управление ключом.
- **SLSA generator / reusable workflow сборки** — изоляция сборки для Build L3.
- **Notary v2 (notation)** — альтернативная подпись OCI-артефактов.

## Вопросы с собеседований

<details><summary>1. Что такое атака на цепочку поставок?</summary>

Подмена не вашего кода, а того, из чего и чем он собирается: зависимости, базового образа, action, сборочной машины или уже готового артефакта по пути к пользователю.

→ [basics](basics.ru.md#что-такое-цепочка-поставок)

</details>

<details><summary>2. Что гарантирует контрольная сумма и чего не гарантирует?</summary>

Что файл не изменился после её вычисления. Но не кто его собрал: если атакующий подменит и файл, и `SHA256SUMS`, проверка пройдёт. Нужна подпись или attestation.

→ [basics](basics.ru.md#контрольные-суммы)

</details>

<details><summary>3. Что такое SBOM и зачем он нужен?</summary>

Перечень компонентов артефакта с версиями и идентификаторами (purl). По нему находят, затронула ли новая уязвимость ваши образы, и проверяют лицензии.

→ [basics](basics.ru.md#sbom)

</details>

<details><summary>4. Чем provenance отличается от SBOM?</summary>

SBOM — из чего состоит артефакт. Provenance — как и где он собран: сборщик, исходники и их дайджесты, параметры, базовые образы.

→ [basics](basics.ru.md#provenance)

</details>

<details><summary>5. Какие уровни у SLSA Build track?</summary>

L0 — ничего; L1 — есть provenance; L2 — сборка на хостинговой платформе, которая сама создаёт и подписывает provenance; L3 — укреплённая платформа с защитой от вмешательства.

→ [basics](basics.ru.md#slsa)

</details>

<details><summary>6. Как в GitHub Actions создать attestation для артефакта?</summary>

`actions/attest@v4` с `subject-path` (файл) или `subject-name` + `subject-digest` (образ); права `id-token: write`, `attestations: write`, `contents: read`, для образа ещё `packages: write`.

→ [advanced](advanced.ru.md#artifact-attestations)

</details>

<details><summary>7. Как проверить attestation?</summary>

`gh attestation verify <файл> -R owner/repo` или `oci://ghcr.io/…` для образа; проверяется подпись и то, что артефакт собран в этом репозитории.

→ [advanced](advanced.ru.md#проверка)

</details>

<details><summary>8. Что такое keyless-подпись cosign?</summary>

Ключа нет: Fulcio выдаёт короткоживущий сертификат на OIDC-личность workflow, подпись записывается в публичный журнал Rekor. Проверяют личность (workflow и ветку) и издателя.

→ [advanced](advanced.ru.md#подпись-cosign)

</details>

<details><summary>9. Почему подписывают по дайджесту, а не по тегу?</summary>

Тег изменяем: подпись под тегом могла бы оказаться на другом образе. Дайджест — хэш содержимого.

→ [expert](expert.ru.md#подпись-тега)

</details>

<details><summary>10. Чем `provenance: mode=max` отличается от `min`?</summary>

`max` добавляет определение сборки LLB, Dockerfile и source maps; значения build-args попадают в provenance, поэтому секреты — только через secret mounts.

→ [expert](expert.ru.md#provenance-modemax-и-секреты)

</details>

<details><summary>11. Что даёт attestation, если файл скачан не с GitHub?</summary>

Проверка привязана к содержимому (дайджесту), а не к месту скачивания: зеркало или кэш не мешают, подмена содержимого — обнаруживается.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>12. Где attestations GitHub доступны?</summary>

В публичных репозиториях — на всех тарифах; в частных и внутренних — с GitHub Enterprise Cloud; в GHES не поддерживаются.

→ [expert](expert.ru.md#справочник)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Docker: мультиплатформенность и цепочка поставок](../../../docker/modules/15-multi-platform-and-supply-chain/expert.ru.md)
- [14 · Безопасность конвейера](../14-pipeline-security/expert.ru.md)

## Источники

- [SLSA: Security levels (v1.0)](https://slsa.dev/spec/v1.0/levels)
- [GitHub Docs: Using artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
- [actions/attest-build-provenance releases](https://github.com/actions/attest-build-provenance/releases)
- [Sigstore: Overview](https://docs.sigstore.dev/about/overview/)
- [Docker Docs: Provenance attestations](https://docs.docker.com/build/metadata/attestations/slsa-provenance/)
- [in-toto attestation framework](https://github.com/in-toto/attestation)
