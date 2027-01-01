---
title: "04 · FFI: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# 04 · FFI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Rust как библиотека для C

Обратная задача: расчёт цены на Rust нужен старой программе на C.

```toml
[package]
name = "price"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"] # a library for other languages; "staticlib" gives a .a file
```

```rust
use std::{
    ffi::{CStr, CString, c_char, c_int},
    panic::catch_unwind,
    ptr,
};

/// Writes the price with a discount to `out`. Returns 0, 1 for bad arguments, 2 for a panic inside.
///
/// # Safety
/// `out` must be null or point to a place for one uint64_t.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn price_discount(price: u64, percent: u64, out: *mut u64) -> c_int {
    if out.is_null() || percent > 100 {
        return 1;
    }
    let Ok(result) = catch_unwind(|| price - price.checked_mul(percent).expect("too big") / 100) else {
        return 2;
    };
    // SAFETY: not null, and the caller promised that the place is valid.
    unsafe { out.write(result) };
    0
}

/// Returns a new string; give it back to `price_free`.
#[unsafe(no_mangle)]
pub extern "C" fn price_text(price: u64) -> *mut c_char {
    CString::new(format!("{} rubles", price / 100)).map_or(ptr::null_mut(), CString::into_raw)
}

/// # Safety
/// `text` must be null or come from `price_text` and not be freed yet.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn price_free(text: *mut c_char) {
    if !text.is_null() {
        // SAFETY: promised by the caller.
        drop(unsafe { CString::from_raw(text) });
    }
}

/// # Safety
/// `text` must be a string that ends with a zero.
#[unsafe(no_mangle)]
pub unsafe extern "C" fn price_parse(text: *const c_char) -> i64 {
    // SAFETY: promised by the caller.
    let text = unsafe { CStr::from_ptr(text) };
    text.to_str().ok().and_then(|t| t.trim().parse().ok()).unwrap_or(-1)
}
```

```c
#include <stdint.h>
#include <stdio.h>

int price_discount(uint64_t price, uint64_t percent, uint64_t *out);
char *price_text(uint64_t price);
void price_free(char *text);
int64_t price_parse(const char *text);

int main(void) {
    uint64_t price = 0;
    int code = price_discount(90000, 10, &price);
    printf("%d %llu\n", code, (unsigned long long)price);

    char *text = price_text(price);
    puts(text);
    price_free(text); /* not free(): another allocator */

    printf("%d %d\n", price_discount(1, 200, &price), price_discount(UINT64_MAX, 50, &price));
    printf("%lld %lld\n", (long long)price_parse(" 450 "), (long long)price_parse("tea"));
}
```

```bash
cargo build -q
clang main.c -Ltarget/debug -lprice -o target/debug/app
./target/debug/app
```

```text
thread '<unnamed>' (45240) panicked at src\lib.rs:16:73:
too big
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
0 81000
810 rubles
1 2
450 -1
```

В Linux перед запуском укажите папку библиотеки: `LD_LIBRARY_PATH=target/debug`.

- `#[unsafe(no_mangle)]` оставляет имя как есть. `unsafe` — потому что два одинаковых имени в программе ломают её без предупреждений.
- Результат пишут по указателю, а вернулся код: в C нет `Result`.
- Переполнение вызвало панику, `catch_unwind` превратил её в код 2. Сообщение о панике в stderr осталось.
- Строку освобождает `price_free`.

Заголовок порождает `cbindgen`. Для Python удобнее PyO3, для Node — napi-rs, для нескольких языков сразу — UniFFI.

## ABI

**ABI** — договор о вызове: в каких регистрах аргументы, кто чистит стек. У `extern "Rust"` он не обещан и меняется. Поэтому две библиотеки, собранные разными версиями Rust, общаются только через `extern "C"` и типы `repr(C)`.

| ABI | Паника |
|---|---|
| `"C"` | остановка процесса |
| `"C-unwind"` | проходит дальше: когда по ту сторону Rust или исключения C++ |
| `"system"` | как `"C"`, в 32-битной Windows — `stdcall` |

## Висячая строка

Самая известная ошибка FFI:

```rust
use std::ffi::{CString, c_char};

fn length(text: *const c_char) -> usize { // like a function of C
    let mut len = 0;
    while unsafe { *text.add(len) } != 0 {
        len += 1;
    }
    len
}

fn main() {
    let name = CString::new("sencha").unwrap().as_ptr(); // the string dies right here
    println!("{}", length(name));
}
```

