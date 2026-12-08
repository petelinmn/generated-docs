---
title: "14 · Ввод-вывод и serde: продвинутая теория"
lang: ru
track: rust
kind: module
doc: advanced
slug: 14-io-and-serde
part: 2
tags: [rust, io, files, json, serialization]
versions: "Rust 1.100; edition 2024; serde 1.0; serde_json 1.0"
status: draft
updated: 2026-12-08
---

# 14 · Ввод-вывод и serde: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Read, Write, Seek

```rust
use std::io::{self, Cursor, Read, Seek, SeekFrom, Write};

fn main() -> io::Result<()> {
    let mut source: &[u8] = b"hello world";
    let mut head = [0u8; 5];
    source.read_exact(&mut head)?;
    println!("{:?} left {}", std::str::from_utf8(&head), source.len());

    let mut sink = Vec::new();
    println!("copied {}", io::copy(&mut source, &mut sink)?);

    let mut cursor = Cursor::new(vec![1, 2, 3, 4]);
    cursor.seek(SeekFrom::End(-2))?;
    cursor.write_all(&[9])?;
    println!("{:?} at {}", cursor.get_ref(), cursor.position());

    let mut text = String::new();
    let error = (&[0xff, 0xfe][..]).read_to_string(&mut text).unwrap_err();
    println!("{:?}: {error}", error.kind());
    Ok(())
}
```

```text
Ok("hello") left 6
copied 6
[1, 2, 9, 4] at 3
InvalidData: stream did not contain valid UTF-8
```

`read` и `write` могут обработать меньше, чем просили. Нужен весь объём — берите `read_exact` и `write_all`.

## Буферизация

```rust
use std::io::{self, BufWriter, Write};

struct Counting(usize);

impl Write for Counting {
    fn write(&mut self, buf: &[u8]) -> io::Result<usize> {
        self.0 += 1; // each call would be a system call for a file
        Ok(buf.len())
    }

    fn flush(&mut self) -> io::Result<()> {
        Ok(())
    }
}

fn main() -> io::Result<()> {
    let mut direct = Counting(0);
    for n in 0..1000 {
        writeln!(direct, "{n}")?;
    }

    let mut buffered = BufWriter::new(Counting(0));
    for n in 0..1000 {
        writeln!(buffered, "{n}")?;
    }
    buffered.flush()?; // errors are lost if Drop does the flushing
    let inner = buffered.into_inner()?;

    println!("direct, write calls: {}", direct.0);
    println!("buffered, write calls: {}", inner.0);
    Ok(())
}
```

```text
direct, write calls: 2000
buffered, write calls: 1
```

Один `writeln!` может вызвать `write` несколько раз: отдельно для значения и для перевода строки.

## Открытие и замена файлов

```rust
use std::fs::{self, File, OpenOptions};
use std::io::{self, Write};

fn main() -> io::Result<()> {
    fs::create_dir_all("work/logs")?;
    let path = "work/logs/app.log";

    File::create(path)?.write_all(b"one\n")?; // create truncates
    OpenOptions::new()
        .append(true)
        .open(path)?
        .write_all(b"two\n")?;
    print!("{}", fs::read_to_string(path)?);

    let again = OpenOptions::new().write(true).create_new(true).open(path);
    println!("{:?}", again.unwrap_err().kind());

    // Replace a file without readers ever seeing half of it.
    fs::write("work/logs/app.tmp", "three\n")?;
    fs::rename("work/logs/app.tmp", path)?;

    let mut names: Vec<_> = fs::read_dir("work/logs")?
        .map(|entry| entry.map(|e| e.file_name()))
        .collect::<io::Result<_>>()?;
    names.sort(); // the order of read_dir is not specified
    println!("{names:?} {:?}", fs::read_to_string(path)?);
    fs::remove_dir_all("work")?;
    Ok(())
}
```

```text
one
two
AlreadyExists
["app.log"] "three\n"
```

## Пути

```rust
use std::path::{Path, PathBuf};

fn main() {
    let path = Path::new("reports/2026/summary.tar.gz");
    println!("{:?}", path.file_name());
    println!("{:?}", path.file_stem());
    println!("{:?}", path.extension());
    println!("{:?}", path.parent());
    println!("{:?}", path.with_extension("zip").file_name());
    println!("{}", path.starts_with("reports"));
    println!("{}", path.starts_with("rep")); // whole components only

    let mut out = PathBuf::from("base");
    out.push("a");
    println!("{}", out.components().count());
    out.push("/etc"); // an absolute part replaces what was there
    println!("{}", out.starts_with("base"));
}
```

