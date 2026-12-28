---
title: "Практикум: цепочка поставок"
lang: ru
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

# Практикум: цепочка поставок

🌐 **Русский** · [English](practice.en.md)

Контрольные суммы и то, чего они не доказывают, SBOM и provenance образа. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

```bash
mkdir -p learn-ci15/dist && cd learn-ci15
cat > price.py <<'EOF'
def total(items):
    return sum(price * qty for price, qty in items)
EOF
tar -czf dist/shop-1.5.0.tar.gz price.py
```

## Часть 1. Контрольные суммы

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

**Проверка:** после подмены и файла, и списка сумм проверка снова проходит: сумма не говорит, кто сделал файл. Для этого нужна подпись или аттестация.

## Часть 2. SBOM и provenance образа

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

## Часть 3. Что внутри аттестаций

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

## Часть 4. Подпись и проверка на GitHub

⚠️ Проверить: при составлении практикума не выполнялось. В workflow своего репозитория добавьте шаг `actions/attest-build-provenance` с правами `id-token: write` и `attestations: write`, а полученный файл проверяйте командой `gh attestation verify <файл> --repo <владелец>/<репозиторий>`.

## Убрать за собой

```bash
cd .. && rm -rf learn-ci15
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
