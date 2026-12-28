---
title: "Image optimization and security"
lang: en
track: docker
kind: module
doc: overview
slug: 08-image-optimization-and-security
part: 2
levels: [1, 2, 3, 4]
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Image optimization and security

🌐 [Русский](overview.ru.md) · **English**

> A smaller image means faster delivery and a smaller attack surface; fewer privileges for the process means less damage when it is compromised.

## In short

Image optimization is choosing a light base image, a multi-stage build, layer order and `.dockerignore`. Container security rests on **least privilege**: an unprivileged user (`USER`), a read-only file system (`--read-only`), dropping kernel capabilities (`--cap-drop ALL`) and no secrets in the image.

## Key ideas

- **Base image size:** `alpine` 4 MB, `python:3.12-alpine` 18 MB, `python:3.12-slim` 43 MB.
- **Not root:** by default the process in a container is root; `USER` changes that.
- **`--read-only`:** writing is possible only into explicit volumes and tmpfs.
- **Capabilities:** root in a container gets a default set of kernel capabilities; `--cap-drop ALL` removes them all.
- **Fewer packages, fewer vulnerabilities:** install only what is needed.
- **No secrets in the image:** see [module 07](../07-multi-stage-and-buildkit/advanced.en.md#build-secrets).

## Minimal example

```dockerfile
FROM alpine:3.20
RUN adduser -D -u 10001 appuser
USER appuser
CMD ["id"]
```

```console
$ docker run --rm learn/nonroot:1  # USER appuser
uid=10001(appuser) gid=10001(appuser) groups=10001(appuser)
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Any image in production | not root, minimum packages |
| A service that does not write to disk | `--read-only` |
| A utility with special rights | add only the needed capabilities |

- ❌ Do not run containers with `--privileged` unless strictly necessary.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | image size, `USER`, `--read-only` |
| [2. Advanced theory](advanced.en.md) | capabilities, `no-new-privileges`, scanning, secrets |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 08-image-optimization-and-security level 5` |
| 6. Tests | not created yet — `/learn docker 08-image-optimization-and-security level 6` |

## Related materials

- Before: [07 · Multi-stage builds and BuildKit](../07-multi-stage-and-buildkit/overview.en.md)
- Next: [09 · Compose in practice](../09-compose-in-practice/overview.en.md)
- In Kubernetes: [Security](../../../kubernetes/modules/17-security/overview.en.md)
- Foundation: [Linux: packages](../../../linux/modules/07-packages/overview.en.md)
- Security checks in CI: [CI/CD · 09 Quality gates](../../../cicd/modules/09-quality-gates/overview.en.md)
- [Containerizing a Python application](../../recipes/containerize-python-app/overview.en.md) — recipe: layer cache, non-root, healthcheck
- [A minimal image](../../recipes/minimal-image/overview.en.md) — recipe: slim, alpine, scratch
- [hadolint](../../tools/hadolint/overview.en.md)
- [dive](../../tools/dive/overview.en.md)
