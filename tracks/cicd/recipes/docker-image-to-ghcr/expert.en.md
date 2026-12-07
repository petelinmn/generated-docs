---
title: "Docker image to GHCR: expert"
lang: en
track: cicd
kind: recipe
doc: expert
slug: docker-image-to-ghcr
part: 2
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Docker image to GHCR: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Multiple platforms, caching, secrets and image promotion.

## A multi-platform image

```console
$ docker buildx create --name learn-ghcr-builder --driver docker-container --driver-opt network=host
$ docker buildx build --builder learn-ghcr-builder --platform linux/amd64,linux/arm64 -t localhost:15055/learn/hello:2.0.0 --build-arg VERSION=2.0.0 --cache-to type=registry,ref=localhost:15055/learn/hello:buildcache,mode=max --push .
$ docker buildx imagetools inspect localhost:15055/learn/hello:2.0.0
Name:      localhost:15055/learn/hello:2.0.0
MediaType: application/vnd.oci.image.index.v1+json
  Name:        localhost:15055/learn/hello:2.0.0@sha256:27b0a4e50c9aa58c9259c4c43602c0ddb8ea4e287652f1ac8556d9a5d4513c72
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    linux/amd64
  Name:        localhost:15055/learn/hello:2.0.0@sha256:453c25e7307fec24a8e16763bd262f3949d4d618dddfd1f0641eaf7e123a446a
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    linux/arm64
  Name:        localhost:15055/learn/hello:2.0.0@sha256:be5c616325fca3d694e6a52bc842e545d8743b7000874875fccba80b8c180cc0
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    unknown/unknown
  Name:        localhost:15055/learn/hello:2.0.0@sha256:f7dd54ed67841f86a130ac4c800581881beb743aaf3a763af6bd620a71e9e3de
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    unknown/unknown
```

One tag holds an index with a manifest per platform. The `unknown/unknown` entries are BuildKit attestations, not an extra platform. If the build executes commands for another architecture (`RUN`), you need emulation (`docker/setup-qemu-action`) or native runners.

## Cache in the registry

The builder's local cache was cleared and layers come from the registry:

```console
$ docker buildx build --builder learn-ghcr-builder --platform linux/amd64 --build-arg VERSION=2.0.0 --cache-from type=registry,ref=localhost:15055/le…
#6 importing cache manifest from localhost:15055/learn/hello:buildcache
#9 [2/3] WORKDIR /app
#9 CACHED
#10 [3/3] COPY app.py .
#10 CACHED
```

After changing `app.py`:

```console
$ docker buildx build --builder learn-ghcr-builder --platform linux/amd64 --build-arg VERSION=2.0.0 --cache-from type=registry,ref=localhost:15055/le…
#1 DONE 0.0s
#2 DONE 0.3s
#3 CACHED
#4 DONE 0.3s
#5 DONE 0.0s
#6 DONE 0.0s
#7 DONE 0.0s
#8 DONE 0.0s
#9 [2/3] WORKDIR /app
#9 CACHED
#10 [3/3] COPY app.py .
#10 DONE 0.0s
```

The `COPY` layer and everything after it are rebuilt. `mode=max` also stores layers of intermediate stages.

## A secret in ARG stays in the image

```dockerfile
# syntax=docker/dockerfile:1
FROM alpine:3.22
ARG TOKEN
RUN echo "downloading with token" && test -n "$TOKEN"
```

```console
$ docker history --no-trunc --format '{{.CreatedBy}}' learn/leak:1
RUN |1 TOKEN=demo-not-a-secret /bin/sh -c echo "downloading with token" && test -n "$TOKEN" # buildkit
ARG TOKEN=demo-not-a-secret
```

The right way is to mount the secret for a single instruction:

```dockerfile
# syntax=docker/dockerfile:1
FROM alpine:3.22
RUN --mount=type=secret,id=token,env=TOKEN echo "downloading with token" && test -n "$TOKEN"
```

```console
$ BUILD_TOKEN=demo-not-a-secret docker build -q -t learn/safe:1 -f Dockerfile.safe --secret id=token,env=BUILD_TOKEN .
$ docker history --no-trunc --format '{{.CreatedBy}}' learn/safe:1
RUN /bin/sh -c echo "downloading with token" && test -n "$TOKEN" # buildkit
```

`build-push-action` has a `secrets` input for this. Deleting an image with a leaked secret is not enough — revoke the secret.

## Promotion without rebuilding

`.github/workflows/promote.yml`:

```yaml
name: promote
on:
  workflow_dispatch:
    inputs:
      digest:
        required: true
        type: string
permissions:
  packages: write
jobs:
  tag:
    runs-on: ubuntu-latest
    environment: production
    steps:
      - uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - run: docker buildx imagetools create -t "$IMAGE:production" "$IMAGE@$DIGEST"
        env:
          IMAGE: ghcr.io/${{ github.repository }}
          DIGEST: ${{ inputs.digest }}
```

`imagetools create` adds a tag to an existing manifest in the registry: production receives exactly the image that was tested.

## GHCR specifics and alternatives

- A new package is private by default; visibility and access are set in the package settings.
- A cluster needs `imagePullSecrets` with a `read:packages` token for a private image.
- A package not created by a workflow must be linked to the repository and granted write access.
- Old tags and untagged manifests pile up: set up cleanup without deleting manifests referenced by indexes.

| Option | Gain | Cost |
|---|---|---|
| GHCR | no external secrets | tied to GitHub |
| Docker Hub | the familiar public registry | a separate token, limits |
| A cloud registry | close to the cluster, OIDC | cloud-side setup |

> ⚠️ Check: the workflows were not run on GitHub; GHCR behaviour (visibility, linking, cleanup), the `type=gha` cache, attestations and `promote` follow the documentation.

## Interview questions

<details><summary>1. Which permission allows publishing?</summary>

`packages: write`.

→ [basics](basics.en.md#the-workflow)

</details>

<details><summary>2. Can a tag change?</summary>

Yes, it is reassigned.

→ [advanced](advanced.en.md#a-tag-can-move)

</details>

<details><summary>3. Does a pre-release get `latest`?</summary>

No.

→ [advanced](advanced.en.md#tags-from-git-events)

</details>

<details><summary>4. What is `unknown/unknown`?</summary>

BuildKit attestations.

→ [expert](expert.en.md#a-multi-platform-image)

</details>

<details><summary>5. Why not pass a secret via `ARG`?</summary>

It is visible in the image history.

→ [expert](expert.en.md#a-secret-in-arg-stays-in-the-image)

</details>

<details><summary>6. How to promote without rebuilding?</summary>

`imagetools create` by digest.

→ [expert](expert.en.md#promotion-without-rebuilding)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [08 · Containers in CI](../../modules/08-containers-in-ci/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- Docker images
- BuildKit
- Registries

## Sources

- [Working with the Container registry](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
- [metadata-action](https://github.com/docker/metadata-action/blob/v6/README.md)
- [BuildKit cache backends](https://docs.docker.com/build/cache/backends/)
- [Build secrets](https://docs.docker.com/build/building/secrets/)
- [Artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
