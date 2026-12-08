---
title: "05 · Обработка ошибок: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 05-error-handling
part: 1
tags: [rust, error-handling, result, thiserror, anyhow, panic]
versions: "Rust 1.100; edition 2024; thiserror 2.0.21; anyhow 1.0.105"
status: draft
updated: 2026-12-08
---

# 05 · Обработка ошибок: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Перехват паники

```rust
use std::panic;

struct Guard;

impl Drop for Guard {
    fn drop(&mut self) {
        println!("guard dropped during unwinding");
    }
}

fn main() {
    panic::set_hook(Box::new(|_| println!("hook: a panic happened")));
    let result = panic::catch_unwind(|| {
        let _g = Guard;
        panic!("bug");
    });
    println!("caught: {}", result.is_err());

    let handle = std::thread::spawn(|| panic!("in a thread"));
    println!("thread failed: {}", handle.join().is_err());
}
```

```text
hook: a panic happened
guard dropped during unwinding
caught: true
hook: a panic happened
thread failed: true
```

`catch_unwind` — не `try/catch`: он нужен на границах (пул потоков, вызовы из C), чтобы паника не ушла дальше. Паника в другом потоке видна через `join`.

## panic = abort

С `panic = "abort"` в профиле сборки раскрутки нет: деструкторы не выполняются, перехватить панику нельзя, зато бинарный файл меньше.

```rust
struct Guard;

impl Drop for Guard {
    fn drop(&mut self) {
        println!("never printed");
    }
}

fn main() {
    std::panic::set_hook(Box::new(|_| println!("hook runs, then the process aborts")));
    let result = std::panic::catch_unwind(|| {
        let _g = Guard;
        panic!("bug");
    });
    println!("not reached: {}", result.is_err());
}
```

```text
hook runs, then the process aborts
```

| Стратегия | Деструкторы | `catch_unwind` |
|---|---|---|
| `unwind` (по умолчанию) | выполняются | работает |
| `abort` | не выполняются | не поможет |

Паника во время раскрутки после другой паники тоже аварийно завершает процесс.

> ⚠️ Проверить: 

## Проектирование ошибок

- Варианты соответствуют тому, что вызывающий может сделать по-разному, а не всем внутренним причинам.
- `#[non_exhaustive]` позволяет добавлять варианты без ломающего изменения.
- Большая ошибка увеличивает каждый `Result`: крупные данные прячут в `Box`.
- Тип ошибки должен быть `Send + Sync + 'static`, чтобы свободно ходить между потоками и в `anyhow`.
- Сообщения — со строчной буквы и без точки в конце: их склеивают в цепочки.
- Переменная `RUST_BACKTRACE=1` показывает стек паники.

`?` работает с `Result` и `Option` по отдельности: смешать их в одной функции можно только явным преобразованием (`ok_or`, `ok`).

## Вопросы с собеседований

<details><summary>1. Что такое `Result`?</summary>

`enum` с вариантами `Ok` и `Err`.

→ [основы](basics.ru.md#result)

</details>

<details><summary>2. Что делает `?`?</summary>

Распаковывает успех или возвращает ошибку.

→ [основы](basics.ru.md#оператор-)

</details>

<details><summary>3. Когда паниковать?</summary>

При нарушении предположений программы.

→ [основы](basics.ru.md#panic)

</details>

<details><summary>4. Зачем `From` для ошибки?</summary>

Чтобы `?` преобразовывал её.

→ [продвинутая](advanced.ru.md#свой-тип-ошибки)

</details>

<details><summary>5. Как узнать конкретный тип за `Box<dyn Error>`?</summary>

`downcast_ref`.

→ [продвинутая](advanced.ru.md#box-dyn-error)

</details>

<details><summary>6. Когда `thiserror`?</summary>

Когда вызывающий разбирает варианты.

→ [продвинутая](advanced.ru.md#thiserror)

</details>

<details><summary>7. Что даёт `context`?</summary>

Объяснение, что делали при ошибке.

→ [продвинутая](advanced.ru.md#anyhow)

</details>

<details><summary>8. Что соберёт `collect` в `Result<Vec<_>, _>`?</summary>

Все значения или первую ошибку.

→ [продвинутая](advanced.ru.md#много-результатов-сразу)

</details>

<details><summary>9. Для чего `catch_unwind`?</summary>

Не пустить панику через границу.

→ [эксперт](expert.ru.md#перехват-паники)

</details>

<details><summary>10. Что меняет `panic = "abort"`?</summary>

Нет раскрутки и деструкторов.

→ [эксперт](expert.ru.md#panic--abort)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Структуры, перечисления, шаблоны](../../modules/03-structs-enums-and-patterns/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)

## Источники

- [The Book: error handling](https://doc.rust-lang.org/book/ch09-00-error-handling.html)
- [std::result](https://doc.rust-lang.org/std/result/)
- [std::error::Error](https://doc.rust-lang.org/std/error/trait.Error.html)
- [std::panic](https://doc.rust-lang.org/std/panic/)
- [thiserror](https://docs.rs/thiserror/2.0.21/thiserror/)
- [anyhow](https://docs.rs/anyhow/1.0.105/anyhow/)
