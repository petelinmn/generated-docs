---
title: "09 · Кэш курсов"
lang: ru
track: rust
kind: code-review
doc: task
slug: 09-rate-cache
part: 3
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 09 · Кэш курсов 🔴

🌐 **Русский** · [English](09-rate-cache.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Кэш перед медленным источником курсов, общий для многих потоков. Требования:

- Один ключ загружается один раз, даже при одновременных запросах.
- Медленная загрузка одного ключа не задерживает другие.
- Неудачная загрузка (`None`) не кэшируется.
- Паника в загрузчике не ломает кэш для остальных.

## Код

`rate_cache.rs`:

```rust
use std::collections::HashMap;
use std::sync::RwLock;

#[derive(Default)]
pub struct Cache {
    rates: RwLock<HashMap<String, f64>>,
}

impl Cache {
    pub fn get(&self, key: &str, load: impl Fn(&str) -> Option<f64>) -> Option<f64> {
        if let Some(rate) = self.rates.read().unwrap().get(key) {
            Some(*rate)
        } else {
            let mut rates = self.rates.write().unwrap();
            let rate = load(key).unwrap_or(0.0);
            rates.insert(key.to_string(), rate);
            Some(rate)
        }
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 14 · блокер · блокировка всей карты держится во время загрузки**

Пока источник отвечает, никто не может даже прочитать другие ключи. Паника в `load` отравляет блокировку, и каждый следующий `unwrap` паникует — кэш мёртв до перезапуска. Дай каждому ключу свой `Mutex`, а общий держи только на время поиска.

**Комментарий к PR:** «Блокер: медленная загрузка останавливает всех»

</details>

<details><summary>Проблема 2</summary>

**Строка 15 · блокер · сбой превращается в курс 0**

`unwrap_or(0.0)` выдумывает значение, оно кэшируется навсегда и возвращается как `Some`. Возвращай `None` и ничего не сохраняй.

**Комментарий к PR:** «Блокер: курс 0 после временного сбоя»

</details>

<details><summary>Проблема 3</summary>

**Строка 16 · важно · после захвата записи нет повторной проверки**

Два потока могли одновременно не найти ключ; второй дождётся блокировки и загрузит снова. Проверь карту ещё раз под блокировкой (здесь это решается ячейкой на ключ).

**Комментарий к PR:** «Двойная загрузка при одновременных промахах»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 11.** Выглядит как взаимная блокировка: блокировка чтения берётся в `if let`, а в `else` — записи. В редакции 2024 временные значения из выражения `if let` уничтожаются **до** ветки `else`, поэтому здесь всё верно. В редакции 2021 это был бы deadlock.

</details>

<details><summary>Замечания вне счёта</summary>

Курсы не устаревают — нужен TTL. `f64` для денежных расчётов — отдельный вопрос. Ячейки для неудачных ключей накапливаются в исправленной версии.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/rate_cache.rs](code/src/fixed/rate_cache.rs), [code/tests/rate_cache.rs](code/tests/rate_cache.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test rate_cache
```

</details>

<details><summary>Связанные материалы</summary>

- [12 · Многопоточность](../modules/12-concurrency/overview.ru.md)
- [11 · Умные указатели](../modules/11-smart-pointers/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [RwLock and poisoning](https://doc.rust-lang.org/std/sync/struct.RwLock.html)
- [if let temporary scope (Rust 2024)](https://doc.rust-lang.org/edition-guide/rust-2024/temporary-if-let-scope.html)

</details>
