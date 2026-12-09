---
title: "Лексический анализ: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 02-lexing
part: 2
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Лексический анализ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры используют `tokenize` и `LexError` из [основ](basics.ru.md):

```python
import re
from typing import NamedTuple


class Token(NamedTuple):
    kind: str
    text: str
    line: int
    col: int


class LexError(Exception):
    pass


KEYWORDS = {"let", "if", "else", "while", "print"}
TOKEN_SPEC = [                                   # the ORDER matters: the first alternative that matches wins
    ("NUMBER", r"\d+(?:\.\d+)?"),
    ("STRING", r'"(?:[^"\\\n]|\\.)*"'),
    ("BADSTRING", r'"[^"\n]*'),                  # an opening quote without a closing one
    ("IDENT", r"[A-Za-z_]\w*"),
    ("OP", r"==|!=|<=|>=|[-+*/%<>=!(){},;]"),    # two-character operators before one-character ones
    ("COMMENT", r"#[^\n]*"),
    ("NEWLINE", r"\n"),
    ("SKIP", r"[ \t\r]+"),
    ("MISMATCH", r"."),
]
MASTER = re.compile("|".join(f"(?P<{name}>{pattern})" for name, pattern in TOKEN_SPEC))


def tokenize(source):
    """Generate tokens lazily, tracking line and column (both start at 1)."""
    line, line_start = 1, 0
    for match in MASTER.finditer(source):
        kind, text = match.lastgroup, match.group()
        col = match.start() - line_start + 1
        if kind == "NEWLINE":
            line, line_start = line + 1, match.end()
            continue
        if kind in ("SKIP", "COMMENT"):
            continue                              # whitespace and comments never reach the parser
        if kind == "BADSTRING":
            raise LexError(f"{line}:{col}: unterminated string")
        if kind == "MISMATCH":
            raise LexError(f"{line}:{col}: unexpected character {text!r}")
        if kind == "IDENT" and text in KEYWORDS:
            kind = "KEYWORD"
        yield Token(kind, text, line, col)
    yield Token("EOF", "", line, len(source) - line_start + 1)
```

## Самое длинное совпадение

Если в позиции подходят несколько правил, лексер выбирает **самое длинное** (maximal munch): в `a <= b` оператор — `<=`, а не `<` и `=`. В регулярном выражении с перечислением через `|` движок Python берёт **первую подошедшую альтернативу**, а не самую длинную, поэтому порядок записи важен:

```python
import re

text = "a <= b"
good = re.findall(r"<=|<|=|\w+", text)          # the longest operator first
bad = re.findall(r"<|=|<=|\w+", text)           # a shorter alternative first: "<=" can never match
print(good)
print(bad)
```

```text
['a', '<=', 'b']
['a', '<', '=', 'b']
```

Если короткая альтернатива `<` стоит раньше `<=`, длинная уже никогда не сработает, и `a <= b` разбивается на `<` и `=`. Поэтому двухсимвольные операторы записывают первыми. Лексеры на автоматах (flex и другие) сами выбирают самое длинное совпадение, и там порядок важен только при равной длине.

Последовательность `a>=b==c` разбирается правильно за счёт этого порядка:

```python
print([t.text for t in tokenize("a>=b==c")][:-1])
```

```text
['a', '>=', 'b', '==', 'c']
```

## Автоматы

Регулярное выражение для токена соответствует **конечному автомату**: он читает символы по одному, переходит между состояниями и «принимает» строку, если остановился в принимающем состоянии. Число с необязательной дробной частью — автомат из четырёх состояний:

```python
# A hand-written DFA for numbers: digits, optionally '.' followed by at least one digit
TRANSITIONS = {
    ("start", "digit"): "int",
    ("int", "digit"): "int",
    ("int", "dot"): "dot",
    ("dot", "digit"): "frac",
    ("frac", "digit"): "frac",
}
ACCEPTING = {"int", "frac"}


def classify(ch):
    return "digit" if ch.isdigit() else "dot" if ch == "." else "other"


def accepts(text):
    state = "start"
    for ch in text:
        state = TRANSITIONS.get((state, classify(ch)))
        if state is None:                          # no transition: the automaton rejects
            return False
    return state in ACCEPTING


for sample in ["123", "12.5", "1.", ".5", "1.2.3", ""]:
    print(repr(sample), accepts(sample))
```

```text
'123' True
'12.5' True
'1.' False
'.5' False
'1.2.3' False
'' False
```

`1.` и `.5` не принимаются: после точки нужна хотя бы одна цифра, а число не может начинаться с точки. Таблицу переходов можно сгенерировать из регулярных выражений автоматически (так работают flex и подобные генераторы); связь регулярных выражений и автоматов разобрана в [конечных автоматах](../../../theory-of-computation/modules/06-finite-automata/overview.ru.md).

