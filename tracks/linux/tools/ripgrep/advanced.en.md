---
title: "ripgrep: advanced"
lang: en
track: linux
kind: library
doc: advanced
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# ripgrep: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same repository.

## What is skipped

```console
$ cd /lab/p
$ rg --sort path -l 'TODO|DB_URL'
src/app.js
src/db.py
$ echo ---
---
$ rg --sort path -l --hidden -g '!.git' 'TODO|DB_URL'
.github/ci.yml
src/app.js
src/db.py
$ echo ---
---
$ rg --sort path -l -uu 'TODO' 
.git/hooks/sendemail-validate.sample
build/out.txt
debug.log
src/db.py
```

`-u` disables `.gitignore`, `-uu` also the hidden-file skip, `-uuu` binaries too. With `-uu` the search enters `.git/` as well. Your own exclusions go into `.ignore` or `.rgignore`.

## Types and globs

```console
$ cd /lab/p
$ rg -t py -n url
src/db.py:4:    url = os.getenv("DB_URL")
src/db.py:5:    return url  # TODO: retry
$ rg --sort path -g '*.js' -n url
src/app.js:1:const url = process.env.DB_URL; // todo
$ rg --sort path -g '!*.py' -l url
src/app.js
```

`rg --type-list` shows known types; `--type-add 'web:*.{html,css}'` adds your own.

## Groups and output replacement

`-o` prints only the matched part, `-r` substitutes groups:

```console
$ cd /lab/p
$ rg -o 'getenv\("(\w+)"\)' -r '$1' src/db.py
DB_URL
$ rg --sort path --passthru -r DATABASE_URL DB_URL src/app.js
const url = process.env.DATABASE_URL; // todo
$ grep -c DB_URL src/app.js
1
```

The file did not change. To replace inside files, combine with another tool: `rg -l old | xargs sed -i 's/old/new/g'`.

## PCRE2 and multiline search

The default engine supports neither lookahead nor backreferences; `-P` enables PCRE2:

```console
$ cd /lab/p
$ rg -n 'DB_(?=URL)' src/db.py; echo "exit=$?"
rg: regex parse error:
    (?:DB_(?=URL))
          ^^^
error: look-around, including look-ahead and look-behind, is not supported

Consider enabling PCRE2 with the --pcre2 flag, which can handle backreferences
and look-around.
exit=2
$ rg -n -P 'DB_(?=URL)' src/db.py
4:    url = os.getenv("DB_URL")
```

`-U` lets a match span lines:

```console
$ cd /lab/p
$ rg -n -U 'def connect\(\):\n\s+url' src
src/db.py:3:def connect():
src/db.py:4:    url = os.getenv("DB_URL")
```

## Common mistakes

- **An unquoted pattern**: the shell expands `*` and `|`.
- **An unquoted glob** in `-g`.
- **"rg finds nothing"**: the file is ignored or hidden.
- **A pattern starting with `-`:** `rg -- -v` or `-e`.

## Related materials

- [Expert theory](expert.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [fzf](../../tools/fzf/overview.en.md)

## Sources

- [ripgrep user guide](https://github.com/BurntSushi/ripgrep/blob/master/GUIDE.md)
- [ripgrep FAQ](https://github.com/BurntSushi/ripgrep/blob/master/FAQ.md)
- [Rust regex syntax](https://docs.rs/regex/latest/regex/#syntax)
