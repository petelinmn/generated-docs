---
title: "04 · FFI: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# 04 · FFI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [безопасные обёртки](../03-safe-abstractions/overview.ru.md), [вызов C: первое знакомство](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md) · **Время:** ~55 мин

## О чём этот модуль

У магазина есть складская библиотека на C: ей пятнадцать лет, ошибок в ней почти не осталось, и переписывать её никто не даст. Новый сервис пишут на Rust. К концу модуля читатель умеет:

- объявить и вызвать функцию C;
- передать строку и получить результат;
- не перепутать, кто освобождает память.

## Модель: таможня

Две страны с разными правилами. В Rust у каждой вещи есть владелец и документы (типы, времена жизни). В C есть только вещи. На границе стоит таможня — ваша **обёртка**: она проверяет всё, что въезжает, и оформляет документы. За границу уходит только то, что там поймут.

| Rust | C |
|---|---|
| `c_int`, `i32` | `int`, `int32_t` |
| `usize` | `size_t` |
| `&CStr`, `CString` | `const char *` |
| `*mut T`, `Option<NonNull<T>>` | `T *` |
| `Option<extern "C" fn()>` | указатель на функцию |
| `#[repr(C)] struct` | `struct` |
| `String`, `&str`, `Vec`, срезы | **не передавать** |

## Объявить и вызвать

Пример — в [обзоре](overview.ru.md):

- `unsafe extern "C"` — обещание: «эти функции есть, и типы указаны верно». Ошибётесь — компилятор не заметит.
- `safe fn abs` можно звать без `unsafe`: при любом числе ничего не сломается.
- `CString::new` добавляет ноль в конце и отказывает, если ноль уже внутри.
- `c"…"` — строка C прямо в коде.
- `CStr::from_ptr` читает до нуля. Результат сразу скопирован: указатель из `getenv` чужой.

## Библиотека склада

Проект `tea`:

```text
tea/
├── Cargo.toml
├── build.rs          собирает C
├── native/tea.h      договор
├── native/tea.c
└── src/main.rs, store.rs
```

Заголовок — единственное, что обещает библиотека:

```c
#include <stddef.h>
#include <stdint.h>

typedef struct tea_store tea_store;              /* the contents are hidden */

enum tea_status { TEA_OK = 0, TEA_FULL = 1, TEA_BAD_NAME = 2 };

tea_store *tea_open(size_t limit);               /* NULL if there is no memory */
void tea_close(tea_store *store);                /* the store must not be used after this */
int tea_put(tea_store *store, const char *name, uint32_t count); /* copies the name */
int64_t tea_count(const tea_store *store, const char *name);     /* -1 if there is none */
void tea_each(const tea_store *store,
              void (*visit)(void *context, const char *name, uint32_t count),
              void *context);
```

В комментариях — самое важное: кто владеет, что копируется, что вернётся при ошибке. Типами C этого не выразить.

Crate `cc` запускает компилятор C при сборке:

```toml
[package]
name = "tea"
version = "0.1.0"
edition = "2024"

[build-dependencies]
cc = "1"
```

```rust
fn main() {
    cc::Build::new().file("native/tea.c").compile("tea"); // libtea.a, linked automatically
    println!("cargo::rerun-if-changed=native");
}
```

<details>
<summary>native/tea.c</summary>

