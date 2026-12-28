---
title: "Registries and CI: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Registries and CI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 02](../02-images-and-registries/basics.en.md). Output is from real runs with a local `registry:2` on port 15000.

## What this module is about

In [module 02](../02-images-and-registries/basics.en.md) an image was published to a local registry by hand. The shop releases versions regularly and publishing is done by a continuous integration pipeline ([CI/CD](../../../cicd/overview.en.md)): every version must get predictable tags and a released version must not be replaced. By the end of the module the reader can:

- give an image several tags in one build and publish them all;
- apply the tag scheme "version, minor, major, commit, latest";
- check through the registry HTTP API which tags exist;
- forbid overwriting a released tag.

## The model: tags are pointers to one image

A registry stores an image as a **manifest** — a description of layers — and a tag as a pointer to a manifest. One image can have many tags and a tag can be moved to another manifest at any moment. A tag scheme answers the questions "which exact build" (the commit tag and the full version) and "which is the latest of a line" (the floating `1`, `1.0`, `latest`). A pipeline computes tags from the version number and the commit hash, builds the image once and publishes all tags.

An analogy: an image is a product in a warehouse and tags are labels on it. The label "1.0.0" is the serial number of a batch which is not changed; the label "latest" is "new arrival" and it is moved to every new batch.

```mermaid
flowchart LR
  G[git tag 1.0.1 + commit e4f5a6b] --> CI[CI: build once]
  CI --> T1[1.0.1]
  CI --> T2[1.0 and 1: floating]
  CI --> T3[sha-e4f5a6b]
  CI --> T4[latest: floating]
  T1 --> M[(one manifest, one digest)]
  T2 --> M
  T3 --> M
  T4 --> M
  M --> R[(registry)]
```

## Several tags for one image

```console
$ docker build -t localhost:15000/learn/app:1.0.0 -t localhost:15000/learn/app:1 -t localhost:15000/learn/app:latest .
$ docker push --all-tags localhost:15000/learn/app
$ curl -s http://localhost:15000/v2/learn/app/tags/list
{"name":"learn/app","tags":["latest","1.0.0","1"]}
$ curl -sI -H "Accept: application/vnd.oci.image.index.v1+json, …" http://localhost:15000/v2/learn/app/manifests/1.0.0   # Docker-Content-Digest
sha256:50b37e2178bb...
1.0.0 and latest: same digest
```

- One `docker build` can give an image several tags (`-t` several times), and `docker push --all-tags` sends all of them.
- The typical scheme: a full version (`1.0.0`), a major one (`1`) and a floating `latest`; in CI additionally the commit hash for exact tracing.
- The registry stores tags as pointers to a manifest: `1.0.0` and `latest` got the same digest (`Docker-Content-Digest`) because it is one image.
- The tag list is available through the registry's HTTP API: `GET /v2/<name>/tags/list`.

## Tagging rules

| Tag | Meaning | Mutability |
|---|---|---|
| `1.0.0` | an exact release | do not overwrite |
| `1`, `1.0` | floating major/minor | updated with releases |
| `latest` | the latest release by convention | floating |
| `<sha>` | a commit | immutable |

## A scenario: a release step

The `Dockerfile` writes the version number into a file of the image (`ARG VERSION`). The script `release.sh` does what a pipeline would: the function `tags_for` computes tags from the version and the commit hash, the function `release` refuses to overwrite an existing release and otherwise builds the image and publishes all tags to a local registry. The `curl` commands address the registry HTTP API:

```dockerfile
FROM alpine:3.20
ARG VERSION=dev
RUN echo "$VERSION" > /version
CMD ["cat", "/version"]
```

`release.sh`:

```bash
#!/usr/bin/env bash
# A release step as CI would run it: compute tags, refuse to overwrite an exact release, push.
set -u
export MSYS_NO_PATHCONV=1
REG=localhost:15000
IMG=$REG/learn/shop
docker rm -f learn-reg >/dev/null 2>&1
docker run -d --name learn-reg -p 15000:5000 registry:2 >/dev/null
sleep 2

tags_for() {  # version sha -> full, minor, major, sha, latest
  local v=$1 sha=$2
  echo "$v ${v%.*} ${v%%.*} sha-$sha latest"
}
exists() { curl -s -o /dev/null -w '%{http_code}' -I -H 'Accept: application/vnd.oci.image.index.v1+json, application/vnd.docker.distribution.manifest.v2+json, application/vnd.oci.image.manifest.v1+json' "http://localhost:15000/v2/learn/shop/manifests/$1"; }
release() {
  local v=$1 sha=$2
  if [ "$(exists "$v")" = 200 ]; then echo "release $v: REFUSED, tag $v already exists"; return; fi
  local args=() t
  for t in $(tags_for "$v" "$sha"); do args+=(-t "$IMG:$t"); done
  docker build -q --build-arg VERSION="$v" "${args[@]}" ctx >/dev/null
  docker push -q --all-tags "$IMG" >/dev/null
  echo "release $v: pushed $(tags_for "$v" "$sha")"
}
release 1.0.0 a1b2c3d
release 1.0.1 e4f5a6b
release 1.0.0 deadbee
echo "tags in registry: $(curl -s http://localhost:15000/v2/learn/shop/tags/list | sed 's/.*\[//; s/\].*//; s/"//g' | tr ',' '\n' | sort | tr '\n' ' ')"
echo "latest runs:      $(docker run --rm $IMG:latest)"
echo "major 1 runs:     $(docker run --rm $IMG:1)"
echo "1.0.0 runs:       $(docker run --rm $IMG:1.0.0)"
docker rm -f learn-reg >/dev/null
docker images "$IMG" -q | sort -u | xargs -r docker rmi -f >/dev/null 2>&1
```

