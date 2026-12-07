---
title: "fzf: продвинутая теория"
lang: ru
track: linux
kind: library
doc: advanced
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# fzf: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Регистр

По умолчанию действует smart-case: запрос в нижнем регистре не различает регистр, а с заглавными — различает.

```console
$ printf '%s\n' Readme readme README | fzf -f readme | sort
README
Readme
readme
$ echo ---
---
$ printf '%s\n' Readme readme README | fzf -f README
README
```

`-i` всегда игнорирует регистр, `+i` всегда различает.

## Поля и коды возврата

`--nth` ограничивает поиск нужными полями:

```console
$ printf '%s\n' '101 alice admin' '102 bob dev' '103 carol admin' > users.txt
$ fzf -f admin < users.txt
101 alice admin
103 carol admin
$ fzf -f 'bob' --delimiter ' ' --nth 2 < users.txt
102 bob dev
$ fzf -f 'dev' --delimiter ' ' --nth 2 < users.txt; echo "exit=$?"
exit=1
```

```console
$ printf 'a\nb\n' | fzf -f zzz; echo "exit=$?"
exit=1
$ printf 'a\nb\n' | fzf -f a; echo "exit=$?"
a
exit=0
```

В скриптах с `set -e` учитывайте код 1.

## Preview и рецепты

```bash
fzf --preview 'head -50 {}'
git branch --format='%(refname:short)' | fzf | xargs git switch
kill -TERM "$(ps -eo pid,comm | fzf | awk '{print $1}')"
rg --line-number . | fzf --delimiter : --preview 'sed -n 1,200p {1}'
```

`{}` — вся строка, `{1}` — первое поле; значения экранируются самим fzf. `--select-1` выбирает единственный вариант без вопросов:

```console
$ printf '%s\n' alpha beta | fzf --query al --select-1 --exit-0
alpha
```

> ⚠️ Проверить: команды с preview, git и kill интерактивны и здесь не запускались.

## Интеграция с оболочкой

`eval "$(fzf --bash)"` в `~/.bashrc` (для zsh — `fzf --zsh`) подключает:

- `Ctrl+R` — поиск по истории;
- `Ctrl+T` — вставить путь к файлу;
- `Alt+C` — перейти в каталог;
- автодополнение по `**<Tab>`.

```console
$ fzf --bash 2>/dev/null | grep -E '"\\C-[rt]"|\\ec' | head -3 | cut -c1-70
    bind -m emacs-standard '"\C-t": " \C-b\C-k \C-u`__fzf_select__`\e\
    bind -m vi-command '"\C-t": "\C-z\C-t\C-z"'
    bind -m vi-insert '"\C-t": "\C-z\C-t\C-z"'
$ fzf --bash | wc -l
871
```

Переменные `FZF_DEFAULT_COMMAND` (откуда брать список) и `FZF_DEFAULT_OPTS` (опции по умолчанию):

```bash
export FZF_DEFAULT_COMMAND='rg --files --hidden --glob "!.git"'
export FZF_DEFAULT_OPTS='--height 40% --reverse'
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Основы оболочки](../../modules/03-shell-basics/overview.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [tmux](../../tools/tmux/overview.ru.md)

## Источники

- [fzf README](https://github.com/junegunn/fzf)
- [Search syntax](https://junegunn.github.io/fzf/search-syntax/)
- [Shell integration](https://junegunn.github.io/fzf/shell-integration/)
