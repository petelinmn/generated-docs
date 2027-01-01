---
title: "Упражнения: 04 · FFI"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 04-ffi
part: 1
tags: [rust, ffi, c-interop, bindgen, abi]
versions: "Rust 1.101, cc 1, bindgen 0.73"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · FFI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Сортировка из C

**Задача:** отсортируйте `&mut [i32]` функцией `qsort`, передав сравнение на Rust.

<details>
<summary>Подсказка</summary>


Тип сравнения: `unsafe extern "C" fn(*const c_void, *const c_void) -> c_int`.


</details>

<details>
<summary>Решение</summary>


```rust
use std::ffi::{c_int, c_void};

unsafe extern "C" {
    fn qsort(
        base: *mut c_void, count: usize, size: usize,
        compare: unsafe extern "C" fn(*const c_void, *const c_void) -> c_int,
    );
}

fn sort(values: &mut [i32]) {
    unsafe extern "C" fn compare(a: *const c_void, b: *const c_void) -> c_int {
        // SAFETY: qsort passes pointers to elements of the array of i32.
        let (a, b) = unsafe { (*a.cast::<i32>(), *b.cast::<i32>()) };
        a.cmp(&b) as c_int // not a - b: it overflows
    }
    // SAFETY: the pointer, the count and the size describe one slice; compare does not panic.
    unsafe { qsort(values.as_mut_ptr().cast(), values.len(), size_of::<i32>(), compare) }
}

fn main() {
    let mut prices = [900, i32::MIN, 450, i32::MAX];
    sort(&mut prices);
    println!("{prices:?}");
}
```

```text
[-2147483648, 450, 900, 2147483647]
```

`a - b` на крайних числах переполняется: паника внутри `extern "C"` остановит процесс. В жизни берут `sort_unstable`: он быстрее, сравнение встраивается.


</details>

## 2. Составить договор

**Задача:** C-функция `char *tea_report(tea_store *s);` возвращает отчёт. Какие вопросы задать, прежде чем писать обёртку?

<details>
<summary>Подсказка</summary>


Владение, потоки, ошибки, кодировка.


</details>

<details>
<summary>Решение</summary>

1. Кто освобождает строку и чем? Или она живёт внутри `s` до следующего вызова?
2. Что при ошибке: `NULL`, пустая строка, `errno`?
3. Меняет ли функция `s`? От этого зависит `&self` или `&mut self`.
4. Можно ли звать из разных потоков?
5. Какая кодировка?

Если строка живёт внутри `s`, обёртка: `fn report(&mut self) -> Option<&CStr>` — пока ссылка жива, следующий вызов не скомпилируется.

</details>

## 3. Найти ошибки

**Задача:** что неверно?

```rust
unsafe extern "C" { fn save(data: *const u8, len: i32); }

#[unsafe(no_mangle)]
pub extern "C" fn on_event(name: *const c_char) {
    let name = unsafe { CStr::from_ptr(name) }.to_str().unwrap();
    let bytes = name.to_uppercase().as_ptr();
    unsafe { save(bytes, name.len() as i32) };
}
```

<details>
<summary>Подсказка</summary>


Мест несколько.


</details>

<details>
<summary>Решение</summary>

1. `name` не проверен на `NULL`, и функция не помечена `unsafe`, хотя верит указателю.
2. `unwrap` на не-UTF-8 — паника в `extern "C"`: процесс остановится.
3. `to_uppercase()` — временная строка, `bytes` висячий.
4. Длина взята у исходной строки: у `ß` заглавная форма `SS`, и длины других строк тоже могут разойтись. Передавать `upper.len()`, переводя в `i32` через `try_from`.

</details>
