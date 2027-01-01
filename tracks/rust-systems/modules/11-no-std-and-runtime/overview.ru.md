---
title: "11 · Без стандартной библиотеки"
lang: ru
track: rust-systems
kind: module
doc: overview
slug: 11-no-std-and-runtime
part: 3
levels: [1, 2, 3, 4]
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 11 · Без стандартной библиотеки

🌐 **Русский** · [English](overview.en.md)

> Убрали `std` — остались язык, `core` и пустота. Вывод, память, запуск и даже паника становятся вашей заботой.

## Коротко

Модуль показывает, что стандартная библиотека делает за программу, и учит писать код, который работает и на сервере, и на весах с 64 КБ памяти.

## Ключевые идеи

- `core` — язык без ОС, `alloc` — плюс куча, `std` — плюс ОС.
- Библиотеку стоит делать `no_std`, если ей не нужны файлы и сеть.
- Программе без `std` нужны точка входа и обработчик паники.
- Запуск программы — это код до `main`.

## Минимальный пример

Программа для Linux без единой библиотеки:

```rust
#![no_std] // there is no standard library
#![no_main] // and the ordinary start either

use core::{arch::{asm, naked_asm}, panic::PanicInfo};

/// The first instruction of the program. The kernel leaves the arguments on the stack.
#[unsafe(no_mangle)]
#[unsafe(naked)]
extern "C" fn _start() -> ! {
    naked_asm!(
        "and rsp, -16", // the calling convention needs an aligned stack
        "call {main}",
        main = sym main,
    )
}

extern "C" fn main() -> ! {
    write(1, b"no library at all\n");
    exit(0)
}

fn write(fd: usize, bytes: &[u8]) -> isize {
    syscall(1, fd, bytes.as_ptr() as usize, bytes.len())
}

fn exit(code: usize) -> ! {
    syscall(60, code, 0, 0);
    loop {}
}

fn syscall(number: usize, a: usize, b: usize, c: usize) -> isize {
    let result;
    // SAFETY: only `write` of a live slice and `exit` are called; the kernel changes rcx and r11.
    unsafe {
        asm!("syscall", inlateout("rax") number => result, in("rdi") a, in("rsi") b, in("rdx") c,
             lateout("rcx") _, lateout("r11") _, options(nostack));
    }
    result
}

#[panic_handler]
fn panic(_: &PanicInfo) -> ! {
    exit(101)
}
```

```text
no library at all
```

## Когда применять и когда нет

| Случай | Нужно ли |
|---|---|
| контроллер, ядро, загрузчик | да |
| библиотека разбора, криптография | да: пригодится всем |
| WebAssembly | часто полезно для размера |
| обычная программа | нет |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | core, alloc и std; библиотека для любого устройства |
| [2. Продвинутая теория](advanced.ru.md) | программа без std: точка входа, паника, память |
| [3. Экспертная теория](expert.ru.md) | что бывает до main, размер файла, аргументы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-systems 11-no-std-and-runtime level 5` |
| 6. Тесты | пока не создан — `/learn rust-systems 11-no-std-and-runtime level 6` |

## Связанные материалы

- [Аллокаторы](../07-allocators/overview.ru.md)
- [Системные вызовы](../08-os-interfaces/overview.ru.md)
- [Rust для встраиваемых систем](../../../rust-embedded/overview.ru.md)
- [Ассемблер и вызовы](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)
- [01 · Программа без операционной системы (Rust embedded)](../../../rust-embedded/modules/01-no-std/overview.ru.md)
