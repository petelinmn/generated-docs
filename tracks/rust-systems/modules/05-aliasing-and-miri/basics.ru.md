---
title: "05 · Алиасинг и Miri: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Алиасинг и Miri: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сырые указатели](../02-raw-pointers/overview.ru.md), [безопасные обёртки](../03-safe-abstractions/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Память жива, адрес выровнен, число на месте, а Miri всё равно сообщает об ошибке. Причина — не в байтах, а в обещаниях. К концу модуля читатель умеет:

- объяснить, что обещают `&T` и `&mut T`;
- найти в `unsafe`-коде нарушение;
- изменять данные за общей ссылкой законно.

## Модель: документ на редактировании

Документ либо раздали читать (сколько угодно копий, но менять нельзя), либо отдали одному редактору. Редактор уверен, что никто не правит вместе с ним, и держит правки у себя в голове, пока не закончит. Если кто-то тайком изменит оригинал, правки потеряются.

Компилятор — такой редактор: он держит значение в регистре, вместо того чтобы перечитывать память.

```mermaid
flowchart LR
  P["место в памяти"] -->|"&mut T"| A["один, читает и пишет"]
  P -->|"&T, &T, &T"| B["много, только читают"]
  P -->|"*mut T"| C["сколько угодно,<br>но не во время &mut"]
```

## Зачем эти правила

```rust
fn apply_discount(price: &mut u64, discount: &u64) {
    *price -= *discount;
    *price -= *discount; // the compiler may reuse the first value of `discount`
}

fn main() {
    let mut price = 100;
    let pointer = &raw mut price;
    unsafe { apply_discount(&mut *pointer, &*pointer) }; // the same place twice
    println!("{price}");
}
```

```text
error: Undefined Behavior: trying to retag from <523> for SharedReadOnly permission at alloc1[0x0], but that tag does not exist in the borrow stack for this location
 --> src/main.rs:1:36
  |
1 | fn apply_discount(price: &mut u64, discount: &u64) {
  |                                    ^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of function-entry retag at alloc1[0x0..0x8]
help: <523> was created by a SharedReadOnly retag at offsets [0x0..0x8]
 --> src/main.rs:9:44
  |
9 |     unsafe { apply_discount(&mut *pointer, &*pointer) }; // the same place twice
  |                                            ^^^^^^^^^
help: <523> was later invalidated at offsets [0x0..0x8] by a Unique function-entry retag inside this call
 --> src/main.rs:9:14
  |
9 |     unsafe { apply_discount(&mut *pointer, &*pointer) }; // the same place twice
  |              ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
```

Функция дважды вычитает скидку. Компилятор вправе прочитать `discount` один раз: `&u64` обещает, что число не меняется. Но вызвавший передал одно место дважды, и после первого вычитания скидка стала нулём. Ответ зависит от того, как скомпилировано: 0 или −100 по модулю 2⁶⁴. Безопасный код так вызвать нельзя.

Miri остановил программу ещё на входе в функцию.

## Кто-то вмешался

```rust
fn main() {
    let mut price = 450;
    let pointer = &raw mut price;

    let unique = unsafe { &mut *pointer }; // "only I use this place now"
    unsafe { *pointer = 500 }; // …but someone else does
    *unique += 1;
    println!("{price}");
}
```

```text
error: Undefined Behavior: attempting a read access using <521> at alloc1[0x0], but that tag does not exist in the borrow stack for this location
 --> src/main.rs:7:5
  |
7 |     *unique += 1;
  |     ^^^^^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of an access at alloc1[0x0..0x4]
help: <521> was created by a Unique retag at offsets [0x0..0x4]
 --> src/main.rs:5:27
  |
5 |     let unique = unsafe { &mut *pointer }; // "only I use this place now"
  |                           ^^^^^^^^^^^^^
help: <521> was later invalidated at offsets [0x0..0x4] by a write access
 --> src/main.rs:6:14
  |
6 |     unsafe { *pointer = 500 }; // …but someone else does
  |              ^^^^^^^^^^^^^^
```

Читать отчёт снизу вверх:

1. Строка 5: создана ссылка `unique` — единственный доступ.
2. Строка 6: запись через `pointer`. С этого мига `unique` **недействительна**.
3. Строка 7: ею всё же пользуются — UB.

Дело не в том, что `pointer` сырой. Дело в порядке. Верно так:

```rust
fn main() {
    let mut price = 450;
    let pointer = &raw mut price;

    let unique = unsafe { &mut *pointer };
    *unique += 1; // the last use: from here on the reference does not count
    unsafe { *pointer += 50 };
    println!("{price}");
}
```

