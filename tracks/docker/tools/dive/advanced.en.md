---
title: "dive: advanced"
lang: en
track: docker
kind: library
doc: advanced
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# dive: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Automated checks and taking layers apart.

## CI mode

With `CI=true` the interface does not open and the exit code says whether the rules passed. The `.dive-ci` file in the repository root:

```yaml
rules:
  lowestEfficiency: 0.95
  highestWastedBytes: 20MB
  highestUserWastedPercent: 0.20
```

- `lowestEfficiency` — the minimum efficiency, from 0 to 1.
- `highestWastedBytes` — the waste limit in B, KB, MB, GB.
- `highestUserWastedPercent` — the share of waste, with the base layer left out of the total size.

`--ci-config` points to another file. The values come from the documentation's example, they are not mandatory defaults.

## Your own layer analysis

`layers.py`:

```python
"""Report files that are stored in an image but no longer visible: input is a `docker save` archive."""
import json
import sys
import tarfile

archive = tarfile.open(sys.argv[1])


def blob(name):
    return archive.extractfile(name).read()


manifest = json.loads(blob("manifest.json"))[0]
visible, wasted = {}, []
for number, layer in enumerate(manifest["Layers"], 1):
    with tarfile.open(fileobj=archive.extractfile(layer)) as files:
        for item in files:
            folder, _, name = item.name.rpartition("/")
            if name.startswith(".wh."):
                path = f"{folder}/{name[4:]}".lstrip("/")
                if path in visible:
                    wasted.append((visible.pop(path), path, f"deleted in layer {number}"))
            elif item.isfile():
                if item.name in visible:
                    wasted.append((visible[item.name], item.name, f"overwritten in layer {number}"))
                visible[item.name] = item.size

for size, path, reason in sorted(wasted, reverse=True)[:5]:
    if size >= 100_000:
        print(f"{size / 1e6:6.1f} MB  {path}  ({reason})")
print(f"hidden bytes in total: {sum(size for size, _, _ in wasted) / 1e6:.1f} MB")
```

A deletion is recorded in a layer as a `.wh.name` marker file; an overwrite is the same path in a later layer.

```console
$ docker save learn/dive:bad -o image.tar && python layers.py image.tar
  21.0 MB  usr/local/bin/app.bin  (overwritten in layer 5)
  21.0 MB  tmp/build.bin  (deleted in layer 4)
hidden bytes in total: 41.9 MB
```

```console
$ docker save learn/dive:good -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

This is a simplification: the script ignores opaque directories and does not reproduce dive's scoring formula.

## One instruction instead of four

```dockerfile
FROM alpine:3.22
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none && \
    install -m 755 /tmp/build.bin /usr/local/bin/app.bin && \
    rm /tmp/build.bin
```

```console
$ docker build -q -t learn/dive:one . >/dev/null && docker save learn/dive:one -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

A temporary file created and removed within one instruction never reaches a layer.

## Related materials

- [Expert theory](expert.en.md)
- [07 · Multi-stage builds and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [12 · Internals](../../modules/12-internals/overview.en.md)
- [hadolint](../../tools/hadolint/overview.en.md)
- [Image to GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [dive README](https://github.com/wagoodman/dive/blob/v0.13.1/README.md)
- [Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
- [OCI image layer changesets](https://github.com/opencontainers/image-spec/blob/main/layer.md)
