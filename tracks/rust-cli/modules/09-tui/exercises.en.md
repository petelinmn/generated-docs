---
title: "Exercises: 09 · An interface in the terminal"
lang: en
track: rust-cli
kind: module
doc: exercises
slug: 09-tui
part: 3
tags: [rust, cli, tui, ratatui, terminal]
versions: "Rust 1.101, ratatui 0.30, crossterm 0.29"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · An interface in the terminal

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Tabs in a circle

**Task:** three tabs are switched in a circle with Tab and Shift+Tab.

<details>
<summary>Hint</summary>


`as usize` and the remainder of a division; add the length for a step back.


</details>

<details>
<summary>Solution</summary>


```rust
#[derive(Debug, Default, Clone, Copy, PartialEq)]
enum Tab {
    #[default]
    Products,
    Orders,
    Clients,
}

impl Tab {
    const ALL: [Tab; 3] = [Tab::Products, Tab::Orders, Tab::Clients];

    fn next(self) -> Self {
        Self::ALL[(self as usize + 1) % Self::ALL.len()]
    }

    fn previous(self) -> Self {
        Self::ALL[(self as usize + Self::ALL.len() - 1) % Self::ALL.len()]
    }
}

fn main() {
    let tab = Tab::default();
    println!("{:?} {:?} {:?}", tab.next(), tab.previous(), tab.next().next().next());
}
```

```text
Orders Clients Products
```

```text
Orders Clients Products
```


</details>

## 2. A filter and the selected line

**Task:** while a filter is typed, the list narrows, but the selected product stays selected if it is visible.

<details>
<summary>Hint</summary>


Keep the number of the product, not of the line; the visible ones are a list of numbers.


</details>

<details>
<summary>Solution</summary>


```rust
fn visible(products: &[&str], filter: &str) -> Vec<usize> {
    let filter = filter.to_lowercase();
    (0..products.len()).filter(|i| products[*i].to_lowercase().contains(&filter)).collect()
}

/// Keeps the selection on the same product if it is still visible.
fn keep(old: Option<usize>, visible: &[usize]) -> Option<usize> {
    old.and_then(|product| visible.iter().position(|i| *i == product)).or((!visible.is_empty()).then_some(0))
}

fn main() {
    let products = ["Black tea", "Cup", "Green tea", "Teapot"];
    let shown = visible(&products, "tea");
    println!("{shown:?}");
    println!("{:?}", keep(Some(2), &shown)); // Green tea is the second row now
    println!("{:?}", keep(Some(1), &shown)); // Cup is hidden
    println!("{:?}", keep(Some(1), &visible(&products, "sofa")));
}
```

```text
[0, 2, 3]
Some(1)
Some(0)
None
```

```text
[0, 2, 3]
Some(1)
Some(0)
None
```


</details>

## 3. A confirmation window

**Task:** draw a window in the center over the list.

<details>
<summary>Hint</summary>


`Flex::Center` and the `Clear` widget, which erases an area.


</details>

<details>
<summary>Solution</summary>


```rust
use ratatui::{
    Terminal,
    backend::TestBackend,
    layout::{Constraint, Flex, Layout, Rect},
    widgets::{Block, Clear, Paragraph},
};

fn center(area: Rect, width: u16, height: u16) -> Rect {
    let [row] = area.layout(&Layout::vertical([Constraint::Length(height)]).flex(Flex::Center));
    let [cell] = row.layout(&Layout::horizontal([Constraint::Length(width)]).flex(Flex::Center));
    cell
}

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let mut terminal = Terminal::new(TestBackend::new(32, 7))?;
    terminal.draw(|frame| {
        let background = ["tea teapot cup lamp tea teapot cu"; 7].join("\n");
        frame.render_widget(Paragraph::new(background), frame.area());
        let area = center(frame.area(), 20, 3);
        frame.render_widget(Clear, area);
        frame.render_widget(Paragraph::new("y / n").centered().block(Block::bordered().title("Delete tea?")), area);
    })?;
    print!("{}", terminal.backend());
    Ok(())
}
```

```text
"tea teapot cup lamp tea teapot c"
"tea teapot cup lamp tea teapot c"
"tea te┌Delete tea?───────┐apot c"
"tea te│       y / n      │apot c"
"tea te└──────────────────┘apot c"
"tea teapot cup lamp tea teapot c"
"tea teapot cup lamp tea teapot c"
```

```text
"tea teapot cup lamp tea teapot c"
"tea teapot cup lamp tea teapot c"
"tea te┌Delete tea?───────┐apot c"
"tea te│       y / n      │apot c"
"tea te└──────────────────┘apot c"
"tea teapot cup lamp tea teapot c"
"tea teapot cup lamp tea teapot c"
```


</details>

## 4. A small terminal

**Task:** if the window is smaller than 20×3, show "too small" instead of a broken layout.

<details>
<summary>Hint</summary>


`frame.area()` is known on every frame.


</details>

<details>
<summary>Solution</summary>


```rust
use ratatui::{Terminal, backend::TestBackend, widgets::Paragraph};

fn main() -> Result<(), Box<dyn std::error::Error>> {
    for (width, height) in [(40, 4), (12, 2)] {
        let mut terminal = Terminal::new(TestBackend::new(width, height))?;
        terminal.draw(|frame| {
            let area = frame.area();
            let text = if area.width < 20 || area.height < 3 {
                "too small".to_string()
            } else {
                format!("{}x{}: the whole interface", area.width, area.height)
            };
            frame.render_widget(Paragraph::new(text), area);
        })?;
        print!("{}", terminal.backend());
    }
    Ok(())
}
```

```text
"40x4: the whole interface               "
"                                        "
"                                        "
"                                        "
"too small   "
"            "
```

```text
"40x4: the whole interface               "
"                                        "
"                                        "
"                                        "
"too small   "
"            "
```


</details>
