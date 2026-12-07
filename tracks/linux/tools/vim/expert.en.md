---
title: "Vim: expert"
lang: en
track: linux
kind: library
doc: expert
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Vim: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Group | Commands |
|---|---|
| Operators | `d`, `c`, `y`, `>`, `<`, `=`, `g~`, `gu`, `gU` |
| Objects | `iw`, `aw`, `i"`, `i'`, `i(`, `i{`, `i[`, `it`, `ip`, `is` |
| Registers | `"ayy` into register a, `"+y` to the system clipboard, `"0p` the last yank |
| Marks | `ma`, `'a`, `''` |
| Windows and buffers | `:sp`, `:vsp`, `Ctrl+w w`, `:e`, `:bn`, `:ls`, `:tabnew` |
| Ranges | `%`, `1,10`, `.`, `$`, `'<,'>` |
| Search | `*`, `#`, `:noh`, `\v` "very magic" |
| Visual mode | `v`, `V`, `Ctrl+v` (block) |
| Startup | `vim +42 f`, `vim +/word f`, `vim -R`, `vim -d a b`, `vimdiff` |
| Help | `:help topic`, `vimtutor` |

> ⚠️ Check: the list follows the Vim documentation; only the commands in the examples were checked. `"+y` needs a build with clipboard support.

## Internals

Vim keeps a file in a **buffer** in memory; a window is a view of a buffer, a tab a set of windows. While a file is open, changes are written to a temporary **swap file** for crash recovery (`vim -r file`). `:swapname` tells its name:

```console
$ echo base > s.txt
$ vim -Nu NONE -es -c 'redir! > name.txt | swapname | redir END | q!' s.txt < /dev/null
$ grep . name.txt
/lab/.s.txt.swp
```

Undo is a tree rather than a linear stack: edit branches are not lost (`:undotree()`, `g-`, `g+`).

## Gotchas

**Read-only mode does not stop `:wq!` or editing the buffer** — it only refuses an ordinary write:

```console
$ echo data > ro.txt
$ vim -Nu NONE -es -R -c 'normal! ggdd' -c 'wq' ro.txt < /dev/null; echo "exit=$?"
exit=1
$ cat ro.txt
data
```

- **`:%s` without `g`** changes only the first occurrence in a line.
- **Vim pattern metacharacters** differ from PCRE: `+` and `()` need escaping (or `\v`).
- **`crontab -e`, `visudo`, `git commit`** may open Vim, depending on `$EDITOR`.
- **`vi` on minimal systems** is `vim.tiny` or BusyBox without many features.

## Alternatives

- **nano** is simple, with hints on screen.
- **Neovim** is a modern fork with Lua and LSP.
- **sed/awk** for non-interactive edits.
- **VS Code Remote-SSH** is a full IDE on a server when allowed.

## Interview questions

<details><summary>1. How to quit Vim without saving?</summary>

`Esc`, then `:q!`.

→ [basics](basics.en.md#modes-saving-and-quitting)

</details>

<details><summary>2. How does `i` differ from `o`?</summary>

`i` inserts before the cursor, `o` on a new line below.

→ [basics](basics.en.md#modes-saving-and-quitting)

</details>

<details><summary>3. How to go to the end of the file?</summary>

`G`.

→ [basics](basics.en.md#motion)

</details>

<details><summary>4. What do `dd` and `yy` do?</summary>

Delete and copy a line.

→ [basics](basics.en.md#delete-copy-paste)

</details>

<details><summary>5. What does `ci"` do?</summary>

Deletes inside quotes and enters insert mode.

→ [advanced](advanced.en.md#text-objects)

</details>

<details><summary>6. How to replace all occurrences in the file?</summary>

`:%s/a/b/g`.

→ [advanced](advanced.en.md#substitution-and-line-commands)

</details>

<details><summary>7. What does `.` do?</summary>

Repeats the last change.

→ [advanced](advanced.en.md#repeat-and-macros)

</details>

<details><summary>8. How to record and run a macro?</summary>

`qa` … `q`, then `@a`.

→ [advanced](advanced.en.md#repeat-and-macros)

</details>

<details><summary>9. Why the swap file?</summary>

For crash recovery and warning about a second open.

→ [expert](expert.en.md#internals)

</details>

<details><summary>10. How do Vim patterns differ from PCRE?</summary>

Some metacharacters need a backslash.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. How to open a file at a line?</summary>

`vim +42 file`.

→ [expert](expert.en.md#reference)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [01 · Setup](../../modules/01-setup/overview.en.md)

## Sources

- [Vim: motion](https://vimhelp.org/motion.txt.html)
- [Vim: change (substitute, operators)](https://vimhelp.org/change.txt.html)
- [Vim: recording and macros](https://vimhelp.org/repeat.txt.html)
- [Vim: Ex mode and -es](https://vimhelp.org/starting.txt.html)
- [Vim user manual](https://vimhelp.org/usr_toc.txt.html)
