---
title: "07 · Процессы и сигналы: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 07-processes-and-signals
part: 2
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 07 · Процессы и сигналы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Группа процессов

`kill` убивает одного ребёнка, а его собственные дети живут дальше. Группа решает это:

```rust
use std::{io, os::unix::process::CommandExt, process::Command, thread, time::Duration};

fn count() -> usize {
    let output = Command::new("pgrep").args(["-f", "^sleep 77"]).output().unwrap();
    output.stdout.iter().filter(|b| **b == b'\n').count()
}

fn main() -> io::Result<()> {
    let script = "sleep 77 & sleep 77 & wait";
    let mut child = Command::new("sh").args(["-c", script]).process_group(0).spawn()?;
    thread::sleep(Duration::from_millis(200));
    println!("sleeping: {}", count());

    // A negative id means the whole group.
    unsafe { libc::kill(-(child.id() as i32), libc::SIGTERM) };
    println!("shell: {}", child.wait()?);
    thread::sleep(Duration::from_millis(100));
    println!("sleeping: {}", count());
    Ok(())
}
```

```text
$ shop
sleeping: 2
shell: signal: 15 (SIGTERM)
sleeping: 0
```

`process_group(0)` создаёт новую группу, отрицательный номер в `kill` адресует её целиком. Обратная сторона: `Ctrl+C` из терминала получает только группа переднего плана, и отделённый ребёнок его не увидит — передавайте сигнал сами.

## exec: стать другой программой

```rust
use std::{os::unix::process::CommandExt, process::Command};

fn main() {
    println!("setting up");
    let error = Command::new("sh").args(["-c", "echo \"now $0\"; exit 7", "sh"]).exec();
    eprintln!("shop: {error}"); // only if the start failed
    std::process::exit(127);
}
```

```text
$ shop; echo "code: $?"
setting up
now sh
code: 7
```

На Unix `exec` заменяет текущий процесс: тот же номер, тот же терминал, код возврата новой программы. Так делают обёртки (`env`, `sudo`, запуск в контейнере). Деструкторы не выполнятся. В Windows `exec` нет: запускают ребёнка и возвращают его код.

## Разные сигналы

```rust
use std::{thread, time::Duration};

use signal_hook::{
    consts::{SIGHUP, SIGTERM, SIGUSR1},
    iterator::Signals,
};

fn main() -> std::io::Result<()> {
    let mut signals = Signals::new([SIGHUP, SIGUSR1, SIGTERM])?;
    let worker = thread::spawn(move || {
        for signal in signals.forever() {
            match signal {
                SIGHUP => println!("read the settings again"),
                SIGUSR1 => println!("progress: 40%"),
                _ => {
                    println!("finishing");
                    return;
                }
            }
        }
    });
    let pid = std::process::id() as i32;
    for signal in [SIGHUP, SIGUSR1, SIGTERM] {
        unsafe { libc::kill(pid, signal) };
        thread::sleep(Duration::from_millis(50));
    }
    worker.join().unwrap();
    Ok(())
}
```

```text
$ shop
read the settings again
progress: 40%
finishing
```

| Сигнал | Когда приходит | По умолчанию |
|---|---|---|
| `SIGINT` (2) | `Ctrl+C` | завершение |
| `SIGTERM` (15) | `kill`, остановка службы и контейнера | завершение |
| `SIGHUP` (1) | закрыт терминал; службам — перечитать настройки | завершение |
| `SIGKILL` (9) | `kill -9`, нехватка памяти | завершение, перехватить нельзя |
| `SIGPIPE` (13) | запись в закрытую трубу | в Rust игнорируется |
| `SIGTSTP` (20) | `Ctrl+Z` | пауза |

Внутри настоящего обработчика сигнала допустимы лишь несколько функций: `println!` и выделение памяти могут зависнуть. Крейты `ctrlc` и `signal-hook` выполняют ваш код в обычном потоке. `ctrlc` по умолчанию ловит только `SIGINT`; возможность `termination` добавляет `SIGTERM` и `SIGHUP`.

Второе нажатие `Ctrl+C` пользователь ждёт как «немедленно»: если флаг уже стоит, завершайтесь сразу.

## Windows

- Программа получает одну строку аргументов и разбирает её сама; Rust ставит кавычки по обычным правилам. Для `.bat` и `.cmd` правила другие: небезопасные аргументы Rust отвергает с ошибкой `InvalidInput`.
- Сигналов нет, есть события консоли; `ctrlc` их понимает.
- `kill` — это `TerminateProcess`, мягкой просьбы нет. Группу заменяет Job Object.
- Имена ищутся с расширением `.exe`; скрипт `npm` — это `npm.cmd`, его нужно назвать полностью.

