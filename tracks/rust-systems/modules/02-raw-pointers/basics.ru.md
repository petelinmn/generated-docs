---
title: "02 · Сырые указатели: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Сырые указатели: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [размещение в памяти](../01-memory-layout/overview.ru.md), [знакомство с unsafe](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Хранилищу нужен свой список записей, которого нет в стандартной библиотеке. Ссылками его не построить: компилятор не может доказать, что всё верно. Остаются адреса. К концу модуля читатель умеет:

- получить указатель, прочитать, записать, сдвинуть;
- назвать главные нарушения;
- проверить программу в Miri.

## Модель: адрес на бумажке

Ссылка `&T` — пропуск с охраной: пока он у вас, дом стоит и дверь открывается. Сырой указатель `*const T` — бумажка с адресом. Дом могли снести, на его месте мог вырасти другой. Бумажку можно копировать, терять и хранить сколько угодно. Опасно одно: пойти по адресу.

| | `&T`, `&mut T` | `*const T`, `*mut T` |
|---|---|---|
| может быть нулевым | нет | да |
| данные живы | проверяет компилятор | проверяете вы |
| выровнен | всегда | проверяете вы |
| сколько их на одно место | один `&mut` или много `&` | сколько угодно |
| чтение | обычный код | `unsafe` |

## Создать, прочитать, сдвинуть

Пример — в [обзоре](overview.ru.md). По строкам:

- `prices.as_mut_ptr()` — адрес первого элемента. Ещё способы: `&raw const x`, `&raw mut x`.
- `*start` — чтение, нужен `unsafe`.
- `start.add(1)` — следующий `u32`: адрес вырос на 4 байта.
- `// SAFETY:` отвечает на вопрос «почему это верно». Не можете ответить — блок неверен.

## Неопределённое поведение

Если правило нарушено, программа не обязана упасть. Она может вернуть верный ответ сегодня, неверный — завтра, а после смены компилятора удалить проверку пароля. Компилятор **исходит из того, что нарушений нет**, и строит на этом оптимизации. Это и есть **неопределённое поведение** (undefined behavior, UB).

Обычный запуск UB не показывает. Показывает **Miri** — исполнитель, который следит за каждым байтом:

```text
rustup toolchain install nightly --component miri,rust-src
cargo +nightly miri run
```

### Дом снесли

```rust
fn latest() -> *const u32 {
    let price = 450;
    &raw const price // the variable dies at the end of the function
}

fn main() {
    let pointer = latest();
    println!("{}", unsafe { *pointer });
}
```

```text
error: Undefined Behavior: memory access failed: alloc1 has been freed, so this pointer is dangling
 --> src/main.rs:8:29
  |
8 |     println!("{}", unsafe { *pointer });
  |                             ^^^^^^^^ Undefined Behavior occurred here
help: alloc1 was allocated here:
 --> src/main.rs:2:9
  |
2 |     let price = 450;
  |         ^^^^^
help: alloc1 was deallocated here:
 --> src/main.rs:4:1
  |
4 | }
  | ^
```

Функция вернула адрес своей переменной, а поднос стека уже убран. Ссылку компилятор бы не пропустил, указатель — ваша забота. Miri называет место чтения, рождения и смерти.

### За забором

```rust
fn main() {
    let prices = vec![450_u32, 900];
    let start = prices.as_ptr();
    println!("{}", unsafe { *start.add(1) });
    println!("{}", unsafe { *start.add(2) }); // past the end
}
```

```text
900
error: Undefined Behavior: memory access failed: attempting to access 4 bytes, but got alloc1+0x8 which is at or beyond the end of the allocation of size 8 bytes
 --> src/main.rs:5:29
  |
5 |     println!("{}", unsafe { *start.add(2) }); // past the end
  |                             ^^^^^^^^^^^^^ Undefined Behavior occurred here
help: alloc1 was allocated here:
 --> src/main.rs:2:18
  |
2 |     let prices = vec![450_u32, 900];
  |                  ^^^^^^^^^^^^^^^^^^
```

Два элемента — индексы 0 и 1. Первое чтение верно, второе попало за конец.

### Кривой адрес

```rust
fn main() {
    let bytes = [1_u8, 44, 1, 0, 0, 7];
    let number = unsafe { *bytes.as_ptr().add(1).cast::<u32>() };
    println!("{number}");
}
```

```text
error: Undefined Behavior: accessing memory based on pointer with alignment 1, but alignment 4 is required
 --> src/main.rs:3:27
  |
3 |     let number = unsafe { *bytes.as_ptr().add(1).cast::<u32>() };
  |                           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
```

На вашем компьютере это, скорее всего, сработает и вернёт 300. Но правило нарушено. Верно — так:

```rust
fn main() {
    let bytes = [1_u8, 44, 1, 0, 0, 7];
    // SAFETY: bytes 1..5 are inside the array; read_unaligned does not need alignment.
    let number = unsafe { bytes.as_ptr().add(1).cast::<u32>().read_unaligned() };
    println!("{number}");
}
```

```text
300
```

## Когда использовать

| Вместо указателя | Если |
|---|---|
| индекс в `Vec` | узлы ссылаются друг на друга |
| `Rc<RefCell<T>>` | владельцев несколько, скорость не главное |
| `split_at_mut`, `get_disjoint_mut` | нужны две части среза |
| готовый crate (`slab`, `petgraph`) | структура известна |

**Не подходит:** «обойти» проверку заимствований. Если компилятор отказал, обычно он прав, и указатель лишь спрячет ошибку.

## Попробуйте сами

<details>
<summary>В первом примере прочитайте `*start.add(3)` и запустите `cargo run`, затем Miri.</summary>


Обычный запуск напечатает случайное число или упадёт. Miri укажет строку.


</details>

<details>
<summary>Уберите `unsafe`.</summary>


Ошибка E0133: чтение по сырому указателю требует `unsafe`.


</details>

## Ошибки новичка

- ❌ «Работает — значит, верно» → ✅ Miri.
- ❌ `add(4)` «на 4 байта» → ✅ счёт идёт в элементах.
- ❌ Один `unsafe` на всю функцию → ✅ маленькие блоки с объяснением.
- ❌ Хранить указатель на элемент `Vec` и добавлять новые → ✅ при росте элементы переезжают.

## Итоги

- Указатель безопасен, пока по нему не ходят.
- UB — это нарушенный договор с компилятором, а не падение.
- Каждый `unsafe` объясняют и проверяют в Miri.

**Дальше:** как спрятать указатели за безопасным интерфейсом — [модуль 03](../03-safe-abstractions/overview.ru.md).

## Связанные материалы

- [Память и размещение](../01-memory-layout/overview.ru.md)
- [Безопасные обёртки](../03-safe-abstractions/overview.ru.md)
- [Unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)

## Источники

- [std::ptr](https://doc.rust-lang.org/std/ptr/)
- [Miri](https://github.com/rust-lang/miri)
- [Rust Reference: Behavior considered undefined](https://doc.rust-lang.org/reference/behavior-considered-undefined.html)