```text
error: Undefined Behavior: memory access failed: alloc1 has been freed, so this pointer is dangling
  --> src/main.rs:5:20
   |
 5 |     while unsafe { *text.add(len) } != 0 {
   |                    ^^^^^^^^^^^^^^ Undefined Behavior occurred here
help: alloc1 was allocated here:
  --> src/main.rs:12:16
   |
12 |     let name = CString::new("sencha").unwrap().as_ptr(); // the string dies right here
   |                ^^^^^^^^^^^^^^^^^^^^^^
help: alloc1 was deallocated here:
  --> src/main.rs:12:56
   |
12 |     let name = CString::new("sencha").unwrap().as_ptr(); // the string dies right here
   |                                                        ^
```

`CString` — временное значение, оно умирает в конце строки. В новых версиях есть предупреждение `dangling_pointers_from_temporaries`, но только если оно видит весь путь.

## Непрозрачный тип

`TeaStore` в обёртке — `repr(C)` с пустым массивом и маркером. Он не создаётся, не `Send`, не `Sync`, не `Unpin`. `enum TeaStore {}` для этого не годится: ссылка на невозможное значение — UB. `*mut c_void` подойдёт, но перепутать два разных указателя станет легко.

## Подвохи

- **`errno`** читают сразу после вызова: `io::Error::last_os_error()`. Любой `println!` между ними может его изменить.
- **Функции с переменным числом аргументов** (`printf`) вызвать можно, но `f32` нужно привести к `f64`, а типы никто не проверит.
- **`longjmp` через кадры Rust** с деструкторами — UB.
- **Статические данные в C** делают «безопасную» библиотеку небезопасной для потоков.
- **Miri не исполняет C** в обычной настройке: обёртки проверяют AddressSanitizer (`-Zsanitizer=address`) и Valgrind.

## Вопросы с собеседований

<details>
<summary>Что обещает блок `unsafe extern "C"`?</summary>


Что функции существуют с такими типами. Проверить компилятор не может.


</details>

<details>
<summary>Чем `CString` отличается от `CStr`?</summary>


Первый владеет, второй — заимствует, как `String` и `str`.


</details>

<details>
<summary>Можно ли освободить память из `malloc` через `Box`?</summary>


Нет: аллокатор другой.


</details>

<details>
<summary>Как передать замыкание в C?</summary>


Функция-переходник и указатель на замыкание в `context`.


</details>

<details>
<summary>Что будет при панике в `extern "C" fn`?</summary>


Процесс остановится.


</details>

<details>
<summary>Зачем `#[unsafe(no_mangle)]`?</summary>


Чтобы C нашёл функцию по имени.


</details>

<details>
<summary>Почему enum из C принимают числом?</summary>


Незнакомое значение для enum Rust — UB.


</details>

<details>
<summary>Что такое `-sys` crate?</summary>


Голые объявления и сборка библиотеки C, без обёртки.


</details>

<details>
<summary>Какие типы можно передавать?</summary>


С обещанным размещением: числа, указатели, `repr(C)`.


</details>

<details>
<summary>Кто владеет указателем?</summary>


Тот, кого назвала документация; в Rust это закрепляют типом с `Drop`.


</details>

## Чек-лист code review

- Объявления порождены, а не написаны.
- У каждого указателя назван владелец.
- `NULL` и коды ошибок проверены.
- Наружу не выходит ни один сырой указатель.
- Паника ловится в функциях для C.
- `Send` и `Sync` согласованы с документацией библиотеки.

## Связанные материалы

- [Безопасные обёртки](../03-safe-abstractions/overview.ru.md)
- [Интерфейсы ОС](../08-os-interfaces/overview.ru.md)
- [Вызов нативного кода из .NET](../../../csharp/modules/20a-interop-and-unsafe/overview.ru.md)

## Источники

- [Rust Reference: ABI](https://doc.rust-lang.org/reference/items/functions.html#extern-function-qualifier)
- [cbindgen](https://github.com/mozilla/cbindgen)
- [std::panic::catch_unwind](https://doc.rust-lang.org/std/panic/fn.catch_unwind.html)
