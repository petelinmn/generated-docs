---
title: "fzf: advanced"
lang: en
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

# fzf: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same examples in `--filter` mode.

## Letter case

Smart case is the default: a lower-case query ignores case, one with capitals respects it.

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

`-i` always ignores case, `+i` always respects it.

## Fields and exit codes

`--nth` restricts the search to certain fields:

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

In scripts with `set -e` take code 1 into account.

## Preview and recipes

```bash
fzf --preview 'head -50 {}'
git branch --format='%(refname:short)' | fzf | xargs git switch
kill -TERM "$(ps -eo pid,comm | fzf | awk '{print $1}')"
rg --line-number . | fzf --delimiter : --preview 'sed -n 1,200p {1}'
```

`{}` is the whole line, `{1}` the first field; fzf quotes the values itself. `--select-1` picks a single candidate without asking:

```console
$ printf '%s\n' alpha beta | fzf --query al --select-1 --exit-0
alpha
```

> ⚠️ Check: the preview, git and kill commands are interactive and were not run here.

## Shell integration

`eval "$(fzf --bash)"` in `~/.bashrc` (`fzf --zsh` for zsh) enables:

- `Ctrl+R`: search history;
- `Ctrl+T`: insert a file path;
- `Alt+C`: change directory;
- completion with `**<Tab>`.

```console
$ fzf --bash 2>/dev/null | grep -E '"\\C-[rt]"|\\ec' | head -3 | cut -c1-70
    bind -m emacs-standard '"\C-t": " \C-b\C-k \C-u`__fzf_select__`\e\
    bind -m vi-command '"\C-t": "\C-z\C-t\C-z"'
    bind -m vi-insert '"\C-t": "\C-z\C-t\C-z"'
$ fzf --bash | wc -l
871
```

The variables `FZF_DEFAULT_COMMAND` (where the list comes from) and `FZF_DEFAULT_OPTS` (default options):

```bash
export FZF_DEFAULT_COMMAND='rg --files --hidden --glob "!.git"'
export FZF_DEFAULT_OPTS='--height 40% --reverse'
```

## Related materials

- [Expert theory](expert.en.md)
- [03 · Shell basics](../../modules/03-shell-basics/overview.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [tmux](../../tools/tmux/overview.en.md)

## Sources

- [fzf README](https://github.com/junegunn/fzf)
- [Search syntax](https://junegunn.github.io/fzf/search-syntax/)
- [Shell integration](https://junegunn.github.io/fzf/shell-integration/)
