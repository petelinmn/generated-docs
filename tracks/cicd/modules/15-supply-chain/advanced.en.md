---
title: "Supply chain: advanced"
lang: en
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

# Supply chain: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). The workflows of this level were checked with actionlint 1.7.12; creating and verifying attestations and cosign signatures needs the real GitHub, Sigstore and a registry — the behavior is described from the GitHub and Sigstore documentation.

## Artifact attestations

A Python package release with provenance and an SBOM attestation:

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

- `id-token: write` — get an OIDC token for signing; `attestations: write` — store the attestation in GitHub.
- `actions/attest@v4` with `subject-path` creates signed SLSA provenance for each file; with `sbom-path` — an attestation with an SBOM.
- `actions/attest-build-provenance` since v4 is a wrapper over `actions/attest`; for new workflows the documentation recommends `actions/attest`.
- `anchore/sbom-action` runs Syft; the formats are `spdx-json` (the default), `cyclonedx-json` and others.
- Available in public repositories on all plans; in private and internal ones — with GitHub Enterprise Cloud.

## An image: attestation and signature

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

- BuildKit adds its own SBOM and provenance to the image (`sbom: true`, `provenance: mode=max`).
- `actions/attest` with `subject-name` + `subject-digest` and `push-to-registry: true` puts a GitHub attestation into the registry next to the image.
- `cosign sign` signs the image **by digest** without keys.

## Cosign signing

A Sigstore keyless signature:

1. cosign gets the workflow's OIDC token (`id-token: write`).
2. **Fulcio** issues a short-lived certificate bound to this identity and a one-time key.
3. The signature is recorded in **Rekor** — an immutable public log.
4. The key is thrown away: there is nothing to store or rotate.

Verification is by the workflow identity and the token issuer:

```bash
cosign verify ghcr.io/acme/shop@sha256:… \
  --certificate-identity https://github.com/acme/shop/.github/workflows/image.yml@refs/heads/main \
  --certificate-oidc-issuer https://token.actions.githubusercontent.com
```

## Verification

Creating an attestation is not enough — whoever uses the artifact must verify it:

```bash
# a release file
gh attestation verify dist/learn_calc-1.5.0-py3-none-any.whl -R acme/calc

# an image
gh attestation verify oci://ghcr.io/acme/shop:1.5.0 -R acme/shop

# the SBOM attestation of the same file
gh attestation verify dist/learn_calc-1.5.0-py3-none-any.whl -R acme/calc \
  --predicate-type https://spdx.dev/Document/v2.3
```

`gh attestation verify` checks the signature, the link to the repository and (with `--predicate-type`) the statement type. In Kubernetes admission controllers (Kyverno, the Sigstore policy-controller) do the same: an image without a signature of the right identity does not run.

## Publishing packages with provenance

- **PyPI**: trusted publishing through `pypa/gh-action-pypi-publish` publishes attestations by default ([10 · Releases and versioning](../10-releases-and-versioning/advanced.en.md#publishing-to-pypi-without-a-token)).
- **npm**: with trusted publishing (npm CLI 11.5.1+, Node 22.14.0+) provenance is created automatically; without it — `npm publish --provenance` with `id-token: write` on a GitHub-hosted runner.

## Best practices

- Attestations and an SBOM for every release; verification in the deployment pipeline.
- Images by digest both in manifests and in signatures.
- Building and signing in a separate job or reusable workflow with a minimum of steps.
- Base images and actions are pinned; updates come through Dependabot.
- The SBOM is stored and scanned regularly, not only at build time.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [08 · Containers in CI](../08-containers-in-ci/advanced.en.md) — publishing to GHCR
- [Docker: security deep dive](../../../docker/modules/13-security-deep-dive/overview.en.md)

## Sources

- [GitHub Docs: Using artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
- [actions/attest](https://github.com/actions/attest)
- [anchore/sbom-action](https://github.com/anchore/sbom-action)
- [Sigstore: Signing containers](https://docs.sigstore.dev/cosign/signing/signing_with_containers/)
- [Sigstore: Verifying signatures](https://docs.sigstore.dev/cosign/verifying/verify/)
- [npm Docs: Trusted publishing](https://docs.npmjs.com/trusted-publishers)
