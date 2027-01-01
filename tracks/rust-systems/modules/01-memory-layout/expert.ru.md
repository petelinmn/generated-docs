---
title: "01 · Память и размещение: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Память и размещение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Layout: считать размещение самому

Тип, который лежит одним куском «счётчик и элементы», описывают через `Layout`:

```rust
use std::alloc::Layout;

fn main() {
    // A block "counter + items" allocated at once, as in Arc<[T]>.
    let counter = Layout::new::<u32>();
    let items = Layout::array::<u64>(5).expect("the size fits");
    let (both, offset) = counter.extend(items).expect("the size fits");
    let both = both.pad_to_align();

    println!("counter: {} bytes, aligned to {}", counter.size(), counter.align());
    println!("items:   {} bytes, aligned to {}", items.size(), items.align());
    println!("both:    {} bytes, aligned to {}, items start at {offset}", both.size(), both.align());
    println!("too much: {}", Layout::array::<u64>(usize::MAX / 4).is_err());
}
```

```text
counter: 4 bytes, aligned to 4
items:   40 bytes, aligned to 8
both:    48 bytes, aligned to 8, items start at 8
too much: true
```

`extend` вставил четыре пустых байта между счётчиком и элементами, `pad_to_align` дополнил конец. `array` проверяет переполнение: умножение размеров вручную — классическая дыра в безопасности.

## Упакованные структуры

```rust
#[repr(C, packed)]
struct Header {
    kind: u8,
    length: u32, // at address 1: not aligned
}

fn main() {
    let header = Header { kind: 1, length: 300 };
    let length = &header.length;
    println!("{} {length}", header.kind);
}
```

```text
error[E0793]: reference to field of packed struct is unaligned
 --> src/main.rs:9:18
  |
9 |     let length = &header.length;
  |                  ^^^^^^^^^^^^^^
  |
  = note: this struct is 1-byte aligned, but the type of this field may require higher alignment
  = note: creating a misaligned reference is undefined behavior (even if that reference is never dereferenced)
  = help: copy the field contents to a local variable, or replace the reference with a raw pointer and use `read_unaligned`/`write_unaligned` (loads and stores via `*p` must be properly aligned even when using raw pointers)
```

`packed` убирает заполнение, и поле оказывается на «кривом» адресе. Ссылка обязана быть выровнена, поэтому компилятор её запрещает. Скопировать поле — `let length = header.length` — можно.

Цена: медленнее на некоторых процессорах и неудобно всегда. Для файлов и сети разбирают байты по полям.

## Строки кэша

Процессор берёт память кусками по 64 байта — **строками кэша** (cache lines). Если два потока меняют разные переменные в одной строке, она переезжает от ядра к ядру. Это **ложное разделение** (false sharing):

```rust
use std::{
    sync::atomic::{AtomicU64, Ordering::Relaxed},
    thread,
    time::{Duration, Instant},
};

#[derive(Default)]
struct Close { // both counters are in one cache line
    a: AtomicU64,
    b: AtomicU64,
}

#[derive(Default)]
#[repr(align(128))] // two lines: the processor loads them in pairs
struct Alone(AtomicU64);

#[derive(Default)]
struct Apart {
    a: Alone,
    b: Alone,
}

fn race(a: &AtomicU64, b: &AtomicU64) -> Duration {
    let start = Instant::now();
    thread::scope(|s| {
        for counter in [a, b] {
            s.spawn(move || for _ in 0..50_000_000 { counter.fetch_add(1, Relaxed); });
        }
    });
    start.elapsed()
}

fn main() {
    let (close, apart) = (Close::default(), Apart::default());
    let best = |f: &dyn Fn() -> Duration| (0..3).map(|_| f()).min().unwrap();
    let slow = best(&|| race(&close.a, &close.b));
    let fast = best(&|| race(&apart.a.0, &apart.b.0));
    println!("sizes: {} and {} bytes", size_of::<Close>(), size_of::<Apart>());
    println!("in one line at least twice as slow: {}", slow > fast * 2);
}
```

```text
sizes: 16 and 256 bytes
in one line at least twice as slow: true
```

Программа делает одно и то же, разница только в размещении. Выравнивают по 128: процессоры Intel подгружают строки парами, у Apple строка 128 байт. Готовая обёртка — `CachePadded` из `crossbeam-utils`.

## Справочник: что обещано

| | `repr(Rust)` | `repr(C)` |
|---|---|---|
| поля не пересекаются, выровнены | да | да |
| порядок полей | нет | да |
| две одинаковые структуры размещены одинаково | нет | да |
| структура из тех же полей, но обобщённая | нет | да |
| размер enum с данными | нет | тег, затем union |

| Тип | Обещание |
|---|---|
| `[T; N]` | размер `N * size_of::<T>()`, без пустот |
| `Box<T>`, `&T` при известном размере | один адрес |
| `Vec<T>`, `String` | три слова, но порядок не обещан |
| `()` и `struct A;` | размер 0 |

## Подвохи

- **Чтение заполнения** — неопределённое поведение: там неинициализированная память. Её же нельзя отправлять по сети: утекут чужие данные.
- **`repr(C)` у enum без данных** имеет размер `int` языка C, обычно 4 байта, а не 1.
- **Тип нулевого размера** имеет адрес, но аллокатор для него не вызывают.
- **`size_of_val` у `dyn Trait`** берёт размер из таблицы методов.
- **Большое значение, возвращённое через `Box::new([0; 1 << 20])`,** в отладочной сборке сначала построится в стеке и может его переполнить. Берите `vec![0; n].into_boxed_slice()`.

## Вопросы с собеседований

<details>
<summary>Почему структура из `u8, u64, u16` занимает 16, а не 11 байт?</summary>


Выравнивание и то, что размер кратен ему: 8 + 2 + 1 + 5.


</details>

<details>
<summary>Почему 24 в `repr(C)`?</summary>


Порядок сохранён: пустоты перед `u64` и в конце.


</details>

<details>
<summary>Что копируется при перемещении `String`?</summary>


Три слова заголовка.


</details>

<details>
<summary>Размер `Option<Box<T>>`?</summary>


Одно слово: `None` — нулевой адрес.


</details>

<details>
<summary>Почему `&str` вдвое больше `&u8`?</summary>


Хранит ещё длину.


</details>

<details>
<summary>Можно ли взять ссылку на поле `packed`?</summary>


Нет, если тип поля требует выравнивания больше упаковки.


</details>

<details>
<summary>Что такое ложное разделение?</summary>


Разные данные разных потоков в одной строке кэша.


</details>

<details>
<summary>Как уменьшить enum с одним огромным вариантом?</summary>


Убрать его содержимое в `Box`.


</details>

<details>
<summary>Чем `repr(transparent)` отличается от `repr(C)`?</summary>


Обещает то же размещение и передачу в функции, что у единственного поля.


</details>

<details>
<summary>Как закрепить размер типа?</summary>


Проверкой `const _: () = assert!(…)`.


</details>

## Чек-лист code review

- У типов, которые видит C или другой процесс, есть `repr`.
- В файл и сеть пишут поля, а не память структуры.
- `transmute` обоснован и проверен размером.
- Арифметика размеров идёт через `Layout`.
- Размер горячих типов закреплён проверкой.

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Производительность и память Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [std::alloc::Layout](https://doc.rust-lang.org/std/alloc/struct.Layout.html)
- [Rustonomicon: Other reprs](https://doc.rust-lang.org/nomicon/other-reprs.html)
- [crossbeam: CachePadded](https://docs.rs/crossbeam-utils/latest/crossbeam_utils/struct.CachePadded.html)
