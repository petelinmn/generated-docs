---
title: "01 · Первая утилита: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 01-first-tool
part: 1
tags: [rust, cli, exit-code, stdio]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Первая утилита: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Соглашения командной строки

| Запись | Смысл |
|---|---|
| `-v` | короткий флаг |
| `-abc` | то же, что `-a -b -c` |
| `-o file`, `-ofile` | короткий параметр со значением |
| `--output file`, `--output=file` | длинный параметр |
| `--` | дальше только позиционные аргументы |
| `-` вместо файла | stdin или stdout |
| `-h`, `--help`, `-V`, `--version` | справка и версия, в stdout, код 0 |

Имена `-v` (подробнее), `-q` (тише), `-o` (вывод), `-f` (файл или принудительно), `-n` (пробный прогон или количество) встречаются почти везде: не давайте им другой смысл.

## Свой разбор

```rust
use std::process::ExitCode;

#[derive(Debug, Default, PartialEq)]
struct Options {
    verbose: bool,
    output: Option<String>,
    files: Vec<String>,
}

fn parse(args: impl IntoIterator<Item = String>) -> Result<Options, String> {
    let mut options = Options::default();
    let mut args = args.into_iter();
    while let Some(argument) = args.next() {
        match argument.as_str() {
            "--" => options.files.extend(args.by_ref()),
            "-v" | "--verbose" => options.verbose = true,
            "-o" | "--output" => {
                let value = args.next().ok_or("--output needs a value")?;
                options.output = Some(value);
            }
            other if other.starts_with("--output=") => {
                options.output = Some(other["--output=".len()..].to_string());
            }
            other if other.starts_with('-') && other != "-" => {
                return Err(format!("unknown option {other}"));
            }
            _ => options.files.push(argument),
        }
    }
    Ok(options)
}

fn main() -> ExitCode {
    match parse(std::env::args().skip(1)) {
        Ok(options) => {
            println!("{options:?}");
            ExitCode::SUCCESS
        }
        Err(message) => {
            eprintln!("shop: {message}");
            ExitCode::from(2)
        }
    }
}
```

```text
$ shop -v --output=report.txt a.csv -
Options { verbose: true, output: Some("report.txt"), files: ["a.csv", "-"] }
$ shop -o r.txt -- -strange-name.csv
Options { verbose: false, output: Some("r.txt"), files: ["-strange-name.csv"] }
$ shop --colour
shop: unknown option --colour
$ shop -vo r.txt
shop: unknown option -vo
```

Сорок строк — и всё ещё нет склейки `-vo`, справки, подсказок при опечатке, проверки типов. Ручной разбор оправдан для одной-двух опций или если важен размер файла; промежуточный вариант — крейты `lexopt` и `pico-args`. Метка `--` спасает от файлов, начинающихся с дефиса: вспомните `rm -- -rf`.

## Коды возврата

| Код | Кто использует |
|---|---|
| 0 / 1 / 2 | успех / «нет» или неудача / неверный вызов или сбой |
| `grep`, `diff` | 1 — не найдено, есть различия; 2 — ошибка |
| 64–78 | `sysexits.h`: 64 — вызов, 65 — данные, 66 — нет входного файла |
| 126, 127 | оболочка: не запускается, не найдена |
| 128 + N | завершение сигналом N; 130 — `Ctrl+C` |

Коды — часть интерфейса: их описывают в справке и не меняют без новой основной версии. Различать больше трёх-четырёх случаев кодами редко нужно.

## `process::exit` и деструкторы

```rust
struct Report;

impl Drop for Report {
    fn drop(&mut self) {
        println!("the report is closed");
    }
}

fn main() {
    let _report = Report;
    if std::env::args().len() > 1 {
        std::process::exit(3); // destructors do not run
    }
}
```

```text
$ shop
the report is closed
$ shop now
$ echo "code: $?"
code: 3
```

`Drop` не выполнился. Поэтому `exit` вызывают только в `main`, когда всё закрыто, или возвращают `ExitCode`.

## Подвохи

- `cargo run` добавляет свой код: при неудаче программы печатает сообщение и возвращает её код.
- Windows передаёт программе одну строку; разделяет её сама стандартная библиотека Rust по правилам MSVC. Шаблоны `*` там не раскрываются.
- Пароль в аргументе виден всем в `ps` и остаётся в истории: берите переменную окружения, файл или ввод без эха.
- `args().nth(0)` задаёт тот, кто запускает: доверять ему для поиска своих файлов нельзя, есть `std::env::current_exe`.
- stdout в Rust построчно буферизован всегда, stderr — не буферизован.

## Вопросы с собеседований

<details>
<summary>Почему сообщения об ошибках пишут в stderr?</summary>


Чтобы они не попали в файл или в следующую команду конвейера вместе с данными.


</details>

<details>
<summary>Какой код вернёт программа при панике?</summary>


101. При `panic = "abort"` процесс завершается аварийно, в Linux это сигнал SIGABRT, оболочка покажет 134.


</details>

<details>
<summary>Чем `args` отличается от `args_os`?</summary>


`args` требует Unicode и паникует на других данных; `args_os` возвращает `OsString`.


</details>

<details>
<summary>Почему `println!` паникует с `| head`?</summary>


Читатель закрыл трубу, запись вернула `BrokenPipe`. Среда выполнения Rust игнорирует SIGPIPE, поэтому программа не завершается молча, как программы на C.


</details>

<details>
<summary>Что делает `--`?</summary>


Завершает список опций: всё после него — позиционные аргументы.


</details>

<details>
<summary>Кто раскрывает `*.csv`?</summary>


В Unix — оболочка до запуска программы; в `cmd.exe` и PowerShell — никто, программе нужен свой код или крейт.


</details>

<details>
<summary>`process::exit` или `ExitCode`?</summary>


`ExitCode` из `main`: деструкторы выполнятся. `exit` — только в самом верху.


</details>

<details>
<summary>Как сделать утилиту удобной и человеку, и скрипту?</summary>


Данные — в stdout в устойчивом виде, оформление — только для терминала, режим `--json`, осмысленные коды.


</details>

<details>
<summary>Почему `-` часто означает stdin?</summary>


Это соглашение позволяет вставить программу в конвейер там, где ожидается имя файла.


</details>

<details>
<summary>Где разбирать аргументы: в `main` или глубже?</summary>


В `main` или рядом: остальной код получает готовую структуру и не зависит от командной строки, его легко тестировать.


</details>

## Чек-лист code review

- Данные и сообщения идут в разные потоки.
- Коды возврата документированы.
- Нет `unwrap` на вводе пользователя.
- Пути читаются через `args_os` или `PathBuf`.
- Конвейер с `head` не вызывает панику.
- Секреты не передаются аргументами.
- `process::exit` встречается только в `main`.

## Связанные материалы

- [Rust: основы и Cargo](../../../rust/modules/01-basics-and-cargo/overview.ru.md)
- [Rust: обработка ошибок](../../../rust/modules/05-error-handling/overview.ru.md)
- [Linux](../../../linux/overview.ru.md)

## Источники

- [Command Line Interface Guidelines](https://clig.dev/)
- [POSIX: Utility Conventions](https://pubs.opengroup.org/onlinepubs/9799919799/basedefs/V1_chap12.html)
- [std::process::exit](https://doc.rust-lang.org/std/process/fn.exit.html)
