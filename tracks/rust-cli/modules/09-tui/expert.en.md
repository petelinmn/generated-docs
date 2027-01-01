---
title: "09 · An interface in the terminal: expert"
lang: en
track: rust-cli
kind: module
doc: expert
slug: 09-tui
part: 3
tags: [rust, cli, tui, ratatui, terminal]
versions: "Rust 1.101, ratatui 0.30, crossterm 0.29"
status: draft
updated: 2027-01-01
---

# 09 · An interface in the terminal: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Two buffers and the difference

A frame is drawn not to the terminal but to a **buffer**, a grid of cells: a symbol, colors, a style. `Terminal` has two buffers: the previous and the new one. After `draw` it compares them and sends only the changed cells:

```rust
use std::io::{self, Write};

use ratatui::{Terminal, TerminalOptions, Viewport, backend::CrosstermBackend, layout::Rect, widgets::Paragraph};

/// Counts bytes sent to the terminal.
#[derive(Default)]
struct Counter(usize);

impl Write for &mut Counter {
    fn write(&mut self, data: &[u8]) -> io::Result<usize> {
        self.0 += data.len();
        Ok(data.len())
    }

    fn flush(&mut self) -> io::Result<()> {
        Ok(())
    }
}

fn main() -> io::Result<()> {
    let mut sizes = Vec::new();
    for texts in [vec!["tea 250"], vec!["tea 250", "tea 250"], vec!["tea 250", "tea 251"]] {
        let mut counter = Counter::default();
        {
            let viewport = Viewport::Fixed(Rect::new(0, 0, 80, 24));
            let backend = CrosstermBackend::new(&mut counter);
            let mut terminal = Terminal::with_options(backend, TerminalOptions { viewport })?;
            for text in texts {
                terminal.draw(|frame| frame.render_widget(Paragraph::new(text), frame.area()))?;
            }
        }
        sizes.push(counter.0);
    }
    println!("first frame: {} bytes", sizes[0]);
    println!("the same again: +{}", sizes[1] - sizes[0]);
    println!("one digit changed: +{}", sizes[2] - sizes[0]);
    Ok(())
}
```

```text
$ shop
first frame: 49 bytes
the same again: +25
one digit changed: +32
```

A frame without changes costs only a few service bytes. Over a slow SSH this decides everything. Hence the rule: foreign output to the screen breaks the picture because the previous buffer does not have it; `terminal.clear()` fixes it.

## Your own widget

```rust
use ratatui::{
    Terminal,
    backend::TestBackend,
    buffer::Buffer,
    layout::Rect,
    style::{Color, Style},
    widgets::Widget,
};

/// Prices over time, one column per value.
struct Bars<'a>(&'a [u32]);

impl Widget for Bars<'_> {
    fn render(self, area: Rect, buf: &mut Buffer) {
        let max = self.0.iter().copied().max().unwrap_or(1).max(1);
        for (x, value) in (area.left()..area.right()).zip(self.0) {
            let height = (value * u32::from(area.height)).div_ceil(max) as u16;
            for y in area.bottom() - height..area.bottom() {
                buf[(x, y)].set_symbol("█").set_style(Style::new().fg(Color::Green));
            }
        }
    }
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let mut terminal = Terminal::new(TestBackend::new(8, 4))?;
    terminal.draw(|frame| frame.render_widget(Bars(&[1, 2, 4, 3, 0, 4]), frame.area()))?;
    print!("{}", terminal.backend());
    Ok(())
}
```

```text
"  █  █  "
"  ██ █  "
" ███ █  "
"████ █  "
```

```text
"  █  █  "
"  ██ █  "
" ███ █  "
"████ █  "
```

`Widget::render` receives an area and a buffer; going beyond the buffer is a panic, so the coordinates are taken from `area`. `StatefulWidget` also gets a mutable state. An implementation for `&Bars` instead of `Bars` allows drawing one object many times.

## The terminal after a panic

