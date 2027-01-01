---
title: "09 · Интерфейс в терминале: экспертная теория"
lang: ru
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

# 09 · Интерфейс в терминале: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Два буфера и разница

Кадр рисуется не в терминал, а в **буфер** — сетку ячеек: символ, цвета, начертание. У `Terminal` два буфера: прошлый и новый. После `draw` он сравнивает их и отправляет только изменившиеся ячейки:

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

Кадр без изменений стоит лишь несколько служебных байтов. По медленному SSH это решает всё. Отсюда же правило: посторонний вывод на экран ломает картину, потому что в прошлом буфере его нет; исправляет `terminal.clear()`.

## Свой виджет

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

`Widget::render` получает область и буфер; выход за пределы буфера — паника, поэтому координаты берут из `area`. `StatefulWidget` получает ещё и изменяемое состояние. Реализация для `&Bars` вместо `Bars` позволит рисовать один объект много раз.

## Терминал после паники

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

`ratatui::run` и `ratatui::init` ставят обработчик паники, который сначала возвращает терминал, и сообщение видно на обычном экране. `icanon` без минуса — построчный режим снова включён. Сигнал `SIGKILL` и `process::exit` обходят эту защиту: терминал чинит команда `reset`.

`Ctrl+C` в сыром режиме — обычная клавиша, сигнала нет: обработайте `KeyModifiers::CONTROL` и `'c'`. Для `Ctrl+Z` нужно вернуть терминал, послать себе `SIGTSTP` и после продолжения включить режим снова.

## Режимы окна

| `Viewport` | Что делает |
|---|---|
| `Fullscreen` | весь экран, обычно альтернативный |
| `Inline(n)` | `n` строк под приглашением, история остаётся |
| `Fixed(rect)` | заданный прямоугольник |

`Inline` и `insert_before` подходят установщикам: сверху растёт журнал, внизу полоса прогресса.

## Устройство больших программ

- **Один `App` и `match`** — до нескольких экранов.
- **Компоненты**: каждый экран со своими `on_key` и `draw`, общий цикл раздаёт события.
- **Сообщения** (как в Elm): клавиша → сообщение → `update(state, message)`. Легко записать и повторить сеанс.

Фокус, открытые окна и режим ввода — часть состояния: `enum Mode { Browse, Filter(Input), Confirm(u64) }` делает невозможные сочетания непредставимыми.

## Вопросы с собеседований

<details>
<summary>Почему ratatui называют immediate mode?</summary>


Виджеты не живут между кадрами: программа каждый раз описывает весь экран. В retained mode библиотека хранит дерево элементов.


</details>

<details>
<summary>Не медленно ли рисовать всё заново?</summary>


Кадр собирается в памяти за доли миллисекунды, в терминал уходит разница.


</details>

<details>
<summary>Что такое сырой режим?</summary>


Терминал не ждёт Enter, не печатает ввод и не превращает `Ctrl+C` в сигнал.


</details>

<details>
<summary>Зачем альтернативный экран?</summary>


После выхода история команд на месте.


</details>

<details>
<summary>Как проверить TUI?</summary>


Состояние — обычными тестами, вид — `TestBackend`, весь путь — псевдотерминалом.


</details>

<details>
<summary>Как обновлять экран без нажатий?</summary>


Поток событий с каналом и тиком или `event::poll` с тайм-аутом.


</details>

<details>
<summary>Почему клавиша срабатывает дважды в Windows?</summary>


Приходит и отпускание: проверяйте `KeyEventKind::Press`.


</details>

<details>
<summary>Как показать миллион строк?</summary>


Хранить данные, на кадр строить только видимое окно строк.


</details>

<details>
<summary>Что делать, когда окно стало очень маленьким?</summary>


Показать короткое сообщение; размеры вычитать с `saturating_sub`.


</details>

<details>
<summary>Куда писать журнал?</summary>


В файл: stdout и stderr — это экран.


</details>

## Чек-лист code review

- `draw` не меняет данные и не ждёт.
- Терминал восстанавливается при ошибке, панике и выходе.
- `Ctrl+C` работает.
- Маленькое окно не роняет программу.
- Каждое действие доступно и обычной командой.
- Клавиши показаны на экране.
- Если stdout не терминал, программа говорит об этом, а не портит файл.

## Связанные материалы

- [06 · Вывод](../06-output/overview.ru.md)
- [08 · Тестирование утилит](../08-testing/overview.ru.md)

## Источники

- [Ratatui: Rendering under the hood](https://ratatui.rs/concepts/rendering/under-the-hood/)
- [ratatui: Widget](https://docs.rs/ratatui/latest/ratatui/widgets/trait.Widget.html)
- [crossterm: terminal](https://docs.rs/crossterm/latest/crossterm/terminal/index.html)
