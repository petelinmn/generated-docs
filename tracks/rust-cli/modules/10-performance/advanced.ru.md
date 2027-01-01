---
title: "10 · Производительность утилиты: продвинутая теория"
lang: ru
track: rust-cli
kind: module
doc: advanced
slug: 10-performance
part: 3
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# 10 · Производительность утилиты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Все ядра: rayon

Файлы независимы, поэтому их можно раздать потокам. `par_iter` вместо `iter` — вся правка:

```rust
use std::{fs, path::PathBuf, time::Instant};

use rayon::prelude::*;

/// Heavy work for one file: the number of different words.
fn words(path: &PathBuf) -> usize {
    let text = fs::read_to_string(path).unwrap_or_default();
    let mut words: Vec<&str> = text.split_whitespace().collect();
    words.sort_unstable();
    words.dedup();
    words.len()
}

fn main() -> std::io::Result<()> {
    let mut files: Vec<PathBuf> = fs::read_dir("data")?.map(|e| Ok(e?.path())).collect::<std::io::Result<_>>()?;
    files.sort();

    let start = Instant::now();
    let one: Vec<usize> = files.iter().map(words).collect();
    let single = start.elapsed();

    let start = Instant::now();
    let many: Vec<usize> = files.par_iter().map(words).collect();
    let parallel = start.elapsed();

    println!("{} files, the same order: {}", files.len(), one == many);
    eprintln!("one thread {single:.0?}, rayon {parallel:.0?}");
    println!("faster: {}", parallel < single);
    Ok(())
}
```

```text
$ mkdir data; for i in $(seq 40); do seq 1 200000 > data/$i.txt; done
$ shop
40 files, the same order: true
one thread 1s, rayon 178ms
faster: true
```

(Числа — с машины с 20 логическими ядрами.)

- `collect` сохраняет исходный порядок, хотя работа шла вперемешку.
- Общая изменяемая переменная не пройдёт компиляцию: вместо неё `sum`, `reduce`, `fold`.
- Ускорение меньше числа ядер: общая память и диск, части разного размера.
- Число потоков задаёт `RAYON_NUM_THREADS` или опция `--jobs` через `ThreadPoolBuilder`.

Если на элемент уходит меньше микросекунды, раздача съест выигрыш: берите куски (`par_chunks`).

## Обход папок

Крейт `ignore` — основа `ripgrep`. Он обходит папки в нескольких потоках и пропускает то, что перечислено в `.gitignore`:

```rust
use std::sync::atomic::{AtomicU64, Ordering};

use ignore::{WalkBuilder, WalkState};

fn main() {
    let files = AtomicU64::new(0);
    let bytes = AtomicU64::new(0);
    WalkBuilder::new("project").hidden(false).build_parallel().run(|| {
        Box::new(|entry| {
            if let Ok(entry) = entry
                && entry.file_type().is_some_and(|t| t.is_file())
            {
                files.fetch_add(1, Ordering::Relaxed);
                bytes.fetch_add(entry.metadata().map_or(0, |m| m.len()), Ordering::Relaxed);
            }
            WalkState::Continue
        })
    });
    println!("{} files, {} bytes", files.into_inner(), bytes.into_inner());
}
```

```text
$ mkdir -p project/.git project/target project/src; echo target/ > project/.gitignore
$ echo 'fn main() {}' > project/src/main.rs; echo garbage > project/target/out.bin
$ shop
2 files, 21 bytes
```

Учтены `.gitignore` и `main.rs`; `target` пропущен по правилу, хотя `hidden(false)` разрешил скрытые файлы. Не читать лишнего — самое сильное ускорение.

## Порядок вывода

Потоки заканчивают в случайном порядке, а пользователь ждёт исходный и желательно сразу. Держим в запасе только то, что пришло раньше времени:

```rust
use std::{collections::BTreeMap, sync::mpsc, thread, time::Duration};

fn main() {
    let (tx, rx) = mpsc::channel();
    thread::scope(|scope| {
        for id in 0..5u64 {
            let tx = tx.clone();
            scope.spawn(move || {
                thread::sleep(Duration::from_millis((5 - id) * 20)); // the last one is ready first
                tx.send((id, format!("report {id}"))).unwrap();
            });
        }
        drop(tx);

        let (mut waiting, mut next) = (BTreeMap::new(), 0);
        for (id, text) in rx {
            waiting.insert(id, text);
            while let Some(text) = waiting.remove(&next) {
                println!("{text}");
                next += 1;
            }
        }
    });
}
```

```text
report 0
report 1
report 2
report 3
report 4
```

```text
report 0
report 1
report 2
report 3
report 4
```

Первым готов отчёт 4, но напечатаны все по порядку.

## Конвейер с ограничением

Если читатель быстрее обработчика, очередь съест память. `sync_channel(n)` останавливает отправителя, когда `n` элементов ждут ([упражнение 3](exercises.ru.md)).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `println!` внутри `par_iter` | потоки ждут одну блокировку | собрать результаты, вывести потом |
| `Mutex<Vec>` для результатов | очередь к замку | `map` и `collect` |
| поток на каждый файл | тысячи потоков | rayon или пул |
| параллельное чтение с жёсткого диска | головка мечется, медленнее | один читатель, много обработчиков |

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Rust: производительность и память](../../../rust/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [rayon](https://docs.rs/rayon/latest/rayon/)
- [ignore: WalkParallel](https://docs.rs/ignore/latest/ignore/struct.WalkParallel.html)
- [std: mpsc::sync_channel](https://doc.rust-lang.org/std/sync/mpsc/fn.sync_channel.html)
