---
title: "09 · Testing a service: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 09 · Testing a service: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Where tests live

| Place | What it sees | Peculiarity |
|---|---|---|
| `mod tests` in a file | private functions | built together with the crate |
| `tests/*.rs` | only the public API | every file is a separate program and build |
| `tests/it/main.rs` with modules | the same | one program: a faster build |

For `tests/` to see the application, a `lib.rs` is needed: nothing can be imported from `main.rs`.

## Speed

- Building tests usually takes longer than running them. One integration file with modules builds faster than ten.
- `cargo nextest` runs every test as a separate process: a hung test does not hold the others.
- `argon2` in a debug build takes seconds: tests use weak parameters or `[profile.dev.package."*"] opt-level = 3`.

## What else to check

- That the application builds at all: overlapping routes in axum are a panic on construction. A test calling `app()` catches it before a release.
- That an error does not reveal internals: no database text in the body of a 500.
- Settings: the example settings file from the repository is readable.

## Gotchas

- `oneshot` does not check the proxy's body size limit, TLS and HTTP/2.
- A streaming response: `collect()` waits for the end. An endless SSE hangs the test; read `frame()` under a `timeout`.
- `#[tokio::test]` is single-threaded: a block in a handler stops both the client and the server, and the test hangs instead of failing.
- Initializing the log in two tests panics: use `try_init()`.
- A helper with `unwrap` hides the place of an error: `#[track_caller]` has no effect on an asynchronous function, so return the status and check in the test itself.

## Interview questions

<details>
<summary>How to check axum without a network?</summary>


Build a `Router` and call `oneshot`.


</details>

<details>
<summary>Why not call a handler directly?</summary>


The path, the method, extractors, layers and error conversion are not checked.


</details>

<details>
<summary>When is a real socket needed?</summary>


Shutdown, the client address, WebSocket, compression, HTTP/2.


</details>

<details>
<summary>How to choose a port?</summary>


Bind to port 0 and read `local_addr`.


</details>

<details>
<summary>How to isolate tests?</summary>


A new state for every test, no global variables.


</details>

<details>
<summary>Why is the expected JSON written by hand?</summary>


So that the test notices a change of the contract.


</details>

<details>
<summary>What does a plain call of `app()` check?</summary>


The absence of conflicting routes: axum panics on construction.


</details>

<details>
<summary>A fake or an HTTP stub?</summary>


A fake of the trait for your own logic, a stub for the client of an external API.


</details>

<details>
<summary>Why have a `lib.rs` in an application?</summary>


Integration tests import only a library.


</details>

<details>
<summary>How to check that all routes are protected?</summary>


Walk through the list of paths (for example from OpenAPI) without a login and expect 401.


</details>

## Code review checklist

- There is a test for a refusal and not only for success.
- The state is created in every test.
- No fixed ports or external network.
- JSON is compared with a handwritten one.
- No `sleep` where an event can be awaited.

## Related materials

- [HTTP client](../08-http-client/overview.en.md)
- [Testing asynchronous code](../../../rust-async/modules/09-testing-async/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)

## Sources

- [Cargo: integration tests](https://doc.rust-lang.org/cargo/reference/cargo-targets.html#integration-tests)
- [cargo-nextest](https://nexte.st/)
- [Router: panics](https://docs.rs/axum/0.8/axum/struct.Router.html#method.route)
