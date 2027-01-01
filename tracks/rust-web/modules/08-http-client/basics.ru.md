---
title: "08 · HTTP-клиент: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP-клиент: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-extractors-and-responses/basics.ru.md), [таймауты](../../../rust-async/modules/05-timeouts-and-shutdown/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

«Лавка чая» берёт закупочные цены у поставщика по HTTP. Поставщик то отвечает за 20 мс, то молчит. К концу модуля читатель умеет:

- делать запросы и разбирать ответы;
- отличать ошибку сети от плохого статуса;
- не зависать вместе с поставщиком.

## Модель: телефон на стойке

Чтобы спросить цену, не покупают новый телефон: линия уже подключена, трубку берут снова и снова. Есть три исхода: ответили по делу, ответили «не знаем такого» или трубку никто не взял. Первые два — разговор состоялся. Последний без правила «жду не больше трёх секунд» приковывает к телефону навсегда.

```mermaid
flowchart LR
  H[handler] --> S[Supplier: our type]
  S --> C[reqwest::Client]
  C --> P[(connection pool)]
  P --> X[supplier server]
```

## Подготовка

Проект из [модуля 01](../01-axum-hyper-tower/basics.ru.md):

```bash
cargo add reqwest --features json,query
cargo add serde --features derive
cargo add anyhow
cargo add --dev wiremock
```

Настоящего поставщика заменяет `wiremock`: сервер-заглушка на свободном локальном порту. В примерах ниже он стартует прямо в `main`, поэтому для них крейт нужен среди обычных зависимостей.

## Первый запрос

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

Разбор:

- `Client::builder` задаёт пределы: секунда на соединение и три на весь запрос вместе с чтением тела. **Без `timeout` предела нет вообще.**
- `query` кодирует параметры сам. Склеивать адрес из строк опасно: `&` в названии чая изменит запрос.
- `error_for_status` превращает 4xx и 5xx в ошибку, а `json` разбирает тело в структуру.
- Обработчики знают только о `Supplier`. Адреса, пределы и формат чужого API собраны в одном месте.

## Статус — не ошибка

```rust
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    let answer = ResponseTemplate::new(500).set_body_string("database is down");
    Mock::given(any()).respond_with(answer).mount(&server).await;

    let response = reqwest::get(server.uri()).await?; // not an error!
    println!("{}: {}", response.status(), response.text().await?);
    Ok(())
}
```

```text
500 Internal Server Error: database is down
```

Для `reqwest` запрос удался: сервер ответил. Забытый `error_for_status` приводит к странным ошибкам разбора JSON вместо понятного «500».

## Предел времени

```rust
use std::time::{Duration, Instant};
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    let slow = ResponseTemplate::new(200).set_delay(Duration::from_secs(2));
    Mock::given(any()).respond_with(slow).mount(&server).await;

    let client = reqwest::Client::builder().timeout(Duration::from_millis(200)).build()?;
    let start = Instant::now();
    let error = client.get(server.uri()).send().await.unwrap_err();
    println!("timeout {}, waited less than a second: {}", error.is_timeout(), start.elapsed().as_secs() < 1);

    // a longer limit for one request
    let response = client.get(server.uri()).timeout(Duration::from_secs(4)).send().await?;
    println!("{}", response.status());
    Ok(())
}
```

```text
timeout true, waited less than a second: true
200 OK
```

Предел выбирают от своего обещания: если наш ответ должен занять не больше секунды, ждать поставщика три секунды нельзя.

## Один клиент на программу

`Client` внутри — `Arc`: его копирование ничего не стоит. Соединение с TLS требует нескольких обменов пакетами, а пул хранит готовые. `Client::new()` в каждом обработчике теряет пул и под нагрузкой исчерпывает порты. Клиент кладут в [состояние приложения](../04-state-and-configuration/basics.ru.md).

## Когда использовать

| Критерий | `reqwest` | `hyper` | gRPC (`tonic`) |
|---|---|---|---|
| удобство | высокое | низкое | высокое, по договору |
| JSON, cookies, прокси | есть | нет | — |
| чужой публичный API | да | да | редко |
| потоки в обе стороны | ограниченно | да | да |

Те же задачи в других треках: [HttpClient в .NET](../../../aspnet-core/modules/13-http-clients/overview.ru.md), [Go: веб-разработка](../../../go-web/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `error_for_status` в первом примере. Какой будет ошибка для `coffee`?</summary>


Ошибка разбора: тело ответа 404 пустое, а ожидался JSON.


</details>

<details>
<summary>Остановите сервер перед запросом. Что скажет `error.is_connect()`?</summary>


`true`: соединение не установлено, до HTTP дело не дошло.


</details>

## Ошибки новичка

- ❌ Нет таймаута → ✅ `timeout` в построителе.
- ❌ `Client::new()` на каждый запрос → ✅ один клиент в состоянии.
- ❌ Показывать пользователю текст чужой ошибки → ✅ 502 и запись в журнал.

## Итоги

- Клиент один, пределы заданы.
- Статус проверяют явно.
- Внешняя система спрятана за своим типом.

**Дальше:** как проверить весь сервис целиком — [модуль 09](../09-testing/overview.ru.md).

## Связанные материалы

- [Состояние и настройки](../04-state-and-configuration/overview.ru.md)
- [Таймауты и остановка](../../../rust-async/modules/05-timeouts-and-shutdown/overview.ru.md)
- [HTTP-клиенты в ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [reqwest](https://docs.rs/reqwest/0.13.6/reqwest/)
- [ClientBuilder::timeout](https://docs.rs/reqwest/0.13.6/reqwest/struct.ClientBuilder.html#method.timeout)
- [wiremock](https://docs.rs/wiremock/0.6.5/wiremock/)
