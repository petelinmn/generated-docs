---
title: "tmux: базовая теория"
lang: ru
track: linux
kind: library
doc: basics
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Команды выполнялись в контейнере без интерактивного клиента: сессии создаются отсоединёнными (`-d`), а экран читается через `capture-pane`.

## Первая сессия

```console
$ tmux -V
tmux 3.6
```

Интерактивно достаточно `tmux new -s work`; `prefix d` отсоединяет, `tmux attach -t work` возвращает. Здесь то же самое командами:

```console
$ tmux new-session -d -s work -x 80 -y 24
$ tmux ls | sed 's/(created.*)/(created …)/'
work: 1 windows (created …)
$ tmux send-keys -t work 'cd /tmp && echo hello from tmux' Enter
$ sleep 1
$ tmux capture-pane -t work -p | grep -v '^$' | sed 's/^root@[^#]*#/prompt$/'
prompt$ cd /tmp && echo hello from tmux
hello from tmux
prompt$
```

## Сессии переживают отключение

Программа внутри сессии работает, даже когда ни один клиент не подключён:

```console
$ tmux new-session -d -s long 'for i in 1 2 3 4 5 6; do date +%s >> /lab/beat; sleep 1; done; sleep 60'
$ sleep 3; wc -l < /lab/beat
3
$ sleep 3; wc -l < /lab/beat
6
$ tmux has-session -t long && echo "still running, no client attached"
still running, no client attached
$ tmux list-clients | wc -l
0
```

## Окна и панели

```console
$ tmux new-window -t work -n logs
$ tmux split-window -t work:logs -h
$ tmux split-window -t work:logs.1 -v
$ tmux list-windows -t work -F '#{window_index} #{window_name} panes=#{window_panes}'
0 bash panes=1
1 logs panes=3
$ tmux list-panes -t work:logs -F '#{pane_index} #{pane_width}x#{pane_height}'
0 40x24
1 39x12
2 39x11
```

Основные клавиши (после префикса):

| Клавиша | Действие |
|---|---|
| `d` | отсоединиться |
| `c`, `n`, `p`, `0`–`9` | новое окно, следующее, предыдущее, по номеру |
| `%`, `"` | разделить вертикальной, горизонтальной чертой |
| стрелки | перейти между панелями |
| `z` | развернуть панель на всё окно и обратно |
| `[` | режим копирования и прокрутки (`q` — выход) |
| `s`, `w` | выбрать сессию, окно |
| `?` | список всех клавиш |

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)

## Источники

- [tmux(1)](https://man.openbsd.org/tmux.1)
- [tmux wiki: Getting Started](https://github.com/tmux/tmux/wiki/Getting-Started)
- [tmux wiki: Advanced Use](https://github.com/tmux/tmux/wiki/Advanced-Use)
