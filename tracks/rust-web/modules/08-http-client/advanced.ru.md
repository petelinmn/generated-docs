---
title: "08 · HTTP-клиент: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP-клиент: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Повторы

```rust
use reqwest::{Client, Response, StatusCode, header::RETRY_AFTER};
use std::time::Duration;
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

fn worth_retrying(result: &reqwest::Result<Response>) -> bool {
    match result {
        Ok(response) => {
            let status = response.status();
            status == StatusCode::TOO_MANY_REQUESTS || status.is_server_error()
        }
        Err(error) => error.is_timeout() || error.is_connect(),
    }
}

fn pause(attempt: u32, result: &reqwest::Result<Response>) -> Duration {
    let asked = result
        .as_ref()
        .ok()
        .and_then(|response| response.headers().get(RETRY_AFTER)?.to_str().ok()?.parse().ok());
    if let Some(seconds) = asked {
        return Duration::from_secs(seconds);
    }
    let limit = 50 * 2u64.pow(attempt); // 50, 100, 200 ms
    let mut byte = [0u8; 1];
    let _ = getrandom::fill(&mut byte); // jitter: clients must not return together
    Duration::from_millis(limit * u64::from(byte[0]) / 255)
}

async fn get_with_retry(client: &Client, url: &str, attempts: u32) -> reqwest::Result<Response> {
    let mut attempt = 0;
    loop {
        let result = client.get(url).send().await;
        attempt += 1;
        if attempt == attempts || !worth_retrying(&result) {
            return result;
        }
        println!("attempt {attempt} failed");
        tokio::time::sleep(pause(attempt - 1, &result)).await;
    }
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    Mock::given(any()).respond_with(ResponseTemplate::new(503)).up_to_n_times(2).mount(&server).await;
    Mock::given(any()).respond_with(ResponseTemplate::new(200)).mount(&server).await;

    let client = Client::new();
    println!("{}", get_with_retry(&client, &server.uri(), 4).await?.status());
    println!("requests received: {}", server.received_requests().await.unwrap().len());
    Ok(())
}
```

```text
attempt 1 failed
attempt 2 failed
200 OK
requests received: 3
```

Разбор:

- Повторяют то, что может пройти само: обрыв, предел времени, 429 и 5xx. Ответ 400 через секунду останется 400.
- Пауза растёт вдвое и умножается на случайное число (**джиттер**, jitter). Без него все клиенты вернутся одновременно и снова уронят сервер.
- Заголовок `Retry-After` важнее своей формулы.
- Число попыток ограничено, а общий срок стоит ограничить ещё и `tokio::time::timeout` снаружи.

### Можно ли повторять `POST`

Предел времени не говорит, выполнено ли действие. Повтор «списать деньги» может списать дважды. Выход — **ключ идемпотентности** (idempotency key): клиент создаёт случайный ключ до первой попытки и шлёт тот же ключ при каждом повторе, а сервер узнаёт запрос и возвращает прежний ответ. Без поддержки на сервере `POST` не повторяют.

## Размыкатель

Когда поставщик лежит час, повторы только добавляют ожидания. **Размыкатель** (circuit breaker) после нескольких неудач подряд отказывает сразу, а через паузу пробует снова:

```rust
use std::sync::Mutex;
use std::time::{Duration, Instant};

#[derive(Debug, PartialEq)]
enum Refused {
    Open,
    Failed,
}

struct Breaker {
    limit: u32,
    rest: Duration,
    state: Mutex<(u32, Option<Instant>)>, // failures in a row, when opened
}

impl Breaker {
    async fn call<T, E>(&self, work: impl Future<Output = Result<T, E>>) -> Result<T, Refused> {
        {
            let mut state = self.state.lock().unwrap();
            if let Some(opened) = state.1 {
                if opened.elapsed() < self.rest {
                    return Err(Refused::Open); // do not even try
                }
                state.1 = Some(Instant::now()); // let one probe through
            }
        }
        let result = work.await;
        let mut state = self.state.lock().unwrap();
        match result {
            Ok(value) => {
                *state = (0, None);
                Ok(value)
            }
            Err(_) => {
                state.0 += 1;
                if state.0 >= self.limit {
                    state.1 = Some(Instant::now());
                }
                Err(Refused::Failed)
            }
        }
    }
}

#[tokio::main]
async fn main() {
    let breaker = Breaker { limit: 2, rest: Duration::from_millis(100), state: Mutex::default() };
    for _ in 0..3 {
        println!("{:?}", breaker.call(async { Err::<(), _>("no answer") }).await);
    }
    tokio::time::sleep(Duration::from_millis(120)).await;
    println!("{:?}", breaker.call(async { Ok::<_, &str>("price") }).await);
    println!("{:?}", breaker.call(async { Ok::<_, &str>("price") }).await);
}
```

```text
Err(Failed)
Err(Failed)
Err(Open)
Ok("price")
Ok("price")
```

Порядок слоёв: повторы снаружи или внутри размыкателя — решение осознанное. Обычно внутри размыкателя находится каждая попытка, а повтор прекращается, увидев `Open`. Готовые реализации: слои Tower и крейт `failsafe`.

## Проверка с заглушкой

`wiremock` хорош и в тестах: `Mock::expect(1)` требует ровно одного вызова, а `set_delay` проверяет таймаут. Адрес сервера передают в `Supplier::new`: поэтому он не зашит в коде.

## Связанные материалы

- [Состояние и настройки](../04-state-and-configuration/overview.ru.md)
- [Таймауты и остановка](../../../rust-async/modules/05-timeouts-and-shutdown/overview.ru.md)
- [HTTP-клиенты в ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [AWS: timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
- [Retry-After](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Retry-After)
- [Mock](https://docs.rs/wiremock/0.6.5/wiremock/struct.Mock.html)
