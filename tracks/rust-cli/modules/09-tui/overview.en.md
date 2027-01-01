---
title: "09 · An interface in the terminal"
lang: en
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

# 09 · An interface in the terminal

🌐 [Русский](overview.ru.md) · **English**

> The whole screen is drawn anew from the state on every event; ratatui sends the terminal only the difference.

## In brief

The module is about programs that take the whole terminal and answer keys: how to draw a frame, where to keep state and how to check all of it without a screen.

## Key ideas

- The loop: draw → wait for an event → change the state.
- A widget is created anew for every frame, the state lives in your struct.
- `ratatui::run` turns on the screen mode and puts the terminal back in order.
- Changing the state is separate from drawing, so it is easy to check.
- `TestBackend` draws into memory: the screen is compared as text.

## Minimal example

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

The down arrow and Enter:

```text
$ (sleep 0.3; printf '\033[B'; sleep 0.1; printf '\r') | script -qc "stty rows 8 cols 30; shop" /dev/null | tail -n 1 | sed 's/.*\x1b\[?25h//' | tr -d '\r'
chosen: cup
```

## When to use it and when not

| Task | Choice |
|---|---|
| viewing and choosing from live data | ratatui |
| one question: yes/no, a choice from a list | `dialoguer`, `inquire` |
| scripts, CI | ordinary arguments |
| pictures, a mouse, ordinary users | a graphical or web program |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a frame, events, state, a list with selection |
| [2. Advanced](advanced.en.md) | layout, text input, background tasks, checking the screen |
| [3. Expert](expert.en.md) | how drawing works, your own widget, restoring the terminal, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-cli 09-tui level 5` |
| 6. Tests | not created yet — `/learn rust-cli 09-tui level 6` |

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [08 · Testing tools](../08-testing/overview.en.md)
