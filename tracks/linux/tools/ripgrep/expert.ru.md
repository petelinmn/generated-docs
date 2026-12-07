---
title: "ripgrep: экспертная теория"
lang: ru
track: linux
kind: library
doc: expert
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# ripgrep: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник опций

| Группа | Опции |
|---|---|
| Шаблон | `-e`, `-f файл`, `-F`, `-w`, `-x`, `-v`, `-i`, `-S`, `-s`, `-U`, `--multiline-dotall`, `-P` |
| Файлы | `-t`, `-T`, `-g`, `--iglob`, `--hidden`, `--no-ignore`, `-u`, `-L`, `--max-depth`, `--max-filesize` |
| Вывод | `-n`, `-N`, `-H`, `-I`, `-o`, `-r`, `-A`, `-B`, `-C`, `-c`, `--count-matches`, `-l`, `--heading`, `--vimgrep`, `--json`, `--column`, `--max-columns` |
| Управление | `-m`, `-q`, `-j`, `--sort`, `--stats`, `--debug`, `-z`, `--pre` |

Файл настроек задаётся переменной `RIPGREP_CONFIG_PATH`: по одной опции в строке.

> ⚠️ Проверить: таблица — по руководству ripgrep; запуском проверены опции из примеров.

## Машинный вывод и диагностика

`--json` выдаёт поток объектов (`begin`, `match`, `end`, `summary`):

```console
$ cd /lab/p
$ rg --json -n TODO src/db.py | head -2 | cut -c1-150
{"type":"begin","data":{"path":{"text":"src/db.py"}}}
{"type":"match","data":{"path":{"text":"src/db.py"},"lines":{"text":"    return url  # TODO: retry\n"},"line_number":5,"absolute_offset":56,"submatche
```

`--stats` и `--debug` помогают понять, что и почему пропущено:

```console
$ cd /lab/p
$ rg --stats --sort path TODO | grep -E '(matched lines|files contained|files searched)'
1 matched lines
1 files contained matches
2 files searched
$ rg --debug TODO 2>&1 | grep -E 'ignoring .*(build|debug.log)' | sed 's/^.*: ignoring/ignoring/' | cut -c1-60
ignoring ./build: Ignore(IgnoreMatch(Gitignore(Glob { from: 
ignoring ./debug.log: Ignore(IgnoreMatch(Gitignore(Glob { fr
```

Коды возврата:

```console
$ cd /lab/p
$ rg -q TODO; echo "$?"
0
$ rg -q nothing-here; echo "$?"
1
$ rg -q '(' ; echo "$?"
rg: regex parse error:
    (?:()
    ^
error: unclosed group
2
```

## Внутреннее устройство

ripgrep обходит каталоги параллельно и применяет правила игнорирования на ходу, не заходя в исключённые каталоги. Движок регулярных выражений построен на конечных автоматах и гарантирует линейное время по размеру входа — поэтому в нём нет обратных ссылок и lookaround. Сначала ищутся обязательные литералы (с использованием SIMD), а полное выражение проверяется только на кандидатах.

## Подвохи

- **Порядок вывода не гарантирован** из-за параллелизма; `--sort path` упорядочивает, но медленнее.
- **Явно названный файл ищется всегда**, даже если игнорируется.
- **При выводе в конвейер** меняется формат: нет заголовков и номеров строк.
- **`.gitignore` действует в git-репозитории**; вне его нужен `--no-require-git`.
- **`rg` без шаблона по stdin:** в некоторых окружениях ждёт ввода — указывайте путь `./`.
- **Двоичный файл** обрывает поиск по нему сообщением; `-a` читает как текст.

## Альтернативы

- **GNU grep** — стандарт, есть везде.
- **git grep** — только отслеживаемые файлы и история.
- **The Silver Searcher (ag)** — предшественник.
- **ast-grep** — поиск по синтаксическому дереву.

## Вопросы с собеседований

<details><summary>1. Что `rg` пропускает по умолчанию?</summary>

Игнорируемые, скрытые и двоичные файлы.

→ [основы](basics.ru.md#первый-поиск)

</details>

<details><summary>2. Что такое `-S`?</summary>

Smart case.

→ [основы](basics.ru.md#регистр-и-слова)

</details>

<details><summary>3. Как вывести только имена файлов?</summary>

`-l`.

→ [основы](basics.ru.md#списки-файлов)

</details>

<details><summary>4. Когда нужен `-F`?</summary>

Когда ищут обычную строку со спецсимволами.

→ [основы](basics.ru.md#обычная-строка)

</details>

<details><summary>5. Что делает `-uu`?</summary>

Отключает ignore-правила и пропуск скрытых файлов.

→ [продвинутая](advanced.ru.md#что-пропускается)

</details>

<details><summary>6. Меняет ли `-r` файлы?</summary>

Нет, только вывод.

→ [продвинутая](advanced.ru.md#группы-и-замена-в-выводе)

</details>

<details><summary>7. Почему lookahead не работает без `-P`?</summary>

Движок по умолчанию на автоматах.

→ [продвинутая](advanced.ru.md#pcre2-и-многострочный-поиск)

</details>

<details><summary>8. Коды возврата `rg`?</summary>

0, 1, 2.

→ [эксперт](expert.ru.md#машинный-вывод-и-диагностика)

</details>

<details><summary>9. Почему порядок вывода меняется?</summary>

Поиск параллельный.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Ищет ли `rg` в игнорируемом файле, названном явно?</summary>

Да.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [fzf](../../tools/fzf/overview.ru.md)

## Источники

- [ripgrep user guide](https://github.com/BurntSushi/ripgrep/blob/master/GUIDE.md)
- [ripgrep FAQ](https://github.com/BurntSushi/ripgrep/blob/master/FAQ.md)
- [Rust regex syntax](https://docs.rs/regex/latest/regex/#syntax)
