---
title: "ripgrep: basics"
lang: en
track: linux
kind: library
doc: basics
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# ripgrep: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples run in a small git repository with `src/db.py`, `src/app.js`, ignored `build/` and `*.log`, and a hidden `.github/ci.yml`. `--sort path` is there only to keep the output order stable.

## The first search

```console
$ cd /lab/p
$ rg --version | head -1 | awk '{print $1, $2}'
ripgrep 15.1.0
$ rg -n --sort path DB_URL
src/app.js:1:const url = process.env.DB_URL; // todo
src/db.py:4:    url = os.getenv("DB_URL")
```

`-n` shows line numbers (on by default in a terminal). There are no hits from ignored or hidden files.

## Case and words

`-c` counts matching lines per file; `-i` ignores case; `-S` (smart case) ignores it while the pattern has no capitals.

```console
$ cd /lab/p
$ rg --sort path -c TODO
src/db.py:1
$ rg --sort path -i -c todo
src/app.js:1
src/db.py:1
$ rg --sort path -S -c todo
src/app.js:1
src/db.py:1
```

Context and whole words:

```console
$ cd /lab/p
$ rg -n -C1 getenv src/db.py
3-def connect():
4:    url = os.getenv("DB_URL")
5-    return url  # TODO: retry
$ rg -n -w url src/db.py
4:    url = os.getenv("DB_URL")
5:    return url  # TODO: retry
```

## File lists

```console
$ cd /lab/p
$ rg --files --sort path
src/app.js
src/db.py
$ rg --sort path -l DB_URL
src/app.js
src/db.py
$ rg --sort path --files-without-match DB_URL
```

## A literal string

A parenthesis in a pattern is part of the regex. `-F` searches the text as is:

```console
$ cd /lab/p
$ rg -n 'getenv(' src; echo "exit=$?"
rg: regex parse error:
    (?:getenv()
    ^
error: unclosed group
exit=2
$ rg -n -F 'getenv(' src
src/db.py:4:    url = os.getenv("DB_URL")
```

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [fzf](../../tools/fzf/overview.en.md)

## Sources

- [ripgrep user guide](https://github.com/BurntSushi/ripgrep/blob/master/GUIDE.md)
- [ripgrep FAQ](https://github.com/BurntSushi/ripgrep/blob/master/FAQ.md)
- [Rust regex syntax](https://docs.rs/regex/latest/regex/#syntax)