## Строки и комментарии

Строковый литерал нельзя разбирать «в лоб»: внутри строки символ `#` не начинает комментарий, а `\"` не закрывает строку:

```python
for source in [r'print("a # not a comment")', r'print("quote: \" inside")', '# only a comment "x"']:
    print([(t.kind, t.text) for t in tokenize(source)][:-1])
```

```text
[('KEYWORD', 'print'), ('OP', '('), ('STRING', '"a # not a comment"'), ('OP', ')')]
[('KEYWORD', 'print'), ('OP', '('), ('STRING', '"quote: \\" inside"'), ('OP', ')')]
[]
```

Правило `STRING` читает кавычку, затем любые символы, кроме кавычки, обратной косой черты и перевода строки, либо пару «обратная косая + любой символ». Содержимое строки лексер сохраняет как есть, а значение (с преобразованием `\n`, `\t`) вычисляют позже ([упражнение](exercises.ru.md)).

## Значимые пробелы

В Python отступы — часть синтаксиса: лексер вставляет токены `INDENT` и `DEDENT`, когда уровень отступа меняется. Модуль `tokenize` показывает это:

```python
import io
import tokenize as py_tokenize

source = "if x:\n    y = 1\nz = 2\n"
names = [py_tokenize.tok_name[t.type] for t in py_tokenize.generate_tokens(io.StringIO(source).readline)]
print(names)
```

```text
['NAME', 'NAME', 'OP', 'NEWLINE', 'INDENT', 'NAME', 'OP', 'NUMBER', 'NEWLINE', 'DEDENT', 'NAME', 'OP', 'NUMBER', 'NEWLINE', 'ENDMARKER']
```

Вложенный блок окружён парой `INDENT`/`DEDENT`, а парсер использует их как скобки блока. Для реализации лексер хранит стек уровней отступа.

## Позиции и перевод строки

Позиция вычисляется как смещение от начала текущей строки; при встрече `\n` номер строки растёт, а начало строки сдвигается. Символ `\r` (в Windows-окончаниях `\r\n`) обрабатывается как пробел, поэтому номера не сбиваются:

```python
unix = 'let a = 1\nlet b = @'
windows = 'let a = 1\r\nlet b = @'
for source in (unix, windows):
    try:
        list(tokenize(source))
    except LexError as error:
        print(error)
```

```text
2:9: unexpected character '@'
2:9: unexpected character '@'
```

Столбцы лучше считать в символах (или кодовых точках), а не в байтах; решение о табуляции (один столбец или до следующей позиции табуляции) стоит зафиксировать.

## Лучшие практики

- Описывайте токены таблицей «имя → регулярное выражение» и собирайте в одно выражение.
- Ставьте длинные альтернативы раньше коротких и покрывайте особые случаи отдельными правилами (`BADSTRING`).
- Выдавайте токены лениво (генератором) и завершайте потоком токеном `EOF`.
- Сохраняйте позиции начала (а часто и конца) токена.
- Не вычисляйте значения слишком рано: лексер отдаёт лексему, преобразование в число или строку делают позже.
- Тестируйте таблицей «входная строка → список токенов» и отдельно ошибки.

## Частые ошибки

- ❌ Порядок правил случайный → ✅ длинные операторы и специальные случаи первыми.
- ❌ Лексер падает на первом непонятном символе без позиции → ✅ сообщение со строкой и столбцом.
- ❌ Комментарии внутри строк обрабатываются как комментарии → ✅ строка и комментарий — разные правила с чётким порядком.
- ❌ Считать, что пробелы всегда незначимы → ✅ учитывайте языки с отступами.

## Сравнение с другими технологиями

- **Генераторы лексеров** (flex, ANTLR, Ragel) строят автомат по описанию; ручной лексер проще отлаживать и гибче в особых случаях.
- **Лексер и парсер в одном** (PEG и «безсканерные» парсеры) обходятся без отдельного этапа, но теряют простоту токенов.
- **Готовые библиотеки**: в Python есть `tokenize` для самого Python, `shlex` для оболочек, `re.Scanner` (недокументированный).

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [Конвейер компилятора](../01-pipeline-and-interpreters/advanced.ru.md), [конечные автоматы](../../../theory-of-computation/modules/06-finite-automata/overview.ru.md)

## Источники

- [Python: tokenize](https://docs.python.org/3/library/tokenize.html)
- [Python: Lexical analysis (отступы)](https://docs.python.org/3/reference/lexical_analysis.html#indentation)
- [Python re: порядок альтернатив](https://docs.python.org/3/library/re.html#regular-expression-syntax)
- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [flex manual](https://westes.github.io/flex/manual/)
