---
title: "03 · Безопасные обёртки: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Безопасные обёртки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сырые указатели](../02-raw-pointers/overview.ru.md), [трейты](../../../rust/modules/08-traits-and-generics/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Хранилищу нужен растущий список записей. Можно раздать указатели всем, кто с ним работает, и тогда ошибка в любом месте программы испортит память. Можно спрятать их в один тип из ста строк и проверить только эти сто строк. К концу модуля читатель умеет:

- сформулировать инвариант и защитить его;
- написать список с выделением памяти;
- вернуть память в `Drop`.

## Модель: розетка в стене

За стеной — провода под напряжением. Снаружи — розетка, в которую нельзя сунуть палец. Электрик (автор модуля) работает с проводами и отвечает за них. Жилец просто включает чайник.

Свойство «безопасный код не вызовет UB, что бы он ни делал» по-английски называется **soundness**. Если хоть один безопасный вызов может привести к UB, виновата обёртка, а не вызвавший.

```mermaid
flowchart LR
  U["любой безопасный код"] --> P["публичные функции<br>проверяют вход"] --> I["инвариант"] --> X["unsafe"]
```

## Инвариант

В примере из [обзора](overview.ru.md) указан инвариант: `current < items.len()`. На нём держится `get_unchecked` — чтение без проверки.

Кто может его нарушить? Только код, которому видно поле `current`. Поле закрыто, значит — только модуль `store`. Поэтому проверяют **весь модуль**, а не один блок `unsafe`: строка `self.current = index` безопасна, но ошибка в ней сломает чтение.

Сделайте поле `pub` — и обёртка неверна, хотя ни один `unsafe` не изменился.

## Свой список

```rust
use std::{
    alloc::{Layout, alloc, dealloc, handle_alloc_error, realloc},
    ops::Deref,
    ptr::{self, NonNull},
};

/// A growing list, a small copy of Vec<T>.
///
/// Invariant: `start` points to memory for `capacity` elements (or dangles if it is 0),
/// the first `len` of them are initialised, `len <= capacity`.
pub struct List<T> {
    start: NonNull<T>,
    capacity: usize,
    len: usize,
}

impl<T> List<T> {
    pub fn new() -> Self {
        assert!(size_of::<T>() != 0, "zero-sized types are not supported");
        Self { start: NonNull::dangling(), capacity: 0, len: 0 }
    }

    fn grow(&mut self) {
        let capacity = if self.capacity == 0 { 4 } else { self.capacity * 2 };
        let layout = Layout::array::<T>(capacity).expect("the list is too big");
        // SAFETY: the size is not zero; the old block was allocated here with the old layout.
        let new = unsafe {
            if self.capacity == 0 {
                alloc(layout)
            } else {
                let old = Layout::array::<T>(self.capacity).unwrap();
                realloc(self.start.as_ptr().cast(), old, layout.size())
            }
        };
        let Some(start) = NonNull::new(new.cast()) else { handle_alloc_error(layout) };
        self.start = start;
        self.capacity = capacity;
    }

    pub fn push(&mut self, value: T) {
        if self.len == self.capacity {
            self.grow();
        }
        // SAFETY: len < capacity, the cell is ours and empty, so nothing must be dropped.
        unsafe { self.start.add(self.len).write(value) };
        self.len += 1;
    }

    pub fn pop(&mut self) -> Option<T> {
        if self.len == 0 {
            return None;
        }
        self.len -= 1;
        // SAFETY: the cell was initialised, and it is now outside of len: nobody reads it again.
        Some(unsafe { self.start.add(self.len).read() })
    }
}

impl<T> Deref for List<T> {
    type Target = [T];
    fn deref(&self) -> &[T] {
        // SAFETY: the first len elements are initialised; the slice lives as long as &self.
        unsafe { std::slice::from_raw_parts(self.start.as_ptr(), self.len) }
    }
}

impl<T> Drop for List<T> {
    fn drop(&mut self) {
        if self.capacity == 0 {
            return;
        }
        // SAFETY: first the elements, then the memory, with the layout it was allocated with.
        unsafe {
            ptr::slice_from_raw_parts_mut(self.start.as_ptr(), self.len).drop_in_place();
            dealloc(self.start.as_ptr().cast(), Layout::array::<T>(self.capacity).unwrap());
        }
    }
}

fn main() {
    let mut names = List::new();
    for name in ["sencha", "oolong", "puer", "matcha", "gyokuro"] {
        names.push(name.to_string());
    }
    println!("{:?}, the memory is for {}", names.pop(), names.capacity);
    println!("{} names, the longest has {:?} letters", names.len(), names.iter().map(|n| n.len()).max());
}
```

```text
Some("gyokuro"), the memory is for 8
4 names, the longest has Some(6) letters
```

Разбор:

- **`grow`** удваивает место. Сначала `alloc`, потом `realloc`: он может переложить элементы в другое место. Если памяти нет, `handle_alloc_error` останавливает программу.
- **`push`** пишет через `write`: ячейка пуста, уничтожать нечего.
- **`pop`** сначала уменьшает `len`, потом читает: с этого мига ячейка снова «пуста», и `Drop` её не тронет.
- **`Deref`** отдаёт срез, и список получает `iter`, `len`, `first`, сортировку и индексы даром.
- **`Drop`** уничтожает элементы, затем возвращает память с **тем же** `Layout`.

Пять строк уничтожены, память возвращена: Miri, которым проверен пример, сообщил бы об утечке.

## Когда использовать

| Вместо своего | Когда хватает |
|---|---|
| `Vec`, `VecDeque` | почти всегда |
| `smallvec`, `arrayvec` | список короткий, жалко кучи |
| `slab`, `slotmap` | нужны стойкие номера |
| `bumpalo` | всё живёт и умирает вместе |

**Не подходит:** писать `unsafe` ради скорости без измерения: безопасный вариант часто не медленнее.

## Попробуйте сами

<details>
<summary>В `Drop` уберите строку с `drop_in_place` и запустите Miri.</summary>


Память списка вернётся, а тексты строк — нет: «memory leaked».


</details>

<details>
<summary>В `pop` поменяйте местами чтение и уменьшение `len`.</summary>


Здесь ничего не изменится: между ними нечему упасть. Но привычка «сначала исключить ячейку» спасает, когда между ними чужой код.


</details>

## Ошибки новичка

- ❌ `pub` поля в типе с `unsafe` → ✅ функции с проверкой.
- ❌ Инвариант в голове → ✅ в комментарии к типу.
- ❌ Освободить с другим `Layout` → ✅ считать его так же, как при выделении.
- ❌ Забыть уничтожить элементы → ✅ `drop_in_place` до `dealloc`.

## Итоги

- Инвариант записан, поля закрыты, проверен весь модуль.
- `write` кладёт, `read` забирает, `len` говорит, что живо.
- `Deref` к срезу даёт готовый интерфейс.

**Дальше:** та же граница, но по другую сторону — C: [модуль 04](../04-ffi/overview.ru.md).

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Аллокаторы](../07-allocators/overview.ru.md)
- [Потоки в Rust](../../../rust/modules/12-concurrency/overview.ru.md)

## Источники

- [Rustonomicon: Implementing Vec](https://doc.rust-lang.org/nomicon/vec/vec.html)
- [std::alloc](https://doc.rust-lang.org/std/alloc/)
- [Rustonomicon: Working with unsafe](https://doc.rust-lang.org/nomicon/working-with-unsafe.html)
