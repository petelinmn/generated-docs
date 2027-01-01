---
title: "09 · Интерфейс в терминале: базовая теория"
lang: ru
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

# 09 · Интерфейс в терминале: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [вывод и терминал](../06-output/overview.ru.md), перечисления и `match` · **Время:** ~1 ч

## О чём этот модуль

Менеджер просматривает каталог: пролистать, найти, удалить. Запускать `shop list`, потом `shop remove 17` и снова `shop list` утомительно. Нужен экран, по которому ходят стрелками. После модуля читатель умеет:

- рисовать кадр из виджетов;
- обрабатывать клавиши;
- хранить состояние отдельно от рисунка.

## Модель: мультфильм

Мультипликатор не передвигает нарисованного героя по листу — он рисует **новый кадр** целиком по сценарию. Сценарий — это **состояние** программы: список товаров и номер выбранного. Кадр всегда рисуется по нему от начала до конца. Нажата клавиша — изменился сценарий — рисуется следующий кадр. Спрашивать «что сейчас на экране?» не нужно никогда.

```mermaid
flowchart LR
  S["состояние"] -->|draw| F["кадр"]
  F --> T["терминал"]
  T -->|"клавиша"| E["событие"]
  E -->|"on_key"| S
```

Такие программы называют **TUI** (text user interface). Крейт `ratatui` рисует, `crossterm` читает клавиши.

## Первый экран

В примере из обзора:

- `ratatui::run` готовит терминал: **альтернативный экран** (чтобы не испортить историю команд) и **сырой режим** (raw mode), в котором клавиши приходят сразу, без Enter и без печати на экран. В конце всё возвращает.
- `terminal.draw` вызывает замыкание с `Frame` — листом для рисования.
- **Виджет** (`List`, `Block`) — описание того, что нарисовать. Он создаётся каждый раз заново, это дёшево.
- `ListState` — состояние списка: что выбрано и куда прокручено. Оно живёт снаружи цикла.
- `as_key_press_event` отбирает только нажатия: в Windows приходят ещё и отпускания.

Ответ напечатан после `run`, на обычном экране: его можно передать дальше.

## Состояние отдельно от рисунка

Когда клавиш становится больше, программу делят на две функции:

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

`on_key` меняет состояние и не знает о терминале; `draw` читает состояние и ничего не решает. Тесты вызывают их без экрана. Вот что нарисовано на экране 28×6 после одной стрелки вниз:

```text
"┌Products: 3───────────────┐"
"│  tea        250          │"
"│> cup        700          │"
"│  lamp      1999          │"
"└──────────────────────────┘"
"↑↓ select  d delete  q quit "
```

`TestBackend` хранит экран как строки в кавычках. Номер выбранного может оказаться за концом списка после удаления — поэтому в `on_key` стоит `filter`, а сам `List` при рисовании поправляет номер.

`Layout::vertical` делит область: одна строка внизу (`Length(1)`), остальное — списку (`Fill(1)`).

## Когда использовать

**Подходит:** просмотр журналов, панель состояния, выбор из сотен строк, работа по SSH.

**Не подходит, лучше взять другое:**

- вопрос «точно удалить?» → `dialoguer::Confirm`;
- результат для скрипта → обычный [вывод](../06-output/overview.ru.md); TUI должен быть дополнением к командам, а не единственным путём;
- процент выполнения → [`indicatif`](../06-output/advanced.ru.md).

| | ratatui | dialoguer, inquire | cursive |
|---|---|---|---|
| Подход | рисуете кадр сами | готовые вопросы | готовые окна и обработчики |
| Цикл событий | ваш | внутри | внутри |
| Проверка экрана | `TestBackend` | трудно | есть |
| Для чего | панели, свои экраны | один–два вопроса | формы и меню |

## Попробуйте сами

<details>
<summary>Добавьте в `on_key` клавишу `g`, которая выбирает первый товар. Какой метод нужен?</summary>


`self.list.select_first()`; для конца — `select_last()`.


</details>

<details>
<summary>Уберите `as_key_press_event` и обрабатывайте любое событие клавиши. Что изменится в Windows?</summary>


Каждое нажатие сработает дважды: при нажатии и при отпускании.


</details>

<details>
<summary>Напечатайте что-нибудь `println!` внутри цикла. Что увидите?</summary>


Текст ляжет поверх кадра и испортит его: ratatui о нём не знает. Пишите в файл или в строку состояния.


</details>

## Ошибки новичка

- ❌ Хранить виджеты в структуре → ✅ хранить данные, виджеты строить в `draw`.
- ❌ Долгая работа в `on_key` → ✅ поток: пока она идёт, экран мёртв ([продвинутая теория](advanced.ru.md)).
- ❌ `println!` и `eprintln!` в режиме экрана → ✅ журнал в файл.
- ❌ Выход через `process::exit` → ✅ `break`: иначе терминал останется в сыром режиме.

## Итоги

- Кадр — функция от состояния, рисуется целиком.
- События меняют состояние, рисование его только читает.
- `ratatui::run` приводит терминал в порядок, `TestBackend` заменяет его в тестах.

**Дальше:** каталог вырос до миллионов строк, и утилита задумалась. Где время — в [модуле 10](../10-performance/overview.ru.md).

## Связанные материалы

- [06 · Вывод](../06-output/overview.ru.md)
- [08 · Тестирование утилит](../08-testing/overview.ru.md)

## Источники

- [Ratatui: Concepts](https://ratatui.rs/concepts/)
- [ratatui::run](https://docs.rs/ratatui/latest/ratatui/fn.run.html)
- [crossterm: event](https://docs.rs/crossterm/latest/crossterm/event/index.html)
