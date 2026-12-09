---
title: "Конвейер компилятора и интерпретаторы: экспертная теория"
lang: ru
track: compilers
kind: module
doc: expert
slug: 01-pipeline-and-interpreters
part: 3
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Конвейер компилятора и интерпретаторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры подвохов используют мини-язык из [основ](basics.ru.md):

```python
import re


def lex(text):
    """Source text -> list of tokens (numbers and one-character operators)."""
    tokens = []
    for number, op in re.findall(r"\s*(?:(\d+)|(.))", text):
        if number:
            tokens.append(("NUM", int(number)))
        elif op:
            tokens.append(("OP", op))
    return tokens


def parse(tokens):
    """Tokens -> AST. Precedence comes from the grammar levels: expr -> term -> factor."""
    pos = 0

    def peek():
        return tokens[pos] if pos < len(tokens) else (None, None)

    def take():
        nonlocal pos
        pos += 1
        return tokens[pos - 1]

    def expr():
        node = term()
        while peek() in (("OP", "+"), ("OP", "-")):
            node = ("bin", take()[1], node, term())
        return node

    def term():
        node = factor()
        while peek() in (("OP", "*"), ("OP", "/")):
            node = ("bin", take()[1], node, factor())
        return node

    def factor():
        kind, value = take()
        if kind == "NUM":
            return ("num", value)
        if (kind, value) == ("OP", "("):
            node = expr()
            take()                                   # the closing parenthesis
            return node
        if (kind, value) == ("OP", "-"):
            return ("neg", factor())
        raise SyntaxError(f"unexpected token {value!r}")

    return expr()


OPS = {"+": lambda a, b: a + b, "-": lambda a, b: a - b, "*": lambda a, b: a * b, "/": lambda a, b: a // b}


def evaluate(node):
    """Tree-walking interpreter: walks the AST every time it runs."""
    if node[0] == "num":
        return node[1]
    if node[0] == "neg":
        return -evaluate(node[1])
    return OPS[node[1]](evaluate(node[2]), evaluate(node[3]))


def compile_stack(node, code=None):
    """AST -> flat list of stack-machine instructions (post-order traversal)."""
    code = [] if code is None else code
    if node[0] == "num":
        code.append(("PUSH", node[1]))
    elif node[0] == "neg":
        compile_stack(node[1], code)
        code.append(("NEG", None))
    else:
        compile_stack(node[2], code)
        compile_stack(node[3], code)
        code.append(("BIN", node[1]))
    return code


def run_vm(code):
    """A stack virtual machine: one loop over the instructions."""
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "NEG":
            stack.append(-stack.pop())
        else:
            b, a = stack.pop(), stack.pop()
            stack.append(OPS[arg](a, b))
    return stack[0]
```

## Справочник

### Термины конвейера

| Термин | Значение |
|---|---|
| Токен | наименьшая значащая единица текста: тип и значение (и позиция) |
| Лексема | конкретная строка, из которой получен токен (`42`, `+`) |
| Дерево разбора (parse tree) | дерево, точно отражающее применение правил грамматики, включая скобки и служебные символы |
| AST | упрощённое дерево: только суть программы |
| IR (промежуточное представление) | форма программы между передней и задней частями: граф потока управления, SSA, трёхадресный код |
| Байт-код | компактный набор инструкций для виртуальной машины |
| Front end / back end | часть, зависящая от языка / от целевой машины |
| Bootstrapping, самоприменимость | компилятор языка, написанный на нём самом |
| Кросс-компиляция | сборка на одной платформе для другой |

### Реализации (по документации проектов)

| Система | Как выполняет программу |
|---|---|
| CPython | компилирует в байт-код, выполняет его в виртуальной машине; кэш байт-кода хранится в файлах `.pyc` |
| Java (JVM) | `javac` компилирует в байт-код; JVM интерпретирует и компилирует горячие участки (JIT) |
| .NET | компилятор создаёт IL; среда выполнения компилирует его JIT-ом, возможны предварительная компиляция (ReadyToRun) и AOT |
| C, C++, Rust, Go | AOT-компиляция в машинный код |
| JavaScript (V8) | интерпретатор и оптимизирующие JIT-компиляторы нескольких уровней |
| TypeScript | транспиляция в JavaScript |

> ⚠️ Проверить: детали по версиям — уровни JIT в V8, экспериментальный JIT в CPython 3.13, формат IL и режимы AOT в .NET — в этом материале не запускались и сверены только с общей документацией; уточняйте их в документации нужной версии.

### Виды анализа текста

