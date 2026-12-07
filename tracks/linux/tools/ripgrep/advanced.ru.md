---
title: "ripgrep: продвинутая теория"
lang: ru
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

# ripgrep: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Что пропускается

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

`-u` отключает `.gitignore`, `-uu` — ещё и пропуск скрытых, `-uuu` — и двоичных. С `-uu` поиск заходит и в `.git/`. Свои исключения кладут в `.ignore` или `.rgignore`.

## Типы и glob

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

`rg --type-list` показывает известные типы; `--type-add 'web:*.{html,css}'` добавляет свой.

## Группы и замена в выводе

`-o` печатает только совпавшую часть, `-r` подставляет группы:

```console
$ cd /lab/p
$ rg -o 'getenv\("(\w+)"\)' -r '$1' src/db.py
DB_URL
$ rg --sort path --passthru -r DATABASE_URL DB_URL src/app.js
const url = process.env.DATABASE_URL; // todo
$ grep -c DB_URL src/app.js
1
```

Файл не изменился. Для замены в файлах соединяют с другим инструментом: `rg -l старое | xargs sed -i 's/старое/новое/g'`.

## PCRE2 и многострочный поиск

Lookahead и обратные ссылки движок по умолчанию не поддерживает; `-P` включает PCRE2:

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

`-U` разрешает совпадению пересекать строки:

```console
$ cd /lab/p
$ rg -n -U 'def connect\(\):\n\s+url' src
src/db.py:3:def connect():
src/db.py:4:    url = os.getenv("DB_URL")
```

## Частые ошибки

- **Шаблон без кавычек** — оболочка раскроет `*` и `|`.
- **Glob без кавычек** в `-g`.
- **«rg не находит»** — файл игнорируется или скрыт.
- **Шаблон, начинающийся с `-`:** `rg -- -v` или `-e`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [fzf](../../tools/fzf/overview.ru.md)

## Источники

- [ripgrep user guide](https://github.com/BurntSushi/ripgrep/blob/master/GUIDE.md)
- [ripgrep FAQ](https://github.com/BurntSushi/ripgrep/blob/master/FAQ.md)
- [Rust regex syntax](https://docs.rs/regex/latest/regex/#syntax)
