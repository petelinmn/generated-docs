---
title: "07 · Аллокаторы: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# 07 · Аллокаторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Внутри общего аллокатора

Большинство современных устроены похоже:

1. **Классы размеров.** Просьбу округляют: 24 → 32, 100 → 112. Для каждого класса — свой список свободных ячеек.
2. **Запас потока.** Мелкое выдают без замка, из списка своего потока.
3. **Общая куча.** Пополняет запасы потоков, замок нужен редко.
4. **Крупное** (у glibc — от 128 КБ, порог растёт) берут прямо у системы через `mmap` и ей же возвращают.

| Явление | Что это |
|---|---|
| внутренняя фрагментация | округление до класса |
| внешняя | свободного много, но кусками |
| «память не вернулась» | аллокатор держит страницы в запасе |

Поэтому занятая память процесса после `drop` часто не падает, и это не утечка.

## Контракт GlobalAlloc

| Правило | Кто отвечает |
|---|---|
| размер не ноль | вызывающий |
| `dealloc` с тем же `Layout` | вызывающий |
| выравнивание соблюдено | аллокатор |
| нет памяти → нулевой указатель | аллокатор |
| не паниковать | аллокатор: раскрутка отсюда — UB |
| не рассчитывать на вызов | компилятор вправе убрать выделение |

Из последнего правила следует: счётчик выделений может показать меньше, чем написано в коде.

Trait `Allocator` (свой аллокатор у отдельного `Vec`) пока доступен только в nightly. В стабильной версии — crate `allocator-api2` и коллекции `bumpalo`.

## Когда памяти нет

`Vec::push` при нехватке останавливает процесс. Вернуть ошибку умеют методы `try_reserve`:

```rust
fn read_body(length: usize) -> Result<Vec<u8>, String> {
    let mut body = Vec::new();
    // The length came from the network: do not trust it.
    body.try_reserve_exact(length).map_err(|e| format!("{length} bytes: {e}"))?;
    body.resize(length, 0);
    Ok(body)
}

fn main() {
    println!("{:?}", read_body(10).map(|b| b.len()));
    println!("{:?}", read_body(usize::MAX / 2 + 1).map(|b| b.len()));
    println!("{:?}", read_body(1 << 46).map(|b| b.len()));
}
```

```text
Ok(10)
Err("9223372036854775808 bytes: memory allocation failed because the computed capacity exceeded the collection's maximum")
Err("70368744177664 bytes: memory allocation failed because the memory allocator returned an error")
```

Вторая ошибка — размер больше `isize::MAX`, просьба даже не ушла. Третья — отказ системы.

На Linux отказ — редкость: система обещает больше, чем имеет, а при нужде убивает процесс (OOM killer). Поэтому размеры из сети ограничивают **сами**, до `try_reserve`.

## Справочник

| Средство | Для чего |
|---|---|
| `Layout::new::<T>()`, `Layout::array::<T>(n)` | описать просьбу |
| `alloc`, `alloc_zeroed`, `realloc`, `dealloc` | общий аллокатор |
| `handle_alloc_error` | правильная остановка |
| `System` | аллокатор системы |
| `Vec::leak`, `Box::leak` | отдать навсегда, получить `&'static` |
| `dhat`, `heaptrack` | кто и сколько просит |

## Подвохи

- **`vec![0; n]` просит обнулённое**: система отдаёт чистые страницы, и большой массив «создаётся» мгновенно, а платят при первом касании.
- **`collect::<Vec<_>>()` из `into_iter()`** может остаться в прежнем блоке: выделений ноль, но ёмкость велика.
- **`String` на один символ** просит 8 байтов минимум.
- **`HashMap::clear`** держит память, как `Vec`, а обход пустой большой таблицы — медленный.
- **Освобождение в другом потоке** дороже: ячейка возвращается в чужой запас.

## Вопросы с собеседований

<details>
<summary>Почему `push` в среднем стоит константу?</summary>


Рост вдвое: переносов мало, в сумме меньше 2n.


</details>

<details>
<summary>Что такое арена?</summary>


Блок, из которого выдают подряд и который освобождают целиком.


</details>

<details>
<summary>Почему у `clear` арены `&mut self`?</summary>


Чтобы компилятор доказал, что выданных ссылок нет.


</details>

<details>
<summary>Что станет с деструкторами в арене?</summary>


Не вызовутся.


</details>

<details>
<summary>Зачем ключу версия?</summary>


Чтобы старый ключ не показал новое содержимое ячейки.


</details>

<details>
<summary>Почему занятая память не падает после `drop`?</summary>


Аллокатор держит страницы для следующих просьб.


</details>

<details>
<summary>Можно ли паниковать в `GlobalAlloc`?</summary>


Нет: раскрутка из него — UB.


</details>

<details>
<summary>Чем `try_reserve` отличается от `reserve`?</summary>


Возвращает ошибку, а не останавливает процесс.


</details>

<details>
<summary>Чего `try_reserve` не даёт на Linux?</summary>


Гарантии: страницы появятся при касании, и тогда процесс могут убить.


</details>

<details>
<summary>Когда менять аллокатор целиком?</summary>


Много потоков и мелкого, сборка под musl; после измерения.


</details>

## Чек-лист code review

- Размер из внешних данных ограничен.
- В горячем коде нет `format!`, `to_string`, лишнего `collect`.
- Буферы, живущие долго, ужимаются.
- В арену не кладут того, что владеет памятью.
- Ключи пула с версией.
- `global_allocator` — только в программе.

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Сборщик мусора .NET](../../../dotnet-internals/modules/05-gc/overview.ru.md)
- [Виртуальная память](../../../operating-systems/modules/07-virtual-memory/overview.ru.md)

## Источники

- [std::alloc::Layout](https://doc.rust-lang.org/std/alloc/struct.Layout.html)
- [malloc: glibc](https://sourceware.org/glibc/wiki/MallocInternals)
- [Vec::try_reserve](https://doc.rust-lang.org/std/vec/struct.Vec.html#method.try_reserve)
