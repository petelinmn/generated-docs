---
title: "12 · Performance and delivery: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Performance and delivery: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A container image

A [multi-stage build](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md): the compiler stays in the first stage.

```dockerfile
# syntax=docker/dockerfile:1
FROM rust:1.101-slim AS build
WORKDIR /app
COPY . .
RUN --mount=type=cache,target=/usr/local/cargo/registry \
    --mount=type=cache,target=/app/target \
    cargo build --release --locked && cp target/release/tea-shop /tea-shop

FROM gcr.io/distroless/cc-debian13:nonroot
COPY --from=build /tea-shop /tea-shop
EXPOSE 3000
ENTRYPOINT ["/tea-shop"]
```

> ⚠️ Verify: building the image was not run in this module.

- The BuildKit cache keeps the crates and `target` between builds. Without it every edit rebuilds hundreds of dependencies. The file is copied out of `target` in the same `RUN`: the cache does not get into the layer.
- `distroless/cc` contains only glibc and certificates: no shell, no package manager, no extra vulnerabilities.
- The glibc of the build image must not be newer than that of the final one, otherwise the program does not start.
- In a container one listens on `0.0.0.0` and not on `127.0.0.1`.
- The program gets PID 1 and [must handle SIGTERM itself](../10-reliability/basics.en.md).

## Compression

```rust
use axum::{Json, Router, body::Body, http::Request, routing::get};
use serde_json::{Value, json};
use tower::ServiceExt;
use tower_http::compression::CompressionLayer;

async fn teas() -> Json<Vec<Value>> {
    Json((1..=100).map(|id| json!({"id": id, "name": "sencha"})).collect())
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = Router::new().route("/teas", get(teas)).layer(CompressionLayer::new());
    for accepts in ["identity", "gzip"] {
        let request = Request::get("/teas").header("accept-encoding", accepts).body(Body::empty())?;
        let response = app.clone().oneshot(request).await?;
        let encoding = response.headers().get("content-encoding").cloned();
        let body = axum::body::to_bytes(response.into_body(), 1_000_000).await?;
        println!("{accepts}: {encoding:?}, shorter than 1000 bytes: {}", body.len() < 1000);
    }
    Ok(())
}
```

```text
identity: None, shorter than 1000 bytes: false
gzip: Some("gzip"), shorter than 1000 bytes: true
```

Lists in JSON compress several times. Compression spends the processor: if a proxy stands in front of the service, let it compress. The layer skips already compressed pictures and event streams by itself.

## Checks in CI

```yaml
steps:
  - uses: actions/checkout@v5
  - uses: Swatinem/rust-cache@v2
  - run: cargo fmt --check
  - run: cargo clippy --all-targets --locked -- -D warnings
  - run: cargo test --locked
  - run: cargo deny check
```

`--locked` forbids changing `Cargo.lock`: what was checked is what is built. `cargo deny` watches vulnerabilities and licences.

## Related materials

- [Reliability](../10-reliability/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)
- [Deploying ASP.NET Core](../../../aspnet-core/modules/19-deployment-and-observability/overview.en.md)

## Sources

- [distroless](https://github.com/GoogleContainerTools/distroless)
- [CompressionLayer](https://docs.rs/tower-http/0.7/tower_http/compression/index.html)
- [cargo-deny](https://embarkstudios.github.io/cargo-deny/)
