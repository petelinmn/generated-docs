---
title: "12 · Performance and delivery"
lang: en
track: rust-web
kind: module
doc: overview
slug: 12-delivery
part: 3
levels: [1, 2, 3, 4]
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Performance and delivery

🌐 [Русский](overview.ru.md) · **English**

> A finished Rust service is one executable file. What remains is to build it with the right profile, measure it under load and put it into a small image.

## In short

The module covers build profiles, the file size, a load measurement, a container image and checks in CI.

## Key ideas

- A debug build suits only development.
- Throughput is measured together with latency percentiles.
- The load generator must not share the processor with the service.
- A multi-stage build leaves only the program in the image.
- A dependency cache saves minutes on every build.

## Minimal example

```bash
cargo build --release --locked
./target/release/tea-shop
```

## When to use it and when not

| Setting | When |
|---|---|
| the ordinary `release` | almost always |
| `lto`, `codegen-units = 1` | a release, if the build time allows |
| `opt-level = "z"` | size matters more than speed |
| PGO | a proven lack of processor |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a release build, size, measuring with load |
| [2. Advanced](advanced.en.md) | a container image, a dependency cache, response compression, CI |
| [3. Expert](expert.en.md) | OS limits, a static build, PGO, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 12-delivery level 5` |
| 6. Tests | not created yet — `/learn rust-web 12-delivery level 6` |

## Related materials

- [Reliability](../10-reliability/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)
- [Deploying ASP.NET Core](../../../aspnet-core/modules/19-deployment-and-observability/overview.en.md)
