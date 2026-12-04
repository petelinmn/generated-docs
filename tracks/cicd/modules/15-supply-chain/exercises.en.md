---
title: "Exercises: Supply chain"
lang: en
track: cicd
kind: module
doc: exercises
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-04
---

# Exercises: Supply chain

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 Checksums

**Task:** build the wheel of the package from module 10, create `SHA256SUMS`, verify it, then corrupt the file and verify again.

**Expected result:** first `OK`, after the corruption — `FAILED` and exit code 1.

<details><summary>Hint</summary>

`sha256sum *.whl > SHA256SUMS`, `sha256sum -c`.

</details>

<details><summary>Solution</summary>

```console
$ cd dist && sha256sum *.whl > SHA256SUMS && cat SHA256SUMS
d03aeba4d54b1efe45618858a93a887feac1ae351d69d0b389c68d89a329a057 *learn_calc-1.5.0-py3-none-any.whl
$ sha256sum -c SHA256SUMS
learn_calc-1.5.0-py3-none-any.whl: OK
$ printf 'x' >> learn_calc-1.5.0-py3-none-any.whl      # tamper with the file
$ sha256sum -c SHA256SUMS; echo "exit=$?"
learn_calc-1.5.0-py3-none-any.whl: FAILED
sha256sum: WARNING: 1 computed checksum did NOT match
exit=1
```

</details>

## 2. 🟡 What is inside the image

**Task:** build an image with BuildKit SBOM and provenance into a tar archive and write a script that prints the number of packages by purl type, the pip version and the base image with its digest from the provenance.

**Expected result:** `SPDX-2.3 | packages: 47`, `pkg:pypi/pip@…`, `material: pkg:docker/python@3.12-alpine…`.

<details><summary>Hint</summary>

`--output type=tar`; on Windows `type=local` fails on the base image symlinks.

</details>

<details><summary>Solution</summary>

```console
$ docker buildx build --sbom=true --provenance=mode=max --output type=tar,dest=../out.tar .
$ tar -tf ../out.tar | grep -v /
provenance.json
sbom.spdx.json
```

```python
"""Summarize the SBOM and provenance that BuildKit attached to a build."""
import collections
import json
import sys

sbom = json.load(open(sys.argv[1], encoding="utf-8"))
print("SBOM predicateType:", sbom["predicateType"])
spdx = sbom["predicate"]
print("SPDX version:", spdx["spdxVersion"], "| packages:", len(spdx["packages"]))
kinds = collections.Counter()
for pkg in spdx["packages"]:
    for ref in pkg.get("externalRefs", []):
        if ref["referenceType"] == "purl":
            kinds[ref["referenceLocator"].split("/")[0]] += 1
print("by purl type:", dict(kinds.most_common()))
for pkg in spdx["packages"]:
    if pkg["name"] in ("pip", "busybox", "openssl"):
        purl = next(r["referenceLocator"] for r in pkg.get("externalRefs", []) if r["referenceType"] == "purl")
        print("  ", purl)

prov = json.load(open(sys.argv[2], encoding="utf-8"))
print("provenance predicateType:", prov["predicateType"])
p = prov["predicate"]
bd = p.get("buildDefinition", {})
print("buildType:", bd.get("buildType", p.get("buildType")))
for dep in bd.get("resolvedDependencies", p.get("materials", []))[:3]:
    print("  material:", dep["uri"][:80], dep["digest"])
```

```console
$ python inspect_att.py att/sbom.spdx.json att/provenance.json
SBOM predicateType: https://spdx.dev/Document
SPDX version: SPDX-2.3 | packages: 47
by purl type: {'pkg:apk': 38, 'pkg:pypi': 1, 'pkg:generic': 1}
   pkg:apk/alpine/busybox@1.37.0-r31?arch=x86_64&distro=alpine-3.24.4
   pkg:pypi/pip@25.0.1
provenance predicateType: https://slsa.dev/provenance/v1
buildType: https://github.com/moby/buildkit/blob/master/docs/attestations/slsa-definitions.md
  material: pkg:docker/docker/buildkit-syft-scanner@stable-1 {'sha256': 'a190379321cf51fba8c284a1834555b55e7bf58d577d574db23370461defc430'}
  material: pkg:docker/python@3.12-alpine?platform=linux%2Famd64 {'sha256': 'c5ba3deef00c7758561a0f03c26f44f10589263d40e732b8748e0d1f38f6dd89'}
```

</details>

## 3. 🟡 A release with attestations

**Task:** a workflow on a tag: building the wheel, `SHA256SUMS`, an SBOM with Syft, provenance and an SBOM attestation with `actions/attest`. Minimal permissions per job.

**Expected result:** no actionlint findings; verification commands for the file and the SBOM.

<details><summary>Hint</summary>

`permissions: {}` on the workflow; `id-token`, `attestations: write`, `contents: read` on the job.

</details>

<details><summary>Solution</summary>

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

```bash
# a release file
gh attestation verify dist/learn_calc-1.5.0-py3-none-any.whl -R acme/calc

# an image
gh attestation verify oci://ghcr.io/acme/shop:1.5.0 -R acme/shop

# the SBOM attestation of the same file
gh attestation verify dist/learn_calc-1.5.0-py3-none-any.whl -R acme/calc \
  --predicate-type https://spdx.dev/Document/v2.3
```

</details>

## 4. 🔴 A signed image

**Task:** a workflow: build and push an image to GHCR with BuildKit SBOM and provenance, a GitHub attestation in the registry and a keyless cosign signature by digest; a signature verification command with an exact identity.

**Expected result:** no actionlint findings; signing and verification by `@sha256:…`.

<details><summary>Hint</summary>

The `digest` output of `build-push-action`; `push-to-registry: true`; `--certificate-identity` with the workflow path and ref.

</details>

<details><summary>Solution</summary>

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

```bash
cosign verify ghcr.io/acme/shop@sha256:… \
  --certificate-identity https://github.com/acme/shop/.github/workflows/image.yml@refs/heads/main \
  --certificate-oidc-issuer https://token.actions.githubusercontent.com
```

</details>
