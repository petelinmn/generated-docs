---
title: "Упражнения: 09 · Lock-free структуры"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · Lock-free структуры

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Почтовый ящик

**Задача:** ящик на одно письмо: новое заменяет непрочитанное, два читающих не получат одно и то же. Без замков. Почему здесь не нужны эпохи?

<details>
<summary>Подсказка</summary>


Одной операции `swap` хватает и для отправки, и для чтения.


</details>

<details>
<summary>Решение</summary>


```rust
use std::{
    ptr,
    sync::atomic::{AtomicPtr, Ordering::{AcqRel, Acquire}},
    thread,
};

/// A place for one letter; a new one replaces the one that was not read.
struct Mailbox<T>(AtomicPtr<T>);

// SAFETY: the value moves from thread to thread as a whole.
unsafe impl<T: Send> Sync for Mailbox<T> {}

impl<T> Mailbox<T> {
    fn put(&self, value: T) -> Option<T> {
        Self::open(self.0.swap(Box::into_raw(Box::new(value)), AcqRel))
    }
    fn take(&self) -> Option<T> {
        Self::open(self.0.swap(ptr::null_mut(), Acquire))
    }
    fn open(letter: *mut T) -> Option<T> {
        // SAFETY: swap gave this pointer only to us, and it came from a Box.
        (!letter.is_null()).then(|| *unsafe { Box::from_raw(letter) })
    }
}

impl<T> Drop for Mailbox<T> {
    fn drop(&mut self) {
        self.take();
    }
}

fn main() {
    let price = Mailbox(AtomicPtr::new(ptr::null_mut()));
    println!("{:?} {:?}", price.put(450), price.put(500));
    println!("{:?} {:?}", price.take(), price.take());
    let taken = thread::scope(|s| {
        price.put(600);
        let both = [s.spawn(|| price.take()), s.spawn(|| price.take())];
        both.into_iter().filter_map(|t| t.join().unwrap()).count()
    });
    println!("two readers, one letter: {taken}");
}
```

```text
None Some(450)
Some(500) None
two readers, one letter: 1
```

`swap` отдаёт указатель ровно одному потоку, и никто не читает содержимое «издали». Поэтому владелец может освобождать сразу. В стеке беда была в чтении `next` у чужого узла.


</details>

## 2. Ускорить очередь

**Задача:** в SPSC каждый `push` читает `read` — чужую строку кэша. Как читать её реже?

<details>
<summary>Подсказка</summary>


Чужой счётчик только растёт.


</details>

<details>
<summary>Решение</summary>

Пишущий хранит **запомненное** значение `read`. Пока по нему место есть, чужой атомик не трогают: настоящий счётчик мог только вырасти, места не меньше. Если по запомненному «полно» — прочитать настоящий и запомнить.

Плюс `written` и `read` кладут в разные строки через `CachePadded`. Так устроен `rtrb`.

</details>

## 3. Выбрать средство

**Задача:** а) обработчик звука берёт команды от интерфейса; б) восемь потоков считают слова; в) десять потоков читают таблицу маршрутов, раз в минуту она меняется; г) кэш на сто тысяч ключей с частыми записями.

<details>
<summary>Подсказка</summary>


Начните с вопроса «можно ли не делить».


</details>

<details>
<summary>Решение</summary>

- а) SPSC: обработчик не имеет права ждать замка;
- б) свои таблицы у потоков, слияние в конце;
- в) `arc-swap`;
- г) `dashmap` или несколько `Mutex<HashMap>` по хешу ключа.

</details>
