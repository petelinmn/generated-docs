---
title: "11 · Распространение: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 11-distribution
part: 3
tags: [rust, cli, distribution, cross-compilation, releases]
versions: "Rust 1.101, clap_complete 4.6, clap_mangen 0.3"
status: draft
updated: 2027-01-01
---

# 11 · Распространение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Справочник целей

| Цель | Для чего |
|---|---|
| `x86_64-unknown-linux-gnu` | обычный Linux, нужна glibc не старее сборочной |
| `x86_64-unknown-linux-musl`, `aarch64-unknown-linux-musl` | статический файл |
| `aarch64-apple-darwin`, `x86_64-apple-darwin` | macOS; один общий файл делает `lipo` |
| `x86_64-pc-windows-msvc` | Windows, компоновщик Microsoft |
| `x86_64-pc-windows-gnu`, `…-gnullvm` | Windows, MinGW |
| `wasm32-wasip2` | среды WebAssembly |

Код, который зависит от цели, выбирает `cfg!`:

```rust
fn config_hint() -> &'static str {
    if cfg!(target_os = "windows") {
        r"%APPDATA%\shop\config.toml"
    } else if cfg!(target_os = "macos") {
        "~/Library/Application Support/shop/config.toml"
    } else {
        "~/.config/shop/config.toml"
    }
}

fn main() {
    println!("{} {}", std::env::consts::OS, std::env::consts::FAMILY);
    println!("{}, static C library: {}", config_hint(), cfg!(target_feature = "crt-static"));
}
```

```text
$ shop
linux unix
~/.config/shop/config.toml, static C library: true
```

`cfg!(…)` — значение, обе ветки компилируются; `#[cfg(…)]` вырезает код до компиляции и нужен, когда функции на другой ОС просто нет.

## Сборка с одной машины

| Способ | Как работает |
|---|---|
| `cross` | сборка в готовом контейнере Docker |
| `cargo zigbuild` | компоновщик из Zig; можно указать версию glibc: `…-gnu.2.17` |
| `cargo xwin` | библиотеки Windows на Linux |
| `rust-lld` и цель musl | для чистого Rust хватает компоновщика из комплекта; так собраны примеры этого трека |

Сложности создают крейты с кодом на C (`openssl-sys`, `ring`, `libsqlite3-sys`): им нужен компилятор C под цель. Сборки для macOS с других систем ограничены лицензией SDK.

## musl: цена независимости

- Распределитель памяти медленнее, особенно в нескольких потоках: подключите `mimalloc`.
- Имена узлов разрешает собственный код без `nsswitch`: корпоративные настройки могут не сработать.
- У потоков, созданных кодом на C, маленький стек; `std::thread` задаёт свои 2 МБ.

## Доверие

- **Подпись.** Windows SmartScreen и macOS Gatekeeper предупреждают о неподписанных файлах. Нужны сертификат и, для macOS, нотариальное заверение Apple.
- **Происхождение.** `actions/attest-build-provenance` записывает, из какого коммита и каким workflow собран файл; проверка — `gh attestation verify`.
- **Зависимости.** `cargo audit` ищет известные уязвимости, `cargo deny` проверяет лицензии и источники, `cargo auditable` вкладывает список зависимостей в сам файл.
- `curl … | sh` удобен, но требует доверия: дайте и ручной способ.

## Обновление

Сравнивать версии как строки нельзя:

```rust
#[derive(Debug, PartialEq, Eq, PartialOrd, Ord)]
struct Version(u32, u32, u32);

fn parse(text: &str) -> Option<Version> {
    let mut parts = text.trim().trim_start_matches('v').split('.').map(str::parse);
    let version = Version(parts.next()?.ok()?, parts.next()?.ok()?, parts.next()?.ok()?);
    parts.next().is_none().then_some(version)
}

fn main() {
    println!("{}", parse("v1.10.0") > parse("1.9.3"));
    println!("{}", "v1.10.0" > "v1.9.3");
    println!("{:?} {:?}", parse("1.4"), parse("nightly"));
}
```

```text
true
false
None None
```

```text
true
false
None None
```

Полные правила SemVer (предварительные версии, сборки) реализует крейт `semver`. Если утилита сама проверяет обновления: не чаще раза в сутки, с возможностью выключить, без отправки данных о пользователе. Поставленное менеджером пакетов обновляет только он.

Запущенный файл в Linux и macOS можно заменить переименованием; в Windows — сначала переименовать старый, поскольку удалить работающий `.exe` нельзя (крейт `self-replace`).

## Вопросы с собеседований

<details>
<summary>Почему файл с новой Ubuntu не запускается на старом сервере?</summary>


Требуются символы более новой glibc. Собрать на старой системе, через `zigbuild` или для musl.


</details>

<details>
<summary>Чем статическая сборка хуже?</summary>


Обновление системной библиотеки её не исправит: нужно выпускать заново. Плюс особенности musl.


</details>

<details>
<summary>Зачем `--locked`?</summary>


Чтобы сборка использовала проверенный `Cargo.lock`.


</details>

<details>
<summary>Что делает `strip`?</summary>


Удаляет символы: файл меньше, стек без имён.


</details>

<details>
<summary>Как уменьшить файл?</summary>


`opt-level = "z"`, LTO, одна единица генерации, `panic = "abort"`, `strip`; затем убрать тяжёлые зависимости (`cargo bloat`).


</details>

<details>
<summary>Как получить версию в программе?</summary>


`env!("CARGO_PKG_VERSION")`.


</details>

<details>
<summary>Зачем контрольные суммы?</summary>


Обнаружить повреждение; против подмены нужна подпись.


</details>

<details>
<summary>Чем `cargo binstall` отличается от `cargo install`?</summary>


Скачивает готовый файл из релиза, а не собирает.


</details>

<details>
<summary>Как поддерживать несколько ОС в коде?</summary>


`#[cfg]` для отсутствующих API, `cfg!` для значений, тесты на каждой ОС в CI.


</details>

<details>
<summary>Что такое MSRV?</summary>


Минимальная поддерживаемая версия Rust, поле `rust-version`; её повышение описывают в журнале изменений.


</details>

## Чек-лист code review

- Релиз собирает CI из тега, а не разработчик.
- `--locked`, тесты на всех целях.
- `--version` показывает номер и коммит.
- Есть контрольные суммы, лицензия, журнал изменений.
- Дополнения и man-страница входят в архив.
- Поломки совместимости отражены в номере версии.
- Права и секреты в workflow минимальны.

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [rustc: Platform Support](https://doc.rust-lang.org/rustc/platform-support.html)
- [Cargo: Profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [actions/attest-build-provenance](https://github.com/actions/attest-build-provenance)
- [cargo-zigbuild](https://github.com/rust-cross/cargo-zigbuild)