```text
Some("summary.tar.gz")
Some("summary.tar")
Some("gz")
Some("reports/2026")
Some("summary.tar.zip")
true
false
2
false
```

Разделитель при выводе пути зависит от платформы.

## Дочерние процессы

```rust
use std::io::{self, Read, Write};
use std::process::{Command, Stdio};

fn main() -> io::Result<()> {
    // The program starts itself as the child, so the example is portable.
    if std::env::args().nth(1).as_deref() == Some("child") {
        let mut input = String::new();
        io::stdin().read_to_string(&mut input)?;
        println!("{}", input.to_uppercase());
        eprintln!("child done");
        std::process::exit(3);
    }

    let mut child = Command::new(std::env::current_exe()?)
        .arg("child")
        .stdin(Stdio::piped())
        .stdout(Stdio::piped())
        .stderr(Stdio::piped())
        .spawn()?;
    child.stdin.take().expect("piped").write_all(b"hello")?; // dropped: end of input

    let output = child.wait_with_output()?;
    println!("code: {:?}", output.status.code());
    println!("stdout: {:?}", String::from_utf8_lossy(&output.stdout));
    println!("stderr: {:?}", String::from_utf8_lossy(&output.stderr));
    Ok(())
}
```

```text
code: Some(3)
stdout: "HELLO\n"
stderr: "child done\n"
```

Аргументы передаются списком, без оболочки: подстановка в строку команды не нужна. Ненулевой код возврата не является `Err` — проверяйте `status`.

## Атрибуты полей

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};

fn default_port() -> u16 {
    8080
}

#[derive(Debug, Serialize, Deserialize)]
#[serde(rename_all = "camelCase", deny_unknown_fields)]
struct Config {
    host_name: String,
    #[serde(default = "default_port")]
    port: u16,
    #[serde(default, skip_serializing_if = "Vec::is_empty")]
    tags: Vec<String>,
    #[serde(rename = "type")]
    kind: String,
    #[serde(skip)]
    cached: u32,
}

fn main() {
    let config: Config = serde_json::from_str(r#"{"hostName": "a", "type": "web"}"#).unwrap();
    println!("{} {} {}", config.host_name, config.port, config.cached);
    println!("{}", serde_json::to_string(&config).unwrap());

    let typo = serde_json::from_str::<Config>(r#"{"hostName": "a", "type": "x", "prot": 1}"#);
    println!("{}", typo.unwrap_err());
}
```

```console
$ cargo run -q
a 8080 0
{"hostName":"a","port":8080,"type":"web"}
unknown field `prot`, expected one of `hostName`, `port`, `tags`, `type` at line 1 column 37
```

## Перечисления

`src/main.rs`:

```rust
use serde::{Deserialize, Serialize};

#[derive(Serialize)]
enum External {
    Circle { r: u32 },
    Empty,
}

#[derive(Serialize)]
#[serde(tag = "type", rename_all = "lowercase")]
enum Internal {
    Circle { r: u32 },
}

#[derive(Serialize)]
#[serde(tag = "t", content = "c")]
enum Adjacent {
    Circle(u32),
}

#[derive(Debug, Deserialize)]
#[serde(untagged)]
#[allow(dead_code)]
enum Id {
    Number(u64),
    Text(String),
}

fn show(value: impl Serialize) {
    println!("{}", serde_json::to_string(&value).unwrap());
}

fn main() {
    show(External::Circle { r: 1 });
    show(External::Empty);
    show(Internal::Circle { r: 1 });
    show(Adjacent::Circle(1));
    println!(
        "{:?}",
        serde_json::from_str::<Vec<Id>>(r#"[7, "seven"]"#).unwrap()
    );
    println!("{}", serde_json::from_str::<Id>("true").unwrap_err());
}
```

```console
$ cargo run -q
{"Circle":{"r":1}}
"Empty"
{"type":"circle","r":1}
{"t":"Circle","c":1}
[Number(7), Text("seven")]
data did not match any variant of untagged enum Id
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Обработка ошибок](../../modules/05-error-handling/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [Файлы и потоки в C#](../../../csharp/modules/12b-files-and-streams/overview.ru.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Файлы в Python](../../../python/modules/11-files-and-io/overview.ru.md)

## Источники

- [std::io](https://doc.rust-lang.org/std/io/)
- [std::fs](https://doc.rust-lang.org/std/fs/)
- [std::process::Command](https://doc.rust-lang.org/std/process/struct.Command.html)
- [Serde: attributes](https://serde.rs/attributes.html)
- [Serde: enum representations](https://serde.rs/enum-representations.html)
- [serde_json](https://docs.rs/serde_json/latest/serde_json/)
