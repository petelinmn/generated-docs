---
title: "Упражнения: 11 · Тесты и обновление прошивки"
lang: ru
track: rust-embedded
kind: module
doc: exercises
slug: 11-testing-and-updates
part: 3
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Упражнения: 11 · Тесты и обновление прошивки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Заголовок образа

**Задача:** перед образом лежат 16 байт: метка `TEA1`, номер платы, версия, длина. Разберите их и откажите, если образ чужой, для другой платы, больше слота или не новее текущей версии.

<details>
<summary>Подсказка</summary>


`#[derive(PartialOrd)]` сравнивает поля по порядку.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "version"
version = "0.1.0"
edition = "2024"
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

#[derive(Debug, Clone, Copy, PartialEq, Eq, PartialOrd, Ord)]
pub struct Version(pub u8, pub u8, pub u16); // compared field by field

#[derive(Debug, PartialEq)]
pub enum Refusal { NotOurs, OtherBoard, TooBig, Older }

/// The header before the program: mark, board, version, length.
pub struct Header { board: u16, pub version: Version, pub length: u32 }

impl Header {
    pub fn parse(bytes: &[u8; 16]) -> Result<Self, Refusal> {
        let [b'T', b'E', b'A', b'1', b0, b1, major, minor, p0, p1, _, _, l @ ..] = *bytes else { return Err(Refusal::NotOurs) };
        Ok(Self { board: u16::from_le_bytes([b0, b1]), version: Version(major, minor, u16::from_le_bytes([p0, p1])), length: u32::from_le_bytes(l) })
    }

    pub fn check(&self, board: u16, current: Version, slot: u32) -> Result<(), Refusal> {
        if self.board != board { return Err(Refusal::OtherBoard) }
        if self.length > slot { return Err(Refusal::TooBig) }
        if self.version <= current { return Err(Refusal::Older) }
        Ok(())
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    const GOOD: [u8; 16] = [b'T', b'E', b'A', b'1', 7, 0, 1, 10, 0, 0, 0, 0, 0, 16, 0, 0];

    fn check(bytes: [u8; 16], current: Version) -> Result<(), Refusal> {
        Header::parse(&bytes)?.check(7, current, 32 * 1024)
    }

    #[test]
    fn takes_only_what_suits() {
        assert_eq!(check(GOOD, Version(1, 9, 3)), Ok(())); // 1.10 is newer than 1.9
        assert_eq!(check(GOOD, Version(1, 10, 0)), Err(Refusal::Older));
        let spoil = |n: usize| { let mut bytes = GOOD; bytes[n] ^= 0x80; check(bytes, Version(1, 0, 0)) };
        assert_eq!(spoil(0), Err(Refusal::NotOurs));
        assert_eq!(spoil(4), Err(Refusal::OtherBoard));
        assert_eq!(spoil(15), Err(Refusal::TooBig));
    }
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

Версия 1.10 новее 1.9: сравнение строк здесь ошиблось бы. Длина проверяется до чтения образа, иначе чужое число уведёт чтение за пределы Flash.


</details>

## 2. Обрыв в любой момент

**Задача:** первая версия делает пять шагов: стирает слот B, пишет образ, стирает страницу записи, пишет длину и CRC, пишет `MAGIC`. Что запустится, если питание пропадёт после каждого из них?

<details>
<summary>Подсказка</summary>


Смотрите, есть ли `MAGIC` и чья это запись.


</details>

<details>
<summary>Решение</summary>

| После шага | `MAGIC` | Запустится |
|---|---|---|
| 1, 2 | остался от прошлого обновления или его нет | см. ниже |
| 3, 4 | нет | A |
| 5 | есть | B на пробу |

Опасны шаги 1 и 2, если раньше уже было подтверждённое обновление: запись ещё говорит «B подтверждена», а слот стёрт. Спасает проверка CRC при каждом запуске: решение станет `Damaged`, и запустится A.

Надёжнее поменять порядок: сначала стереть запись, потом слот. Тогда CRC — второй рубеж, а не единственный. Кроме того, программа, работающая из B, не должна писать в B: ей нужен слот A.

</details>

## 3. План проверки

**Задача:** в контроллере изменили разбор команд UART и обработчик датчика двери. Что и где проверить перед отправкой на сто складов?

<details>
<summary>Подсказка</summary>


Идите по рисунку из базовой части слева направо.


</details>

<details>
<summary>Решение</summary>

1. **Компьютер:** тесты разбора, включая слишком длинные и оборванные строки; случайные данные через `cargo-fuzz`; защита от дребезга на подделке вывода.
2. **QEMU или чип в CI:** прерывание двери вызывает обработчик, запас стека не уменьшился, размер укладывается в слот.
3. **Стенд:** настоящая дверь, UART на рабочей скорости при включённом вентиляторе, ток во сне.
4. **Обновление:** с прошлой версии на новую, обрыв питания посреди записи, откат.
5. **Выпуск частями:** один склад на сутки, потом десять, потом остальные. Между частями смотреть число перезапусков и записи чёрного ящика.

</details>
