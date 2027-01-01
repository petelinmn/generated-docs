---
title: "05 · Алиасинг и Miri"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 05-aliasing-and-miri
part: 2
levels: [1, 2, 3, 4]
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Алиасинг и Miri

🌐 **Русский** · [English](overview.en.md)

> `&mut` значит «кроме меня, сюда никто не смотрит». Компилятор верит этому и ускоряет код. Нарушили обещание в `unsafe` — получите UB, даже если в памяти всё верно.

## Коротко

Модуль объясняет правила ссылок, которые `unsafe`-код обязан соблюдать, и показывает, как Miri находит их нарушения.

## Ключевые идеи

- **Алиасинг** — два имени у одного места в памяти.
- `&mut T` — единственный доступ, `&T` — никто не меняет.
- Правило действует и для ссылок, полученных из сырых указателей.
- Менять через `&T` можно только внутри `UnsafeCell`.
- Miri проверяет правила при каждом обращении.

## Минимальный пример

Свой `Cell` — изменяемое значение за общей ссылкой:

```rust
use std::cell::UnsafeCell;

/// The same as std::cell::Cell.
struct Cell<T>(UnsafeCell<T>);

impl<T: Copy> Cell<T> {
    fn get(&self) -> T {
        // SAFETY: no references to the inside are ever given out, and the type is not Sync.
        unsafe { *self.0.get() }
    }
    fn set(&self, value: T) {
        // SAFETY: as above.
        unsafe { *self.0.get() = value }
    }
}

fn touch(counter: &Cell<u32>) {
    counter.set(counter.get() + 1);
}

fn main() {
    let opened = Cell(UnsafeCell::new(0));
    touch(&opened);
    touch(&opened);
    println!("{}", opened.get());
}
```

```text
2
```

## Когда применять и когда нет

| Случай | Что нужно |
|---|---|
| безопасный код | ничего: правила соблюдает компилятор |
| `Cell`, `RefCell`, `Mutex` хватает | взять их |
| пишете структуру на указателях | этот модуль |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | почему &mut — единственный, UnsafeCell, запуск Miri |
| [2. Продвинутая теория](advanced.ru.md) | хранилище, выдающее ссылки, два &mut сразу, Box |
| [3. Экспертная теория](expert.ru.md) | Stacked и Tree Borrows, пределы Miri, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 05-aliasing-and-miri level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 05-aliasing-and-miri level 6` |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Атомики](../06-atomics/overview.ru.md)
- [Умные указатели](../../../rust/modules/11-smart-pointers/overview.ru.md)
