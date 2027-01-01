---
title: "06 · WASI: базовая теория"
lang: ru
track: rust-wasm
kind: module
doc: basics
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 06 · WASI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модель WebAssembly](../01-wasm-model/overview.ru.md) · **Время:** ~35 мин

## О чём этот модуль

Магазин принимает от партнёров программы для отчётов. Запустить чужую программу на сервере страшно: она может прочитать любой файл. В браузере такой беды нет — там песочница. WASI переносит песочницу на сервер. К концу модуля читатель умеет:

- собрать программу для WASI и запустить её;
- выдать ей папку и переменную;
- прочитать сообщение об отказе.

## Модель: гость с ключами от двух комнат

Обычная программа — член семьи: ходит везде, куда может её хозяин. Программа WASI — гость. При входе ему дают ключи от названных комнат, и других дверей он не видит вовсе.

```mermaid
flowchart LR
  P["report.wasm"] -->|"fs::read"| W["WASI"]
  W -->|"папка выдана"| F["data/"]
  W -.->|"не выдана"| X["отказ"]
  H["wasmtime --dir data"] --> W
```

Раздаёт ключи **среда** (runtime) — здесь Wasmtime.

## Подготовка

Установите [Wasmtime](https://docs.wasmtime.dev/cli-install.html) и цель:

```bash
rustup target add wasm32-wasip2
```

`Cargo.toml`:

```toml
[package]
name = "report"
version = "0.1.0"
edition = "2024"
```

Зависимостей нет: `std` умеет WASI сам.

## Первый запуск

Код и запуск — в [обзоре](overview.ru.md). Ввод, вывод и аргументы работают сразу. Переменная `CURRENCY` дошла, потому что её передали через `--env`: переменные самой системы программа не видит.

## Отказ и разрешение

`data/orders.csv`:

```text
sencha;450
oolong;900
puer;300
```

Файл лежит рядом, но:

```bash
wasmtime run report.wasm data/orders.csv
```

```text
Error: "data/orders.csv: No such file or directory (os error 44)"
```

Ни одной папки не выдано, поэтому нет даже места, относительно которого искать.

```bash
wasmtime run --dir data report.wasm data/orders.csv
wasmtime run --dir data::/in report.wasm /in/orders.csv
```

```text
3 orders, 1650 RUB
3 orders, 1650 RUB
```

Первая запись выдаёт папку под её именем, вторая — под другим: `откуда::куда`. Программе всё равно, где папка на диске.

Выйти за пределы папки не получится:

```bash
wasmtime run --dir data report.wasm data/../Cargo.toml
```

```text
Error: "data/../Cargo.toml: Operation not permitted (os error 63)"
```

## Когда использовать

| | WASI | контейнер | обычная программа |
|---|---|---|---|
| права по умолчанию | никаких | свой корень, сеть | права пользователя |
| запуск | миллисекунды и меньше | доли секунды | миллисекунды |
| размер | десятки КБ — МБ | десятки МБ | МБ |
| любой процессор | да | отдельные сборки | отдельные сборки |
| потоки, драйверы | нет | да | да |

**Не подходит:** сервер базы данных. Ему нужны потоки, отображение файлов в память и тонкая работа с диском.

## Попробуйте сами

<details>
<summary>Запустите `cargo run --target wasm32-wasip2`.</summary>


Cargo не знает, чем открыть `.wasm`. Подскажите в `.cargo/config.toml`: `[target.wasm32-wasip2] runner = "wasmtime run --dir ."`.


</details>

<details>
<summary>Запустите тот же файл на другой системе.</summary>


Ответ тот же: пересборка не нужна.


</details>

## Ошибки новичка

- ❌ `--dir /` «чтобы работало» → ✅ одна нужная папка.
- ❌ Аргументы программы перед именем файла → ✅ после: `wasmtime run [права] файл [аргументы]`.
- ❌ Ждать переменных системы → ✅ `--env ИМЯ=значение`.
- ❌ `unwrap()` при открытии файла → ✅ ошибка с именем файла.

## Итоги

- WASI — системные функции с правами на входе.
- Код обычный, меняется только цель.
- Не выдано — значит, не существует.

**Дальше:** компоненты, которые обмениваются строками и записями без договорённостей, — [модуль 07](../07-component-model/overview.ru.md).

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [Компонентная модель](../07-component-model/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [WASI](https://wasi.dev/)
- [wasm32-wasip2](https://doc.rust-lang.org/rustc/platform-support/wasm32-wasip2.html)
- [Wasmtime CLI](https://docs.wasmtime.dev/cli.html)
