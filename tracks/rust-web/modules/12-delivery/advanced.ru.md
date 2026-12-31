---
title: "12 · Производительность и поставка: продвинутая теория"
lang: ru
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

# 12 · Производительность и поставка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Образ контейнера

[Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md): компилятор остаётся в первом этапе.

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

> ⚠️ Проверить: сборка образа в этом модуле не запускалась.

- Кэш BuildKit хранит крейты и `target` между сборками. Без него каждая правка пересобирает сотни зависимостей. Файл копируют из `target` в том же `RUN`: кэш не попадает в слой.
- `distroless/cc` содержит только glibc и сертификаты: нет оболочки, менеджера пакетов и лишних уязвимостей.
- Версия glibc в сборочном образе не должна быть новее, чем в конечном, иначе программа не запустится.
- В контейнере слушают `0.0.0.0`, а не `127.0.0.1`.
- Программа получает PID 1 и [обязана сама обработать SIGTERM](../10-reliability/basics.ru.md).

## Сжатие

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

Списки в JSON сжимаются в разы. Сжатие тратит процессор: если перед сервисом стоит прокси, пусть сжимает он. Уже сжатые картинки и потоки событий слой пропускает сам.

## Проверки в CI

```yaml
steps:
  - uses: actions/checkout@v5
  - uses: Swatinem/rust-cache@v2
  - run: cargo fmt --check
  - run: cargo clippy --all-targets --locked -- -D warnings
  - run: cargo test --locked
  - run: cargo deny check
```

`--locked` запрещает менять `Cargo.lock`: собирается то, что проверено. `cargo deny` следит за уязвимостями и лицензиями.

## Связанные материалы

- [Надёжность](../10-reliability/overview.ru.md)
- [Производительность и память (Rust)](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Оптимизация и безопасность образов](../../../docker/modules/08-image-optimization-and-security/overview.ru.md)
- [Развёртывание ASP.NET Core](../../../aspnet-core/modules/19-deployment-and-observability/overview.ru.md)

## Источники

- [distroless](https://github.com/GoogleContainerTools/distroless)
- [CompressionLayer](https://docs.rs/tower-http/0.7/tower_http/compression/index.html)
- [cargo-deny](https://embarkstudios.github.io/cargo-deny/)
