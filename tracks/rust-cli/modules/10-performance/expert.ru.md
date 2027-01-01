---
title: "10 · Производительность утилиты: экспертная теория"
lang: ru
track: rust-cli
kind: module
doc: expert
slug: 10-performance
part: 3
tags: [rust, cli, performance, rayon, profiling]
versions: "Rust 1.101, rayon 1"
status: draft
updated: 2027-01-01
---

# 10 · Производительность утилиты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Профилировщик

Секундомер говорит «сколько», **профилировщик** — «где». Он много раз в секунду записывает стек вызовов; частые функции и есть узкое место.

| Инструмент | Что показывает |
|---|---|
| `samply record ./shop …` | диаграмма «пламя» в браузере; Linux, macOS, Windows |
| `perf record -g`, `perf report` | то же в Linux, плюс счётчики процессора |
| `cargo flamegraph` | SVG поверх `perf` или `dtrace` |
| `strace -c ./shop` | число и время системных вызовов |
| `heaptrack`, `dhat` | выделения памяти |
| `hyperfine`, `criterion` | время программы и функции |

Чтобы вместо адресов были имена, нужны отладочные сведения в сборке release:

```toml
[profile.profiling]
inherits = "release"
debug = "line-tables-only"
```

> ⚠️ Проверить: `samply`, `perf` и остальные программы из таблицы для этого модуля не запускались; команды приведены по их документации.

## Считать выделения памяти

```rust
use std::{
    alloc::{GlobalAlloc, Layout, System},
    io::BufRead,
    sync::atomic::{AtomicUsize, Ordering},
};

static COUNT: AtomicUsize = AtomicUsize::new(0);

struct Counting;

unsafe impl GlobalAlloc for Counting {
    unsafe fn alloc(&self, layout: Layout) -> *mut u8 {
        COUNT.fetch_add(1, Ordering::Relaxed);
        unsafe { System.alloc(layout) }
    }

    unsafe fn dealloc(&self, pointer: *mut u8, layout: Layout) {
        unsafe { System.dealloc(pointer, layout) }
    }
}

#[global_allocator]
static ALLOCATOR: Counting = Counting;

fn count<T>(name: &str, work: impl FnOnce() -> T) {
    let before = COUNT.load(Ordering::Relaxed);
    let result = work();
    println!("{name}: {} allocations", COUNT.load(Ordering::Relaxed) - before);
    drop(result);
}

fn main() {
    let text = "tea,250\n".repeat(1000);
    count("lines()", || text.as_bytes().lines().map(|l| l.unwrap().len()).sum::<usize>());
    count("str::lines()", || text.lines().map(str::len).sum::<usize>());
    count("collect", || text.lines().collect::<Vec<_>>());
    count("with_capacity", || {
        let mut lines = Vec::with_capacity(1000);
        lines.extend(text.lines());
        lines
    });
}
```

```text
lines(): 1000 allocations
str::lines(): 0 allocations
collect: 9 allocations
with_capacity: 1 allocations
```

```text
lines(): 1000 allocations
str::lines(): 0 allocations
collect: 9 allocations
with_capacity: 1 allocations
```

`BufRead::lines` создаёт строку каждый раз, `str::lines` — ни разу: он возвращает части исходного текста. `collect` заранее не знает числа строк и несколько раз увеличивает `Vec`. Счётчик хорош для теста: число не зависит от скорости машины.

## Время запуска

```rust
use std::{process::Command, time::Instant};

fn main() {
    if std::env::args().nth(1).is_some() {
        return;
    }
    let me = std::env::current_exe().unwrap();
    let mut times: Vec<_> = (0..200)
        .map(|_| {
            let start = Instant::now();
            Command::new(&me).arg("child").status().unwrap();
            start.elapsed()
        })
        .collect();
    times.sort();
    println!("median {:?}, worst {:?}", times[times.len() / 2], times[times.len() - 1]);
}
```

```text
$ shop
median 346.285µs, worst 1.013561ms
```

Это нижняя граница: создание процесса. Сравните со своей утилитой: лишнее дают регулярные выражения, собранные в `main`, чтение настроек, запрос версии в сети. Стройте дорогое при первом обращении — `std::sync::LazyLock`.

## Настройки сборки

| `[profile.release]` | Действие | Цена |
|---|---|---|
| `opt-level = 3` | по умолчанию | |
| `opt-level = "s"`, `"z"` | меньше файл | медленнее вычисления |
| `lto = "thin"`, `true` | оптимизация между крейтами | сборка дольше |
| `codegen-units = 1` | лучше код | сборка дольше |
| `panic = "abort"` | меньше файл | нет `catch_unwind` и деструкторов при панике |
| `strip = true` | меньше файл | нет имён в стеке |

`RUSTFLAGS="-C target-cpu=native"` ускоряет вычисления, но файл может не запуститься на чужом процессоре. Другой распределитель памяти (`mimalloc`, `jemalloc`) заметен на программах с множеством выделений в потоках, особенно с musl.

## Подвохи измерений

- Второй запуск быстрее: файл уже в памяти ОС.
- Оптимизатор выбрасывает результат, который никто не использует: `std::hint::black_box`.
- Ноутбук снижает частоту от нагрева и батареи.
- Вывод в терминал медленнее, чем в файл: сравнивайте с `> /dev/null`.
- Антивирус проверяет каждый новый `.exe` при первом запуске.

## Вопросы с собеседований

<details>
<summary>С чего начать ускорение?</summary>


С измерения сборки release и профиля; затем ввод-вывод, алгоритм, память, потоки.


</details>

<details>
<summary>Почему `println!` в цикле медленный?</summary>


Захват блокировки и запись в ядро на каждой строке.


</details>

<details>
<summary>Что даёт `BufWriter`?</summary>


Одну запись в ядро вместо сотен.


</details>

<details>
<summary>Почему ускорение меньше числа ядер?</summary>


Закон Амдала: последовательная часть остаётся; плюс общая память, диск и неравные куски.


</details>

<details>
<summary>Сохраняет ли rayon порядок?</summary>


`collect` индексируемого итератора — да; порядок побочных действий — нет.


</details>

<details>
<summary>Как найти лишние выделения памяти?</summary>


Профилировщик кучи или свой `GlobalAlloc` со счётчиком.


</details>

<details>
<summary>Когда отображение файла в память быстрее чтения?</summary>


При случайном доступе и поиске по всему файлу; при последовательном чтении разница мала.


</details>

<details>
<summary>Что делает LTO?</summary>


Оптимизирует через границы крейтов при компоновке.


</details>

<details>
<summary>Почему замер в терминале обманывает?</summary>


Меряется скорость отрисовки терминала.


</details>

<details>
<summary>Как не сделать медленнее снова?</summary>


Тест на число операций (вызовов, выделений) или регулярные замеры в CI с запасом на шум.


</details>

## Чек-лист code review

- К оптимизации приложены числа до и после на release.
- Ввод и вывод буферизованы.
- Нет квадратичных поисков.
- Память ограничена при любом размере входа.
- Вывод идёт в предсказуемом порядке.
- Число потоков настраивается.
- Сложный код оправдан профилем.

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Rust: производительность и память](../../../rust/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [samply](https://github.com/mstange/samply)
- [std: GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