```rust
fn main() {
    ratatui::run(|terminal| {
        terminal.draw(|frame| frame.render_widget("working", frame.area())).unwrap();
        let empty: Vec<u32> = Vec::new();
        println!("{}", empty[0]);
    });
}
```

```text
$ script -qc "stty rows 5 cols 60; shop; stty -a | grep -o '.icanon'" /dev/null | sed 's/\x1b\[[?0-9;]*[a-zA-Z]//g' | tr -d '\r' | tail -n 4
thread 'main' (473) panicked at src/main.rs:5:29:
index out of bounds: the len is 0 but the index is 0
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
 icanon
```

`ratatui::run` and `ratatui::init` set a panic hook that returns the terminal first, and the message is visible on the ordinary screen. `icanon` without a minus means that the line mode is on again. The `SIGKILL` signal and `process::exit` go around this protection: the command `reset` repairs the terminal.

`Ctrl+C` in raw mode is an ordinary key, there is no signal: handle `KeyModifiers::CONTROL` and `'c'`. For `Ctrl+Z` the terminal has to be returned, `SIGTSTP` sent to yourself, and the mode turned on again after the continuation.

## Modes of the window

| `Viewport` | What it does |
|---|---|
| `Fullscreen` | the whole screen, usually the alternate one |
| `Inline(n)` | `n` lines under the prompt, the history stays |
| `Fixed(rect)` | a given rectangle |

`Inline` and `insert_before` suit installers: a log grows above, a progress bar is below.

## The structure of large programs

- **One `App` and `match`** up to a few screens.
- **Components**: every screen with its own `on_key` and `draw`, a common loop distributes events.
- **Messages** (as in Elm): a key → a message → `update(state, message)`. A session is easy to record and repeat.

Focus, open windows and the input mode are a part of the state: `enum Mode { Browse, Filter(Input), Confirm(u64) }` makes impossible combinations unrepresentable.

## Interview questions

<details>
<summary>Why is ratatui called immediate mode?</summary>


Widgets do not live between frames: the program describes the whole screen every time. In retained mode the library keeps a tree of elements.


</details>

<details>
<summary>Is it not slow to draw everything anew?</summary>


A frame is assembled in memory in fractions of a millisecond, the difference goes to the terminal.


</details>

<details>
<summary>What is raw mode?</summary>


The terminal does not wait for Enter, does not print the input and does not turn `Ctrl+C` into a signal.


</details>

<details>
<summary>Why the alternate screen?</summary>


The history of commands is in place after the exit.


</details>

<details>
<summary>How to check a TUI?</summary>


The state with ordinary tests, the look with `TestBackend`, the whole way with a pseudo-terminal.


</details>

<details>
<summary>How to update the screen without key presses?</summary>


A thread of events with a channel and a tick, or `event::poll` with a timeout.


</details>

<details>
<summary>Why does a key work twice in Windows?</summary>


The release comes too: check `KeyEventKind::Press`.


</details>

<details>
<summary>How to show a million lines?</summary>


Keep the data, build only the visible window of lines for a frame.


</details>

<details>
<summary>What to do when the window has become very small?</summary>


Show a short message; subtract sizes with `saturating_sub`.


</details>

<details>
<summary>Where to write a log?</summary>


To a file: stdout and stderr are the screen.


</details>

## Code review checklist

- `draw` does not change data and does not wait.
- The terminal is restored on an error, a panic and an exit.
- `Ctrl+C` works.
- A small window does not crash the program.
- Every action is available as an ordinary command too.
- Keys are shown on the screen.
- If stdout is not a terminal, the program says so and does not spoil a file.

## Related materials

- [06 · Output](../06-output/overview.en.md)
- [08 · Testing tools](../08-testing/overview.en.md)

## Sources

- [Ratatui: Rendering under the hood](https://ratatui.rs/concepts/rendering/under-the-hood/)
- [ratatui: Widget](https://docs.rs/ratatui/latest/ratatui/widgets/trait.Widget.html)
- [crossterm: terminal](https://docs.rs/crossterm/latest/crossterm/terminal/index.html)
