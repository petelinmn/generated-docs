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
updated: 2026-12-24
---

# Лексический анализ: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [конвейер компилятора и интерпретаторы](../01-pipeline-and-interpreters/overview.ru.md), регулярные выражения · **Время:** ~1,5 ч

## О чём этот модуль

[Модуль 01](../01-pipeline-and-interpreters/basics.ru.md) показал конвейер, первая стадия которого — лексер. Здесь она разбирается подробно: пререквизитом служат регулярные выражения. К концу модуля читатель умеет:

- объяснить, что такое токен и какие категории токенов бывают;
- записать правила лексера таблицей регулярных выражений и понять роль порядка правил;
- отличать ключевые слова от идентификаторов и пропускать комментарии;
- выдавать лексические ошибки с позицией.

## Модель: разбиение на слова

**Лексер** (lexer, scanner) превращает поток символов в поток **токенов**: слов языка с типом, текстом (**лексемой**) и позицией. Аналогия — чтение предложения по словам, не по буквам: «let total = price» сразу видится как «ключевое слово, имя, знак равенства, имя». Лексер нужен, чтобы парсер работал с готовыми словами и не заботился о пробелах, комментариях и записи чисел. Правила лексера — регулярные выражения для каждого вида токенов: число, строка, идентификатор, оператор. Из нескольких правил, которые подходят в данном месте, побеждает **самое длинное совпадение** (maximal munch): `>=` — один токен, а не `>` и `=`. Чтобы лексер не терял символы, в конец списка добавляют правило «любой другой символ», которое сообщает об ошибке.

```mermaid
flowchart LR
  T["let total = price * 3.5  # sale"] --> L["лексер"]
  L --> K["KEYWORD let"]
  L --> I["IDENT total"]
  L --> O["OP ="]
  L --> N["NUMBER 3.5"]
```

## Подготовка

Нужен Python 3.12 или новее (в версиях до 3.12 `tokenize` сообщает о незакрытой строке иначе); пример запускается командой `python app.py` и не требует библиотек.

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

## Сценарий: поиск TODO в комментариях и порядок правил

Практическая задача: найти в исходном файле все пометки `TODO`, но только в комментариях. Поиск по тексту находит и строку-литерал. Лексер из стандартной библиотеки Python (`tokenize`) отличает комментарии от строк по типу токена. Затем показано, почему при ручной записи правил порядок альтернатив решает исход: «самое длинное совпадение» для `>=`.

`app.py`:

```python
import io
import re
import tokenize

SOURCE = '''\
def check(x):
    # TODO: validate x
    message = "TODO: this is text, not a comment"
    if x >= 10:  # TODO tune the limit
        return message
    return x <= 3
'''

# 1. A plain text search cannot tell comments from string contents
naive = [i for i, line in enumerate(SOURCE.splitlines(), 1) if "TODO" in line]
print("naive grep lines:", naive)

# 2. A lexer sees token kinds: only COMMENT tokens count
tokens = list(tokenize.generate_tokens(io.StringIO(SOURCE).readline))
todos = [(t.start[0], t.string) for t in tokens if t.type == tokenize.COMMENT and "TODO" in t.string]
print("comment TODOs:", todos)

# 3. Longest match: >= and <= are single tokens
ops = [t.string for t in tokens if t.type == tokenize.OP]
print("operators:", ops)

# 4. A tiny lexer by hand: the order of alternatives decides the result
SPEC = r"(?P<NUM>\d+)|(?P<OP>>=|<=|==|[<>=+*])|(?P<SKIP>\s+)"
def lex(text, spec):
    return [(m.lastgroup, m.group()) for m in re.finditer(spec, text) if m.lastgroup != "SKIP"]

print("longest first:", lex("a>=1".replace("a", "7"), SPEC))
WRONG = r"(?P<NUM>\d+)|(?P<OP>[<>=+*]|>=|<=|==)|(?P<SKIP>\s+)"
print("short first:  ", lex("7>=1", WRONG))

# 5. Errors carry a position: the lexer knows line and column
try:
    list(tokenize.generate_tokens(io.StringIO('x = "unterminated\n').readline))
except tokenize.TokenError as error:
    print("TokenError:", error.args[0])
except SyntaxError as error:
    print("SyntaxError:", error.msg, error.args[1][1:3])
```

```text
naive grep lines: [2, 3, 4]
comment TODOs: [(2, '# TODO: validate x'), (4, '# TODO tune the limit')]
operators: ['(', ')', ':', '=', '>=', ':', '<=']
longest first: [('NUM', '7'), ('OP', '>='), ('NUM', '1')]
short first:   [('NUM', '7'), ('OP', '>'), ('OP', '='), ('NUM', '1')]
TokenError: unterminated string literal (detected at line 1)
```

