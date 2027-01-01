---
title: "03 · Файлы и потоки: базовая теория"
lang: ru
track: rust-cli
kind: module
doc: basics
slug: 03-files-and-streams
part: 1
tags: [rust, cli, files, streams, io]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 03 · Файлы и потоки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [аргументы с clap](../02-clap/overview.ru.md), `Result` и `?` · **Время:** ~1 ч

## О чём этот модуль

Магазин получает заказы файлами: сегодня четыре строки, в декабре — десять миллионов. Утилита должна считать итоги и по файлу, и в конвейере после `grep`. Аргументы уже [разобраны](../02-clap/overview.ru.md); теперь нужны сами данные. После модуля читатель умеет:

- читать файл целиком и построчно;
- принимать stdin вместо файла;
- писать результат быстро и без потерь.

## Модель: цистерна и труба

Воду можно привезти цистерной — всю сразу, если хватит места, — или пустить по трубе и наливать по ведру. `fs::read_to_string` — цистерна: весь файл в памяти. **Поток** (stream) — труба: программа просит очередную порцию и забывает прежнюю. Обращаться к ядру за каждым байтом дорого, поэтому у трубы стоит бак — **буфер**: ядро наполняет его тысячами байтов за раз.

```mermaid
flowchart LR
  F["файл на диске"] -->|"8 КБ за вызов"| B["BufReader"]
  B -->|"строка"| P["программа"]
  P -->|"строка"| W["BufWriter"]
  W -->|"8 КБ за вызов"| O["stdout или файл"]
```

## Файл целиком

```csv
tea,3
cup,1
tea,2
pot,1
```

```rust
use std::{fs, io};

fn main() -> io::Result<()> {
    let text = fs::read_to_string("orders.csv")?;
    println!("{} bytes, {} lines", text.len(), text.lines().count());

    fs::write("report.txt", "done\n")?;
    println!("{}", fs::metadata("report.txt")?.len());
    Ok(())
}
```

```text
$ shop
24 bytes, 4 lines
5
$ cat report.txt
done
```

`fs::write` создаёт файл или **перезаписывает** существующий. Оператор `?` возвращает ошибку из `main`; понятные сообщения — тема [модуля 04](../04-errors/overview.ru.md).

## Построчно, из файла или stdin

```rust
use std::{
    collections::BTreeMap,
    env,
    fs::File,
    io::{self, BufRead, BufReader},
};

fn open(path: &str) -> io::Result<Box<dyn BufRead>> {
    Ok(match path {
        "-" => Box::new(io::stdin().lock()),
        _ => Box::new(BufReader::new(File::open(path)?)),
    })
}

fn main() -> io::Result<()> {
    let path = env::args().nth(1).unwrap_or_else(|| "-".to_string());
    let mut totals: BTreeMap<String, u32> = BTreeMap::new();

    for line in open(&path)?.lines() {
        let line = line?;
        let Some((name, count)) = line.split_once(',') else {
            eprintln!("skipped: {line:?}");
            continue;
        };
        *totals.entry(name.to_string()).or_default() += count.trim().parse().unwrap_or(0);
    }

    for (name, count) in totals {
        println!("{name}\t{count}");
    }
    Ok(())
}
```

```text
$ shop orders.csv
cup	1
pot	1
tea	5
$ grep tea orders.csv | shop
tea	5
$ echo "broken line" | shop -
skipped: "broken line"
```

- `BufRead` — общий трейт для всего, что читается через буфер: у файла его даёт `BufReader`, у stdin — `lock()`.
- Имя `-` означает stdin — принятое соглашение. Если аргумента нет, программа тоже читает stdin.
- `lines()` отдаёт `Result`: диск может подвести посреди файла.
- Битая строка не останавливает работу, но о ней сказано в stderr.

Памяти нужно на одну строку и словарь итогов, сколько бы строк ни было в файле.

## Запись

`println!` на каждой строке захватывает блокировку stdout и при выводе строки обращается к ядру. Для большого вывода берут `BufWriter`, как в примере из обзора. В конце нужен `flush()`: при обычном уничтожении буфер тоже запишется, но ошибка этой записи потеряется.

## Когда использовать

**Подходит** построчная обработка: журналы, CSV, фильтры в конвейере, файлы неизвестного размера.

**Не подходит, лучше взять другое:**

- маленький файл настроек → `read_to_string`: проще;
- JSON одним документом → `serde_json::from_reader` ([ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md));
- частые изменения отдельных записей → [SQLite](../../../rust-databases/overview.ru.md).

| | `read_to_string` | `lines()` | `read_line` в одну строку |
|---|---|---|---|
| Память | весь файл | строка | строка |
| Выделений памяти | одно | на каждую строку | почти нет |
| Код | проще всего | простой | цикл с `clear` |
| Конвейер | ждёт конца | сразу | сразу |

## Попробуйте сами

<details>
<summary>Запустите программу построчного чтения без аргументов и без перенаправления. Что происходит?</summary>


Она ждёт ввода с клавиатуры. `Ctrl+D` на пустой строке (в Windows `Ctrl+Z` и Enter) означает конец ввода.


</details>

<details>
<summary>Уберите `BufReader` и вызовите `lines()` у `File`. Почему не компилируется?</summary>


`lines` есть только у `BufRead`, а `File` реализует лишь `Read`: искать конец строки без буфера было бы слишком медленно.


</details>

<details>
<summary>Запустите `shop orders.csv > orders.csv`. Почему файл пуст?</summary>


Оболочка очистила его до запуска программы. Читать и писать один файл нужно через временный — [продвинутая теория](advanced.ru.md).


</details>

## Ошибки новичка

- ❌ Целиком читать файл неизвестного размера → ✅ построчно.
- ❌ `File::create` для дописывания → ✅ `File::options().append(true)`: `create` стирает содержимое.
- ❌ `lines().map(|l| l.unwrap())` → ✅ `?`: файл бывает не в UTF-8.
- ❌ Писать `BufWriter` без `flush` → ✅ `flush()?` в конце.

## Итоги

- Чтение — цистерна для малого, труба для большого.
- `BufRead` делает файл и stdin взаимозаменяемыми.
- Вывод буферизуют и завершают `flush`.

**Дальше:** `No such file or directory (os error 2)` — какой файл? Сообщения, которые помогают, — в [модуле 04](../04-errors/overview.ru.md).

## Связанные материалы

- [02 · Разбор аргументов с clap](../02-clap/overview.ru.md)
- [Rust: ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)

## Источники

- [std: fs](https://doc.rust-lang.org/std/fs/index.html)
- [std: BufRead](https://doc.rust-lang.org/std/io/trait.BufRead.html)
- [std: BufWriter](https://doc.rust-lang.org/std/io/struct.BufWriter.html)
