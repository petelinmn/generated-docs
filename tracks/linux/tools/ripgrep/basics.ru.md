---
title: "ripgrep: базовая теория"
lang: ru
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

# ripgrep: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры выполняются в маленьком git-репозитории с `src/db.py`, `src/app.js`, игнорируемыми `build/` и `*.log` и скрытым `.github/ci.yml`. `--sort path` нужен только для того, чтобы порядок вывода был постоянным.

## Первый поиск

```console
$ cd /lab/p
$ rg --version | head -1 | awk '{print $1, $2}'
ripgrep 15.1.0
$ rg -n --sort path DB_URL
src/app.js:1:const url = process.env.DB_URL; // todo
src/db.py:4:    url = os.getenv("DB_URL")
```

`-n` — номера строк (в терминале включены по умолчанию). Нет совпадений из игнорируемых и скрытых файлов.

## Регистр и слова

`-c` считает совпадающие строки по файлам; `-i` игнорирует регистр; `-S` (smart case) игнорирует, пока в шаблоне нет заглавных.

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

Контекст и целые слова:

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

## Списки файлов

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

## Обычная строка

Скобка в шаблоне — часть регулярного выражения. `-F` ищет текст как есть:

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [fzf](../../tools/fzf/overview.ru.md)

## Источники

- [ripgrep user guide](https://github.com/BurntSushi/ripgrep/blob/master/GUIDE.md)
- [ripgrep FAQ](https://github.com/BurntSushi/ripgrep/blob/master/FAQ.md)
- [Rust regex syntax](https://docs.rs/regex/latest/regex/#syntax)
