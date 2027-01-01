---
title: "03 · Безопасные обёртки: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Безопасные обёртки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Drop не обещан

`mem::forget` — безопасная функция, и цикл из `Rc` тоже не вызовет `Drop`:

```rust
struct Guard<'a>(&'a mut Vec<u32>);

impl Drop for Guard<'_> {
    fn drop(&mut self) {
        println!("the guard tidies up");
    }
}

fn main() {
    let mut prices = vec![450];
    std::mem::forget(Guard(&mut prices)); // safe code: drop is not guaranteed
    println!("{prices:?}, but the guard said nothing");
}
```

```text
[450], but the guard said nothing
```

Поэтому **нельзя** строить безопасность на том, что охранник отработает. В 2015 году из-за этого убрали `thread::scoped`: охранник ждал поток в `Drop`, а его можно было забыть. Нынешняя `thread::scope` принимает замыкание и ждёт сама.

Правило: `Drop` может освобождать ресурсы, но если его пропустили, должна быть утечка, а не UB.

## Типы нулевого размера

```rust
struct Marker;

fn main() {
    let mut list = Vec::new();
    for _ in 0..1000 {
        list.push(Marker);
    }
    println!("{} elements, capacity is unlimited: {}", list.len(), list.capacity() == usize::MAX);
    println!("the elements take {} bytes", size_of_val(list.as_slice()));
}
```

```text
1000 elements, capacity is unlimited: true
the elements take 0 bytes
```

Аллокатор нельзя просить о нуле байт — это UB. `Vec` для таких типов не выделяет ничего и лишь считает. Наша `List` отказывается в `new`. Полная реализация хранит `dangling` и вместимость `usize::MAX`.

## Вариантность

Можно ли передать `List<&'static str>` туда, где ждут `List<&'a str>`? С `NonNull<T>` — да: он **ковариантен**. С `*mut T` — нет.

| Поле | Вариантность по `T` | Когда |
|---|---|---|
| `NonNull<T>`, `*const T`, `Box<T>` | ковариантен | владеем или только читаем |
| `*mut T`, `&mut T`, `Cell<T>` | инвариантен | меняем через общую ссылку |
| `PhantomData<fn(T)>` | контравариантен | только принимаем |

Если тип меняет `T` через `&self`, ковариантность неверна: через неё положат ссылку, которая проживёт меньше нужного. Тогда добавляют `PhantomData<Cell<T>>`.

## Проверка

| Средство | Что ловит |
|---|---|
| Miri на тестах | UB на пройденных путях |
| `proptest` против `Vec` | расхождение поведения: случайные операции над обоими |
| тип элемента с `panic!` в `Clone` и `Drop` | безопасность при панике |
| счётчик `Drop` | утечки и двойное уничтожение |
| `cargo careful` | проверки стандартной библиотеки |
| loom | порядок в потоках, [модуль 06](../06-atomics/overview.ru.md) |

## Подвохи

- **Проверка через `debug_assert!`** в безопасной функции исчезнет в выпуске: безопасный вызов даст UB.
- **`unsafe trait`** нужен, когда `unsafe`-код полагается на чужую реализацию. `Ord` безопасный, и полагаться на его честность нельзя.
- **`#[derive(Clone)]`** у типа с указателем копирует указатель: два владельца.
- **`Drop` у обобщённого типа** требует, чтобы `T` жил дольше: стандартная `Vec` обходит это nightly-атрибутом `may_dangle`.
- **Макрос** с `unsafe` внутри позволяет вызывающему писать `unsafe`-действия без слова `unsafe`.

## Вопросы с собеседований

<details>
<summary>Что значит «обёртка корректна» (sound)?</summary>


Никакой безопасный код через неё не вызовет UB.


</details>

<details>
<summary>Почему проверяют модуль, а не блок `unsafe`?</summary>


Инвариант может нарушить любая строка, видящая закрытые поля.


</details>

<details>
<summary>Где вызывать чужие замыкания?</summary>


Там, где инвариант выполнен.


</details>

<details>
<summary>Почему `Vec::set_len` — `unsafe`?</summary>


Обещает, что элементы инициализированы.


</details>

<details>
<summary>Можно ли рассчитывать на `Drop`?</summary>


Для очистки — да, для безопасности — нет.


</details>

<details>
<summary>Зачем `PhantomData<&'a T>`?</summary>


Связать тип без ссылок со временем жизни.


</details>

<details>
<summary>Когда `unsafe impl Send` верен?</summary>


Когда владение уникально или доступ защищён и `T: Send`.


</details>

<details>
<summary>Как устроена `Vec` из `()`?</summary>


Память не выделяется, растёт только длина.


</details>

<details>
<summary>Почему порядок «удалить элементы, затем память»?</summary>


Деструкторам нужны живые данные.


</details>

<details>
<summary>Чем `unsafe fn` отличается от функции с `unsafe` внутри?</summary>


Первая перекладывает условия на вызывающего, вторая выполняет их сама.


</details>

## Чек-лист code review

- Инвариант записан у типа.
- Поля закрыты, и нет функций, которые его обходят.
- Каждый вызов чужого кода проверен на панику.
- `Send` и `Sync` с условиями и объяснением.
- `Drop` без `Layout`, посчитанного иначе.
- Есть тесты под Miri и тест с паникой.

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Аллокаторы](../07-allocators/overview.ru.md)
- [Потоки в Rust](../../../rust/modules/12-concurrency/overview.ru.md)

## Источники

- [Rustonomicon: Leaking](https://doc.rust-lang.org/nomicon/leaking.html)
- [Rustonomicon: Subtyping and variance](https://doc.rust-lang.org/nomicon/subtyping.html)
- [Unsafe Code Guidelines: glossary](https://rust-lang.github.io/unsafe-code-guidelines/glossary.html)
