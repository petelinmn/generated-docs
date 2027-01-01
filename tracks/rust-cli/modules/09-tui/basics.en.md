---
title: "09 · An interface in the terminal: basics"
lang: en
track: rust-cli
kind: module
doc: basics
slug: 09-tui
part: 3
tags: [rust, cli, tui, ratatui, terminal]
versions: "Rust 1.101, ratatui 0.30, crossterm 0.29"
status: draft
updated: 2027-01-01
---

# 09 · An interface in the terminal: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [output and the terminal](../06-output/overview.en.md), enums and `match` · **Time:** ~1 h

## What this module is about

A manager looks through the catalog: scroll, find, delete. Running `shop list`, then `shop remove 17` and `shop list` again is tiresome. A screen that is walked with arrows is needed. After the module the reader can:

- draw a frame from widgets;
- handle keys;
- keep state apart from the picture.

## The model: a cartoon

An animator does not move a drawn hero across the sheet, they draw a **new frame** as a whole by the script. The script is the **state** of the program: the list of products and the number of the chosen one. A frame is always drawn by it from beginning to end. A key is pressed, the script changes, the next frame is drawn. There is never a need to ask "what is on the screen now?".

```mermaid
flowchart LR
  S["state"] -->|draw| F["frame"]
  F --> T["terminal"]
  T -->|"a key"| E["event"]
  E -->|"on_key"| S
```

Such programs are called a **TUI** (text user interface). The `ratatui` crate draws, `crossterm` reads keys.

## The first screen

In the example from the overview:

- `ratatui::run` prepares the terminal: the **alternate screen** (not to spoil the history of commands) and **raw mode**, in which keys come at once, without Enter and without being printed on the screen. At the end it returns everything.
- `terminal.draw` calls a closure with a `Frame`, a sheet for drawing.
- A **widget** (`List`, `Block`) is a description of what to draw. It is created anew every time, this is cheap.
- `ListState` is the state of the list: what is selected and how far it is scrolled. It lives outside the loop.
- `as_key_press_event` picks only presses: releases come too in Windows.

The answer is printed after `run`, on the ordinary screen: it can be passed on.

## State apart from the picture

When there are more keys, the program is divided into two functions:

```rust
use crossterm::event::KeyCode;
use ratatui::{
    Frame,
    style::{Style, Stylize},
    text::Line,
    widgets::{Block, List, ListState, Paragraph},
};

struct App {
    products: Vec<(String, u32)>,
    list: ListState,
    quit: bool,
}

impl App {
    fn new(products: Vec<(String, u32)>) -> Self {
        Self { products, list: ListState::default().with_selected(Some(0)), quit: false }
    }

    /// What changes: no terminal here.
    fn on_key(&mut self, key: KeyCode) {
        match key {
            KeyCode::Down | KeyCode::Char('j') => self.list.select_next(),
            KeyCode::Up | KeyCode::Char('k') => self.list.select_previous(),
            KeyCode::Char('d') => {
                if let Some(index) = self.list.selected().filter(|i| *i < self.products.len()) {
                    self.products.remove(index);
                }
            }
            KeyCode::Char('q') | KeyCode::Esc => self.quit = true,
            _ => {}
        }
    }

    /// What is visible: nothing changes here.
    fn draw(&mut self, frame: &mut Frame) {
        let [main, help] = frame.area().layout(&ratatui::layout::Layout::vertical([
            ratatui::layout::Constraint::Fill(1),
            ratatui::layout::Constraint::Length(1),
        ]));
        let rows = self.products.iter().map(|(name, price)| Line::from(format!("{name:<8}{price:>6}")));
        let list = List::new(rows)
            .block(Block::bordered().title(format!("Products: {}", self.products.len())))
            .highlight_symbol("> ")
            .highlight_style(Style::new().reversed());
        frame.render_stateful_widget(list, main, &mut self.list);
        frame.render_widget(Paragraph::new("↑↓ select  d delete  q quit").dim(), help);
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use ratatui::{Terminal, backend::TestBackend};

    fn app() -> App {
        App::new(vec![("tea".into(), 250), ("cup".into(), 700), ("lamp".into(), 1999)])
    }

    #[test]
    fn deletes_the_selected_product() {
        let mut app = app();
        app.on_key(KeyCode::Down);
        app.on_key(KeyCode::Char('d'));
        let names: Vec<&str> = app.products.iter().map(|p| p.0.as_str()).collect();
        assert_eq!(names, ["tea", "lamp"]);
    }

    #[test]
    fn draws_the_list() {
        let mut terminal = Terminal::new(TestBackend::new(28, 6)).unwrap();
        let mut app = app();
        app.on_key(KeyCode::Down);
        terminal.draw(|frame| app.draw(frame)).unwrap();
        println!("{}", terminal.backend());
    }
}

fn main() -> std::io::Result<()> {
    let mut app = App::new(vec![("tea".into(), 250), ("cup".into(), 700)]);
    ratatui::run(|terminal| {
        while !app.quit {
            terminal.draw(|frame| app.draw(frame))?;
            if let Some(key) = crossterm::event::read()?.as_key_press_event() {
                app.on_key(key.code);
            }
        }
        Ok(())
    })
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`on_key` changes the state and knows nothing of the terminal; `draw` reads the state and decides nothing. Tests call them without a screen. This is what is drawn on a 28×6 screen after one down arrow:

```text
"┌Products: 3───────────────┐"
"│  tea        250          │"
"│> cup        700          │"
"│  lamp      1999          │"
"└──────────────────────────┘"
"↑↓ select  d delete  q quit "
```

`TestBackend` keeps the screen as strings in quotes. The number of the selected item may end up past the end of the list after a deletion, so there is a `filter` in `on_key`, and `List` itself corrects the number when drawing.

`Layout::vertical` divides the area: one line at the bottom (`Length(1)`), the rest to the list (`Fill(1)`).

## When to use it

**Suitable:** viewing logs, a status panel, a choice out of hundreds of lines, work over SSH.

**Not suitable, take something else:**

- the question "really delete?" → `dialoguer::Confirm`;
- a result for a script → ordinary [output](../06-output/overview.en.md); a TUI has to be an addition to commands, not the only way;
- a percentage of completion → [`indicatif`](../06-output/advanced.en.md).

| | ratatui | dialoguer, inquire | cursive |
|---|---|---|---|
| Approach | you draw the frame | ready questions | ready windows and handlers |
| The event loop | yours | inside | inside |
| Checking the screen | `TestBackend` | hard | yes |
| For what | panels, your own screens | one or two questions | forms and menus |

## Try it yourself

<details>
<summary>Add the key `g` to `on_key` that selects the first product. Which method is needed?</summary>


`self.list.select_first()`; for the end it is `select_last()`.


</details>

<details>
<summary>Remove `as_key_press_event` and handle any key event. What changes in Windows?</summary>


Every press works twice: on the press and on the release.


</details>

<details>
<summary>Print something with `println!` inside the loop. What do you see?</summary>


The text lies over the frame and spoils it: ratatui does not know about it. Write to a file or to a status line.


</details>

## Beginner mistakes

- ❌ Keeping widgets in a struct → ✅ keep data, build widgets in `draw`.
- ❌ Long work in `on_key` → ✅ a thread: while it runs, the screen is dead ([advanced](advanced.en.md)).
- ❌ `println!` and `eprintln!` in the screen mode → ✅ a log to a file.
- ❌ Leaving through `process::exit` → ✅ `break`: otherwise the terminal stays in raw mode.

## Summary

- A frame is a function of the state and is drawn as a whole.
- Events change the state, drawing only reads it.
- `ratatui::run` puts the terminal in order, `TestBackend` replaces it in tests.

**Next:** the catalog has grown to millions of lines, and the tool has become thoughtful. Where the time goes is in [module 10](../10-performance/overview.en.md).

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [08 · Testing tools](../08-testing/overview.en.md)

## Sources

- [Ratatui: Concepts](https://ratatui.rs/concepts/)
- [ratatui::run](https://docs.rs/ratatui/latest/ratatui/fn.run.html)
- [crossterm: event](https://docs.rs/crossterm/latest/crossterm/event/index.html)
