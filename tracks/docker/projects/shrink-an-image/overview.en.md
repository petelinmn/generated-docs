---
title: "Project: shrink an image"
lang: en
track: docker
kind: project
doc: overview
slug: shrink-an-image
part: 2
tags: [docker, image-optimization, multi-stage, security]
status: draft
updated: 2026-12-04
---

# Project: shrink an image

🌐 [Русский](overview.ru.md) · **English**

> We take a "heavy" image of a sample application and shrink and harden it step by step, recording the size after each step. It reinforces multi-stage builds, layers and image security.

**Uses modules:** [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md), [07 · Multi-stage and BuildKit](../../modules/07-multi-stage-and-buildkit/overview.en.md), [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md), [13 · Security deep dive](../../modules/13-security-deep-dive/overview.en.md)  
**Time:** ~3–5 h

## Requirements

### Mandatory

- The original Dockerfile on a full base image with a compiler and tools; record the size and the number of layers.
- Steps: `.dockerignore`, layer order for the cache, merging `RUN`, removing the package manager cache, multi-stage, a light base image.
- After each step — a table: the step, the size, the cold and warm build times.
- The final image runs as non-root and contains only what is needed to run.
- The application works after each step (verified by running it).

### Extra

- Comparing base images (slim, alpine, distroless) taking compatibility into account.
- Vulnerability scanning before and after.
- Layer analysis with an image inspection tool.

## Architecture

```mermaid
flowchart LR
    A[Heavy image] --> B[.dockerignore + layer order]
    B --> C[Cleanup in the same RUN]
    C --> D[Multi-stage]
    D --> E[Light base image]
    E --> F[Non-root, minimal image]
```

Each step is a separate Dockerfile version with a tag, so sizes are compared on the same application.

## Stages

1. Build the original image and record the size.
2. Add `.dockerignore` and change the layer order.
3. Clean the cache in the same layer.
4. Switch to multi-stage.
5. Change the base image and check that it works.
6. Run as non-root.
7. Extra: scanner, layer analysis.
8. A final table and a conclusion.

## Definition of done

- The final image is noticeably smaller than the original; the numbers in the table were measured.
- The application starts and responds in the final image.
- The container process is not root.
- All images use the `learn/` prefix, extras are removed.

## Hints

<details><summary>Stuck on size</summary>

Deleting a file in a later layer does not shrink the image: layers are immutable. Clean the cache in the same `RUN` instruction that created it, or move the build into a separate stage ([08 · Optimization](../../modules/08-image-optimization-and-security/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
