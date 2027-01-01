---
title: "06 · Вывод"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 06-output
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, terminal, colors, json, progress]
versions: "Rust 1.101, anstream 1, indicatif 0.18"
status: draft
updated: 2027-01-01
---

# 06 · Вывод

🌐 **Русский** · [English](overview.en.md)

> У вывода два читателя: человек у экрана и программа за конвейером. Каждому — своё.

## Коротко

Модуль о том, что печатать: выравнивание и цвет для человека, устойчивый формат для скрипта, прогресс, который ничего не портит.

## Ключевые идеи

- `is_terminal()` отвечает, кто читает: экран или программа.
- Цвет — только на экран, с уважением к `NO_COLOR`.
- Скриптам — JSON или поля через табуляцию, и это публичный интерфейс.
- Прогресс и сообщения — в stderr.
- Ширина слова на экране не равна числу байтов и символов.

## Минимальный пример

```rust
use std::io::{self, IsTerminal, Write};

fn main() -> io::Result<()> {
    let products = [("tea", 250), ("teapot", 4000)];
    let mut out = io::stdout().lock();
    let person = out.is_terminal();
    for (name, price) in products {
        if person {
            writeln!(out, "{name:<10}{:>8.2} EUR", f64::from(price) / 100.0)?;
        } else {
            writeln!(out, "{name}\t{price}")?;
        }
    }
    Ok(())
}
```

```text
$ script -qc shop /dev/null | tr -d '\r'
tea           2.50 EUR
teapot       40.00 EUR
$ shop | cat
tea	250
teapot	4000
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| показать список человеку | выравнивание, таблица |
| передать данные дальше | JSON, JSON Lines, TSV |
| долгая работа | полоса прогресса |
| постоянно меняющийся экран | [интерфейс в терминале](../09-tui/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вывод для человека и для скрипта, цвет, таблица, JSON |
| [2. Продвинутая теория](advanced.ru.md) | прогресс, ширина текста, постраничный вывод, журнал |
| [3. Экспертная теория](expert.ru.md) | управляющие коды, безопасность, переносимость, потоки, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 06-output level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 06-output level 6` |

## Связанные материалы

- [01 · Первая утилита](../01-first-tool/overview.ru.md)
- [09 · Интерфейс в терминале](../09-tui/overview.ru.md)
