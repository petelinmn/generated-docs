---
title: "Practicum: the supply chain"
lang: en
track: cicd
kind: module
doc: practice
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-28
---

# Practicum: the supply chain

🌐 [Русский](practice.ru.md) · **English**

Checksums and what they do not prove, the SBOM and the provenance of an image. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

```bash
mkdir -p learn-ci15/dist && cd learn-ci15
cat > price.py <<'EOF'
def total(items):
    return sum(price * qty for price, qty in items)
EOF
tar -czf dist/shop-1.5.0.tar.gz price.py
```

## Part 1. Checksums

```bash
cd dist
sha256sum *.tar.gz > SHA256SUMS && cat SHA256SUMS
sha256sum -c SHA256SUMS
printf 'x' >> shop-1.5.0.tar.gz                  # tamper with the file
sha256sum -c SHA256SUMS; echo "exit=$?"
sha256sum *.tar.gz > SHA256SUMS && sha256sum -c SHA256SUMS
cd ..
```

```text
<id> *shop-1.5.0.tar.gz
shop-1.5.0.tar.gz: OK
shop-1.5.0.tar.gz: FAILED
sha256sum: WARNING: 1 computed checksum did NOT match
exit=1
shop-1.5.0.tar.gz: OK
```

**Check:** after replacing both the file and the checksum list the check passes again: a checksum does not say who made the file. A signature or an attestation does.

## Part 2. The SBOM and provenance of an image

```bash
cat > Dockerfile <<'EOF'
FROM python:3.12-alpine
WORKDIR /app
COPY price.py .
CMD ["python", "-c", "import price; print(price.total([(10.0, 2)]))"]
EOF
docker buildx build -q --sbom=true --provenance=mode=max --output type=tar,dest=out.tar . > /dev/null 2>&1; echo "exit=$?"
mkdir -p out && tar -xf out.tar -C out sbom.spdx.json provenance.json && ls out
```

```text
exit=0
provenance.json
sbom.spdx.json
```

## Part 3. What the attestations contain

```bash
docker run --rm -i python:3.12-alpine python -c 'import json,sys; s=json.load(sys.stdin); p=s.get("predicate", s); print("packages:", len(p["packages"])); print([x["name"] for x in p["packages"]][:8])' < out/sbom.spdx.json
docker run --rm -i python:3.12-alpine python -c 'import json,sys; s=json.load(sys.stdin); p=s.get("predicate", s); d=p.get("buildDefinition") or p; print("top-level:", sorted(p)); print("inputs:", [m.get("uri","")[:60] for m in (d.get("resolvedDependencies") or d.get("materials") or [])][:3])' < out/provenance.json
```

```text
packages: 47
['.python-rundeps', 'Simple Launcher', 'Simple Launcher', 'Simple Launcher', 'Simple Launcher', 'Simple Launcher', 'Simple Launcher', 'alpine-baselayout']
top-level: ['buildConfig', 'buildType', 'builder', 'invocation', 'materials', 'metadata']
inputs: ['pkg:docker/docker/buildkit-syft-scanner@stable-1', 'pkg:docker/python@3.12-alpine?platform=linux%2Famd64']
```

## Part 4. Signing and verification on GitHub

⚠️ Check: not performed while the practicum was written. In a workflow of your own repository add the `actions/attest-build-provenance` step with `id-token: write` and `attestations: write`, then verify the downloaded file with `gh attestation verify <file> --repo <owner>/<repository>`.

## Cleaning up

```bash
cd .. && rm -rf learn-ci15
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
