---
title: "tmux: продвинутая теория"
lang: ru
track: linux
kind: library
doc: advanced
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Окружение скриптом

`/lab/dev.sh`:

```bash
#!/usr/bin/env bash
set -euo pipefail
s=dev
tmux has-session -t "$s" 2>/dev/null && { echo "session exists"; exit 0; }
tmux new-session -d -s "$s" -n app
tmux new-window -t "$s" -n logs
tmux send-keys -t "$s:logs" 'tail -f /var/log/dpkg.log' Enter
tmux select-window -t "$s:app"
echo "created"
```

Скрипт идемпотентен — повторный запуск ничего не ломает:

```console
$ bash /lab/dev.sh
created
$ bash /lab/dev.sh
session exists
$ tmux list-windows -t dev -F '#{window_name} active=#{window_active}'
app active=1
logs active=0
```

## Конфигурация

Пример `~/.tmux.conf`; `source-file` применяет без перезапуска:

```console
$ printf '%s\n' 'set -g prefix C-a' 'unbind C-b' 'bind C-a send-prefix' 'set -g mouse on' 'set -g history-limit 50000' 'set -g base-index 1' > ~/.tmux.conf
$ tmux source-file ~/.tmux.conf
$ tmux show -gv prefix
C-a
$ tmux show -gv history-limit
50000
$ tmux show -gv mouse
on
```

## Копирование и история

В режиме копирования (`prefix [`) можно листать и искать; `prefix ]` вставляет буфер. `set -g mode-keys vi` включает клавиши в стиле Vim. Размер прокрутки задаёт `history-limit` и действует на новые панели. Вывод панели в файл: `tmux capture-pane -p -S - > pane.log` или `tmux pipe-pane -o 'cat >> pane.log'`.

> ⚠️ Проверить: интерактивные клавиши, мышь и `pipe-pane` здесь не проверялись.

## Частые ошибки

- **Запуск tmux внутри tmux:** префикс уходит внешней сессии (дважды нажмите префикс).
- **Закрыть вместо отсоединиться:** `exit` в последней панели завершает сессию.
- **Устаревший `SSH_AUTH_SOCK`** после переподключения.
- **Считать tmux сервисом:** после перезагрузки сессий нет.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)

## Источники

- [tmux(1)](https://man.openbsd.org/tmux.1)
- [tmux wiki: Getting Started](https://github.com/tmux/tmux/wiki/Getting-Started)
- [tmux wiki: Advanced Use](https://github.com/tmux/tmux/wiki/Advanced-Use)
