---
title: "03 · Скользящее среднее"
lang: ru
track: rust
kind: code-review
doc: task
slug: 03-moving-average
part: 1
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 03 · Скользящее среднее 🟢

🌐 **Русский** · [English](03-moving-average.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Дашборд сглаживает метрики. Требования:

- `averages(values, window)` возвращает средние по всем окнам длины `window`, с дробной частью.
- Окно больше данных или равное нулю — пустой результат.
- Значения — любые `u32`.

## Код

`moving_average.rs`:

```rust
pub fn averages(values: Vec<u32>, window: usize) -> Vec<f64> {
    let mut result = Vec::new();
    for start in 0..values.len() - window {
        let mut sum = 0u32;
        for value in &values[start..start + window] {
            sum += value;
        }
        result.push((sum / window as u32) as f64);
    }
    result
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера, 1 важная и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · мелочь · функция забирает вектор во владение**

Данные только читаются. Принимай `&[u32]`: вызывающему не придётся клонировать.

**Комментарий к PR:** «nit: `&[u32]` вместо `Vec<u32>`»

</details>

<details><summary>Проблема 2</summary>

**Строка 3 · блокер · ошибка на единицу и вычитание из меньшего**

Окон `len - window + 1`, а цикл делает на одно меньше: последнее значение теряется. При `window > len` вычитание `usize` паникует в debug и даёт огромную границу в release. `slice::windows` решает оба случая.

**Комментарий к PR:** «Блокер: теряется последнее окно и panic на большом окне»

</details>

<details><summary>Проблема 3</summary>

**Строка 6 · важно · сумма в `u32` переполняется**

Значения — любые `u32`, поэтому уже два больших переполняют сумму. Складывай в `u64`.

**Комментарий к PR:** «Суммируй в `u64`»

</details>

<details><summary>Проблема 4</summary>

**Строка 8 · блокер · деление целых до преобразования, ноль не проверен**

Дробная часть пропадает до `as f64`; нужно преобразовать обе стороны и только потом делить. При `window == 0` это деление на ноль — panic. `windows(0)` тоже паникует, поэтому проверка нужна явная.

**Комментарий к PR:** «Блокер: среднее округляется вниз, `window = 0` роняет»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 2.** Отсутствие `Vec::with_capacity` — не проблема, о которой стоит писать: сначала корректность. Тип элементов компилятор выводит из `push`.

</details>

<details><summary>Замечания вне счёта</summary>

Сумма каждого окна считается заново — O(n·window); скользящая сумма дала бы O(n). Стоит это менять, только если видно в профиле.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/moving_average.rs](code/src/fixed/moving_average.rs), [code/tests/moving_average.rs](code/tests/moving_average.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test moving_average
```

</details>

<details><summary>Связанные материалы</summary>

- [02 · Владение и заимствование](../modules/02-ownership-and-borrowing/overview.ru.md)
- [10 · Замыкания и итераторы](../modules/10-closures-and-iterators/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [slice::windows](https://doc.rust-lang.org/std/primitive.slice.html#method.windows)
- [Integer overflow](https://doc.rust-lang.org/reference/expressions/operator-expr.html#overflow)

</details>
