---
title: "Упражнения: 01 · Future и исполнитель"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# Упражнения: 01 · Future и исполнитель

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Уступить один раз

**Задача:** напишите будущее `YieldNow`, которое один раз возвращает `Pending`.

<details>
<summary>Решение</summary>


```rust
struct YieldNow(bool);

impl Future for YieldNow {
    type Output = ();

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<()> {
        if self.0 {
            return Poll::Ready(());
        }
        self.0 = true;
        cx.waker().wake_by_ref();
        Poll::Pending
    }
}
```


</details>

## 2. Счётчик опросов

**Задача:** оберните любое будущее и верните вместе с результатом число вызовов `poll`.

<details>
<summary>Подсказка</summary>


Для обёртки над `Unpin`-будущим хватит `Pin::new`.


</details>

<details>
<summary>Решение</summary>


```rust
struct Counted<F>(F, u32);

impl<F: Future + Unpin> Future for Counted<F> {
    type Output = (F::Output, u32);

    fn poll(mut self: Pin<&mut Self>, cx: &mut Context<'_>) -> Poll<Self::Output> {
        self.1 += 1;
        match Pin::new(&mut self.0).poll(cx) {
            Poll::Ready(value) => Poll::Ready((value, self.1)),
            Poll::Pending => Poll::Pending,
        }
    }
}
```


</details>

## 3. Два будущих

**Задача:** напишите будущее, готовое, когда готовы оба из двух.

<details>
<summary>Решение</summary>


Хранить два `Option` с результатами; в `poll` опрашивать только незавершённые и вернуть `Ready`, когда оба заполнены. Готовое будущее повторно не опрашивать.


</details>
