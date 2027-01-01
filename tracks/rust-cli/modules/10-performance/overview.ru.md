---
title: "10 · Производительность утилиты"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 10-performance
part: 3
levels: [1, 2, 3, 4]
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# 10 · Производительность утилиты

🌐 **Русский** · [English](overview.en.md)

> Сначала release и буфер, потом измерение, потом алгоритм — и только затем потоки.

## Коротко

Модуль о том, как сделать утилиту быстрой: где обычно теряется время, как это увидеть и как задействовать все ядра.

## Ключевые идеи

- Измеряйте сборку `--release`: отладочная медленнее в разы.
- Обращения к ядру дороги: читайте и пишите через буфер.
- Меньше временных `String` — меньше работы.
- `rayon` делит независимую работу между ядрами, сохраняя порядок.
- Профилировщик показывает узкое место; догадка обычно ошибается.

## Минимальный пример

```rust
use std::io::{self, BufWriter, Write};

/// Counts how many times data goes to the kernel.
struct Counter(u32);

impl Write for Counter {
    fn write(&mut self, data: &[u8]) -> io::Result<usize> {
        self.0 += 1;
        Ok(data.len())
    }

    fn flush(&mut self) -> io::Result<()> {
        Ok(())
    }
}

fn report(out: &mut impl Write) -> io::Result<()> {
    for id in 0..100_000 {
        writeln!(out, "order {id}")?;
    }
    out.flush()
}

fn main() -> io::Result<()> {
    let mut direct = Counter(0);
    report(&mut direct)?;
    println!("without a buffer: {} writes", direct.0);

    let mut buffered = BufWriter::new(Counter(0));
    report(&mut buffered)?;
    println!("with a buffer: {} writes", buffered.get_ref().0);
    Ok(())
}
```

```text
$ shop
without a buffer: 300000 writes
with a buffer: 146 writes
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| миллионы строк, тысячи файлов | этот модуль |
| утилита работает 50 мс | ничего: человек не заметит |
| время уходит в сеть | одновременные запросы, async |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | release, буферизация, измерение, первое ускорение |
| [2. Продвинутая теория](advanced.ru.md) | параллельная обработка, обход папок, порядок результатов |
| [3. Экспертная теория](expert.ru.md) | профилирование, выделения памяти, время запуска, настройки сборки, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 10-performance level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 10-performance level 6` |

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Rust: производительность и память](../../../rust/modules/19-performance-and-memory/overview.ru.md)
