---
title: "07 · Процессы и сигналы"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 07-processes-and-signals
part: 2
levels: [1, 2, 3, 4]
tags: [rust, cli, processes, signals, temporary-files]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# 07 · Процессы и сигналы

🌐 **Русский** · [English](overview.en.md)

> Чужие программы — тоже функции: аргументы на входе, вывод и код на выходе. Только они могут зависнуть, а вас могут прервать.

## Коротко

Модуль о запуске программ из утилиты и о том, как достойно завершиться по `Ctrl+C`, не оставив половину файла.

## Ключевые идеи

- `Command` передаёт аргументы списком: оболочка не участвует, кавычки не нужны.
- `output()` собирает вывод, `status()` пропускает его на экран, `spawn()` не ждёт.
- Код возврата проверяют всегда: `Ok` означает только «запустилось».
- `Ctrl+C` — сигнал; обработчик ставит флаг, работу завершает основной код.
- Временные файлы удаляет `tempfile`, если дать деструкторам сработать.

## Минимальный пример

```rust
use std::process::Command;

use anyhow::{Context, Result, bail};

fn version(program: &str) -> Result<String> {
    let output = Command::new(program)
        .arg("--version")
        .output()
        .with_context(|| format!("cannot start {program}: is it installed?"))?;
    if !output.status.success() {
        bail!("{program}: {}", output.status);
    }
    let text = String::from_utf8_lossy(&output.stdout);
    Ok(text.lines().next().unwrap_or_default().to_string())
}

fn main() {
    for program in ["sort", "no-such-program"] {
        match version(program) {
            Ok(line) => println!("{line}"),
            Err(error) => eprintln!("shop: {error:#}"),
        }
    }
}
```

```text
$ shop
sort (GNU coreutils) 9.4
shop: cannot start no-such-program: is it installed?: No such file or directory (os error 2)
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| готовая программа делает сложное (git, ffmpeg) | `Command` |
| мелочь вроде `cp`, `grep` | средства Rust: без процесса и переносимо |
| десятки процессов с сетью и тайм-аутами | `tokio::process` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск программ, их вывод и код, Ctrl+C, временные файлы |
| [2. Продвинутая теория](advanced.ru.md) | конвейеры, взаимная блокировка, тайм-аут, параллельный запуск |
| [3. Экспертная теория](expert.ru.md) | группы процессов, exec, Windows, безопасность, ревью, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 07-processes-and-signals level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 07-processes-and-signals level 6` |

## Связанные материалы

- [03 · Файлы и потоки](../03-files-and-streams/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