```text
501
```

Сначала ссылка отработала, потом снова указатель. Ссылка заканчивается последним использованием, а не концом блока.

## Менять через общую ссылку

Самый частый соблазн: «ну одно-то поле». Компилятор ловит простые случаи:

```rust
fn touch(counter: &u32) {
    let counter = std::ptr::from_ref(counter).cast_mut();
    unsafe { *counter += 1 };
}

fn main() {
    touch(&0);
}
```

```text
error: assigning to `&T` is undefined behavior, consider using an `UnsafeCell`
 --> src/main.rs:3:14
  |
2 |     let counter = std::ptr::from_ref(counter).cast_mut();
  |                   -------------------------------------- casting happened here
3 |     unsafe { *counter += 1 };
  |              ^^^^^^^^^^^^^
  |
  = note: for more information, visit <https://doc.rust-lang.org/book/ch15-05-interior-mutability.html>
  = note: `#[deny(invalid_reference_casting)]` on by default
```

Чуть сложнее — и заметит только Miri:

```rust
fn touch(counter: &u32) {
    let counter = &raw const *counter as *mut u32;
    unsafe { *counter += 1 }; // a shared reference promised: nobody writes
}

fn main() {
    let opened = 0;
    touch(&opened);
    println!("{opened}");
}
```

```text
error: Undefined Behavior: attempting a write access using <522> at alloc1[0x0], but that tag only grants SharedReadOnly permission for this location
 --> src/main.rs:3:14
  |
3 |     unsafe { *counter += 1 }; // a shared reference promised: nobody writes
  |              ^^^^^^^^^^^^^ Undefined Behavior occurred here
  |
  = help: this error occurs as part of an access at alloc1[0x0..0x4]
help: <522> was created by a SharedReadOnly retag at offsets [0x0..0x4]
 --> src/main.rs:2:19
  |
2 |     let counter = &raw const *counter as *mut u32;
  |                   ^^^^^^^^^^^^^^^^^^^
```

Законный способ один — `UnsafeCell<T>`, как в [обзоре](overview.ru.md). Он говорит компилятору: «за этой `&` данные могут меняться, не держи их в регистре». На нём построены `Cell`, `RefCell`, `Mutex` и атомики.

`UnsafeCell` разрешает запись, но не отменяет правила про `&mut`: два живых `&mut` на содержимое — по-прежнему UB. Поэтому `Cell` никогда не отдаёт ссылок внутрь.

## Когда использовать

| Нужно | Средство |
|---|---|
| менять число за `&` | `Cell<T>` |
| менять структуру за `&`, проверка при запуске | `RefCell<T>` |
| заполнить один раз | `OnceCell<T>` |
| потоки | `Mutex`, атомики |
| своя логика доступа | `UnsafeCell<T>` |

**Не подходит:** `UnsafeCell`, чтобы «заткнуть» компилятор. Если нельзя объяснить, почему двух `&mut` не будет, берите `RefCell`.

## Попробуйте сами

<details>
<summary>В `stale` замените запись на чтение `println!("{}", unsafe { *pointer })`.</summary>


Тоже UB: чужое чтение прекращает единственный доступ.


</details>

<details>
<summary>Почему `Cell<T>` требует `T: Copy` для `get`?</summary>


Чтобы отдать копию. Ссылку внутрь отдать нельзя.


</details>

## Ошибки новичка

- ❌ «Указатель сырой, значит, правил нет» → ✅ правила нарушает ссылка рядом с ним.
- ❌ `&*p as *const T as *mut T` → ✅ `UnsafeCell`.
- ❌ Чередовать `&mut` и исходный указатель → ✅ один за другим.
- ❌ Считать, что Miri придирается → ✅ следующая версия компилятора этим воспользуется.

## Итоги

- `&mut` — единственный, `&` — неизменный, и компилятор на этом строит код.
- Пользование исходным указателем заканчивает жизнь ссылки.
- Изменение за `&` — только через `UnsafeCell`.

**Дальше:** а если за общей ссылкой пишут несколько потоков — [модуль 06](../06-atomics/overview.ru.md).

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Атомики](../06-atomics/overview.ru.md)
- [Умные указатели](../../../rust/modules/11-smart-pointers/overview.ru.md)

## Источники

- [std::cell::UnsafeCell](https://doc.rust-lang.org/std/cell/struct.UnsafeCell.html)
- [Rustonomicon: Aliasing](https://doc.rust-lang.org/nomicon/aliasing.html)
- [Miri](https://github.com/rust-lang/miri)
