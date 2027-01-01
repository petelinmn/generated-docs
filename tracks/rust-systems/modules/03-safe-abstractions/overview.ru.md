---
title: "03 · Безопасные обёртки"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 03-safe-abstractions
part: 1
levels: [1, 2, 3, 4]
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Безопасные обёртки

🌐 **Русский** · [English](overview.en.md)

> Внутри — указатели, снаружи — обычный безопасный тип. Кто бы ни написал вызывающий код, сломать его нельзя.

## Коротко

Модуль строит свою маленькую `Vec` и учит главному приёму системного Rust: прятать `unsafe` так, чтобы безопасный код не мог его нарушить.

## Ключевые идеи

- **Инвариант** — условие, которое верно между любыми двумя вызовами.
- Поля закрыты: нарушить инвариант может только свой модуль.
- `Drop` возвращает память и уничтожает элементы.
- Паника посреди работы не должна оставить тип сломанным.

## Минимальный пример

```rust
mod store {
    pub struct Names {
        items: Vec<String>,
        current: usize, // invariant: current < items.len()
    }

    impl Names {
        pub fn new(first: &str) -> Self {
            Self { items: vec![first.to_string()], current: 0 }
        }
        pub fn add(&mut self, name: &str) {
            self.items.push(name.to_string());
        }
        pub fn select(&mut self, index: usize) -> bool { // the only way to change `current`
            let ok = index < self.items.len();
            if ok {
                self.current = index;
            }
            ok
        }
        pub fn current(&self) -> &str {
            // SAFETY: current < items.len(): `new` and `select` keep it, and items never shrink.
            unsafe { self.items.get_unchecked(self.current) }
        }
    }
}

fn main() {
    let mut names = store::Names::new("sencha");
    names.add("oolong");
    println!("{} {}", names.select(1), names.current());
    println!("{} {}", names.select(7), names.current());
}
```

```text
true oolong
false oolong
```

## Когда применять и когда нет

| Случай | Решение |
|---|---|
| есть готовый безопасный тип | взять его |
| нужна своя структура, скорость измерена | обёртка по этому модулю |
| библиотека C | обёртка, [модуль 04](../04-ffi/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | инвариант, своя Vec, Drop |
| [2. Продвинутая теория](advanced.ru.md) | паника посреди работы, итератор, Send и Sync, PhantomData |
| [3. Экспертная теория](expert.ru.md) | типы нулевого размера, вариантность, проверка, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 03-safe-abstractions level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 03-safe-abstractions level 6` |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Аллокаторы](../07-allocators/overview.ru.md)
- [Потоки в Rust](../../../rust/modules/12-concurrency/overview.ru.md)
