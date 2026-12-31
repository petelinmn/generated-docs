---
title: "Упражнения: 08 · HTTP-клиент"
lang: ru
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

# Упражнения: 08 · HTTP-клиент

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Свои ошибки

**Задача:** пусть `Supplier::price` различает «такого чая нет» и «поставщик недоступен».

<details>
<summary>Решение</summary>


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

Обработчик переведёт `None` в 404, а ошибку — в 502.


</details>

## 2. Запасная цена

**Задача:** при недоступности поставщика отдавайте последнюю известную цену.

<details>
<summary>Подсказка</summary>


Храните `HashMap<String, Price>` и обновляйте её при каждом успехе.


</details>

<details>
<summary>Решение</summary>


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

Стоит отдавать и возраст цены, чтобы клиент мог решить сам.


</details>

## 3. Рассчитайте пределы

**Задача:** наш ответ обязан уложиться в 1 с. Поставщик обычно отвечает за 100 мс, изредка за 400. Сколько попыток и какой предел выбрать?

<details>
<summary>Решение</summary>


Две попытки по 400 мс с паузой до 100 мс: 400 + 100 + 400 = 900 мс. Остаётся запас на свою работу. Снаружи ставят общий `timeout` 950 мс.


</details>
