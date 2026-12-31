---
title: "Exercises: 08 · HTTP client"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · HTTP client

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Your own errors

**Task:** let `Supplier::price` distinguish "there is no such tea" from "the supplier is unavailable".

<details>
<summary>Solution</summary>


```rust
#[derive(Debug, thiserror::Error)]
enum SupplierError {
    #[error("the supplier is unavailable")]
    Unavailable(#[from] reqwest::Error),
}

async fn price(&self, tea: &str) -> Result<Option<Price>, SupplierError> {
    let response = self.http.get(format!("{}/prices", self.base)).query(&[("tea", tea)]).send().await?;
    if response.status() == StatusCode::NOT_FOUND {
        return Ok(None);
    }
    Ok(Some(response.error_for_status()?.json().await?))
}
```

A handler turns `None` into 404 and the error into 502.


</details>

## 2. A fallback price

**Task:** give the last known price when the supplier is unavailable.

<details>
<summary>Hint</summary>


Keep a `HashMap<String, Price>` and update it on every success.


</details>

<details>
<summary>Solution</summary>


```rust
match supplier.price(tea).await {
    Ok(Some(price)) => {
        last.lock().unwrap().insert(tea.to_string(), price.clone());
        Ok(price)
    }
    Ok(None) => Err(StatusCode::NOT_FOUND),
    Err(error) => {
        tracing::warn!(%error, "using the last known price");
        last.lock().unwrap().get(tea).cloned().ok_or(StatusCode::BAD_GATEWAY)
    }
}
```

It is worth giving the age of the price too, so that the client can decide by itself.


</details>

## 3. Compute the limits

**Task:** our response must fit in 1 s. The supplier usually answers in 100 ms, sometimes in 400. How many attempts and what limit to choose?

<details>
<summary>Solution</summary>


Two attempts of 400 ms with a pause of up to 100 ms: 400 + 100 + 400 = 900 ms. A margin for your own work remains. A total `timeout` of 950 ms is put outside.


</details>
