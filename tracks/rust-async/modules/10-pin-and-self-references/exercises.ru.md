---
title: "Упражнения: 10 · Pin и самоссылки"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# Упражнения: 10 · Pin и самоссылки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Уступить один раз

**Задача:** напишите будущее, которое один раз вернёт `Pending`, а затем завершится.

<details>
<summary>Подсказка</summary>


Перед `Pending` нужно разбудить себя.


</details>

<details>
<summary>Решение</summary>


```rust
struct YieldOnce(bool);

impl Future for YieldOnce {
    type Output = ();
    fn poll(mut self: Pin<&mut Self>, context: &mut Context<'_>) -> Poll<()> {
        if self.0 {
            return Poll::Ready(());
        }
        self.0 = true;
        context.waker().wake_by_ref();
        Poll::Pending
    }
}
```

Проекция не нужна: `bool` — `Unpin`, и вся структура тоже.


</details>

## 2. Первое из двух

**Задача:** напишите функцию, которая ждёт любое из двух будущих с одинаковым результатом, не используя `select!`.

<details>
<summary>Решение</summary>


```rust
async fn first<T>(a: impl Future<Output = T>, b: impl Future<Output = T>) -> T {
    let mut a = pin!(a);
    let mut b = pin!(b);
    std::future::poll_fn(|context| {
        if let Poll::Ready(value) = a.as_mut().poll(context) {
            return Poll::Ready(value);
        }
        b.as_mut().poll(context)
    })
    .await
}
```

`poll_fn` превращает замыкание в будущее.


</details>

## 3. Ошибка в сигнатуре

**Задача:** функция `fn run(f: &mut impl Future)` не может вызвать `poll`. Предложите две исправленные сигнатуры.

<details>
<summary>Решение</summary>


`fn run(f: Pin<&mut impl Future>)` — закрепляет вызывающий; `fn run(f: &mut (impl Future + Unpin))` — принимаются только перемещаемые будущие, например `Pin<Box<…>>`.


</details>