| Подход | Описание | Когда |
|---|---|---|
| Рекурсивный спуск | функция на каждое правило грамматики | ручной парсер, понятные ошибки |
| Парсер Пратта | рекурсивный спуск с таблицей приоритетов операторов | выражения |
| LL/LR-генераторы (ANTLR, yacc/bison) | парсер строится по грамматике | большие грамматики |
| PEG | упорядоченный выбор альтернатив | компактные грамматики |

## Внутреннее устройство

**Порядок и вложенность.** Грамматика выражений делится на уровни по приоритету: каждый уровень вызывает следующий, более «тесный». Цикл `while` внутри уровня создаёт **левую ассоциативность** (`10 - 4 - 3` = `(10 - 4) - 3`), рекурсия вправо — правую (например, возведение в степень).

**Постфиксный обход.** Компиляция AST в стековый байт-код — обход «сначала операнды, потом операция». Поэтому выражение становится плоским списком без скобок, а виртуальной машине достаточно стека.

**Что теряется по пути.** Лексер отбрасывает пробелы и комментарии, парсер — скобки и служебные символы, а позиции сохраняются отдельно, чтобы сообщения об ошибках оставались точными. Оптимизатор может менять порядок и удалять код, поэтому для отладки хранят таблицы соответствия машинного кода исходным строкам.

**Самоприменимость.** Компилятор, написанный на собственном языке, требует начального компилятора («бутстрап»): первую версию собирают другим средством, а дальше язык собирает сам себя.

## Подвохи

### 1. Левая и правая ассоциативность

```python
tree = parse(lex("10 - 4 - 3"))
print(tree)
print(evaluate(tree), "(left-associative: (10 - 4) - 3);", "right-associative would give", 10 - (4 - 3))
```

```text
('bin', '-', ('bin', '-', ('num', 10), ('num', 4)), ('num', 3))
3 (left-associative: (10 - 4) - 3); right-associative would give 9
```

Парсер с циклом даёт левую ассоциативность: `10 - 4 - 3` равно 3. Рекурсия «вправо» дала бы 9, что неверно для вычитания.

### 2. Три вида ошибок

```python
import ast

for source in ["x = ", "x = undefined_name + 1", "x = 1 / 0"]:
    try:
        tree = ast.parse(source)                    # phase 1: syntax
    except SyntaxError:
        print(f"{source!r:28} -> SyntaxError, found before running anything")
        continue
    try:
        exec(compile(tree, "<demo>", "exec"), {})   # phase 2: execution
    except Exception as error:
        print(f"{source!r:28} -> {type(error).__name__} at run time")
```

```text
'x = '                       -> SyntaxError, found before running anything
'x = undefined_name + 1'     -> NameError at run time
'x = 1 / 0'                  -> ZeroDivisionError at run time
```

Одна и та же «ошибка в программе» обнаруживается в разные моменты, и это определяется этапом конвейера, а не серьёзностью.

### 3. Семантика деления

```python
import math

print("toy language, -7 / 2 =", evaluate(parse(lex("0 - 7 / 2"))), "and (0 - 7) / 2 =", evaluate(parse(lex("(0 - 7) / 2"))))
print("floor division:", -7 // 2, "| truncation toward zero, as in C:", math.trunc(-7 / 2))
```

```text
toy language, -7 / 2 = -3 and (0 - 7) / 2 = -4
floor division: -4 | truncation toward zero, as in C: -3
```

Целочисленное деление отрицательных чисел зависит от языка: Python округляет вниз (`//`), C усекает к нулю. Мини-язык унаследовал поведение Python, поэтому `(0 - 7) / 2` равно `-4`. Семантику операций нужно фиксировать в спецификации языка.

### 4. Анализ при каждом запуске

```python
parses = 0


def parse_counted(tokens):
    global parses
    parses += 1
    return parse(tokens)


source, runs = "2 + 3 * (4 - 1)", 1000

for _ in range(runs):                              # naive: analyse the source again on every run
    evaluate(parse_counted(lex(source)))
print("re-analysing every run:", parses, "parses")

parses = 0
code = compile_stack(parse_counted(lex(source)))   # compile once...
for _ in range(runs):
    run_vm(code)                                   # ...run many times
print("compile once:", parses, "parse")
```

```text
re-analysing every run: 1000 parses
compile once: 1 parse
```

Если исходный текст многократно разбирается заново, это пустая трата: однократная компиляция и повторное выполнение снимают накладные расходы.

### 5. Байт-код зависит от версии

Набор инструкций и формат `.pyc` меняются между версиями CPython, поэтому байт-код нельзя считать стабильным интерфейсом. Это относится и к JVM и IL лишь в смысле расширений: у них формат версионирован и закреплён спецификацией.

### 6. «Быстрый компилятор» ≠ «быстрый код»

Быстрое выполнение даёт сложная оптимизация, которая замедляет компиляцию; JIT и AOT выбирают разные точки этого компромисса.

