---
title: "09 · Интерфейс в терминале"
lang: ru
track: rust-cli
kind: module
doc: overview
slug: 09-tui
part: 3
levels: [1, 2, 3, 4]
tags: [rust, cli, tui, ratatui, terminal]
versions: "Rust 1.101, ratatui 0.30, crossterm 0.29"
status: draft
updated: 2027-01-01
---

# 09 · Интерфейс в терминале

🌐 **Русский** · [English](overview.en.md)

> Экран целиком рисуется заново из состояния при каждом событии; ratatui отправляет терминалу только разницу.

## Коротко

Модуль о программах, которые занимают весь терминал и отвечают на клавиши: как рисовать кадр, где хранить состояние и как всё это проверить без экрана.

## Ключевые идеи

- Цикл: нарисовать → дождаться события → изменить состояние.
- Виджет создаётся заново на каждый кадр, состояние живёт в вашей структуре.
- `ratatui::run` включает режим экрана и возвращает терминал в порядок.
- Изменение состояния отделено от рисования — поэтому его легко проверить.
- `TestBackend` рисует в память: экран сравнивают как текст.

## Минимальный пример

```rust
use crossterm::event::{self, KeyCode};
use ratatui::{
    style::{Modifier, Style},
    widgets::{Block, List, ListState},
};

fn main() -> std::io::Result<()> {
    let products = ["tea", "cup", "lamp"];
    let mut state = ListState::default().with_selected(Some(0));

    let chosen = ratatui::run(|terminal| loop {
        terminal.draw(|frame| {
            let list = List::new(products)
                .block(Block::bordered().title("Products"))
                .highlight_style(Style::new().add_modifier(Modifier::REVERSED))
                .highlight_symbol("> ");
            frame.render_stateful_widget(list, frame.area(), &mut state);
        })?;
        if let Some(key) = event::read()?.as_key_press_event() {
            match key.code {
                KeyCode::Down => state.select_next(),
                KeyCode::Up => state.select_previous(),
                KeyCode::Enter => break std::io::Result::Ok(state.selected()),
                KeyCode::Esc | KeyCode::Char('q') => break Ok(None),
                _ => {}
            }
        }
    })?;

    match chosen {
        Some(index) => println!("chosen: {}", products[index]),
        None => println!("nothing chosen"),
    }
    Ok(())
}
```

Стрелка вниз и Enter:

```text
$ (sleep 0.3; printf '\033[B'; sleep 0.1; printf '\r') | script -qc "stty rows 8 cols 30; shop" /dev/null | tail -n 1 | sed 's/.*\x1b\[?25h//' | tr -d '\r'
chosen: cup
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| просмотр и выбор из живых данных | ratatui |
| один вопрос: да/нет, выбор из списка | `dialoguer`, `inquire` |
| скрипты, CI | обычные аргументы |
| картинки, мышь, обычные пользователи | графическая или веб-программа |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | кадр, события, состояние, список с выбором |
| [2. Продвинутая теория](advanced.ru.md) | разметка, ввод текста, фоновые задачи, проверка экрана |
| [3. Экспертная теория](expert.ru.md) | устройство отрисовки, свой виджет, восстановление терминала, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-cli 09-tui level 5` |
| 6. Тесты | пока не создан — `/learn rust-cli 09-tui level 6` |

## Связанные материалы

- [06 · Вывод](../06-output/overview.ru.md)
- [08 · Тестирование утилит](../08-testing/overview.ru.md)
