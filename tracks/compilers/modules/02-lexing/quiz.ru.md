---
title: "Лексический анализ: квиз"
lang: ru
track: compilers
kind: module
doc: quiz
slug: 02-lexing
part: 4
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Лексический анализ: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз**

## Подготовка

Для вопросов с кодом нужен лексер из [основ](basics.ru.md):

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

## 🟢 Базовые

**1.** Что получает парсер от лексера?

- A. Исходный текст целиком
- B. Поток токенов без пробелов и комментариев
- C. Готовое значение программы
- D. Машинный код

<details>
<summary>Ответ</summary>

**B.** Лексер отбрасывает пробелы и комментарии и выдаёт токены с позициями. См. [основы](basics.ru.md).
</details>

**2.** Как лексер определяет, что `iffy` — имя, а не ключевое слово `if`?

- A. Ищет `if` как префикс
- B. Читает идентификатор целиком и проверяет по таблице ключевых слов
- C. Проверяет длину
- D. Ничего не проверяет

<details>
<summary>Ответ</summary>

**B.** Префиксный поиск ошибся бы на `iffy`. См. [основы](basics.ru.md).
</details>

**3.** Что выведет код?

```python
tokens = list(tokenize("let x = 1\n  print(x)"))
print([(t.text, t.line, t.col) for t in tokens if t.text in ("let", "print", "x")])
```

```text
[('let', 1, 1), ('x', 1, 5), ('print', 2, 3), ('x', 2, 9)]
```

<details>
<summary>Ответ</summary>

Строки и столбцы считаются с 1: `let` — строка 1 столбец 1, `x` — 1:5; на второй строке два пробела, поэтому `print` стоит в столбце 3, а `x` в скобках — в столбце 9. См. [основы](basics.ru.md).
</details>

**4.** Что выведет код?

```python
try:
    list(tokenize('let s = "oops\nprint(s)'))
except LexError as error:
    print(error)
```

```text
1:9: unterminated string
```

<details>
<summary>Ответ</summary>

Незакрытая строка начинается в столбце 9 первой строки (`let s = "oops`), и сообщение указывает на её начало. См. [экспертную теорию](expert.ru.md).
</details>

**5.** Почему нельзя использовать `text.split()` вместо лексера?

<details>
<summary>Ответ</summary>

Токены не обязаны разделяться пробелами (`1+2`), а пробелы внутри строк не разделяют токены. См. [основы](basics.ru.md).
</details>

## 🟡 Продвинутые

**6.** Что выведет код?

```python
print([t.text for t in tokenize("a>=b==c")][:-1])
```

```text
['a', '>=', 'b', '==', 'c']
```

<details>
<summary>Ответ</summary>

Двухсимвольные операторы записаны раньше односимвольных, поэтому читаются целиком: `>=` и `==`. См. [продвинутую теорию](advanced.ru.md).
</details>

**7.** Что произойдёт, если в таблице правил `<` стоит раньше `<=`?

- A. Ничего
- B. `<=` никогда не будет распознан как один токен
- C. Лексер упадёт при запуске
- D. `<` перестанет распознаваться

<details>
<summary>Ответ</summary>

**B.** Регулярное выражение берёт первую подошедшую альтернативу. См. [продвинутую теорию](advanced.ru.md).
</details>

**8.** Какие утверждения о значимых отступах верны? (несколько верных)

- A. Лексер Python генерирует `INDENT` и `DEDENT`
- B. Отступы всегда игнорируются
- C. Для этого лексер хранит стек уровней отступа
- D. Парсер использует эти токены как границы блока

<details>
<summary>Ответ</summary>

**A, C и D.** См. [продвинутую теорию](advanced.ru.md).
</details>

**9.** Почему `#` внутри строкового литерала не начинает комментарий?

<details>
<summary>Ответ</summary>

Правило `STRING` потребляет всё между кавычками, поэтому `#` внутри попадает в токен строки. См. [продвинутую теорию](advanced.ru.md).
</details>

**10.** Какой автомат принимает числа с необязательной дробной частью? Что он делает с `1.`?

<details>
<summary>Ответ</summary>

Состояния «начало», «целая часть», «после точки», «дробная часть»; принимающие — целая и дробная. `1.` заканчивается в состоянии «после точки», которое не принимающее, поэтому строка отвергается. См. [продвинутую теорию](advanced.ru.md).
</details>

## 🔴 Экспертные

**11.** Можно ли описать вложенные блочные комментарии регулярным выражением? Что делают вместо этого?

<details>
<summary>Ответ</summary>

Нет: вложенность требует подсчёта, что выходит за возможности регулярных языков. Лексер хранит счётчик глубины. См. [экспертную теорию](expert.ru.md).
</details>

**12.** Как идентификаторы Python связаны с нормализацией Юникода?

<details>
<summary>Ответ</summary>

Идентификаторы нормализуются (NFKC): лигатура `ﬁ` превращается в `fi`, и это одно и то же имя. См. [экспертную теорию](expert.ru.md).
</details>

**13.** Почему движок `re` в Python не гарантирует самое длинное совпадение между альтернативами?

<details>
<summary>Ответ</summary>

Он перебирает альтернативы слева направо и берёт первую подошедшую, а не самую длинную (в отличие от автоматных лексеров). Поэтому длинные операторы записывают первыми. См. [экспертную теорию](expert.ru.md).
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)

## Источники

- [Crafting Interpreters: Scanning](https://craftinginterpreters.com/scanning.html)
- [Python: Lexical analysis](https://docs.python.org/3/reference/lexical_analysis.html)
