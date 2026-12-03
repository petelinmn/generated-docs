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
updated: 2026-12-03
---

# Registries and CI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 02](../02-images-and-registries/basics.en.md). Output is from real runs with a local `registry:2` on port 15000.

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

## Common beginner mistakes

- ❌ Deploying by `latest` → ✅ an exact tag or a digest.
- ❌ Overwriting `1.0.0` with different content → ✅ a new tag for every release.
- ❌ Forgetting to push all tags → ✅ `--all-tags` or an explicit `push` of each.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Images and registries](../02-images-and-registries/basics.en.md)

## Sources

- [docker image push — Docker Docs](https://docs.docker.com/reference/cli/docker/image/push/)
- [Distribution registry — Docker Docs](https://docs.docker.com/registry/)
- [OCI Distribution Specification](https://github.com/opencontainers/distribution-spec/blob/main/spec.md)
