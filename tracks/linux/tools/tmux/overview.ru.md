---
title: "tmux"
lang: ru
track: linux
kind: library
doc: overview
slug: tmux
part: 1
levels: [1, 2, 3, 4]
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# tmux

🌐 **Русский** · [English](overview.en.md)

> Инструмент: tmux — несколько терминалов в одном окне и сессии, переживающие отключение.

## Коротко

**tmux** — мультиплексор терминала. Он держит ваши оболочки на сервере в фоновом процессе: оборвалась связь по SSH — программы продолжают работать, а вы подключаетесь к той же сессии заново. Внутри сессии — окна (вкладки) и панели (разделение экрана). Управление — клавишей-префиксом (по умолчанию `Ctrl+b`) или командами `tmux …`, что позволяет собирать рабочее окружение скриптом.

## Ключевые идеи

- Иерархия: сервер → сессия → окно → панель.
- Отсоединиться — `prefix d`, вернуться — `tmux attach -t имя`.
- Команды и клавиши делают одно и то же.
- `send-keys` и `capture-pane` позволяют автоматизировать.
- Настройки — в `~/.tmux.conf`.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Подходит ли tmux |
|---|---|
| Долгая команда по SSH | да |
| Несколько логов на одном экране | да |
| Служба, которая должна работать всегда | нет — systemd |
| Локально в IDE с вкладками | обычно не нужен |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сессии, окна, панели, отсоединение |
| [2. Продвинутая теория](advanced.ru.md) | скрипты, конфигурация, копирование, общие сессии |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux tmux level 5` |
| 6. Тесты | пока не создан — `/learn linux tmux level 6` |

## Связанные материалы

- [12 · SSH](../../modules/12-ssh/overview.ru.md)
- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
