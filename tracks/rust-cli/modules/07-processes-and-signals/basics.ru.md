---
title: "07 · Процессы и сигналы: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 07-processes-and-signals
part: 2
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 07 · Процессы и сигналы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [коды возврата](../01-first-tool/overview.ru.md), [ошибки](../04-errors/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Отчёт магазина нужно сжать и отправить: для этого уже есть проверенные программы. А пользователь может нажать `Ctrl+C` в любую секунду, и на диске не должно остаться половины отчёта. После модуля читатель умеет:

- запускать программу и разбирать результат;
- передавать ей данные;
- останавливаться по сигналу и убирать за собой.

## Модель: подрядчик

Вы нанимаете подрядчика: даёте задание (аргументы), материалы (stdin) и ждёте. Он возвращает результат (stdout), замечания (stderr) и отметку «сделано» или «не вышло» (код). «Подрядчик взял трубку» ещё не значит, что работа выполнена. А если заказчик кричит «стоп!» (`Ctrl+C`), нормальный работник не бросает молоток, а доделывает движение и убирает инструмент.

```mermaid
flowchart LR
  U["утилита"] -->|"аргументы, stdin"| C["дочерний процесс"]
  C -->|stdout| U
  C -->|stderr| U
  C -->|"код или сигнал"| U
  K["Ctrl+C: SIGINT"] --> U
  K --> C
```

Запущенная программа называется **дочерним процессом** (child process).

## Запуск и результат

В примере из обзора `output()` вернул `Err`, только когда программу не удалось **запустить**. Её собственная неудача — это `status`:

```rust
use std::{io, process::Command};

fn main() -> io::Result<()> {
    let status = Command::new("ls").args(["-1", "/etc/hostname"]).status()?;
    println!("success: {}, code: {:?}", status.success(), status.code());

    let output = Command::new("ls").arg("/no/such").env("LC_ALL", "C").output()?;
    println!("code: {:?}", output.status.code());
    print!("stderr: {}", String::from_utf8_lossy(&output.stderr));

    let killed = Command::new("sh").args(["-c", "kill -TERM $$"]).status()?;
    println!("code: {:?}, {killed}", killed.code());
    Ok(())
}
```

```text
$ shop
/etc/hostname
success: true, code: Some(0)
code: Some(2)
stderr: ls: cannot access '/no/such': No such file or directory
code: None, signal: 15 (SIGTERM)
```

- `status()` не перехватывает вывод: строка `/etc/hostname` напечатана самой `ls`.
- Код 2 и текст ошибки — ответ `ls`, а для Rust всё прошло успешно.
- Убитый сигналом процесс кода не имеет: `None`.

Аргументы передаются списком. Имя файла с пробелом или `;` остаётся одним аргументом: оболочки между вами нет, `*` и `~` тоже никто не раскроет.

## Данные на вход

```rust
use std::{
    io::{self, Write},
    process::{Command, Stdio},
};

fn main() -> io::Result<()> {
    let mut child = Command::new("sort").stdin(Stdio::piped()).stdout(Stdio::piped()).spawn()?;
    child.stdin.take().expect("piped").write_all(b"tea\ncup\nlamp\n")?;
    let output = child.wait_with_output()?;
    print!("{}", String::from_utf8_lossy(&output.stdout));
    Ok(())
}
```

```text
$ shop
cup
lamp
tea
```

`Stdio::piped()` подключает трубу. `take()` забирает её конец; когда он уничтожен, программа видит конец ввода. Без этого `sort` ждал бы вечно. `wait_with_output` читает вывод и ждёт завершения.

## Ctrl+C и уборка

**Сигнал** — короткое сообщение процессу от системы. `Ctrl+C` посылает `SIGINT`, и по умолчанию программа умирает на месте: деструкторы не работают, временный файл остаётся. Крейт `ctrlc` позволяет заметить просьбу и закончить самим:

```rust
use std::{
    sync::atomic::{AtomicBool, Ordering},
    thread,
    time::Duration,
};

use tempfile::NamedTempFile;

static STOP: AtomicBool = AtomicBool::new(false);

fn main() -> anyhow::Result<()> {
    ctrlc::set_handler(|| STOP.store(true, Ordering::Relaxed))?;

    let part = NamedTempFile::new_in(".")?;
    for id in 1..=100 {
        if STOP.load(Ordering::Relaxed) {
            eprintln!("shop: stopped after {} orders", id - 1);
            drop(part); // process::exit does not run destructors
            std::process::exit(130);
        }
        thread::sleep(Duration::from_millis(50));
    }
    part.persist("report.txt")?;
    println!("done");
    Ok(())
}
```

```text
$ timeout --preserve-status -s INT 0.28 shop
shop: stopped after 6 orders
$ echo "code: $?"
code: 130
$ ls -A | wc -l
0
```

- Обработчик только ставит флаг: он может сработать в любой момент, и сложная работа в нём опасна.
- Цикл проверяет флаг между заказами.
- `NamedTempFile` удаляет файл в деструкторе, но `process::exit` деструкторов не вызывает — поэтому `drop` явный.
- Код 130 = 128 + 2, где 2 — номер `SIGINT`: так принято.
- В папке пусто: ни половины отчёта, ни временного файла.

## Когда использовать

**Подходит** запуск программ: git, ssh, ffmpeg, редактор пользователя, обёртка над чужой утилитой.

**Не подходит, лучше взять другое:**

- копирование, поиск, сортировка → `std::fs`, итераторы: быстрее и работает в Windows;
- у программы есть библиотека → крейт: ошибки с типами вместо разбора текста;
- много одновременных процессов → [Tokio](../../../rust-async/overview.ru.md).

| | `output()` | `status()` | `spawn()` |
|---|---|---|---|
| Ждёт конца | да | да | нет |
| stdout и stderr | в память | на экран | на экран или как настроите |
| stdin | пустой | с клавиатуры | с клавиатуры |
| Для чего | нужен текст ответа | показать работу | свой обмен данными |

## Попробуйте сами

<details>
<summary>Передайте `ls` аргумент `*.txt` через `Command`. Что ответит `ls`?</summary>


Нет файла с именем `*.txt`: звёздочку раскрывает оболочка, а её здесь нет.


</details>

<details>
<summary>Уберите `take()` у `stdin` и запишите через `child.stdin.as_mut()`. Что произойдёт?</summary>


С `wait_with_output` — ничего: он сам закрывает stdin. Если читать `stdout` вручную, программа зависнет: вход остаётся открытым.


</details>

<details>
<summary>В примере с `Ctrl+C` удалите `drop(part)`. Что покажет `ls -A`?</summary>


Временный файл `.tmp…`: `process::exit` завершает процесс, не вызывая деструкторы.


</details>

## Ошибки новичка

- ❌ `Command::new("ls -la")` → ✅ `.arg("-la")`: иначе ищется программа с пробелом в имени.
- ❌ `sh -c` со вставленным именем файла → ✅ аргументы списком: имя `; rm -rf ~` станет командой.
- ❌ `output()?` без проверки `status` → ✅ `success()`.
- ❌ Удалять временный файл в конце функции → ✅ `tempfile`: при раннем возврате до конца не дойдёт.

## Итоги

- `Command` запускает без оболочки; `Ok` — это ещё не успех.
- Вход закрывают, чтобы программа закончила.
- Сигнал ставит флаг, работу завершает код.

**Дальше:** всё это нужно проверять автоматически, запуская настоящую утилиту, — [модуль 08](../08-testing/overview.ru.md).

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [std: process::Command](https://doc.rust-lang.org/std/process/struct.Command.html)
- [ctrlc](https://docs.rs/ctrlc/latest/ctrlc/)
- [Command Line Applications in Rust: Signal handling](https://rust-cli.github.io/book/in-depth/signals.html)
