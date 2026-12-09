---
title: "Лексический анализ: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 02-lexing
part: 1
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Лексический анализ: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [конвейер компилятора и интерпретаторы](../01-pipeline-and-interpreters/overview.ru.md), регулярные выражения · **Время:** ~1,5 ч

## Что делает лексер

Строка `let total = price * 3.5` для человека — предложение, а для компьютера — последовательность символов. Лексер группирует символы в **токены**: ключевое слово `let`, имя `total`, оператор `=`, имя `price`, оператор `*`, число `3.5`. Каждый токен — это тип, исходный текст (лексема) и позиция.

Зачем отдельный этап: парсеру проще работать с готовыми словами, чем с символами, а правила записи чисел, имён и комментариев не засоряют грамматику языка.

## Категории токенов

| Категория | Примеры | Правило |
|---|---|---|
| Число | `42`, `3.5` | цифры, возможно с точкой и дробной частью |
| Строка | `"привет"` | кавычки и всё до закрывающей кавычки с учётом экранирования |
| Идентификатор | `price`, `x1`, `_tmp` | буква или `_`, затем буквы, цифры, `_` |
| Ключевое слово | `let`, `if`, `while` | идентификатор из фиксированного набора |
| Оператор и пунктуация | `+`, `==`, `(`, `;` | одна или две фиксированные литеры |
| Не токены | пробелы, комментарии | пропускаются |

## Таблица правил

Лексер в мини-языке — список пар «имя токена → регулярное выражение», объединённых в одно выражение. Совпавшая группа даёт тип токена. Пробелы и комментарии пропускаются, неизвестный символ вызывает ошибку, а позиция (строка и столбец, обе с 1) вычисляется по ходу:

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

Прогон на двух строках:

```python
source = 'let total = price * 3.5  # sale\nprint("done")'
for token in tokenize(source):
    print(f"{token.line}:{token.col:<3}{token.kind:8}{token.text!r}")
```

```text
1:1  KEYWORD 'let'
1:5  IDENT   'total'
1:11 OP      '='
1:13 IDENT   'price'
1:19 OP      '*'
1:21 NUMBER  '3.5'
2:1  KEYWORD 'print'
2:6  OP      '('
2:7  STRING  '"done"'
2:13 OP      ')'
2:14 EOF     ''
```

В правилах порядок значим: первым стоит число, затем строка и так далее; двухсимвольные операторы (`==`, `<=`) перечислены раньше односимвольных. Комментарий `# sale` и пробелы не попали в результат, а у каждого токена есть строка и столбец. Последним лексер выдаёт специальный токен конца ввода `EOF`: он избавляет парсер от проверок «а есть ли ещё токены».

## Ключевые слова и идентификаторы

Ключевое слово лексически — тот же идентификатор. Поэтому правило одно (`IDENT`), а после совпадения текст сверяется с набором ключевых слов:

```python
print([(t.kind, t.text) for t in tokenize("if iffy else elsewhere while_ x1")][:-1])
```

```text
[('KEYWORD', 'if'), ('IDENT', 'iffy'), ('KEYWORD', 'else'), ('IDENT', 'elsewhere'), ('IDENT', 'while_'), ('IDENT', 'x1')]
```

`iffy` и `elsewhere` — обычные имена: лексер читает идентификатор целиком (самое длинное совпадение) и только потом смотрит в таблицу. Если бы он искал слово `if` как префикс, `iffy` разобрался бы неверно.

## Ошибки

Лексическая ошибка — символ или последовательность, не подходящая ни под одно правило (неизвестный символ `@`, незакрытая строка). Хороший лексер сообщает позицию:

```python
for source in ['let x = 1 @ 2', 'print("abc', 'let y = 1\nlet z = $']:
    try:
        list(tokenize(source))
    except LexError as error:
        print(error)
```

```text
1:11: unexpected character '@'
1:7: unterminated string
2:9: unexpected character '$'
```

Сообщение содержит строку и столбец, а для незакрытой строки — осмысленный текст. Для этого в таблице есть отдельное правило `BADSTRING`: открывающая кавычка без закрывающей.

## Типичные ошибки новичков

- ❌ Делить код по пробелам (`text.split()`) → ✅ `1+2` без пробелов тоже должно давать три токена.
- ❌ Искать ключевые слова как префиксы → ✅ читать имя целиком и проверять по таблице.
- ❌ Не хранить позиции → ✅ строка и столбец нужны для всех сообщений об ошибках.
- ❌ Ставить короткие операторы раньше длинных (`<` до `<=`) → ✅ длинные первыми (см. [продвинутую теорию](advanced.ru.md)).
- ❌ Пытаться разбирать скобки регулярным выражением → ✅ вложенность — задача парсера.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Конвейер компилятора](../01-pipeline-and-interpreters/basics.ru.md), [конечные автоматы](../../../theory-of-computation/modules/06-finite-automata/overview.ru.md)

## Источники

- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [Python: re — регулярные выражения](https://docs.python.org/3/library/re.html)
- [Python: Lexical analysis](https://docs.python.org/3/reference/lexical_analysis.html)