```c
#include "tea.h"
#include <stdlib.h>
#include <string.h>

typedef struct { char name[32]; uint32_t count; } item;
struct tea_store { size_t limit, len; item *items; };

tea_store *tea_open(size_t limit) {
    tea_store *s = malloc(sizeof *s);
    if (!s) return NULL;
    s->limit = limit; s->len = 0;
    s->items = calloc(limit ? limit : 1, sizeof(item));
    if (!s->items) { free(s); return NULL; }
    return s;
}
void tea_close(tea_store *s) { if (s) { free(s->items); free(s); } }

static item *find(const tea_store *s, const char *name) {
    for (size_t i = 0; i < s->len; i++)
        if (strcmp(s->items[i].name, name) == 0) return &s->items[i];
    return NULL;
}
int tea_put(tea_store *s, const char *name, uint32_t count) {
    size_t n = strlen(name);
    if (n == 0 || n >= sizeof s->items->name) return TEA_BAD_NAME;
    item *it = find(s, name);
    if (!it) {
        if (s->len == s->limit) return TEA_FULL;
        it = &s->items[s->len++];
        memcpy(it->name, name, n + 1);
    }
    it->count = count;
    return TEA_OK;
}
int64_t tea_count(const tea_store *s, const char *name) {
    item *it = find(s, name);
    return it ? (int64_t)it->count : -1;
}
void tea_each(const tea_store *s, void (*visit)(void *, const char *, uint32_t), void *context) {
    for (size_t i = 0; i < s->len; i++) visit(context, s->items[i].name, s->items[i].count);
}
```

</details>

## Обёртка

```rust
use std::{
    ffi::{CStr, CString, c_char, c_int, c_void},
    marker::{PhantomData, PhantomPinned},
    ptr::NonNull,
};

mod sys { // exactly what is written in tea.h
    use super::*;

    #[repr(C)]
    pub struct TeaStore { // an opaque type: only pointers to it exist
        _data: [u8; 0],
        _marker: PhantomData<(*mut u8, PhantomPinned)>,
    }

    pub type Visit = unsafe extern "C" fn(context: *mut c_void, name: *const c_char, count: u32);

    unsafe extern "C" {
        pub safe fn tea_open(limit: usize) -> *mut TeaStore;
        pub fn tea_close(store: *mut TeaStore);
        pub fn tea_put(store: *mut TeaStore, name: *const c_char, count: u32) -> c_int;
        pub fn tea_count(store: *const TeaStore, name: *const c_char) -> i64;
        pub fn tea_each(store: *const TeaStore, visit: Visit, context: *mut c_void);
    }
}

#[derive(Debug, PartialEq)]
pub enum Error {
    NoMemory,
    Full,
    BadName,
    Unknown(c_int),
}

/// Owns the store of the C library. Invariant: the pointer came from tea_open and is not closed.
pub struct Store(NonNull<sys::TeaStore>);

impl Store {
    pub fn open(limit: usize) -> Result<Self, Error> {
        NonNull::new(sys::tea_open(limit)).map(Self).ok_or(Error::NoMemory)
    }

    pub fn put(&mut self, name: &str, count: u32) -> Result<(), Error> {
        let name = CString::new(name).map_err(|_| Error::BadName)?;
        // SAFETY: the store is open; `name` lives until the end of the call, and C copies it.
        match unsafe { sys::tea_put(self.0.as_ptr(), name.as_ptr(), count) } {
            0 => Ok(()),
            1 => Err(Error::Full),
            2 => Err(Error::BadName),
            code => Err(Error::Unknown(code)), // the library may be newer than we are
        }
    }

    pub fn count(&self, name: &str) -> Result<Option<u32>, Error> {
        let name = CString::new(name).map_err(|_| Error::BadName)?;
        // SAFETY: as above; the function only reads.
        let count = unsafe { sys::tea_count(self.0.as_ptr(), name.as_ptr()) };
        Ok(u32::try_from(count).ok())
    }

    pub fn each<F: FnMut(&str, u32)>(&self, mut visit: F) {
        unsafe extern "C" fn call<F: FnMut(&str, u32)>(context: *mut c_void, name: *const c_char, count: u32) {
            // SAFETY: `context` is the closure passed below; C gives a string with a zero at the end.
            let (visit, name) = unsafe { (&mut *context.cast::<F>(), CStr::from_ptr(name)) };
            visit(&name.to_string_lossy(), count);
        }
        // SAFETY: the closure lives until the end of the call, and C does not keep it.
        unsafe { sys::tea_each(self.0.as_ptr(), call::<F>, (&raw mut visit).cast()) }
    }
}

impl Drop for Store {
    fn drop(&mut self) {
        // SAFETY: the store is closed once, and nobody has the pointer after this.
        unsafe { sys::tea_close(self.0.as_ptr()) }
    }
}
```

