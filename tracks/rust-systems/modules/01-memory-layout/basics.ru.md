---
title: "01 · Память и размещение: базовая теория"
lang: ru
track: rust-systems
kind: module
doc: basics
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 01 · Память и размещение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [владение](../../../rust/modules/02-ownership-and-borrowing/overview.ru.md), [умные указатели](../../../rust/modules/11-smart-pointers/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Магазин хранит в памяти миллион записей «цена, остаток, удалена ли». По подсчёту полей выходит 11 байт на запись, а программа заняла 24 МБ вместо 11. Куда ушло остальное? К концу модуля читатель умеет:

- сказать, что лежит в стеке, а что в куче;
- посчитать размер структуры;
- убрать лишние байты.

Сквозной пример трека — **хранилище «ключ — значение»** для магазина: от записи в памяти к файлу, аллокатору и нескольким потокам.

## Модель: полки и коробки

Память — длинный ряд пронумерованных ячеек по одному байту. Номер ячейки — **адрес**.

- **Стек** — стопка подносов: функция началась — поднос положили, закончилась — сняли. Быстро, но размер подноса известен заранее.
- **Куча** — склад: просят место нужного размера, получают адрес, потом возвращают. Медленнее, зато размер любой.

```mermaid
flowchart LR
  subgraph стек
    A["name: String<br>адрес · длина · вместимость<br>24 байта"]
  end
  subgraph куча
    B["s e n c h a"]
  end
  A --> B
```

```rust
fn main() {
    let count: u32 = 3;
    let name = String::from("sencha");

    println!("the variable `name` takes {} bytes on the stack", size_of_val(&name));
    println!("its text takes {} bytes on the heap", name.len());

    let stack = &raw const count as usize;
    let header = &raw const name as usize;
    let text = name.as_ptr() as usize;
    println!("count and name are neighbours: {}", stack.abs_diff(header) < 1024);
    println!("the text is far away: {}", text.abs_diff(header) > 1024);

    let moved = name; // 24 bytes are copied, the text stays where it was
    println!("after the move the text is in the same place: {}", moved.as_ptr() as usize == text);
}
```

```text
the variable `name` takes 24 bytes on the stack
its text takes 6 bytes on the heap
count and name are neighbours: true
the text is far away: true
after the move the text is in the same place: true
```

Переменная `name` занимает 24 байта при любой длине текста. При перемещении копируются только они: текст остаётся на месте. Поэтому передать строку в гигабайт так же дёшево, как пустую.

## Размер и выравнивание

Процессор читает число `u64` одним движением, если его адрес делится на 8. Это требование — **выравнивание** (alignment).

| Тип | Размер | Выравнивание |
|---|---|---|
| `u8`, `bool` | 1 | 1 |
| `u16` | 2 | 2 |
| `u32`, `char`, `f32` | 4 | 4 |
| `u64`, `usize`, `f64`, `&T` | 8 | 8 |
| `u128` | 16 | 16 |

Числа для 64-битных процессоров.

## Пустые байты

Пример из [обзора](overview.ru.md): три поля по 1, 8 и 2 байта.

```text
AsWritten: d · · · · · · · p p p p p p p p c c · · · · · ·    24 байта
Record:    p p p p p p p p c c d · · · · ·                    16 байт
```

Точки — **заполнение** (padding). В первой структуре перед ценой семь пустых байт, чтобы она попала на адрес, кратный 8. В конце ещё шесть: в массиве за этой записью идёт следующая, и её цена тоже должна быть выровнена.

Во второй Rust поставил большое поле первым. Он вправе так делать, потому что порядок полей обычной структуры **не обещан**. Полагаться на него нельзя: другая версия компилятора переставит иначе.

`#[repr(C)]` запрещает перестановку. Он нужен, когда структуру читает ещё кто-то: программа на C, устройство, другой процесс.

Размер структуры всегда кратен самому большому выравниванию среди полей.

## Как посмотреть

- `size_of::<T>()`, `align_of::<T>()`, `offset_of!(T, поле)` — в программе.
- В nightly `-Zprint-type-sizes` печатает все типы с заполнением.
- `const _: () = assert!(size_of::<Record>() == 16);` — проверка при компиляции: размер не вырастет незаметно.

## Когда использовать

| Атрибут | Порядок полей | Когда |
|---|---|---|
| никакого | выбирает Rust | почти всегда |
| `repr(C)` | как написано | C, общая память |
| `repr(transparent)` | обёртка равна содержимому | новый тип вокруг одного поля |
| `repr(u8)` у enum | число известного размера | протокол, C |
| `repr(packed)` | без пустот | редко: чтение сложнее |
| `repr(align(N))` | выравнивание не меньше N | строки кэша, устройства |

**Не подходит:** записывать структуру в файл байтами как есть. В заполнении мусор, порядок байтов зависит от процессора. Поля пишут по одному.

## Попробуйте сами

<details>
<summary>Переставьте в `AsWritten` поля: `price`, `count`, `deleted`.</summary>


16 байт: с `repr(C)` порядок выбираете вы, и от большего к меньшему пустот меньше.


</details>

<details>
<summary>Замените `price: u64` на `u32` в `Record`.</summary>


8 байт: 4 + 2 + 1 и один пустой.


</details>

<details>
<summary>Каков размер `()`?</summary>


0: значение одно, хранить нечего.


</details>

## Ошибки новичка

- ❌ Складывать размеры полей → ✅ `size_of`.
- ❌ Ждать, что поля лежат по порядку → ✅ `repr(C)`, если это важно.
- ❌ `Box` вокруг числа «для экономии» → ✅ указатель сам занимает 8 байт.
- ❌ Большой массив в стеке → ✅ `vec![0; N]`: стек потока — 2 МБ, главного — обычно 8 МБ.

## Итоги

- Размер типа — это поля и заполнение.
- Перемещение копирует заголовок, а не данные в куче.
- Rust сам уменьшает пустоты, если не просить иного.

**Дальше:** как обратиться к байту по адресу без ссылки — [модуль 02](../02-raw-pointers/overview.ru.md).

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Производительность и память Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [Rust Reference: Type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [std::mem](https://doc.rust-lang.org/std/mem/)
- [Rustonomicon: Data layout](https://doc.rust-lang.org/nomicon/data.html)
