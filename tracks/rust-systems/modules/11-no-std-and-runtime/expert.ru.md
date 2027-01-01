---
title: "11 · Без стандартной библиотеки: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 11 · Без стандартной библиотеки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Что бывает до main

Для обычной программы на Linux с `std`:

1. `execve`: ядро отображает файл в память, кладёт на стек аргументы и окружение.
2. Динамический загрузчик (`ld.so`) подключает библиотеки. При статической сборке его нет.
3. `_start` → `__libc_start_main`: среда C.
4. `lang_start` из `std`: выключить `SIGPIPE`, приготовить защиту от переполнения стека, дать имя главному потоку, обернуть `main` ловушкой для паники.
5. Ваш `main`. Ответ превращается в код выхода через `Termination`.

Пункт 1 виден напрямую:

```rust
#![no_std]
#![no_main]

use core::{arch::{asm, naked_asm}, ffi::{CStr, c_char}, panic::PanicInfo};

#[unsafe(no_mangle)]
#[unsafe(naked)]
extern "C" fn _start() -> ! {
    naked_asm!("mov rdi, rsp", "and rsp, -16", "call {main}", main = sym main) // the old rsp is the argument
}

/// On the stack: the number of arguments, then pointers to them, then zero, then the environment.
unsafe extern "C" fn main(stack: *const usize) -> ! {
    // SAFETY: the kernel guarantees this form at the start.
    unsafe {
        let count = *stack;
        let arguments = stack.add(1).cast::<*const c_char>();
        for i in 1..count {
            let text = CStr::from_ptr(*arguments.add(i)).to_bytes_with_nul();
            syscall(1, 1, text.as_ptr() as usize, text.len() - 1);
            syscall(1, 1, b"\n".as_ptr() as usize, 1);
        }
        syscall(60, count - 1, 0, 0);
    }
    loop {}
}

unsafe fn syscall(number: usize, a: usize, b: usize, c: usize) {
    // SAFETY: promised by the caller.
    unsafe {
        asm!("syscall", inlateout("rax") number => _, in("rdi") a, in("rsi") b, in("rdx") c,
             lateout("rcx") _, lateout("r11") _, options(nostack));
    }
}

#[panic_handler]
fn panic(_: &PanicInfo) -> ! {
    loop {}
}
```

```bash
shop sencha 5; echo "code: $?"
```

```text
$ shop sencha 5; echo "code: $?"
sencha
5
code: 2
```

Отсюда же `std::env::args`: в Rust они не передаются в `main`, а берутся из того, что сохранила среда.

## Справочник атрибутов

| Атрибут | Что делает |
|---|---|
| `#![no_std]` | подключить `core` вместо `std` |
| `#![no_main]` | не искать `fn main` |
| `#[panic_handler]` | один на программу |
| `#[global_allocator]` | аллокатор |
| `#[unsafe(no_mangle)]` | сохранить имя |
| `#[unsafe(naked)]` | только ассемблер, без пролога; с Rust 1.88 |
| `#[unsafe(link_section = "…")]` | положить в нужную часть файла |
| `#![no_builtins]` | не заменять циклы на `memcpy` |

## Откуда берётся memcpy

Компилятор вправе превратить копирование массива в вызов `memcpy`, даже если программа его не упоминает. На целях `none` эти функции даёт `compiler_builtins`, который входит в `core`. Своя `memcpy`, написанная циклом, без `#![no_builtins]` может вызвать саму себя.

## Ассемблер

`asm!` требует описать всё, что изменится:

| Запись | Смысл |
|---|---|
| `in("rdi") a` | вход |
| `lateout("rcx") _` | испорчен |
| `inlateout("rax") n => r` | вход и выход |
| `options(nostack)` | стек не трогаем |
| `options(nomem)` | память не читаем и не пишем |

Здесь `nomem` ставить нельзя: `write` читает байты по указателю, и компилятор мог бы решить, что их ещё рано записывать. Забытый `rcx` — ошибка, которая проявится в другом месте: ядро портит его при каждом вызове.

## Подвохи

- **`x86_64-unknown-none`** собирает без SSE (`soft-float`): её задумали для ядер.
- **`-C panic=abort`** у целей `none` стоит сразу.
- **Возможности сливаются:** если хоть один crate в дереве включил `std`, она включена для всех.
- **`cargo build` для цели `none`** не проверяет dev-dependencies, им `std` можно.
- **`HashMap` нет в `alloc`** из-за случайного ключа: его берут у ОС.
- **`OnceCell`** есть в `core`, `OnceLock` — нет: ждать там некому.

## Вопросы с собеседований

<details>
<summary>Чем отличаются `core`, `alloc`, `std`?</summary>


Язык; плюс куча; плюс операционная система.


</details>

<details>
<summary>Что обязательно для программы без `std`?</summary>


Точка входа, обработчик паники, для `alloc` — аллокатор.


</details>

<details>
<summary>Почему `_start` не возвращает?</summary>


Возвращаться некуда: её никто не вызывал.


</details>

<details>
<summary>Почему в `no_std` нет `HashMap`?</summary>


Нужна случайность от ОС. Есть `hashbrown`, `BTreeMap`.


</details>

<details>
<summary>Почему возможность зовут `std`, а не `no_std`?</summary>


Возможности складываются и должны только добавлять.


</details>

<details>
<summary>Как проверить, что `std` не просочилась?</summary>


Собрать для цели `*-none-*`.


</details>

<details>
<summary>Кто вызывает `main`?</summary>


`lang_start` из `std`, его — среда C, её — `_start`.


</details>

<details>
<summary>Где лежат аргументы при запуске?</summary>


На стеке: число, указатели, ноль, окружение.


</details>

<details>
<summary>Как напечатать число без `std`?</summary>


`core::fmt::Write` для своего устройства и `write!`.


</details>

<details>
<summary>Почему программа со `std` занимает сотни килобайтов?</summary>


Паника, стек вызовов, форматирование, аллокатор.


</details>

## Чек-лист code review

- Библиотека без нужды в ОС — `no_std` с возможностью `std`.
- В CI есть сборка для цели `none`.
- Зависимости с `default-features = false`.
- Функции не просят память, если могут вернуть ссылку.
- `asm!` перечисляет все изменённые регистры.
- Паника сообщает место, прежде чем остановиться.

## Связанные материалы

- [Аллокаторы](../07-allocators/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Rust для встраиваемых систем](../../../rust-embedded/overview.ru.md)
- [Ассемблер и вызовы](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)

## Источники

- [Reference: inline assembly](https://doc.rust-lang.org/reference/inline-assembly.html)
- [syscall(2)](https://man7.org/linux/man-pages/man2/syscall.2.html)
- [rustc: *-unknown-none](https://doc.rust-lang.org/rustc/platform-support/x86_64-unknown-none.html)
