---
title: "09 · An interface in the terminal: advanced"
lang: en
track: rust-cli
kind: module
doc: advanced
slug: 09-tui
part: 3
tags: [rust, cli, tui, ratatui, terminal]
versions: "Rust 1.101, ratatui 0.30, crossterm 0.29"
status: draft
updated: 2027-01-01
---

# 09 · An interface in the terminal: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Layout

```rust
use ratatui::{
    Terminal,
    backend::TestBackend,
    layout::{Constraint, Layout},
    widgets::{Block, Gauge, Paragraph, Row, Table, Wrap},
};

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let mut terminal = Terminal::new(TestBackend::new(48, 9))?;
    terminal.draw(|frame| {
        let rows = Layout::vertical([Constraint::Fill(1), Constraint::Length(3)]);
        let [top, bottom] = frame.area().layout(&rows);
        let columns = Layout::horizontal([Constraint::Percentage(60), Constraint::Min(10)]);
        let [left, right] = top.layout(&columns);

        let table = Table::new(
            [Row::new(["tea", "2.50"]), Row::new(["lamp", "19.99"])],
            [Constraint::Fill(1), Constraint::Length(6)],
        )
        .header(Row::new(["name", "price"]))
        .block(Block::bordered().title("Products"));
        frame.render_widget(table, left);

        let text = Paragraph::new("Black tea from India").wrap(Wrap { trim: true });
        frame.render_widget(text.block(Block::bordered().title("About")), right);
        frame.render_widget(Gauge::default().percent(40).block(Block::bordered().title("Sync")), bottom);
    })?;
    print!("{}", terminal.backend());
    Ok(())
}
```

```text
"┌Products───────────────────┐┌About────────────┐"
"│name                 price ││Black tea from   │"
"│tea                  2.50  ││India            │"
"│lamp                 19.99 ││                 │"
"│                           ││                 │"
"└───────────────────────────┘└─────────────────┘"
"┌Sync──────────────────────────────────────────┐"
"│██████████████████   40%                      │"
"└──────────────────────────────────────────────┘"
```

```text
"┌Products───────────────────┐┌About────────────┐"
"│name                 price ││Black tea from   │"
"│tea                  2.50  ││India            │"
"│lamp                 19.99 ││                 │"
"│                           ││                 │"
"└───────────────────────────┘└─────────────────┘"
"┌Sync──────────────────────────────────────────┐"
"│██████████████████   40%                      │"
"└──────────────────────────────────────────────┘"
```

| Constraint | Meaning |
|---|---|
| `Length(n)` | exactly `n` |
| `Min(n)`, `Max(n)` | not less, not more |
| `Percentage(p)`, `Ratio(a, b)` | a share |
| `Fill(w)` | the rest divided by weights |

When there is not enough space, the solver breaks the less important constraints: `Length` and `Min` are more important than `Fill`.

## Text input

Raw mode means that the input line has to be written by yourself too: insertion, erasing, a cursor.

```rust
#[derive(Default, Debug)]
struct Input {
    text: String,
    cursor: usize, // in bytes, always on a character border
}

impl Input {
    fn insert(&mut self, c: char) {
        self.text.insert(self.cursor, c);
        self.cursor += c.len_utf8();
    }

    fn left(&mut self) {
        if let Some(c) = self.text[..self.cursor].chars().next_back() {
            self.cursor -= c.len_utf8();
        }
    }

    fn backspace(&mut self) {
        if let Some(c) = self.text[..self.cursor].chars().next_back() {
            self.cursor -= c.len_utf8();
            self.text.remove(self.cursor);
        }
    }

    fn column(&self) -> usize {
        unicode_width::UnicodeWidthStr::width(&self.text[..self.cursor])
    }
}

fn main() {
    let mut input = Input::default();
    "чаи".chars().for_each(|c| input.insert(c));
    input.backspace();
    input.insert('й');
    input.left();
    println!("{input:?}, column {}", input.column());
}
```

```text
$ shop
Input { text: "чай", cursor: 4 }, column 2
```

The cursor is kept in bytes, moves by a whole character and is put on the screen by the number of columns: `frame.set_cursor_position((x + column, y))`. Ready fields are the crates `tui-input`, `tui-textarea`.

## Background work

`event::read()` waits for a key, and all that time the screen is not updated. If data arrives by itself, all the sources are gathered into one channel:

```rust
use std::{sync::mpsc, thread, time::Duration};

#[derive(Debug)]
enum Event {
    Key(char),
    Loaded(Vec<&'static str>),
    Tick,
}

fn main() {
    let (tx, rx) = mpsc::channel();

    let keys = tx.clone();
    thread::spawn(move || {
        for (pause, key) in [(50, 'j'), (100, 'q')] {
            thread::sleep(Duration::from_millis(pause)); // event::read() in a real program
            let _ = keys.send(Event::Key(key));
        }
    });
    thread::spawn(move || {
        thread::sleep(Duration::from_millis(80)); // a slow request
        let _ = tx.send(Event::Loaded(vec!["tea", "cup"]));
    });

    loop {
        let event = rx.recv_timeout(Duration::from_millis(60)).unwrap_or(Event::Tick);
        println!("{event:?}");
        if let Event::Loaded(products) = &event {
            println!("  now {} products", products.len());
        }
        if matches!(event, Event::Key('q')) {
            break;
        }
    }
}
```

```text
Key('j')
Loaded(["tea", "cup"])
  now 2 products
Tick
Key('q')
```

```text
Key('j')
Loaded(["tea", "cup"])
  now 2 products
Tick
Key('q')
```

Keys are read by a separate thread, loading is done by another, and only the main one changes the state, so no locks are needed. `recv_timeout` gives a "tick" for a clock and animation. Simpler, without threads: `event::poll(Duration)` waits for a key no longer than the given time.

## Redrawing with a purpose

Draw after an event, not in an endless loop: otherwise a core is 100% busy. If events come in a bunch (scrolling), handle all the accumulated ones first, then draw one frame.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a network request in the event loop | a frozen screen | a thread and a channel |
| `Terminal::clear` before every frame | flicker | not needed: the difference is erased |
| a list of a million `ListItem` | a slow frame | build only the visible lines |
| colors only for a dark background | unreadable on a light one | the basic 16 colors, `Modifier` |

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [08 · Testing tools](../08-testing/overview.en.md)

## Sources

- [Ratatui: Layout](https://ratatui.rs/concepts/layout/)
- [Ratatui: Event handling](https://ratatui.rs/concepts/event-handling/)
- [ratatui: Constraint](https://docs.rs/ratatui/latest/ratatui/layout/enum.Constraint.html)
