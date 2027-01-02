---
title: "dive"
lang: en
track: docker
kind: library
doc: overview
slug: dive
part: 2
levels: [1, 2, 3, 4]
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# dive

🌐 [Русский](overview.ru.md) · **English**

> An interactive viewer of image layers: what each instruction added and how much space is wasted.

## In short

dive shows the layers and the file tree of each, estimates the image "efficiency" and can act as a CI check. Facts about dive itself come from its documentation: it was not run. To see where the waste comes from, the same layers were examined with `docker history` and a small script over `docker save` (Docker 29.6.1).

## Key ideas

- A layer is immutable: deleting in a later layer frees nothing.
- "Waste" means duplicates, moves and files not fully removed.
- The efficiency score is an experimental heuristic.
- In CI the thresholds go into `.dive-ci`.
- A file "removed" from an image remains available to anyone who has the image.

## Minimal example

```bash
dive nginx:1.29-alpine
CI=true dive my-app:latest
```

## When to use and when not

| Task | Tool |
|---|---|
| Find which layer bloated the image | dive or `docker history` |
| See the actual files in layers | dive |
| Check a Dockerfile before building | [hadolint](../hadolint/overview.en.md) |
| Find vulnerabilities | an image scanner |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | why look inside layers and how to read the interface |
| [2. Advanced theory](advanced.en.md) | CI mode, rules, image sources, your own layer analysis |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker dive level 5` |
| 6. Tests | not created yet — `/learn docker dive level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [07 · Multi-stage builds and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [12 · Internals](../../modules/12-internals/overview.en.md)
- [hadolint](../../tools/hadolint/overview.en.md)
- [Image to GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.en.md)