```text
release 1.0.0: pushed 1.0.0 1.0 1 sha-a1b2c3d latest
release 1.0.1: pushed 1.0.1 1.0 1 sha-e4f5a6b latest
release 1.0.0: REFUSED, tag 1.0.0 already exists
tags in registry: 1 1.0 1.0.0 1.0.1 latest sha-a1b2c3d sha-e4f5a6b 
latest runs:      1.0.1
major 1 runs:     1.0.1
1.0.0 runs:       1.0.0
```

### Walkthrough

- The first release `1.0.0` got five tags: `1.0.0`, `1.0`, `1`, `sha-a1b2c3d`, `latest`; the release `1.0.1` moved `1.0`, `1` and `latest` to the new build and added its own `1.0.1` and `sha-e4f5a6b`.
- A repeated release of `1.0.0` was rejected by the check: a HEAD request to the manifest returned 200, the tag already exists. That is how released versions stay immutable.
- The registry tag list contains seven names and `1.0.0` and `1.0.1` stayed separate.
- `latest` and `1` run version `1.0.1` while `1.0.0` still gives `1.0.0`: floating tags were moved and the exact tag was not. A rollback is a deployment of `1.0.0` or of its digest.

## When to use what

| Environment | Tag for deployment | Why |
|---|---|---|
| production | the exact version or a digest | reproducibility, rollback |
| a test environment | `sha-<commit>` | it is visible which commit is checked |
| development | `latest` or a major tag | quick updates |
| debugging an incident | the commit tag | exact tracing of the build |

| Approach | Suits | Does not suit, better |
|---|---|---|
| one image — many tags | build once, promotion between environments | a rebuild for every environment: the images will differ |
| overwriting `latest` | for development | production |
| a cloud registry (Docker Hub, GHCR) | shared access, permissions, scanning | a local registry without TLS — only for experiments |

Comparison with analogues: the scheme matches semantic versioning of packages (npm, NuGet) but an image tag can be overwritten so the ban on overwriting is a convention of the pipeline or a registry setting. Building and publishing in GitHub Actions is covered by the [CI/CD track](../../../cicd/overview.en.md).

## Try it yourself

1. Release `2.0.0`. Which tags move and which stay as they were?
2. What happens if `1.1.0` is released: where does the tag `1` point?
3. Why is the tag `sha-<commit>` needed if there is a full version?

<details>
<summary>Answers</summary>

1. By the function `tags_for` they are `2.0.0`, `2.0`, `2`, `sha-…` and `latest`: only `latest` moves while `1` and `1.0` stay at `1.0.1`.
2. To `1.1.0`: the major tag is floating and points to the last release of line 1 while `1.0` stays at `1.0.1`.
3. A version may be released from different commits (for example rebuilt after an edit) while a commit hash links the image to the source code unambiguously.

</details>

## Common beginner mistakes

- ❌ Deploying by `latest` → ✅ an exact tag or a digest.
- ❌ Overwriting `1.0.0` with different content → ✅ a new tag for every release.
- ❌ Forgetting to push all tags → ✅ `--all-tags` or an explicit `push` of each.

## Summary

- One image gets several tags in one build; `docker push --all-tags` publishes them all.
- The scheme: the full version, minor, major, the commit tag and `latest`; floating tags move with releases.
- Release tags are not overwritten: the pipeline checks that the tag does not exist yet.
- Deployment in production uses the exact version or a digest.
- The tag list is visible through the registry HTTP API: `/v2/<name>/tags/list`.

**Next:** how Docker is built inside — the client, the daemon, containerd and runc — in [module 12](../12-internals/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Images and registries](../02-images-and-registries/basics.en.md)

## Sources

- [docker image push — Docker Docs](https://docs.docker.com/reference/cli/docker/image/push/)
- [Distribution registry — Docker Docs](https://docs.docker.com/registry/)
- [OCI Distribution Specification](https://github.com/opencontainers/distribution-spec/blob/main/spec.md)
