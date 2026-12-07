---
title: "tmux: экспертная теория"
lang: ru
track: linux
kind: library
doc: expert
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник команд

| Команда | Назначение |
|---|---|
| `new-session -A -s имя` | подключиться или создать |
| `attach -d -t имя` | подключиться, отключив других |
| `ls`, `list-windows`, `list-panes -a` | что запущено |
| `rename-session`, `rename-window` | переименовать |
| `kill-session -t`, `kill-server` | завершить |
| `send-keys -t цель "…" Enter` | отправить ввод |
| `capture-pane -p -S -100` | прочитать экран и историю |
| `set -g`, `setw -g`, `show -g` | опции сервера, сессии, окна |
| `bind`, `unbind`, `list-keys` | клавиши |
| `display-message -p '#{…}'` | значения форматов |
| `wait-for` | синхронизация скриптов |

Цель задаётся как `сессия:окно.панель`.

Привязки по умолчанию из этой установки:

```console
$ tmux list-keys -T prefix | grep -E 'prefix +(d|c|z|n|p|x|s|w) ' | awk '{$1=$2=$3=""; print}' | sed 's/^ *//'
c new-window
d detach-client
n next-window
p previous-window
s choose-tree -Zs
w choose-tree -Zw
x confirm-before -p "kill-pane #P? (y/n)" kill-pane
z resize-pane -Z
```

## Внутреннее устройство

tmux состоит из **сервера** и **клиентов**, общающихся через Unix-сокет (обычно в `/tmp/tmux-<uid>/`). Сервер владеет псевдотерминалами программ, поэтому они не получают `SIGHUP` при обрыве SSH. Внутри панели определена переменная `TMUX`, а `TERM` отличается от внешнего:

```console
$ tmux send-keys -t work 'echo TMUX=${TMUX:+set} TERM=$TERM' Enter
$ sleep 1
$ tmux capture-pane -t work -p | grep '^TMUX='
TMUX=set TERM=tmux-256color
$ tmux kill-server; tmux ls
no server running on /tmp/tmux-0/default
```

## Подвохи

- **Новое окружение не появляется в старых сессиях:** переменные берутся при запуске сервера.
- **systemd может убить сервер tmux при выходе** (`KillUserProcesses=yes`); помогает `loginctl enable-linger`.
- **Цвета ломаются**, если `default-terminal` не соответствует терминалу.
- **Общий сокет** даёт другому пользователю полный контроль над вашими оболочками.
- **Клиенты разного размера** смотрят одно окно в одном размере (см. `window-size`).

> ⚠️ Проверить: поведение systemd при выходе, цвета и общие сессии взяты из документации и не проверялись.

## Альтернативы

- **screen** — старше, есть почти везде, возможностей меньше.
- **Zellij** — дружелюбнее из коробки.
- **nohup / systemd-run** — когда нужно только не потерять процесс.
- **Вкладки терминала** — удобны, но не переживают обрыв.

## Вопросы с собеседований

<details><summary>1. Зачем tmux на сервере?</summary>

Чтобы программы пережили обрыв соединения.

→ [основы](basics.ru.md#первая-сессия)

</details>

<details><summary>2. Как отсоединиться и вернуться?</summary>

`prefix d`, затем `tmux attach -t имя`.

→ [основы](basics.ru.md#первая-сессия)

</details>

<details><summary>3. Чем окно отличается от панели?</summary>

Окно — вкладка, панель — часть окна.

→ [основы](basics.ru.md#окна-и-панели)

</details>

<details><summary>4. Какой префикс по умолчанию?</summary>

`Ctrl+b`.

→ [основы](basics.ru.md#окна-и-панели)

</details>

<details><summary>5. Как создать сессию из скрипта?</summary>

`new-session -d`, затем `send-keys`.

→ [продвинутая](advanced.ru.md#окружение-скриптом)

</details>

<details><summary>6. Как применить конфиг без перезапуска?</summary>

`tmux source-file ~/.tmux.conf`.

→ [продвинутая](advanced.ru.md#конфигурация)

</details>

<details><summary>7. Как задаётся цель команды?</summary>

`сессия:окно.панель`.

→ [эксперт](expert.ru.md#справочник-команд)

</details>

<details><summary>8. Почему программы не получают `SIGHUP`?</summary>

Их терминалом владеет сервер tmux, а не SSH.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>9. Переживают ли сессии перезагрузку?</summary>

Нет.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Почему в панели старое значение переменной?</summary>

Сервер унаследовал окружение при запуске.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>11. Что использовать для постоянной службы?</summary>

systemd.

→ [эксперт](expert.ru.md#альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)

## Источники

- [tmux(1)](https://man.openbsd.org/tmux.1)
- [tmux wiki: Getting Started](https://github.com/tmux/tmux/wiki/Getting-Started)
- [tmux wiki: Advanced Use](https://github.com/tmux/tmux/wiki/Advanced-Use)
