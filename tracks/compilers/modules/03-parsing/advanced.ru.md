---
title: "Синтаксический анализ: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 03-parsing
part: 2
tags: [parser, grammar, recursive-descent, pratt-parser, ast, ll1, error-recovery, ebnf, precedence]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Синтаксический анализ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Парсер Пратта

Если операторов много, функция на каждый уровень приоритета раздувается. **Парсер Пратта** (precedence climbing) сводит их к одной функции и таблице: у каждого оператора есть **сила связывания** слева и справа. Операнд забирает оператор, чья левая сила не меньше текущего порога. Асимметрия сил задаёт ассоциативность: правая сила меньше левой — правоассоциативный оператор.

Парсер на списке токенов (строк):

```python
INFIX = {"+": (1, 2), "-": (1, 2), "*": (3, 4), "/": (3, 4), "^": (6, 5)}   # (left, right) binding powers
PREFIX = {"-": 5}                                                            # prefix minus binds tighter than * but looser than ^


def parse_expr(tokens, min_bp=0):
    """Pratt parser: tokens is a list of strings consumed from the front."""
    token = tokens.pop(0)
    if token == "(":
        left = parse_expr(tokens, 0)
        tokens.pop(0)                                # the closing parenthesis
    elif token in PREFIX:
        left = (token, parse_expr(tokens, PREFIX[token]))
    else:
        left = token                                 # a number or a name
    while tokens and tokens[0] in INFIX:
        left_bp, right_bp = INFIX[tokens[0]]
        if left_bp < min_bp:
            break                                    # the operator belongs to an outer expression
        op = tokens.pop(0)
        left = (op, left, parse_expr(tokens, right_bp))
    return left


def show(tree):
    return tree if isinstance(tree, str) else f"({' '.join(show(part) for part in tree)})"
```

Прогон:

```python
for source in ["1 + 2 * 3", "1 - 2 - 3", "2 ^ 3 ^ 2", "- 2 ^ 2", "( 1 + 2 ) * 3"]:
    print(f"{source:16} {show(parse_expr(source.split()))}")
```

```text
1 + 2 * 3        (+ 1 (* 2 3))
1 - 2 - 3        (- (- 1 2) 3)
2 ^ 3 ^ 2        (^ 2 (^ 3 2))
- 2 ^ 2          (- (^ 2 2))
( 1 + 2 ) * 3    (* (+ 1 2) 3)
```

`2 ^ 3 ^ 2` разобрано как `2 ^ (3 ^ 2)`: у `^` силы `(6, 5)`, правая меньше левой, поэтому правый операнд снова забирает `^`. Вычитание, наоборот, левоассоциативно. Унарный минус имеет силу 5: он связывает слабее `^`, поэтому `- 2 ^ 2` — это `-(2 ^ 2)`, как и в Python. Новый оператор добавляется одной строкой таблицы, а не новой функцией.

## Левая рекурсия

Правило `expr → expr + term | term` корректно как грамматика, но при буквальной записи функция `expr` первым делом вызывает саму себя, не потребив токена, и рекурсия бесконечна:

```python
def expr_naive(tokens, pos):
    """expr -> expr '+' term | term, written literally: the first thing it does is call itself."""
    left, pos = expr_naive(tokens, pos)
    return left, pos


try:
    expr_naive(["1", "+", "2"], 0)
except RecursionError:
    print("RecursionError: a left-recursive rule never consumes a token before it recurses")


def expr_loop(tokens):
    """The fix: expr -> term { '+' term }, the recursion becomes a loop (and the tree stays left-leaning)."""
    tree, pos = tokens[0], 1
    while pos < len(tokens) and tokens[pos] == "+":
        tree, pos = ("+", tree, tokens[pos + 1]), pos + 2
    return tree


print(expr_loop(["1", "+", "2", "+", "3"]))
```

```text
RecursionError: a left-recursive rule never consumes a token before it recurses
('+', ('+', '1', '2'), '3')
```

Стандартное решение — заменить рекурсию циклом: `expr → term { + term }`. Дерево при этом остаётся левоассоциативным. Именно так устроены циклы в [основах](basics.ru.md).

## Множества FIRST и LL(1)

Рекурсивному спуску нужно выбрать альтернативу по ближайшему токену. Для этого считают **FIRST** — множество токенов, с которых может начинаться правило, и признак **nullable** (правило может быть пустым). Вычисление — итерация до неподвижной точки:

```python
def first_sets(grammar):
    """FIRST sets and nullable rules by fixed-point iteration. Terminals are names that are not rules."""
    first = {rule: set() for rule in grammar}
    nullable = set()
    changed = True
    while changed:
        changed = False
        for rule, alternatives in grammar.items():
            for alternative in alternatives:
                add, all_nullable = set(), True
                for symbol in alternative:
                    if symbol in grammar:
                        add |= first[symbol]
                        if symbol not in nullable:
                            all_nullable = False
                            break
                    else:
                        add.add(symbol)
                        all_nullable = False
                        break
                if all_nullable and rule not in nullable:
                    nullable.add(rule)
                    changed = True
                if not add <= first[rule]:
                    first[rule] |= add
                    changed = True
    return first, nullable
```

На грамматике выражений:

```python
GRAMMAR = {
    "expr": [["term", "expr_tail"]],
    "expr_tail": [["+", "term", "expr_tail"], []],     # [] is the empty alternative
    "term": [["NUM"], ["(", "expr", ")"]],
}
first, nullable = first_sets(GRAMMAR)
for rule in GRAMMAR:
    print(rule, sorted(first[rule]), "nullable" if rule in nullable else "")
```

