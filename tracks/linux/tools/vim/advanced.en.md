---
title: "Vim: advanced"
lang: en
track: linux
kind: library
doc: advanced
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Vim: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same commands in Ex mode.

## Text objects

`i` means "inner", `a` "around": `ci"` changes the text inside quotes, `di(` deletes inside parentheses, `dap` a paragraph.

```console
$ echo 'url = "http://old.example" (timeout, 30)' > c.py
$ vi-run c.py 'normal! ggf"ci"http://new.example' 'normal! 0f(di('
$ cat c.py
url = "http://new.example" ()
```

## Substitution and line commands

`:%s/pattern/replacement/flags` works on the whole file; flag `g` means every occurrence in a line, `c` asks for confirmation. `:g/pattern/command` runs a command on matching lines.

```console
$ printf '%s\n' 'port=80' 'host=localhost' '# port=81' 'port=82' > app.conf
$ vi-run app.conf '%s/^port=/PORT=/'
$ vi-run app.conf 'g/^#/d'
$ cat app.conf
PORT=80
host=localhost
PORT=82
```

Sorting and filtering a range through an external program:

```console
$ printf '%s\n' c a b a > list.txt
$ vi-run list.txt 'sort u'
$ cat list.txt
a
b
c
$ vi-run list.txt '%!tac'
$ cat list.txt
c
b
a
```

## Repeat and macros

`.` repeats the last change:

```console
$ printf '%s\n' 'x = 1' 'y = 2' 'z = 3' > v.py
$ vi-run v.py 'normal! ggA;' 'normal! j.j.'
$ cat v.py
x = 1;
y = 2;
z = 3;
```

A macro: `qq` starts recording into register `q`, `q` stops, `3@q` runs it three times. A register can also be filled directly:

```console
$ printf '%s\n' apple banana cherry > fruit.txt
$ vi-run fruit.txt 'let @q = "I- \<Esc>A,\<Esc>j"' 'normal! gg3@q'
$ cat fruit.txt
- apple,
- banana,
- cherry,
```

## Configuration

```console
$ printf '%s\n' 'set number' 'set expandtab shiftwidth=4 tabstop=4' 'set ignorecase smartcase' 'syntax on' > ~/.vimrc
$ vim -es -u ~/.vimrc -c 'redir! > /lab/opts | set number? shiftwidth? ignorecase? | redir END | q' < /dev/null > /dev/null 2>&1
$ tr -s ' \n' '  ' < opts; echo
 number shiftwidth=4 ignorecase 
```

On an unconfigured server `:set number`, `:set paste` (pasting without auto-indent) and `:syntax on` help.

## Common mistakes

- **Typing in normal mode:** keys run as commands. `Esc`, then `u`.
- **`E45: 'readonly' option is set`:** the file is read-only; `:w !sudo tee %` or open it with `sudoedit`.
- **Pressed `Ctrl+s` and the terminal "froze":** that is XOFF, unfreeze with `Ctrl+q`.
- **A swap file warning:** the file is open elsewhere or Vim crashed.

> ⚠️ Check: the interactive messages and terminal behaviour are from the documentation and were not reproduced here.

## Related materials

- [Expert theory](expert.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [01 · Setup](../../modules/01-setup/overview.en.md)

## Sources

- [Vim: motion](https://vimhelp.org/motion.txt.html)
- [Vim: change (substitute, operators)](https://vimhelp.org/change.txt.html)
- [Vim: recording and macros](https://vimhelp.org/repeat.txt.html)
- [Vim: Ex mode and -es](https://vimhelp.org/starting.txt.html)
- [Vim user manual](https://vimhelp.org/usr_toc.txt.html)
