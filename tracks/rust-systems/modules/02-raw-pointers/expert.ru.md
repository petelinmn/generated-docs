---
title: "02 · Сырые указатели: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Сырые указатели: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Указатель — не только число

У указателя есть **происхождение** (provenance): знание, к какому куску памяти он вправе обращаться. Два указателя с одним адресом могут иметь разные права. Поэтому превращать адрес в `usize` и обратно — значит терять происхождение.

Пример — метка в младшем бите: адрес `u32` кратен четырём, и два бита свободны.

```rust
fn main() {
    let prices = Box::new([450_u32, 900]);
    let pointer = prices.as_ptr();

    // A tag in the lowest bit: a pointer to u32 is a multiple of four.
    let tagged = pointer.map_addr(|a| a | 1);
    println!("tagged: {}", tagged.addr() & 1 == 1);

    let clean = tagged.map_addr(|a| a & !1);
    // SAFETY: the address is the original one and the provenance was kept by map_addr.
    println!("{}", unsafe { *clean });
}
```

```text
tagged: true
450
```

| Функция | Что делает |
|---|---|
| `p.addr()` | число для сравнения и печати |
| `p.map_addr(f)` | меняет адрес, сохраняя происхождение |
| `p.with_addr(n)` | то же с готовым числом |
| `p.expose_provenance()` | «запомнить», чтобы потом восстановить |
| `ptr::with_exposed_provenance(n)` | восстановить; Miri проверяет хуже |
| `ptr::without_provenance(n)` | число, по которому ходить нельзя |

`p as usize as *const T` — это `expose` и `with_exposed`: допустимо, но в новом коде пользуются первыми тремя.

## Правила сдвига

`add` и `offset` требуют, чтобы и начало, и результат были внутри **одного** куска (конец на один элемент за последним — можно). Нарушение — UB уже при вычислении, без чтения. `wrapping_add` не требует ничего, но читать за пределами всё равно нельзя.

Общий размер куска не превышает `isize::MAX` байт, это обещает аллокатор.

## Справочник: главные виды UB

| Нарушение | Пример |
|---|---|
| обращение к освобождённой или чужой памяти | висячий указатель |
| невыровненное обращение | `*p` вместо `read_unaligned` |
| недопустимое значение | `bool` равен 2, `char` вне диапазона, нулевая ссылка |
| чтение неинициализированного | `assume_init` без записи |
| нарушение правил ссылок | два `&mut` на одно место, [модуль 05](../05-aliasing-and-miri/overview.ru.md) |
| гонка данных | два потока, один пишет, [модуль 06](../06-atomics/overview.ru.md) |
| неверный вызов | чужое ABI, паника через границу C |
| `unreachable_unchecked` достигнут | — |

Ссылка на недопустимое значение — UB, даже если её не читали. Сырой указатель — нет.

**Не** UB: утечка памяти, взаимная блокировка, переполнение целого (в отладке паника, в выпуске — по модулю).

## Почему «просто работает» ничего не значит

Компилятор видит `if !p.is_null() { … }` после `*p`. Раз по `p` уже сходили, он не нулевой — проверка удаляется. В исходном коде она есть, в программе её нет. Поэтому UB «действует назад» и проявляется в другом месте.

## Подвохи

- **`Vec::from_raw_parts`** требует тех же длины, вместимости, выравнивания и аллокатора: данные из C туда не отдают.
- **`&raw mut` против `&mut`:** ссылка на невыровненное или пустое поле уже UB, `&raw mut` — нет.
- **`slice::from_raw_parts(ptr, 0)`** с нулевым указателем — UB: нужен `NonNull::dangling()`.
- **Ссылка из указателя получает любое время жизни:** `unsafe { &*p }` может оказаться `'static`. Свяжите его с аргументом функции.
- **`unsafe fn`** в edition 2024 не делает тело `unsafe`: блоки пишут и внутри.

## Вопросы с собеседований

<details>
<summary>Что именно `unsafe` в сырых указателях?</summary>


Чтение и запись по ним. Создавать и сравнивать можно свободно.


</details>

<details>
<summary>Что такое UB?</summary>


Нарушение правил, при котором компилятор не обещает ничего о программе.


</details>

<details>
<summary>Отключает ли `unsafe` проверку заимствований?</summary>


Нет, он лишь разрешает пять дополнительных действий.


</details>

<details>
<summary>Чем `write` отличается от присваивания?</summary>


Не уничтожает прежнее значение.


</details>

<details>
<summary>Зачем `NonNull`?</summary>


Не нулевой, даёт нишу для `Option`, ковариантен.


</details>

<details>
<summary>Почему нельзя читать неинициализированную память как `u8`?</summary>


У неё нет определённого значения; два чтения могут дать разное.


</details>

<details>
<summary>Что такое происхождение указателя?</summary>


Право на конкретный кусок памяти, которое адрес-число не несёт.


</details>

<details>
<summary>На сколько сдвигает `p.add(1)` для `*const u64`?</summary>


На 8 байт.


</details>

<details>
<summary>Чего не найдёт Miri?</summary>


Того, что не выполнилось, и того, что делает чужой код на C.


</details>

<details>
<summary>Что писать в `// SAFETY:`?</summary>


Почему выполнено каждое требование из документации вызванной функции.


</details>

## Чек-лист code review

- У каждого `unsafe` есть `// SAFETY:` по существу.
- У `unsafe fn` есть раздел `# Safety`.
- После `read` ясно, кто владелец.
- Память и размеры считаются одинаково при выделении и освобождении.
- Тесты проходят в Miri.
- Безопасный путь рассмотрен и отвергнут обоснованно.

## Связанные материалы

- [Память и размещение](../01-memory-layout/overview.ru.md)
- [Безопасные обёртки](../03-safe-abstractions/overview.ru.md)
- [Unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)

## Источники

- [std::ptr: Provenance](https://doc.rust-lang.org/std/ptr/index.html#provenance)
- [Rustonomicon: What unsafe can do](https://doc.rust-lang.org/nomicon/what-unsafe-does.html)
- [Ralf Jung: What the hardware does is not what your program does](https://www.ralfj.de/blog/2019/07/14/uninit.html)