```text
expr ['(', 'NUM'] 
expr_tail ['+'] nullable
term ['(', 'NUM'] 
```

`expr` и `term` начинаются с числа или скобки, а `expr_tail` — либо с `+`, либо пуст. Если у альтернатив одного правила множества FIRST не пересекаются, выбор по одному токену однозначен: грамматика пригодна для **LL(1)** (чтение слева направо, левый вывод, один токен вперёд). Пересечение означает конфликт:

```python
GRAMMAR = {
    "stmt": [["ID", "=", "expr"], ["ID", "(", "args", ")"]],     # both alternatives start with ID
    "expr": [["NUM"]],
    "args": [["NUM"]],
}
first, _ = first_sets(GRAMMAR)
firsts = [first[alt[0]] if alt[0] in GRAMMAR else {alt[0]} for alt in GRAMMAR["stmt"]]
print("alternatives of stmt start with:", firsts)
print("one-token lookahead can choose:", not (firsts[0] & firsts[1]))
```

```text
alternatives of stmt start with: [{'ID'}, {'ID'}]
one-token lookahead can choose: False
```

Обе альтернативы `stmt` начинаются с `ID`, поэтому одного токена мало. Решение — **левая факторизация** (вынести общий префикс: `stmt → ID ( "=" expr | "(" args ")" )`) либо заглянуть на два токена вперёд, как делает `statement` в [основах](basics.ru.md) для присваивания.

## Неоднозначность

Грамматика **неоднозначна**, если у одного текста больше одного дерева. Классика — «висячий else»: в `if a if b x else y` к какому `if` относится `else`? Парсер выбирает по правилу «к ближайшему»:

```python
def statement(tokens):
    """S -> 'if' COND S [ 'else' S ] | NAME. Without braces the grammar is ambiguous."""
    token = tokens.pop(0)
    if token != "if":
        return token
    condition, then = tokens.pop(0), statement(tokens)
    otherwise = None
    if tokens and tokens[0] == "else":               # greedy: the else goes to the nearest unmatched if
        tokens.pop(0)
        otherwise = statement(tokens)
    return ("if", condition, then, otherwise)


print(statement("if a if b x else y".split()))
```

```text
('if', 'a', ('if', 'b', 'x', 'y'), None)
```

Здесь `else` прикреплён к внутреннему `if b`. В языках с обязательными фигурными скобками (как мини-язык) проблемы нет вовсе. Приоритеты операторов тоже способ убрать неоднозначность: `1 + 2 * 3` имеет два дерева, пока не заданы приоритеты.

## Дерево разбора и AST

**Дерево разбора** повторяет применение правил грамматики со всеми скобками и служебными токенами, **AST** хранит только суть. Рекурсивный спуск обычно строит AST сразу: скобки уже учтены структурой вызовов, а точки с запятой потреблены и отброшены. Лишние узлы в дереве усложняют все следующие этапы.

## Семейства парсеров

| Семейство | Как работает | Особенности |
|---|---|---|
| Рекурсивный спуск (LL) | сверху вниз, функция на правило | простой, понятные ошибки, нет левой рекурсии |
| Парсер Пратта | сверху вниз, таблица сил связывания | удобен для выражений |
| LR, LALR (yacc, bison) | снизу вверх по таблицам | мощнее LL, левая рекурсия допустима, ошибки сложнее |
| PEG и packrat | упорядоченный выбор с запоминанием результатов | нет неоднозначности, но порядок альтернатив важен |

Подробнее — в [экспертной теории](expert.ru.md).

## Лучшие практики

- Сначала запишите грамматику (EBNF), потом код: функции повторяют правила.
- Выражения разбирайте таблицей приоритетов (Пратт), инструкции — рекурсивным спуском.
- Каждая ветка должна продвигать позицию или завершаться ошибкой.
- Сообщения об ошибках: позиция, ожидалось, найдено; одну ошибку не раздувайте в каскад.
- Покрывайте тестами таблицу «входной текст → ожидаемое S-выражение» и отдельно ошибки.

## Частые ошибки

- ❌ Левая рекурсия в рекурсивном спуске → ✅ цикл.
- ❌ Конфликтующие альтернативы без общего префикса → ✅ левая факторизация или два токена вперёд.
- ❌ Приоритет «вшит» в вычисление → ✅ приоритет в таблице или в структуре грамматики.
- ❌ Правоассоциативный оператор (`^`) разобран как левоассоциативный → ✅ правая сила меньше левой.

## Сравнение с другими технологиями

- **Генераторы парсеров** (ANTLR, yacc/bison, tree-sitter) строят парсер по грамматике; ручной разбор проще отлаживать и лучше диагностирует.
- В [C#](../../../csharp/overview.ru.md) парсер Roslyn написан вручную (рекурсивный спуск) ради качества ошибок и инкрементального разбора.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [Контекстно-свободные языки](../../../theory-of-computation/modules/07-context-free-languages/overview.ru.md), [лексический анализ](../02-lexing/advanced.ru.md)

## Источники

- [Crafting Interpreters: Parsing Expressions](https://craftinginterpreters.com/parsing-expressions.html)
- [Pratt, Top Down Operator Precedence (1973)](https://tdop.github.io/)
- [matklad: Simple but Powerful Pratt Parsing](https://matklad.github.io/2020/04/13/simple-but-powerful-pratt-parsing.html)
- [Python: Full Grammar specification](https://docs.python.org/3/reference/grammar.html)
