---
title: "08 · HTTP-клиент: экспертная теория"
lang: ru
track: rust-web
kind: module
doc: expert
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP-клиент: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Настройки клиента

| Настройка | По умолчанию | Замечание |
|---|---|---|
| `timeout` | нет | весь запрос с телом |
| `connect_timeout` | нет | DNS, TCP и TLS |
| `read_timeout` | нет | между порциями тела; для долгих загрузок |
| `pool_idle_timeout` | 90 с | меньше, чем закрывает сервер |
| `pool_max_idle_per_host` | без предела | хранится простаивающих соединений |
| `redirect` | до 10 переходов | `Policy::none()` для API |
| прокси | из переменных окружения | `no_proxy()` отключает |

## Большой ответ

```rust
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

async fn read_limited(mut response: reqwest::Response, limit: usize) -> anyhow::Result<Vec<u8>> {
    let mut body = Vec::new();
    while let Some(chunk) = response.chunk().await? {
        anyhow::ensure!(body.len() + chunk.len() <= limit, "the answer is longer than {limit} bytes");
        body.extend_from_slice(&chunk);
    }
    Ok(body)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    let big = ResponseTemplate::new(200).set_body_bytes(vec![b'x'; 5_000_000]);
    Mock::given(any()).respond_with(big).mount(&server).await;

    let result = read_limited(reqwest::get(server.uri()).await?, 1_000_000).await;
    println!("{}", result.unwrap_err());
    Ok(())
}
```

```text
the answer is longer than 1000000 bytes
```

`bytes()` и `json()` читают тело целиком в память. Если сервер чужой, предел обязателен. Возможность `stream` даёт `bytes_stream()` для копирования в файл.

## Адрес от пользователя

Если адрес запроса задаёт пользователь («укажите ссылку на картинку»), он может указать `http://169.254.169.254/` или внутренний сервис. Это [SSRF](../../../application-security/modules/06-ssrf/overview.ru.md). Нужны: список разрешённых узлов, запрет перенаправлений, проверка адреса **после** DNS (свой `dns_resolver`), отдельная сеть.

## Подвохи

- Непрочитанное тело не даёт вернуть соединение HTTP/1.1 в пул: прочитайте или отбросьте ответ осознанно.
- Ошибка «connection closed before message completed» на простаивающем соединении: сервер закрыл его раньше, чем истёк `pool_idle_timeout`.
- При переходе на другой узел `reqwest` убирает заголовок `Authorization`, но свои заголовки с ключами передаёт дальше.
- `reqwest::Error` в тексте содержит адрес, а в нём может быть ключ: `error.without_url()`.
- `reqwest::blocking` внутри асинхронного кода паникует.
- Возможность `json` отключена, если зависимость добавлена с `default-features = false` без неё; тем же способом выбирают реализацию TLS.

## Вопросы с собеседований

<details>
<summary>Почему клиент создают один раз?</summary>


Он хранит пул соединений и настройки TLS.


</details>

<details>
<summary>Какой таймаут у `reqwest` по умолчанию?</summary>


Никакого.


</details>

<details>
<summary>Что такое джиттер и зачем он?</summary>


Случайная добавка к паузе: разносит повторы клиентов по времени.


</details>

<details>
<summary>Какие запросы можно повторять?</summary>


Идемпотентные; `POST` — с ключом идемпотентности.


</details>

<details>
<summary>Что делает размыкатель?</summary>


После серии неудач отказывает сразу и периодически пробует снова.


</details>

<details>
<summary>Чем `timeout` отличается от `read_timeout`?</summary>


Первый ограничивает весь запрос, второй — паузу между порциями.


</details>

<details>
<summary>Как ответить клиенту, если поставщик недоступен?</summary>


502 или 504, прежнее значение из кэша или ответ без этой части.


</details>

<details>
<summary>Как проверить код, который ходит во внешний API?</summary>


Заглушкой HTTP на локальном порту и адресом из настроек.


</details>

<details>
<summary>Чем опасен адрес, пришедший от пользователя?</summary>


SSRF: запросом во внутреннюю сеть.


</details>

<details>
<summary>Почему повторы на всех уровнях вредны?</summary>


Число запросов перемножается именно тогда, когда система перегружена.


</details>

## Чек-лист code review

- Клиент общий, пределы времени заданы.
- Статус проверен.
- Повторяются только безопасные запросы, с джиттером и пределом.
- Адреса и ключи не попадают в журнал.
- Размер чужого ответа ограничен.

## Связанные материалы

- [Состояние и настройки](../04-state-and-configuration/overview.ru.md)
- [Таймауты и остановка](../../../rust-async/modules/05-timeouts-and-shutdown/overview.ru.md)
- [HTTP-клиенты в ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [ClientBuilder](https://docs.rs/reqwest/0.13.6/reqwest/struct.ClientBuilder.html)
- [reqwest::redirect](https://docs.rs/reqwest/0.13.6/reqwest/redirect/index.html)
- [OWASP: SSRF prevention](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