Что делает таможня:

- `sys` — голые объявления, наружу не видны.
- `Store` владеет указателем: `tea_close` вызовется ровно один раз, в `Drop`.
- `&mut self` у `put` и `&self` у `count` — теперь компилятор следит, чтобы никто не читал во время записи.
- Коды превращены в `Result`, `-1` — в `None`.

## Снаружи — обычный Rust

```rust
mod store;

use store::{Error, Store};

fn main() -> Result<(), Error> {
    let mut store = Store::open(2)?;
    store.put("sencha", 5)?;
    store.put("oolong", 3)?;
    println!("{:?} {:?}", store.count("sencha")?, store.count("puer")?);
    println!("{:?}", store.put("puer", 1));
    println!("{:?}", store.put("sen\0cha", 1));

    let mut total = 0;
    store.each(|name, count| {
        println!("{name}: {count}");
        total += count;
    });
    println!("total: {total}");
    Ok(())
} // tea_close is called here
```

```bash
cargo run -q
```

```text
Some(5) None
Err(Full)
Err(BadName)
sencha: 5
oolong: 3
total: 8
```

В `main.rs` нет ни одного `unsafe`.

## Кто освобождает

| Случай | Кто |
|---|---|
| `tea_open` вернула указатель | `tea_close`, не `free` и не `Box` |
| передали `name.as_ptr()` | Rust, после вызова |
| C «запомнила» указатель | владеть должен кто-то, живущий дольше: читайте документацию |
| отдали `CString::into_raw` | только `CString::from_raw` |

Аллокаторы C и Rust разные: освободить чужое — порча памяти.

## Когда использовать

| | FFI | Отдельный процесс | Сеть |
|---|---|---|---|
| вызов стоит | наносекунды | миллисекунды | сотни микросекунд и больше |
| ошибка в C | роняет вас | роняет его | роняет его |
| сборка | нужен компилятор C | нет | нет |

**Не подходит:** FFI ради одной простой функции, которая есть в Rust.

## Попробуйте сами

<details>
<summary>Уберите `impl Drop`.</summary>


Программа напечатает то же, но память C утечёт.


</details>

<details>
<summary>Объявите `count` в `tea_put` как `u64`.</summary>


Соберётся и, возможно, сработает, но это UB: типы не совпадают с C. Поэтому объявления порождают автоматически.


</details>

## Ошибки новичка

- ❌ `CString::new(x).unwrap().as_ptr()` в переменную → ✅ сначала сохранить `CString`.
- ❌ Передавать `&str` → ✅ в нём нет нуля в конце.
- ❌ Не проверять `NULL` → ✅ `NonNull::new`.
- ❌ `unsafe` по всей программе → ✅ в одном модуле.

## Итоги

- Голые объявления внутри, безопасный тип снаружи.
- Владение указано в договоре и закреплено в `Drop`.
- Строки переводят на границе.

**Дальше:** почему две `&mut` на одно место ломают даже верный на вид код — [модуль 05](../05-aliasing-and-miri/overview.ru.md).

## Связанные материалы

- [Безопасные обёртки](../03-safe-abstractions/overview.ru.md)
- [Интерфейсы ОС](../08-os-interfaces/overview.ru.md)
- [Вызов нативного кода из .NET](../../../csharp/modules/20a-interop-and-unsafe/overview.ru.md)

## Источники

- [Rustonomicon: FFI](https://doc.rust-lang.org/nomicon/ffi.html)
- [std::ffi](https://doc.rust-lang.org/std/ffi/)
- [cc](https://docs.rs/cc/latest/cc/)
