---
title: "fzf: базовая теория"
lang: ru
track: linux
kind: library
doc: basics
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# fzf: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Интерактивный интерфейс здесь показать нельзя, поэтому в примерах используется `--filter` (`-f`): то же сопоставление, но результат печатается сразу.

## Первый поиск

```console
$ fzf --version | awk '{print $1}'
0.67.0
$ cd /lab/p && find . -type f -not -path './node_modules/*' | sort
./README.md
./docs/users.md
./src/order_service.py
./src/user_model.py
./src/user_service.py
```

Интерактивно — просто `fzf` в каталоге или `что-то | fzf`: печатаете, стрелками выбираете, `Enter`. Неинтерактивный эквивалент:

```console
$ cd /lab/p
$ find . -type f -not -path './node_modules/*' | fzf --filter usrsvc
./src/user_service.py
$ find . -type f -not -path './node_modules/*' | fzf --filter service | sort
./src/order_service.py
./src/user_service.py
```

Буквы запроса должны идти по порядку, но не обязательно подряд.

## Интерфейс и клавиши

| Клавиша | Действие |
|---|---|
| стрелки, `Ctrl+j/k` | перемещение |
| `Enter` | выбрать |
| `Esc`, `Ctrl+c` | отменить |
| `Tab`, `Shift+Tab` | отметить несколько (с `--multi`) |

Подстановка результата в команду: `vim "$(fzf)"`.

> ⚠️ Проверить: клавиши интерактивного режима — по документации; не проверялись.

## Синтаксис запроса

| Запрос | Значение |
|---|---|
| `abc` | нечёткое совпадение |
| `'abc` | точная подстрока |
| `^abc`, `abc$` | начало, конец строки |
| `!abc` | не содержит |
| `a b` | и то и другое |
| `a \| b` | одно из двух |

```console
$ cd /lab/p
$ list() { find . -type f -not -path './node_modules/*' | sed 's|^./||' | sort; }
$ list | fzf -f "'order"
src/order_service.py
$ list | fzf -f '^src py$' | sort
src/order_service.py
src/user_model.py
src/user_service.py
$ list | fzf -f 'user !model' | sort
docs/users.md
src/user_service.py
$ list | fzf -f 'md$ | model' | sort
README.md
docs/users.md
src/user_model.py
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Основы оболочки](../../modules/03-shell-basics/overview.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [tmux](../../tools/tmux/overview.ru.md)

## Источники

- [fzf README](https://github.com/junegunn/fzf)
- [Search syntax](https://junegunn.github.io/fzf/search-syntax/)
- [Shell integration](https://junegunn.github.io/fzf/shell-integration/)
