---
title: "09 · Интерфейс в терминале: продвинутая теория"
lang: ru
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

# 09 · Интерфейс в терминале: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Разметка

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

| Ограничение | Смысл |
|---|---|
| `Length(n)` | ровно `n` |
| `Min(n)`, `Max(n)` | не меньше, не больше |
| `Percentage(p)`, `Ratio(a, b)` | доля |
| `Fill(w)` | остаток, поделённый по весам |

При нехватке места решатель нарушает менее важные ограничения: `Length` и `Min` важнее `Fill`.

## Ввод текста

Сырой режим означает, что и строку ввода придётся писать самому: вставка, стирание, курсор.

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

Курсор хранится в байтах, двигается на целый символ, а на экран ставится по числу столбцов: `frame.set_cursor_position((x + column, y))`. Готовые поля — крейты `tui-input`, `tui-textarea`.

## Фоновая работа

`event::read()` ждёт клавишу, и всё это время экран не обновляется. Если данные приходят сами, собирают все источники в один канал:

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

Клавиши читает отдельный поток, загрузку ведёт другой, а состояние меняет только главный — блокировки не нужны. `recv_timeout` даёт «тик» для часов и анимации. Проще без потоков: `event::poll(Duration)` ждёт клавишу не дольше заданного.

## Перерисовка по делу

Рисуйте после события, а не в бесконечном цикле: иначе ядро занято на 100%. Если события идут пачкой (прокрутка), сначала разберите все накопленные, потом нарисуйте один кадр.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| сетевой запрос в цикле событий | зависший экран | поток и канал |
| `Terminal::clear` перед каждым кадром | мерцание | не нужен: стирается разница |
| список на миллион `ListItem` | медленный кадр | строить только видимые строки |
| цвета только для тёмного фона | не читается на светлом | базовые 16 цветов, `Modifier` |

## Связанные материалы

- [06 · Вывод](../06-output/overview.ru.md)
- [08 · Тестирование утилит](../08-testing/overview.ru.md)

## Источники

- [Ratatui: Layout](https://ratatui.rs/concepts/layout/)
- [Ratatui: Event handling](https://ratatui.rs/concepts/event-handling/)
- [ratatui: Constraint](https://docs.rs/ratatui/latest/ratatui/layout/enum.Constraint.html)
