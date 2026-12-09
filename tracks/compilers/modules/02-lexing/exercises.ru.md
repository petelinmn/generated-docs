---
title: "Лексический анализ: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 02-lexing
part: 4
tags: [lexer, tokens, regex, finite-automata, maximal-munch, source-position, scanner]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Лексический анализ: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Упражнение 1 (🟢). Числа с экспонентой

Расширьте правило числа: поддержите экспоненту (`3e10`, `4.5E-3`). Выражение `6e` без цифр после `e` экспонентой не считается, а `7.` — число `7` без точки.

<details>
<summary>Подсказка</summary>

К шаблону числа добавьте необязательную группу `(?:[eE][-+]?\d+)?` после дробной части.
</details>

<details>
<summary>Решение</summary>

```python
import re

NUMBER = re.compile(r"\d+(?:\.\d+)?(?:[eE][-+]?\d+)?")


def numbers(text):
    return [m.group() for m in NUMBER.finditer(text)]


print(numbers("1 2.5 3e10 4.5E-3 6e 7."))
```

```text
['1', '2.5', '3e10', '4.5E-3', '6', '7']
```

Из `6e` взято число `6`, а `e` осталось «лишним» (в настоящем лексере оно стало бы именем); `7.` дало `7`, потому что точка без цифр после неё не входит в число.
</details>

## Упражнение 2 (🟡). Экранирование в строках

Напишите `unescape(body)`: превращает содержимое строкового литерала (между кавычками) в значение. Поддержите `\n`, `\t`, `\"` и `\\`; неизвестное экранирование вызывает ошибку с позицией.

<details>
<summary>Подсказка</summary>

Идите по символам; увидев `\`, берите следующий символ и ищите его в таблице.
</details>

<details>
<summary>Решение</summary>

```python
ESCAPES = {"n": "\n", "t": "\t", '"': '"', "\\": "\\"}


def unescape(body):
    """Turn the characters between the quotes of a string literal into its value."""
    out, i = [], 0
    while i < len(body):
        if body[i] == "\\":
            i += 1
            if i >= len(body) or body[i] not in ESCAPES:
                raise ValueError(f"bad escape at {i}")
            out.append(ESCAPES[body[i]])
        else:
            out.append(body[i])
        i += 1
    return "".join(out)


print(repr(unescape(r'a\tb\n\"c\"\\')))
try:
    unescape(r"bad \q")
except ValueError as error:
    print(error)
```

```text
'a\tb\n"c"\\'
bad escape at 5
```

Лексер сохраняет текст токена как есть, а значение строки вычисляется отдельным шагом: так проще сообщать об ошибках в экранировании с позицией.
</details>

## Упражнение 3 (🔴). Вложенные комментарии

Напишите `strip_block_comments(text)`: удаляет блочные комментарии `/* ... */`, допускающие вложенность. Незакрытый комментарий — ошибка.

<details>
<summary>Подсказка</summary>

Хранить нужно счётчик глубины. `/*` увеличивает его, `*/` уменьшает; символы копируются в результат, только когда глубина нулевая.
</details>

<details>
<summary>Решение</summary>

```python
def strip_block_comments(text):
    """Remove /* ... */ comments, which may be nested. Returns the text or raises on an unclosed comment."""
    out, depth, i = [], 0, 0
    while i < len(text):
        if text.startswith("/*", i):
            depth, i = depth + 1, i + 2
        elif text.startswith("*/", i) and depth:
            depth, i = depth - 1, i + 2
        else:
            if depth == 0:
                out.append(text[i])
            i += 1
    if depth:
        raise ValueError("unclosed comment")
    return "".join(out)


print(repr(strip_block_comments("a /* x /* y */ z */ b")))
try:
    strip_block_comments("a /* never closed")
except ValueError as error:
    print(error)
```

```text
'a  b'
unclosed comment
```

Результат `'a  b'` (два пробела): комментарий целиком удалён вместе с вложенным. Регулярное выражение так не справилось бы: подсчёт вложенности выходит за пределы регулярных языков.
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [квиз](quiz.ru.md)