## Компромиссы и альтернативы

- **Интерпретатор по дереву:** проще всего, но медленнее; хорош для прототипа и небольших языков.
- **Байт-код:** быстрее и компактнее, но нужны компилятор и виртуальная машина.
- **AOT:** быстрый запуск и предсказуемая скорость, но нет оптимизаций по реальному профилю работы.
- **JIT:** оптимизации по фактическому поведению, но прогрев, расход памяти и сложность реализации.
- **Транспиляция:** переиспользует зрелую среду целевого языка, но наследует его ограничения и усложняет отладку.

## Вопросы с собеседований

<details>
<summary>1. Чем компилятор отличается от интерпретатора?</summary>

Компилятор переводит программу в другое представление, которое запускают отдельно; интерпретатор выполняет программу сразу. На практике подходы комбинируют (байт-код, JIT). См. [основы](basics.ru.md).
</details>

<details>
<summary>2. Назовите этапы конвейера.</summary>

Лексический анализ, синтаксический анализ (AST), семантический анализ, промежуточное представление и оптимизации, генерация кода, выполнение.
</details>

<details>
<summary>3. Что такое AST и чем он отличается от дерева разбора?</summary>

AST хранит только суть программы (операции и значения), а дерево разбора — полную структуру применения правил грамматики со скобками и служебными символами.
</details>

<details>
<summary>4. (С подвохом) Python — интерпретируемый язык. Значит ли это, что компиляции нет?</summary>

Нет. CPython компилирует исходный текст в байт-код и выполняет его в виртуальной машине. «Интерпретируемый» описывает реализацию, а не язык.
</details>

<details>
<summary>5. Откуда берётся приоритет операторов?</summary>

Из структуры грамматики и парсера: операторы с более высоким приоритетом разбираются на более глубоком уровне.
</details>

<details>
<summary>6. Что такое левая ассоциативность и как её получить в рекурсивном спуске?</summary>

Выражение `a - b - c` читается как `(a - b) - c`. В парсере это цикл `while`, который на каждой итерации строит узел с накопленным левым операндом.
</details>

<details>
<summary>7. Зачем нужен байт-код?</summary>

Он выносит дорогой разбор и анализ в однократную компиляцию, а выполнение делает быстрым циклом по плоскому списку инструкций; код переносим между платформами с виртуальной машиной.
</details>

<details>
<summary>8. Чем AOT отличается от JIT?</summary>

AOT компилирует всё до запуска, JIT — во время работы по горячим участкам, пользуясь профилем выполнения. AOT быстрее стартует, JIT может оптимизировать по фактическому поведению.
</details>

<details>
<summary>9. Что такое транспилятор?</summary>

Компилятор, у которого результат — исходный код на другом высокоуровневом языке, например TypeScript в JavaScript.
</details>

<details>
<summary>10. Зачем делят компилятор на front end и back end?</summary>

Общее промежуточное представление позволяет сочетать `N` языков и `M` архитектур, написав `N + M` компонентов вместо `N × M` (так устроен LLVM).
</details>

<details>
<summary>11. (С подвохом) Выражение `x = undefined_name` в Python — синтаксическая ошибка?</summary>

Нет. Оно синтаксически верно и разбирается; `NameError` возникнет только при выполнении.
</details>

<details>
<summary>12. Что такое самоприменимость компилятора?</summary>

Компилятор, написанный на том же языке, который он компилирует. Начальную версию собирают другим средством.
</details>

<details>
<summary>13. Зачем хранить позиции токенов и узлов AST?</summary>

Чтобы сообщения об ошибках указывали точное место и чтобы отладчик мог сопоставлять выполняемый код с исходным.
</details>

<details>
<summary>14. Почему вычислять выражения слева направо без грамматики неверно?</summary>

Игнорируется приоритет: `2 + 3 * 4` даст 20 вместо 14.
</details>

## Шпаргалка

- Конвейер: текст → токены → AST → проверки → IR → код → выполнение.
- Front end зависит от языка, back end — от машины.
- Приоритет и ассоциативность — свойства грамматики/парсера.
- Байт-код = компиляция один раз, выполнение много раз.
- AOT vs JIT: старт и предсказуемость против оптимизации по профилю.
- Синтаксические ошибки — до запуска, остальные — зависят от этапа проверки.

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- [Контекстно-свободные языки](../../../theory-of-computation/modules/07-context-free-languages/overview.ru.md), [платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [Python: Data model и code objects](https://docs.python.org/3/reference/datamodel.html)
- [Python: Floor division](https://docs.python.org/3/reference/expressions.html#binary-arithmetic-operations)
- [LLVM Language Reference](https://llvm.org/docs/LangRef.html)