### Разбор

- Поиск подстроки `TODO` нашёл строки 2, 3 и 4, но строка 3 — это значение строки `"TODO: this is text, not a comment"`, а не комментарий. Без знания структуры текст нельзя отличить комментарий от литерала.
- Лексер выдаёт токены с типами, поэтому условие `t.type == tokenize.COMMENT` отбирает ровно два настоящих комментария: `(2, '# TODO: validate x')` и `(4, '# TODO tune the limit')`. Лексеру известно, что строка закрылась и после неё продолжился текст, а не комментарий. Этим пользуются подсветка синтаксиса, линтеры и форматировщики.
- Операторы `>=` и `<=` выданы как одиночные токены: лексер берёт самое длинное совпадение (maximal munch).
- В собственной таблице правил порядок альтернатив определяет результат: когда `>=` стоит раньше `>`, получается один токен `('OP', '>=')`. Если поставить `[<>=+*]` первым, регулярное выражение возьмёт `>`, а затем `=`: два токена вместо одного, и парсер увидит неверную программу, хотя ошибки лексер не сообщит.
- Незакрытая строка приводит к `TokenError` с позицией: лексер знает строку, на которой ошибка обнаружена. Хорошее сообщение о лексической ошибке начинается с позиции.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| подсветка синтаксиса, поиск по структуре кода | лексер (токены с типами) | поиск подстроки или `grep` |
| язык с пробельными блоками, сложными строками | написанный вручную лексер | одно регулярное выражение |
| простой формат (INI, логи) | регулярные выражения построчно | полноценный лексер: избыточно |
| язык с вложенностью (скобки, теги) | лексер + парсер | регулярные выражения: вложенность им недоступна |
| сообщения об ошибках с позицией | токены со строкой и столбцом | позиция вычисляется заново для каждой ошибки |
| промышленный язык | генератор лексеров (flex, re2c) или стандартный `tokenize` | свой лексер с нуля |

Сравнение с аналогами: Лексер строится на тех же регулярных языках, что и [конечные автоматы](../../../theory-of-computation/modules/06-finite-automata/overview.ru.md): таблица правил компилируется в автомат, который читает символы за один проход. В [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md) и [Python](../../../python/overview.ru.md) для небольших задач хватает `re`, но промышленные компиляторы пишут лексеры вручную ради скорости и точных сообщений. Парсеры без отдельного лексера (PEG-парсеры, комбинаторы) работают прямо по символам: проще для небольших языков, но труднее для токенов, зависящих от контекста.

## Попробуйте сами

1. Поставьте в `SOURCE` строку `x = "a" # not a TODO`. Найдёт ли лексерный поиск `TODO`?
2. Вызовите `lex("7 @ 1", SPEC)`. Что вернётся и что это значит для лексера без правила на «любой символ»?
3. Добавьте к `SPEC` правило `(?P<MISMATCH>.)` в конец и повторите. Что изменится?

<details>
<summary>Ответы</summary>

1. Да, но только в настоящем комментарии: слова `# not a TODO` лежат уже после закрытой строки и образуют токен `COMMENT`, поэтому поиск вернёт этот комментарий. Литерал `"a"` не затронут. Лексерный поиск ловит все комментарии, а не только вида «`# TODO: …`».
2. Вернётся `[('NUM', '7'), ('NUM', '1')]`: символ `@` пропущен без сообщения, потому что `finditer` молча перескакивает несовпавшие символы. Лексер без правила на «любой другой символ» теряет ввод и не замечает ошибку.
3. Получится `[('NUM', '7'), ('MISMATCH', '@'), ('NUM', '1')]`: символ превращается в токен `MISMATCH`, и лексер может сообщить об ошибке с позицией. Правило «любой символ» всегда ставится последним.

</details>

## Итоги

- Лексер превращает символы в токены с типом, лексемой и позицией; парсер работает только с токенами.
- Правила лексера — регулярные выражения; при совпадении нескольких побеждает самое длинное, а при равенстве — первое в списке.
- Ключевые слова распознают как идентификаторы и затем сверяют с таблицей; пробелы и комментарии пропускают.
- Правило «любой другой символ» нужно, чтобы не терять ввод и сообщать лексическую ошибку с позицией.
- Лексер отличает комментарий от строки, чего не умеет поиск по тексту.

**Дальше:** как из токенов собирается дерево программы — в [модуле 03](../03-parsing/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Конвейер компилятора](../01-pipeline-and-interpreters/basics.ru.md), [конечные автоматы](../../../theory-of-computation/modules/06-finite-automata/overview.ru.md)

## Источники

- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [Python: re — регулярные выражения](https://docs.python.org/3/library/re.html)
- [Python: Lexical analysis](https://docs.python.org/3/reference/lexical_analysis.html)
