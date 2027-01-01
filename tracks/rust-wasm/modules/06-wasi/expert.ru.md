---
title: "06 · WASI: экспертная теория"
lang: ru
track: rust-wasm
kind: module
doc: expert
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 06 · WASI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Два поколения

| | preview 1 | preview 2 |
|---|---|---|
| цель | `wasm32-wasip1` | `wasm32-wasip2` |
| вид файла | модуль | компонент |
| интерфейс | функции с числами, как в POSIX | типы WIT: `wasi:filesystem`, `wasi:sockets` |
| сеть | почти нет | TCP, UDP, HTTP |
| где работает | почти всюду | Wasmtime, jco и новые среды |

Тот же код для первого поколения:

```bash
cargo build -q --release --target wasm32-wasip1
wasm-tools print target/wasm32-wasip1/release/report.wasm | grep -oE 'import "[^"]+" "[^"]+"'
wasmtime run target/wasm32-wasip1/release/report.wasm < data/orders.csv
```

```text
import "wasi_snapshot_preview1" "args_sizes_get"
import "wasi_snapshot_preview1" "args_get"
import "wasi_snapshot_preview1" "environ_get"
import "wasi_snapshot_preview1" "environ_sizes_get"
import "wasi_snapshot_preview1" "clock_time_get"
import "wasi_snapshot_preview1" "fd_close"
import "wasi_snapshot_preview1" "fd_fdstat_get"
import "wasi_snapshot_preview1" "fd_filestat_get"
import "wasi_snapshot_preview1" "fd_prestat_get"
import "wasi_snapshot_preview1" "fd_prestat_dir_name"
import "wasi_snapshot_preview1" "fd_read"
import "wasi_snapshot_preview1" "fd_write"
import "wasi_snapshot_preview1" "path_open"
import "wasi_snapshot_preview1" "proc_exit"
3 orders, 1650 RUB
```

Всё — через один модуль `wasi_snapshot_preview1`. А компонент перечисляет интерфейсы:

```bash
wasm-tools component wit report.wasm | grep -E "import|export" | head -40
```

```text
  import wasi:cli/environment@0.2.12;
  import wasi:cli/exit@0.2.12;
  import wasi:io/error@0.2.12;
  import wasi:io/poll@0.2.12;
  import wasi:io/streams@0.2.12;
  import wasi:cli/stdin@0.2.12;
  import wasi:cli/stdout@0.2.12;
  import wasi:cli/stderr@0.2.12;
  import wasi:cli/terminal-input@0.2.12;
  import wasi:cli/terminal-output@0.2.12;
  import wasi:cli/terminal-stdin@0.2.12;
  import wasi:cli/terminal-stdout@0.2.12;
  import wasi:cli/terminal-stderr@0.2.12;
  import wasi:clocks/monotonic-clock@0.2.12;
  import wasi:clocks/wall-clock@0.2.12;
  import wasi:filesystem/types@0.2.12;
  import wasi:filesystem/preopens@0.2.12;
  export wasi:cli/run@0.2.12;
```

По этому списку видно, чего программа **может** попросить, ещё до запуска. Список шире нужного: `std` подключает ввод-вывод целиком.

Третье поколение (preview 3) добавляет асинхронность в сами интерфейсы: `async func`, `stream<T>`, `future<T>`. Цель `wasm32-wasip3` уже есть в Rust, но ещё не из числа стабильно готовых.

## Как устроены права

Это **права по возможностям** (capabilities). Нет функции «открыть файл по имени от корня»: есть «открыть файл относительно дескриптора папки». Дескрипторы папок программа получает при запуске, `std` сама подбирает подходящий по началу пути. Поэтому `data/../Cargo.toml` упирается в проверку среды, а не в надежду на правильный путь.

Символическая ссылка, ведущая наружу, тоже не поможет: Wasmtime разбирает путь по шагам и не выходит из папки.

## Справочник Wasmtime

| Флаг | Что даёт |
|---|---|
| `--dir A::B` | папка A под именем B |
| `--env K=V` | переменная |
| `-S inherit-network` | сеть |
| `-S inherit-env` | все переменные |
| `-W timeout=5s` | предел времени |
| `-W max-memory-size=N` | предел памяти |
| `-W fuel=N` | предел команд |
| `--invoke 'f(1)'` | вызвать экспорт |
| `wasmtime compile` | заранее в машинный код |

Права «только чтение» у `--dir` в командной строке нет; их задают при [встраивании](../../overview.ru.md#дорожная-карта) через `FsPerms`.

## Подвохи

- **Код выхода**: WASI различает успех и неудачу. `ExitCode::from(2)` вышел из Wasmtime как 1.
- **`current_dir()`** — `/`, даже если папка выдана под другим именем.
- **Часы и случайность** доступны всегда: для воспроизводимых запусков их подменяет среда.
- **Паника** — ловушка: текст, след вызовов и код неудачи (134 в Linux, 3 в Windows); деструкторы не выполняются.
- **crate с кодом на C** требует wasi-sdk.
- **Боковые каналы** песочница не закрывает: время работы видно.

## Вопросы с собеседований

<details>
<summary>Что такое WASI?</summary>


Стандартные системные интерфейсы для WebAssembly.


</details>

<details>
<summary>Какие права по умолчанию?</summary>


Ввод-вывод, часы, случайность; файлов, сети и переменных нет.


</details>

<details>
<summary>Чем права WASI отличаются от прав пользователя?</summary>


Выдаются на каждый запуск и каждую папку.


</details>

<details>
<summary>Чем p2 отличается от p1?</summary>


Компонент с типами WIT вместо модуля с числами.


</details>

<details>
<summary>Заменит ли WASI контейнеры?</summary>


Нет: нет потоков, процессов и целой системы. Подходит для малых обработчиков.


</details>

<details>
<summary>Почему программа с потоками не работает?</summary>


У WASI нет создания потоков.


</details>

<details>
<summary>Как работает `wasi:http`?</summary>


Среда принимает запрос и зовёт обработчик в новом экземпляре.


</details>

<details>
<summary>Можно ли узнать, чего хочет программа, не запуская?</summary>


Да, по списку импортов.


</details>

<details>
<summary>Можно ли выйти из папки через `..`?</summary>


Нет, среда разбирает путь сама.


</details>

<details>
<summary>Как ограничить бесконечный цикл?</summary>


Временем или топливом.


</details>

## Чек-лист code review

- Выданы только нужные папки и переменные.
- Сеть не открыта чужому коду.
- Есть пределы времени и памяти.
- Код не ждёт потоков и процессов.
- Список импортов просмотрен.
- Состояние HTTP-обработчика — вне программы.

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [Компонентная модель](../07-component-model/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [WASI interfaces](https://github.com/WebAssembly/WASI)
- [Wasmtime: security](https://docs.wasmtime.dev/security.html)
- [wasm32-wasip1](https://doc.rust-lang.org/rustc/platform-support/wasm32-wasip1.html)
