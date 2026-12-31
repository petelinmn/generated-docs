---
title: "Упражнения: 04 · Состояние и конфигурация"
lang: ru
track: rust-web
kind: module
doc: exercises
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# Упражнения: 04 · Состояние и конфигурация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Режим обслуживания

**Задача:** добавьте в состояние флаг, который включает ответ 503, и маршрут для его переключения.

<details>
<summary>Решение</summary>


```rust
#[derive(Clone, Default)]
struct AppState {
    closed: Arc<AtomicBool>,
}

async fn toggle(State(state): State<AppState>) -> StatusCode {
    state.closed.fetch_xor(true, Ordering::Relaxed);
    StatusCode::NO_CONTENT
}

async fn orders(State(state): State<AppState>) -> Result<&'static str, StatusCode> {
    if state.closed.load(Ordering::Relaxed) {
        return Err(StatusCode::SERVICE_UNAVAILABLE);
    }
    Ok("open")
}
```

Флаг действует только в этом экземпляре сервиса.


</details>

## 2. Все ошибки настроек сразу

**Задача:** сейчас `load` останавливается на первой ошибке. Как вернуть список?

<details>
<summary>Подсказка</summary>


Разберите каждое поле в `Result`, а ошибки соберите в вектор.


</details>

<details>
<summary>Решение</summary>


```rust
let addr = parse::<SocketAddr>(&get, "TEA_ADDR", Some("127.0.0.1:3000"));
let url = parse::<String>(&get, "DATABASE_URL", None);
match (addr, url) {
    (Ok(addr), Ok(url)) => Ok((addr, url)),
    (addr, url) => Err([addr.err(), url.err()].into_iter().flatten().collect::<Vec<_>>()),
}
```


</details>

## 3. Обновляемые цены

**Задача:** цены перечитываются из файла раз в минуту. Какой тип выбрать для состояния?

<details>
<summary>Решение</summary>


`tokio::sync::watch`: фоновая задача отправляет новое значение, обработчик берёт `borrow().clone()` от `Arc<Prices>`. Подойдёт и `RwLock<Arc<Prices>>`: запись заменяет ссылку, замок держится мгновение.


</details>
