---
title: "12 · Производительность и поставка: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Производительность и поставка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-axum-hyper-tower/basics.ru.md), [модуль 10](../10-reliability/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сервис «Лавки чая» готов. Сколько покупателей он выдержит, какого размера файл нести на сервер и что изменить, если медленно? К концу модуля читатель умеет:

- собирать программу для выпуска;
- измерять её под нагрузкой и читать результат;
- выбирать настройки по числам, а не по советам.

## Модель: гоночная машина

Машину настраивают в мастерской: капот открыт, датчики висят, ехать неудобно. На гонку всё лишнее снимают. **Отладочная** сборка — машина с открытым капотом: быстро собирается, проверяет переполнения, хранит данные для отладчика. **Выпускная** (release) — та, что едет.

```mermaid
flowchart LR
  S[sources] -->|cargo build| D[debug: fast to build]
  S -->|cargo build --release| R[release: fast to run]
  R --> I[container image]
  R --> L[load measurement]
```

## Подготовка

Сервис для опытов отдаёт сто позиций в JSON:

```rust
use axum::{Json, Router, routing::get};
use serde::Serialize;

#[derive(Serialize)]
struct Tea {
    id: u32,
    name: &'static str,
}

async fn teas() -> Json<Vec<Tea>> {
    Json((1..=100).map(|id| Tea { id, name: "sencha" }).collect())
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/teas", get(teas));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:3000").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

## Профили

Настройки сборки лежат в `Cargo.toml`:

```toml
[profile.small]
inherits = "release"
strip = true         # no symbols
lto = true           # optimize across crates
codegen-units = 1    # slower build, better code

[profile.tiny]
inherits = "small"
opt-level = "z"      # size over speed
panic = "abort"
```

Собирают командой `cargo build --profile small`.

## Измерение

Генератор нагрузки: 32 клиента пять секунд подряд запрашивают список, каждый ждёт ответа и сразу спрашивает снова.

```rust
use std::time::{Duration, Instant};
use tokio::task::JoinSet;

#[tokio::main]
async fn main() {
    let url = std::env::args().nth(1).expect("url");
    let clients: usize = std::env::args().nth(2).expect("clients").parse().unwrap();
    let client = reqwest::Client::new();
    let end = Instant::now() + Duration::from_secs(5);

    let mut tasks = JoinSet::new();
    for _ in 0..clients {
        let (client, url) = (client.clone(), url.clone());
        tasks.spawn(async move {
            let mut times = Vec::new();
            while Instant::now() < end {
                let start = Instant::now();
                let response = client.get(&url).send().await.unwrap().error_for_status().unwrap();
                response.bytes().await.unwrap();
                times.push(start.elapsed());
            }
            times
        });
    }
    let mut times: Vec<_> = tasks.join_all().await.into_iter().flatten().collect();
    times.sort();
    let at = |share: f64| times[(times.len() as f64 * share) as usize].as_micros();
    println!("{} req/s, p50 {} us, p99 {} us", times.len() / 5, at(0.5), at(0.99));
}
```

Результаты на одном настольном компьютере с Windows, сервис и генератор на нём же:

| Профиль | Размер файла | Сборка с нуля | Запросов в секунду | p50 | p99 |
|---|---|---|---|---|---|
| `dev` | 35,5 МБ | 24 с | 24 700 | 1,25 мс | 2,4 мс |
| `release` | 1,7 МБ | 23 с | 48 800 | 0,63 мс | 1,2 мс |
| `small` | 0,9 МБ | 36 с | 49 500 | 0,62 мс | 1,2 мс |
| `tiny` | 0,6 МБ | 30 с | 46 800 | 0,66 мс | 1,3 мс |

Разбор:

- Между `dev` и `release` разница вдвое, хотя большая часть времени уходит в сеть и ОС. На чистых вычислениях бывает и в десятки раз.
- `small` почти не ускорил этот сервис, но уменьшил файл вдвое. Разница в 1–2% меньше разброса между запусками: выводов о скорости из неё не делают.
- **p99** — задержка, которую не превысили 99% запросов. Среднее скрыло бы медленный хвост.
- Генератор отнимал процессор у сервиса, поэтому числа годятся для сравнения профилей, а не для обещаний.

Настоящий обработчик ходит в базу, и её миллисекунды перевесят всё остальное. Мерить нужно свой сервис со своими запросами.

## Когда использовать

| Инструмент | Для чего |
|---|---|
| `oha`, `wrk` | быстро проверить один адрес |
| k6, Goose | сценарии с несколькими шагами |
| `criterion` | одна функция без сети |
| профилировщик | понять, на что уходит время |

По сравнению с [Go](../../../go-web/overview.ru.md) файл обычно меньше, а сборка дольше. По сравнению с [.NET](../../../aspnet-core/modules/19-deployment-and-observability/overview.ru.md) и [Python](../../../fastapi/overview.ru.md) на сервере не нужна среда выполнения.

## Попробуйте сами

<details>
<summary>Запустите генератор с 1 клиентом вместо 32. Как изменится p50?</summary>


Уменьшится: запросы не ждут друг друга. Упадёт и число запросов в секунду.


</details>

<details>
<summary>Увеличьте число клиентов до 1000. Вырастет ли пропускная способность?</summary>


Почти нет: процессор уже занят, вырастет задержка. Это и есть предел сервиса.


</details>

## Ошибки новичка

- ❌ Мерить `cargo run` → ✅ `--release`.
- ❌ Смотреть только среднее → ✅ p50 и p99.
- ❌ Оптимизировать до измерения → ✅ сначала профиль.

## Итоги

- Для выпуска собирают профилем `release`.
- Дополнительные настройки меняют размер сильнее скорости.
- Нагрузка показывает предел и задержку вместе.

Трек завершён. Соседние темы: [Rust: базы данных](../../../rust-databases/overview.ru.md), [асинхронность](../../../rust-async/overview.ru.md), [Docker](../../../docker/overview.ru.md).

## Связанные материалы

- [Надёжность](../10-reliability/overview.ru.md)
- [Производительность и память (Rust)](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Оптимизация и безопасность образов](../../../docker/modules/08-image-optimization-and-security/overview.ru.md)
- [Развёртывание ASP.NET Core](../../../aspnet-core/modules/19-deployment-and-observability/overview.ru.md)

## Источники

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
- [oha](https://github.com/hatoo/oha)
