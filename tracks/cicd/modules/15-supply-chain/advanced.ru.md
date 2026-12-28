---
title: "Цепочка поставок: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-28
---

# Цепочка поставок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Workflow этого уровня проверены actionlint 1.7.12; создание и проверка attestations и подписи cosign требуют настоящего GitHub, Sigstore и реестра — поведение описано по документации GitHub и Sigstore.

## Artifact attestations

Релиз Python-пакета с provenance и SBOM-attestation:

```yaml
name: Release with provenance
on:
  push:
    tags: ["v*.*.*"]
permissions: {}
jobs:
  build:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      id-token: write
      attestations: write
    steps:
      - uses: actions/checkout@v7
        with:
          persist-credentials: false
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install build==1.3.0 && python -m build
      - run: cd dist && sha256sum * > SHA256SUMS
      - uses: anchore/sbom-action@v0
        with:
          path: .
          format: spdx-json
          output-file: dist/sbom.spdx.json
          upload-artifact: false
      - uses: actions/attest@v4
        with:
          subject-path: dist/*.whl
      - uses: actions/attest@v4
        with:
          subject-path: dist/*.whl
          sbom-path: dist/sbom.spdx.json
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
```

- `id-token: write` — получить OIDC-токен для подписи; `attestations: write` — сохранить attestation в GitHub.
- `actions/attest@v4` с `subject-path` создаёт подписанное SLSA provenance для каждого файла; с `sbom-path` — attestation с SBOM.
- `actions/attest-build-provenance` с v4 — обёртка над `actions/attest`; для новых workflow документация рекомендует `actions/attest`.
- `anchore/sbom-action` запускает Syft; форматы `spdx-json` (по умолчанию), `cyclonedx-json` и другие.
- Доступно в публичных репозиториях на всех тарифах; в частных и внутренних — с GitHub Enterprise Cloud.

## Образ: attestation и подпись

```yaml
name: Signed image
on:
  push:
    branches: [main]
permissions: {}
jobs:
  image:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
      id-token: write
      attestations: write
    steps:
      - uses: actions/checkout@v7
        with:
          persist-credentials: false
      - uses: docker/setup-buildx-action@v4
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/build-push-action@v7
        id: build
        with:
          push: true
          tags: ghcr.io/${{ github.repository }}:${{ github.sha }}
          sbom: true
          provenance: mode=max
      - uses: actions/attest@v4
        with:
          subject-name: ghcr.io/${{ github.repository }}
          subject-digest: ${{ steps.build.outputs.digest }}
          push-to-registry: true
      - uses: sigstore/cosign-installer@v4
      - run: cosign sign --yes "ghcr.io/${GITHUB_REPOSITORY}@${DIGEST}"
        env:
          DIGEST: ${{ steps.build.outputs.digest }}
```

- BuildKit добавляет к образу свои SBOM и provenance (`sbom: true`, `provenance: mode=max`).
- `actions/attest` с `subject-name` + `subject-digest` и `push-to-registry: true` кладёт attestation GitHub в реестр рядом с образом.
- `cosign sign` подписывает образ **по дайджесту** без ключей.

## Подпись cosign

Keyless-подпись Sigstore:

1. cosign получает OIDC-токен workflow (`id-token: write`).
2. **Fulcio** выдаёт короткоживущий сертификат, привязанный к этой личности и одноразовому ключу.
3. Подпись записывается в **Rekor** — неизменяемый публичный журнал.
4. Ключ выбрасывается: хранить и ротировать нечего.

Проверка — по личности workflow и издателю токена:

```bash
cosign verify ghcr.io/acme/shop@sha256:… \
  --certificate-identity https://github.com/acme/shop/.github/workflows/image.yml@refs/heads/main \
  --certificate-oidc-issuer https://token.actions.githubusercontent.com
```

## Проверка

Создать attestation мало — проверять его должен тот, кто использует артефакт:

```bash
# a release file
gh attestation verify dist/learn_calc-1.5.0-py3-none-any.whl -R acme/calc

# an image
gh attestation verify oci://ghcr.io/acme/shop:1.5.0 -R acme/shop

# the SBOM attestation of the same file
gh attestation verify dist/learn_calc-1.5.0-py3-none-any.whl -R acme/calc \
  --predicate-type https://spdx.dev/Document/v2.3
```

`gh attestation verify` проверяет подпись, связь с репозиторием и (через `--predicate-type`) тип утверждения. В Kubernetes то же делают admission-контроллеры (Kyverno, Sigstore policy-controller): образ без подписи нужной личности не запускается.

## Публикация пакетов с provenance

- **PyPI**: trusted publishing через `pypa/gh-action-pypi-publish` публикует attestations по умолчанию ([10 · Релизы и версии](../10-releases-and-versioning/advanced.ru.md#публикация-в-pypi-без-токена)).
- **npm**: с trusted publishing (npm CLI 11.5.1+, Node 22.14.0+) provenance создаётся автоматически; без него — `npm publish --provenance` с `id-token: write` на GitHub-hosted раннере.

## Best practices

- Attestations и SBOM для каждого релиза; проверка — в конвейере выкладки.
- Образы — по дайджесту и в манифестах, и в подписи.
- Сборка и подпись — в отдельном job или reusable workflow с минимумом шагов.
- Базовые образы и actions закреплены; обновления — через Dependabot.
- SBOM хранится и сканируется регулярно, а не только при сборке.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [08 · Контейнеры в CI](../08-containers-in-ci/advanced.ru.md) — публикация в GHCR
- [Docker: углублённая безопасность](../../../docker/modules/13-security-deep-dive/overview.ru.md)

## Источники

- [GitHub Docs: Using artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
- [actions/attest](https://github.com/actions/attest)
- [anchore/sbom-action](https://github.com/anchore/sbom-action)
- [Sigstore: Signing containers](https://docs.sigstore.dev/cosign/signing/signing_with_containers/)
- [Sigstore: Verifying signatures](https://docs.sigstore.dev/cosign/verifying/verify/)
- [npm Docs: Trusted publishing](https://docs.npmjs.com/trusted-publishers)
