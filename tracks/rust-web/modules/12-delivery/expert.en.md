---
title: "12 · Performance and delivery: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Performance and delivery: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## An honest measurement

The generator from the basics is **closed**: a client waits for the response before asking again. When the service freezes for a second, the clients freeze too, and 32 slow requests get into the statistics instead of thousands. This is "coordinated omission". An **open** generator sends requests at a given rate regardless of the responses: `oha -q 5000 --latency-correction`, `wrk2`, the `constant-arrival-rate` scenario in k6.

The order: a warm-up, a few minutes at a constant rate, then raising the rate to the knee of the latency. The working load is no more than 60–70% of the knee.

## A static build

The target `x86_64-unknown-linux-musl` gives a file without a dependency on glibc: it works in the empty image `scratch`. The price is musl's slow memory allocator with many threads: `mimalloc` or `jemalloc` is connected. TLS is taken from `rustls` so as not to depend on OpenSSL.

## What really speeds things up

| Technique | When it helps |
|---|---|
| fewer database queries | almost always |
| another memory allocator | many small allocations |
| a `target-cpu` for your servers | computations |
| PGO (`cargo pgo`) | the processor is the bottleneck, 5–15% |
| `simd-json`, `sonic-rs` | large JSON |

## Gotchas

- The limit of open files (`ulimit -n`) restricts connections; the error is "Too many open files".
- In a container Tokio takes the number of threads from the available cores. On Linux the cgroup quota is taken into account, but fractional cores are rounded: with `cpu: 500m` there is still at least one thread, and it will be throttled.
- `panic = "abort"` turns catching panics off: one error in a handler ends the whole service. It usually does not suit servers, and `CatchPanicLayer` is useless.
- `strip = true` removes names from a panic trace. The compromise is `debug = "line-tables-only"` and a separate symbol file.
- `target-cpu=native` in CI builds code for the builder's processor: on another server it is an "illegal instruction".
- `cargo install` without `--locked` takes new versions of dependencies.

## Interview questions

<details>
<summary>How does `release` differ from `dev`?</summary>


Optimizations are on, overflow checks and debug data are off.


</details>

<details>
<summary>What does LTO do?</summary>


Optimizes across crate borders at link time; the build is longer.


</details>

<details>
<summary>Why does p99 matter more than the average?</summary>


It shows the slow tail that real people see.


</details>

<details>
<summary>What is coordinated omission?</summary>


A closed generator stops sending requests while the service stands still and understates the latency.


</details>

<details>
<summary>Why a multi-stage build?</summary>


Only the program stays in the image, without the compiler and sources.


</details>

<details>
<summary>When is musl needed?</summary>


For a fully static file and the `scratch` image.


</details>

<details>
<summary>What is dangerous about `panic = "abort"` in a server?</summary>


One panic ends the process.


</details>

<details>
<summary>How to shorten the build in CI?</summary>


A dependency cache, fewer crate features, a fast linker, `cargo check` instead of a build where it is enough.


</details>

<details>
<summary>Why `--locked`?</summary>


So that exactly the versions recorded in `Cargo.lock` are built.


</details>

<details>
<summary>Where to start speeding up?</summary>


With a measurement and a profile, usually with database queries.


</details>

## Code review checklist

- `Cargo.lock` is in the repository, the build uses `--locked`.
- The image has no compiler and does not run as root.
- SIGTERM is handled.
- A change for speed is confirmed by numbers.
- A panic does not end the service.

## Related materials

- [Reliability](../10-reliability/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)
- [Deploying ASP.NET Core](../../../aspnet-core/modules/19-deployment-and-observability/overview.en.md)

## Sources

- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [Coordinated omission: wrk2](https://github.com/giltene/wrk2#acknowledgements)
- [cargo-pgo](https://github.com/Kobzol/cargo-pgo)
