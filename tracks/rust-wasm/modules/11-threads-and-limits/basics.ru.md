---
title: "11 · Потоки и ограничения: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# 11 · Потоки и ограничения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Web API из Rust](../04-web-apis/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Код собирается, проходит тесты, а на сайте паникует: `Instant::now()` нет, поток не создать. К концу модуля читатель умеет:

- назвать, чего нет в браузере, и чем это заменить;
- вынести долгий расчёт в Worker;
- разбить работу на части, если Worker не подходит.

## Модель: один кассир

У страницы один кассир. Он принимает щелчки, рисует и выполняет ваш код. Пока он считает годовой отчёт, очередь стоит. Web Worker — бухгалтер в соседней комнате: задание передают запиской, ответ приходит запиской.

```mermaid
sequenceDiagram
  participant P as страница
  participant W as Worker
  P->>W: postMessage({ from, limit })
  Note over P: рисует кадры
  Note over W: primes() в своём .wasm
  W->>P: postMessage({ answer })
```

## Подготовка

`Cargo.toml`:

```toml
[package]
name = "work"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
```

## Чего нет

Код — в [обзоре](overview.ru.md). `std` собралась, потому что компилятор не знает, где запустят файл. Отказ приходит при вызове.

| Нет | Замена в браузере |
|---|---|
| файлы | `fetch`, `localStorage`, IndexedDB, OPFS |
| TCP | `fetch`, WebSocket |
| `thread::spawn` | Web Worker |
| `Instant`, `SystemTime` | crate `web-time` |
| `thread::sleep` | `setTimeout`, `gloo-timers` |
| случайные числа в `rand` | `getrandom` с функцией `wasm_js` |

`Instant` опаснее остальных: он не возвращает ошибку, а паникует. Чаще всего его вызывает чужой crate.

## Долгая работа

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;

/// Long work: how many numbers below `limit` are prime.
#[wasm_bindgen]
pub fn primes(from: u32, limit: u32) -> u32 {
    (from.max(2)..limit).filter(|n| (2..).take_while(|d| d * d <= *n).all(|d| n % d != 0)).count() as u32
}
```

Worker загружает **свой** экземпляр того же `.wasm`:

`worker.js`:

```js
import init, { primes } from './pkg/work.js'

const ready = init() // an instance of its own, with its own memory
onmessage = async ({ data: { id, from, limit } }) => {
  await ready
  postMessage({ id, answer: primes(from, limit) })
}
```

Страница измеряет самую длинную паузу между кадрами:

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<script type="module">
  import init, { primes } from './pkg/work.js'
  await init()

  // The longest pause between two frames while `work` goes on.
  async function pause(work) {
    let last = performance.now(), longest = 0, going = true
    const frame = () => {
      longest = Math.max(longest, performance.now() - last)
      last = performance.now()
      if (going) requestAnimationFrame(frame)
    }
    requestAnimationFrame(frame)
    await new Promise((ok) => setTimeout(ok, 50))
    const answer = await work()
    await new Promise((ok) => setTimeout(ok, 50))
    going = false
    return [answer, longest]
  }

  const worker = new Worker('worker.js', { type: 'module' })
  const ask = (from, limit) => new Promise((ok) => {
    worker.onmessage = ({ data }) => ok(data.answer)
    worker.postMessage({ id: 1, from, limit })
  })

  const LIMIT = 3_000_000
  const [a, here] = await pause(() => primes(0, LIMIT))
  const [b, there] = await pause(() => ask(0, LIMIT))
  console.log(a, b)
  console.log('on the page: the pause is over 200 ms:', here > 200)
  console.log('in a worker: under 100 ms:', there < 100)
</script>
```

```text
216816 216816
on the page: the pause is over 200 ms: true
in a worker: under 100 ms: true
```

Ответ одинаков. Но в первом случае страница не рисовала и не отвечала на щелчки всё время расчёта.

## Когда использовать

| | на странице | Worker | части по кадрам | сервер |
|---|---|---|---|---|
| страница живёт | нет | да | да | да |
| доступ к DOM | да | нет | да | нет |
| данные | на месте | копируются | на месте | по сети |
| когда | до 10 мс | долгий расчёт | нужен DOM или нет Worker | большие данные |

**Не подходит:** Worker ради миллисекундного расчёта: запуск и сообщения дороже.

## Попробуйте сами

<details>
<summary>Вызовите в Worker функцию с `web_sys::window()`.</summary>


Она вернёт `None`: окна там нет.


</details>

<details>
<summary>Отправьте в Worker два задания сразу.</summary>


Он выполнит их по очереди. `id` в ответе подскажет, какой к чему.


</details>

## Ошибки новичка

- ❌ `async fn` «чтобы не мешать странице» → ✅ расчёт без `.await` всё равно занимает поток.
- ❌ Новый Worker на каждый щелчок → ✅ один, созданный заранее.
- ❌ Ждать, что Worker увидит корзину страницы → ✅ передать данные.
- ❌ `std::time::Instant` → ✅ `web_time::Instant`.

## Итоги

- Сборка не значит, что функция есть.
- Один поток на страницу, остальное — Worker.
- Worker — это свой экземпляр и сообщения.

**Дальше:** дорожная карта пройдена. Тот же Rust без операционной системы — в треке [Rust для встроенных систем](../../../rust-embedded/overview.ru.md).

## Связанные материалы

- [Web API из Rust](../04-web-apis/overview.ru.md)
- [Размер и скорость](../09-size-and-performance/overview.ru.md)
- [Атомики](../../../rust-systems/modules/06-atomics/overview.ru.md)
- [Безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [Using Web Workers](https://developer.mozilla.org/en-US/docs/Web/API/Web_Workers_API/Using_web_workers)
- [wasm32-unknown-unknown](https://doc.rust-lang.org/rustc/platform-support/wasm32-unknown-unknown.html)
- [web-time](https://docs.rs/web-time/latest/web_time/)