## Пример code review

Изменение: «сжимать отчёт программой gzip».

```rust
use std::process::Command;

fn compress(name: &str) {
    let tmp = "/tmp/shop-report.gz";
    Command::new("sh")
        .arg("-c")
        .arg(format!("gzip -c {name} > {tmp}"))
        .spawn()
        .unwrap();
    std::fs::rename(tmp, format!("{name}.gz")).unwrap();
}

fn main() {
    compress(&std::env::args().nth(1).unwrap());
}
```

Замечания:

1. **Критично.** Имя вставлено в команду оболочки: `a; echo HACKED` выполнит второе действие. Аргументы — списком.
2. **Критично.** `spawn` без ожидания: `rename` сработает раньше, чем gzip допишет, и результат будет обрезан.
3. **Важно.** Код возврата не проверен: при ошибке gzip старый архив заменит пустой файл.
4. **Важно.** Общее имя в `/tmp`: одновременные запуски мешают друг другу, а чужая ссылка с тем же именем направит запись в другое место. К тому же `rename` между дисками не работает.
5. **Мелочь.** `unwrap` вместо сообщений.

Исправлено:

```rust
use std::{
    path::Path,
    process::{Command, Stdio},
};

use anyhow::{Context, Result, ensure};
use tempfile::NamedTempFile;

fn compress(path: &Path) -> Result<()> {
    let folder = path.parent().filter(|p| !p.as_os_str().is_empty()).unwrap_or(Path::new("."));
    let result = NamedTempFile::new_in(folder)?;
    let status = Command::new("gzip")
        .arg("-c")
        .arg("--")
        .arg(path)
        .stdout(Stdio::from(result.reopen()?))
        .status()
        .context("cannot start gzip")?;
    ensure!(status.success(), "gzip: {status}");

    let mut target = path.as_os_str().to_owned();
    target.push(".gz");
    result.persist(target)?;
    Ok(())
}

fn main() -> Result<()> {
    let path = std::env::args_os().nth(1).context("specify a file")?;
    compress(Path::new(&path))
}
```

```text
$ echo tea > 'a; echo HACKED'; shop 'a; echo HACKED'; ls
a; echo HACKED
a; echo HACKED.gz
$ zcat *.gz
tea
$ shop none; ls | wc -l
gzip: none: No such file or directory
Error: gzip: exit status: 1
2
```

## Вопросы с собеседований

<details>
<summary>Что значит `Ok` от `output()`?</summary>


Процесс запущен и завершился; успех показывает `status.success()`.


</details>

<details>
<summary>Почему не стоит запускать через `sh -c`?</summary>


Внедрение команд, разная оболочка на разных системах, её нет в Windows.


</details>

<details>
<summary>Как возникает блокировка при работе с трубами?</summary>


Родитель пишет, не читая; ребёнок заполнил выход и не читает вход.


</details>

<details>
<summary>Что такое зомби?</summary>


Завершённый процесс, код которого никто не забрал. Лечится `wait`.


</details>

<details>
<summary>Что происходит при уничтожении `Child`?</summary>


Ничего: процесс продолжает работать.


</details>

<details>
<summary>Почему код после `Ctrl+C` — 130?</summary>


128 плюс номер сигнала.


</details>

<details>
<summary>Что можно делать в обработчике сигнала?</summary>


Записать в атомарную переменную или трубу; остальное — в обычном коде.


</details>

<details>
<summary>Чем `SIGTERM` отличается от `SIGKILL`?</summary>


Первый можно обработать и завершиться аккуратно, второй нельзя перехватить.


</details>

<details>
<summary>Почему после `process::exit` остались временные файлы?</summary>


Деструкторы не вызываются. Возвращайте код из `main` или удаляйте явно.


</details>

<details>
<summary>Как остановить процесс вместе с его потомками?</summary>


Группа процессов на Unix, Job Object в Windows.


</details>

## Чек-лист code review

- Нет `sh -c` с данными пользователя; перед путями — `--`.
- Код возврата проверен.
- Оба потока читаются одновременно.
- Есть тайм-аут там, где программа может ждать.
- Ребёнка дожидаются на всех путях.
- Временные файлы — через `tempfile`.
- `Ctrl+C` не оставляет половину результата.

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [std: CommandExt](https://doc.rust-lang.org/std/os/unix/process/trait.CommandExt.html)
- [signal-safety(7)](https://man7.org/linux/man-pages/man7/signal-safety.7.html)
- [signal-hook](https://docs.rs/signal-hook/latest/signal_hook/)
- [std: Windows argument splitting](https://doc.rust-lang.org/std/process/index.html#windows-argument-splitting)
