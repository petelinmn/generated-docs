---
title: "04 · Коллекции и строки: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 04-collections-and-strings
part: 1
tags: [rust, collections, vector, hashmap, strings, utf-8]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 04 · Коллекции и строки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Сложность

| Коллекция | Доступ или поиск | Вставка и удаление |
|---|---|---|
| `Vec` | по индексу O(1), по значению O(n) | в конец O(1) в среднем, в середину O(n) |
| `VecDeque` | по индексу O(1) | на обоих концах O(1) в среднем |
| `HashMap`, `HashSet` | O(1) в среднем | O(1) в среднем |
| `BTreeMap`, `BTreeSet` | O(log n) | O(log n) |
| `BinaryHeap` | наибольший O(1) | вставка и `pop` O(log n) |
| `LinkedList` | O(n) | на концах O(1); нужен редко |

## Диапазоны в BTreeMap

```rust
use std::collections::BTreeMap;

fn main() {
    let scores = BTreeMap::from([(10, "a"), (20, "b"), (30, "c"), (40, "d")]);
    println!("{:?}", scores.range(15..=30).collect::<Vec<_>>());
    println!("{:?}", scores.first_key_value());
    println!("{:?}", scores.range(..25).next_back()); // the greatest key below 25
}
```

```text
[(20, "b"), (30, "c")]
Some((10, "a"))
Some((20, "b"))
```

## HashMap изнутри

- Хеш-функция по умолчанию (SipHash 1-3 в текущей реализации) устойчива к атакам на коллизии и использует случайное состояние, поэтому порядок обхода меняется от запуска к запуску.
- Для горячих путей с доверенными ключами подключают более быстрый хешер.
- Ключ должен реализовывать `Eq` и `Hash` согласованно: равные значения — равные хеши. Менять ключ внутри карты нельзя.
- `f64` не реализует `Eq` и `Hash`, поэтому ключом быть не может.
- Поиск в `HashMap<String, V>` принимает `&str` благодаря трейту `Borrow`.

> ⚠️ Проверить: 

## Cow и другие строки

```rust
use std::borrow::Cow;

// Allocates only when something has to change.
fn clean(input: &str) -> Cow<'_, str> {
    if input.contains(' ') {
        Cow::Owned(input.replace(' ', "_"))
    } else {
        Cow::Borrowed(input)
    }
}

fn main() {
    for s in ["ok", "needs work"] {
        let out = clean(s);
        println!("{out} {}", matches!(out, Cow::Borrowed(_)));
    }
}
```

```text
ok true
needs_work false
```

| Тип | Для чего |
|---|---|
| `String`, `&str` | текст UTF-8 |
| `Vec<u8>`, `&[u8]` | произвольные байты |
| `OsString`, `&OsStr` | строки операционной системы |
| `PathBuf`, `&Path` | пути |
| `CString`, `&CStr` | строки с нулевым байтом для C |

## Вопросы с собеседований

<details><summary>1. Чем `v[i]` отличается от `v.get(i)`?</summary>

Паника против `Option`.

→ [основы](basics.ru.md#vec)

</details>

<details><summary>2. `String` против `&str`?</summary>

Владеющий буфер против ссылки.

→ [основы](basics.ru.md#string-и-str)

</details>

<details><summary>3. Что возвращает `len` строки?</summary>

Число байт.

→ [основы](basics.ru.md#utf-8)

</details>

<details><summary>4. Что возвращает `insert` у существующего ключа?</summary>

Старое значение.

→ [основы](basics.ru.md#hashmap-и-hashset)

</details>

<details><summary>5. Зачем `entry`?</summary>

Один поиск вместо двух.

→ [продвинутая](advanced.ru.md#entry)

</details>

<details><summary>6. Как отсортировать `f64`?</summary>

`sort_by(f64::total_cmp)`.

→ [продвинутая](advanced.ru.md#сортировка-и-поиск)

</details>

<details><summary>7. Освобождает ли `clear` память?</summary>

Нет, ёмкость остаётся.

→ [продвинутая](advanced.ru.md#ёмкость)

</details>

<details><summary>8. Когда `BTreeMap` вместо `HashMap`?</summary>

Нужен порядок или диапазоны.

→ [эксперт](expert.ru.md#сложность)

</details>

<details><summary>9. Почему порядок `HashMap` меняется?</summary>

Случайное состояние хешера.

→ [эксперт](expert.ru.md#hashmap-изнутри)

</details>

<details><summary>10. Что даёт `Cow`?</summary>

Копирует только при изменении.

→ [эксперт](expert.ru.md#cow-и-другие-строки)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [Срезы, словари, строки в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- [Коллекции в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [std::collections](https://doc.rust-lang.org/std/collections/)
- [std::vec::Vec](https://doc.rust-lang.org/std/vec/struct.Vec.html)
- [std::string::String](https://doc.rust-lang.org/std/string/struct.String.html)
- [std::collections::HashMap](https://doc.rust-lang.org/std/collections/struct.HashMap.html)
- [The Book: strings](https://doc.rust-lang.org/book/ch08-02-strings.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
