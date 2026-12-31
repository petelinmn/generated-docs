---
title: "08 · HTTP-клиент"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 08-http-client
part: 2
levels: [1, 2, 3, 4]
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP-клиент

🌐 **Русский** · [English](overview.en.md)

> Сервис редко живёт один: он спрашивает поставщиков, платёжные системы, соседей. `reqwest` делает запрос простым, а надёжным его делают таймауты, разумные повторы и отказ вовремя.

## Коротко

Модуль показывает `reqwest`, проверку статуса, пределы времени, повторы, размыкатель и тестирование с заглушкой `wiremock`.

## Ключевые идеи

- `Client` хранит пул соединений: один на программу.
- Без явного таймаута `reqwest` ждёт ответа бесконечно.
- Ответ 500 — не ошибка, пока не вызван `error_for_status`.
- Повторяют временные сбои и только безопасные операции.
- Клиент внешней системы прячут за своим типом.

## Минимальный пример

```rust
use serde::Deserialize;
use std::time::Duration;
use wiremock::matchers::{method, path, query_param};
use wiremock::{Mock, MockServer, ResponseTemplate};

#[derive(Debug, Deserialize)]
struct Price {
    tea: String,
    kopecks: u32,
}

struct Supplier {
    http: reqwest::Client,
    base: String,
}

impl Supplier {
    fn new(base: String) -> reqwest::Result<Self> {
        let http = reqwest::Client::builder()
            .connect_timeout(Duration::from_secs(1))
            .timeout(Duration::from_secs(3))
            .user_agent("tea-stall/1.0")
            .build()?;
        Ok(Self { http, base })
    }

    async fn price(&self, tea: &str) -> reqwest::Result<Price> {
        self.http
            .get(format!("{}/prices", self.base))
            .query(&[("tea", tea)])
            .send()
            .await?
            .error_for_status()? // 4xx and 5xx become errors
            .json()
            .await
    }
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    // a stand-in for the supplier's server on a free local port
    let server = MockServer::start().await;
    Mock::given(method("GET"))
        .and(path("/prices"))
        .and(query_param("tea", "mint & lime"))
        .respond_with(ResponseTemplate::new(200).set_body_string(r#"{"tea":"mint & lime","kopecks":45000}"#))
        .mount(&server)
        .await;

    let supplier = Supplier::new(server.uri())?;
    println!("{:?}", supplier.price("mint & lime").await?);
    let error = supplier.price("coffee").await.unwrap_err();
    println!("status {:?}, timeout {}", error.status(), error.is_timeout());
    Ok(())
}
```

```text
Price { tea: "mint & lime", kopecks: 45000 }
status Some(404), timeout false
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| вызов HTTP API из сервиса | `reqwest` |
| прокси, полный контроль над телом | `hyper` |
| внутренние вызовы по договору | gRPC, `tonic` |
| действие не нужно немедленно | очередь сообщений |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | reqwest: запросы, статусы, таймауты, один клиент на программу |
| [2. Продвинутая теория](advanced.ru.md) | повторы с паузой, ключ идемпотентности, размыкатель, тесты с заглушкой |
| [3. Экспертная теория](expert.ru.md) | пул, перенаправления, потоковые тела, SSRF, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 08-http-client level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 08-http-client level 6` |

## Связанные материалы

- [Состояние и настройки](../04-state-and-configuration/overview.ru.md)
- [Таймауты и остановка](../../../rust-async/modules/05-timeouts-and-shutdown/overview.ru.md)
- [HTTP-клиенты в ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [08 · HTTP-клиент (Go web)](../../../go-web/modules/08-http-client/overview.ru.md)
