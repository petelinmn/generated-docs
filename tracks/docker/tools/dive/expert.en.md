---
title: "dive: expert"
lang: en
track: docker
kind: library
doc: expert
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# dive: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Image sources, security and limitations.

## A deleted secret stays in the image

```dockerfile
FROM alpine:3.22
COPY secret.txt /app/
RUN rm /app/secret.txt
```

```console
$ docker build -q -t learn/dive:secret . >/dev/null
$ docker run --rm learn/dive:secret ls -A /app
$ docker save learn/dive:secret -o image.tar && mkdir x && tar -xf image.tar -C x && for l in x/blobs/sha256/*; do tar -xOf "$l" app/secret.txt 2>/dev/null; done; true
demo-not-a-secret
```

The file is absent in the container but can be extracted from the layer archive. dive's tree is a convenient place to spot such things. Revoke the secret and rebuild with `--mount=type=secret`.

## Sources and configuration

| `--source` | Where the image is read from |
|---|---|
| `docker` (default) | Docker Engine, a missing image is pulled |
| `podman` | Podman's store or socket |
| `docker-archive` | a `docker save` archive |
| `oci-archive`, `oci-dir` | an OCI layout |
| `registry` | directly from a registry, no engine |
| `containerd` | the containerd daemon (`CONTAINERD_NAMESPACE`) |

Other flags: `--platform linux/arm64` for a multi-platform image, `--json file` to write the result without the interface. Interface settings live in `.dive.yaml`; `dive config locations` shows the paths.

## Limitations and alternatives

- Running dive in a container needs the Docker socket, which is effectively root on the host: use a trusted image with a pinned version.
- High efficiency does not mean a small image: a heavy base is not "waste".
- The heuristic may count a deliberate change to base image files as waste.
- `docker history` shows layer sizes without files and is always available.

> ⚠️ Check: dive was not run: the interface, keys, CI mode, rules and sources follow the README.

## Interview questions

<details><summary>1. Does `RUN rm` free space?</summary>

Not for a file from an earlier layer.

→ [basics](basics.en.md#a-wasteful-image)

</details>

<details><summary>2. How to keep intermediate files out?</summary>

Multi-stage or a single instruction.

→ [basics](basics.en.md#the-fix)

</details>

<details><summary>3. What enables CI mode?</summary>

`CI=true`.

→ [advanced](advanced.en.md#ci-mode)

</details>

<details><summary>4. How is a deletion stored in a layer?</summary>

As a `.wh.` marker.

→ [advanced](advanced.en.md#your-own-layer-analysis)

</details>

<details><summary>5. Is deleting a secret in the next instruction safe?</summary>

No.

→ [expert](expert.en.md#a-deleted-secret-stays-in-the-image)

</details>

<details><summary>6. What is risky about mounting the socket?</summary>

It is nearly root on the host.

→ [expert](expert.en.md#limitations-and-alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Multi-stage builds and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [12 · Internals](../../modules/12-internals/overview.en.md)
- [hadolint](../../tools/hadolint/overview.en.md)
- [Image to GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [dive README](https://github.com/wagoodman/dive/blob/v0.13.1/README.md)
- [Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
- [OCI image layer changesets](https://github.com/opencontainers/image-spec/blob/main/layer.md)
