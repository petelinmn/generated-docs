---
title: "Упражнения: 10 · Redis и кэш"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 10-redis-and-caching
part: 3
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# Упражнения: 10 · Redis и кэш

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Нет такого товара

**Задача:** кэшируйте отсутствие товара на 30 секунд.

<details>
<summary>Подсказка</summary>


Храните JSON от `Option<Product>`: отсутствие запишется как `null`.


</details>

<details>
<summary>Решение</summary>


```rust
if let Some(text) = redis.get::<_, Option<String>>(&key).await? {
    return Ok(serde_json::from_str::<Option<Product>>(&text)?);
}
let product: Option<Product> = load(id).await?;
let seconds = if product.is_some() { 300 } else { 30 };
let _: () = redis.set_ex(&key, serde_json::to_string(&product)?, seconds).await?;
Ok(product)
```

При создании товара с этим номером ключ тоже нужно сбросить.


</details>

## 2. Разные сроки

**Задача:** добавьте к сроку случайные 0–59 секунд без новых крейтов, кроме `getrandom`.

<details>
<summary>Решение</summary>


```rust
let mut byte = [0u8; 1];
getrandom::fill(&mut byte)?;
let seconds = 300 + u64::from(byte[0] % 60);
```

Распределение чуть неровное, для этой цели неважно.


</details>

## 3. Что кэшировать

**Задача:** выберите для каждого: список товаров на главной, корзина покупателя, остаток при оплате, курс валют от внешнего сервиса.

<details>
<summary>Решение</summary>


- Список товаров: Redis, несколько минут, сброс при изменении.
- Корзина: это данные, а не копия. Redis годится как хранилище с длинным сроком, если потеря допустима.
- Остаток при оплате: только база.
- Курс: кэш обязателен, иначе упрёмся в лимит чужого сервиса; при его отказе отдавать последнее значение с временем.


</details>
