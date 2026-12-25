---
title: "Конвейер компилятора и интерпретаторы: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 01-pipeline-and-interpreters
part: 1
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-24
---

# Конвейер компилятора и интерпретаторы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** уверенное программирование, рекурсия · **Время:** ~1,5 ч

## О чём этот модуль

Трек посвящён тому, как исходный текст превращается в работающую программу. Модуль открывает его: он предполагает уверенное программирование и понимание рекурсии. К концу модуля читатель умеет:

- назвать стадии конвейера: лексер, парсер, анализ, генерация кода, выполнение;
- отличать компилятор от интерпретатора, JIT и транспилятора;
- увидеть каждую стадию на настоящем интерпретаторе (токены, дерево, байт-код);
- определить по тексту ошибки, на какой стадии она возникла.

## Модель: конвейер преобразований

**Компилятор** переводит программу из одной формы в другую, а **интерпретатор** выполняет её. Аналогия — перевод книги: переводчик (компилятор) сначала переводит всю книгу, и результат читают отдельно, а синхронный переводчик (интерпретатор) переводит речь по ходу. Между «текст» и «выполнение» лежит цепочка стадий, и каждая принимает результат предыдущей: **лексер** (lexer) режет текст на **токены** (слова языка); **парсер** (parser) собирает токены в **дерево** (AST, abstract syntax tree), отражающее структуру; **анализ** проверяет смысл (имена, типы); **генерация кода** превращает дерево в **байт-код** (команды виртуальной машины) или машинный код; **виртуальная машина** или процессор выполняет его. Почти любая система сочетает подходы: CPython компилирует в байт-код и интерпретирует его, а Java добавляет **JIT** (just-in-time, компиляцию «на лету» горячих участков в машинный код).

```mermaid
flowchart LR
  S["исходный текст"] --> L["лексер<br/>токены"] --> P["парсер<br/>AST"] --> A["анализ<br/>имена, типы"] --> G["генерация<br/>байт-код"] --> V["виртуальная<br/>машина"]
```

## Подготовка

Нужен CPython 3.12 или новее (вывод показан для 3.13); пример запускается командой `python app.py` и не требует библиотек. Вывод `dis` меняется между версиями.

## Что такое компилятор и интерпретатор

- **Компилятор** читает программу целиком и производит другую программу: машинный код, байт-код или текст на другом языке. Результат запускают отдельно.
- **Интерпретатор** читает программу и сразу выполняет её, не создавая отдельного результата.

Разница в том, *когда* происходит работа. На практике многие системы объединяют оба подхода: CPython компилирует исходный текст в байт-код и интерпретирует его в виртуальной машине; Java компилирует в байт-код, а JVM интерпретирует и компилирует горячие участки в машинный код «на лету» (JIT).

## Этапы конвейера

| Этап | Вход → выход | Что делает |
|---|---|---|
| Лексический анализ (lexing) | текст → токены | делит текст на слова языка: числа, имена, операторы |
| Синтаксический анализ (parsing) | токены → AST | строит дерево по грамматике языка |
| Семантический анализ | AST → AST с типами и именами | проверяет смысл: объявлены ли имена, совпадают ли типы |
| Промежуточное представление и оптимизации | AST → IR | упрощает и ускоряет программу независимо от целевой машины |
| Генерация кода | IR → машинный код или байт-код | выбирает инструкции целевой машины |
| Выполнение | код → результат | процессор или виртуальная машина |

**Токен** — наименьший значащий кусок текста (число `42`, оператор `+`, имя `x`). **AST** (abstract syntax tree, абстрактное синтаксическое дерево) — дерево, в котором узлы — операции, а листья — значения, а скобки и пробелы уже отброшены.

## Мини-язык: полный конвейер за 70 строк

Дальше используется маленький язык арифметики: целые числа, `+ - * /`, скобки и унарный минус. Код ниже — весь конвейер: лексер, парсер, интерпретатор по дереву, компилятор в байт-код стековой машины и сама машина. Его части подробно разбираются в следующих модулях трека.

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

Прогон полного конвейера на выражении `2 + 3 * (4 - 1)`:

```python
source = "2 + 3 * (4 - 1)"
tokens = lex(source)
tree = parse(tokens)
code = compile_stack(tree)
print(tokens)
print(tree)
print(code)
print("interpreted:", evaluate(tree), "| on the VM:", run_vm(code))
```

```text
[('NUM', 2), ('OP', '+'), ('NUM', 3), ('OP', '*'), ('OP', '('), ('NUM', 4), ('OP', '-'), ('NUM', 1), ('OP', ')')]
('bin', '+', ('num', 2), ('bin', '*', ('num', 3), ('bin', '-', ('num', 4), ('num', 1))))
[('PUSH', 2), ('PUSH', 3), ('PUSH', 4), ('PUSH', 1), ('BIN', '-'), ('BIN', '*'), ('BIN', '+')]
interpreted: 11 | on the VM: 11
```

Токены — плоский список; дерево показывает, что умножение вложено глубже и выполняется раньше сложения; байт-код — это обход дерева «сначала операнды, потом операция» (постфиксный порядок), а стековая машина кладёт значения в стек и применяет операции к верхним двум. Интерпретатор и виртуальная машина дают одно значение 11.

## Приоритет операций приходит из грамматики

Парсер в `mini_lib` устроен по уровням: `expr` (сложение и вычитание) вызывает `term` (умножение и деление), который вызывает `factor` (числа, скобки, минус). Чем глубже уровень, тем плотнее он «связывает» операнды. Наивное вычисление слева направо ошибается:

```python
def left_to_right(tokens):
    """A naive evaluator that ignores precedence."""
    result = tokens[0][1]
    for i in range(1, len(tokens), 2):
        result = OPS[tokens[i][1]](result, tokens[i + 1][1])
    return result

tokens = lex("2 + 3 * 4")
print("naive:", left_to_right(tokens), "| grammar-based:", evaluate(parse(tokens)))
```

```text
naive: 20 | grammar-based: 14
```

Ответ 14 правильный: умножение вычисляется внутри `term`, раньше сложения.

## Компилировать один раз, выполнять много раз

Интерпретатор, который разбирает текст при каждом запуске, повторяет одну и ту же работу. Если программу выполняют много раз, анализ выгодно сделать однократно:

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

На этой идее строятся байт-код и компиляция: дорогая подготовка выносится из горячего пути.

## Конвейер реального языка

Python содержит те же этапы и даёт к ним доступ из стандартной библиотеки: `tokenize` (токены), `ast` (дерево), `compile` (код) и `exec` (выполнение):

```python
import ast
import io
import tokenize

source = "x = 1 + 2"
print([tokenize.tok_name[t.type] for t in tokenize.generate_tokens(io.StringIO(source).readline)])
print(ast.dump(ast.parse(source)))
code = compile(source, "<demo>", "exec")        # AST -> bytecode in a code object
namespace = {}
exec(code, namespace)                           # the bytecode runs on CPython's virtual machine
print(namespace["x"], code.co_consts)
```

```text
['NAME', 'OP', 'NUMBER', 'OP', 'NUMBER', 'NEWLINE', 'ENDMARKER']
Module(body=[Assign(targets=[Name(id='x', ctx=Store())], value=BinOp(left=Constant(value=1), op=Add(), right=Constant(value=2)))], type_ignores=[])
3 (3, None)
```

Строка `x = 1 + 2` разбита на имя, оператор, числа и конец строки. Дерево показывает присваивание, в правой части которого сложение двух констант. Результат компиляции `co_consts` содержит уже `3`: компилятор заранее вычислил `1 + 2` (свёртка констант, см. [оптимизации](../07-intermediate-representation/overview.ru.md)). Вывод проверен на Python 3.10; содержимое байт-кода и некоторые подробности от версии к версии меняются.

## Типичные ошибки новичков

- ❌ Считать, что «интерпретируемый язык» не имеет компиляции → ✅ почти все интерпретаторы сначала строят дерево или байт-код.
- ❌ Вычислять выражение слева направо без грамматики → ✅ приоритет задаёт структура парсера.
- ❌ Писать разбор регулярными выражениями для вложенных конструкций → ✅ скобки требуют рекурсии (см. [контекстно-свободные языки](../../../theory-of-computation/modules/07-context-free-languages/overview.ru.md)).
- ❌ Смешивать «быстро компилируется» и «быстро выполняется» → ✅ это независимые свойства.

## Сценарий: конвейер настоящего CPython на одной строке

Выражение `total = price * 3 + 2` проходит через четыре стадии стандартного интерпретатора CPython 3.13, и скрипт показывает результат каждой: токены (`tokenize`), абстрактное синтаксическое дерево (`ast`), байт-код (`dis`) и выполнение в виртуальной машине (`exec`). Затем три строки с ошибками показывают, на какой стадии обнаруживается каждая.

`app.py`:

```python
import ast
import dis
import io
import tokenize

source = "total = price * 3 + 2"

# Stage 1: lexing -> tokens
tokens = [t.string for t in tokenize.generate_tokens(io.StringIO(source).readline) if t.string.strip()]
print("tokens:", tokens)

# Stage 2: parsing -> abstract syntax tree
tree = ast.parse(source)
print(ast.dump(tree.body[0], indent=2))

# Stage 3: code generation -> bytecode of the virtual machine
code = compile(tree, "<demo>", "exec")
dis.dis(code)

# Stage 4: execution in the virtual machine
namespace = {"price": 5}
exec(code, namespace)
print("total =", namespace["total"])

# Where an error appears tells which stage found it
for text in ("total = price * ", "total = missing + 1", "total = 1 / 0"):
    try:
        exec(compile(text, "<demo>", "exec"), {})
    except Exception as error:
        print(f"{text!r:24} -> {type(error).__name__}: {error}")
```

```text
tokens: ['total', '=', 'price', '*', '3', '+', '2']
Assign(
  targets=[
    Name(id='total', ctx=Store())],
  value=BinOp(
    left=BinOp(
      left=Name(id='price', ctx=Load()),
      op=Mult(),
      right=Constant(value=3)),
    op=Add(),
    right=Constant(value=2)))
  0           RESUME                   0

  1           LOAD_NAME                0 (price)
              LOAD_CONST               0 (3)
              BINARY_OP                5 (*)
              LOAD_CONST               1 (2)
              BINARY_OP                0 (+)
              STORE_NAME               1 (total)
              RETURN_CONST             2 (None)
total = 17
'total = price * '       -> SyntaxError: invalid syntax (<demo>, line 1)
'total = missing + 1'    -> NameError: name 'missing' is not defined
'total = 1 / 0'          -> ZeroDivisionError: division by zero
```

### Разбор

- Лексер разбил строку на 7 токенов: `total`, `=`, `price`, `*`, `3`, `+`, `2`. Пробелы исчезли, а каждый токен получил тип (имя, оператор, число). Дальше программа — последовательность токенов, а не текст.
- Дерево `Assign(targets=[Name('total')], value=BinOp(BinOp(price * 3) + 2))` показывает приоритет: умножение вложено в сложение, потому что оно связывает сильнее. Скобок в тексте не было, структура возникла из грамматики.
- Байт-код — линейный список команд стековой машины: `LOAD_NAME price`, `LOAD_CONST 3`, `BINARY_OP *`, `LOAD_CONST 2`, `BINARY_OP +`, `STORE_NAME total`. Дерево «выпрямилось» в порядок вычисления: оба операнда кладутся на стек, затем операция снимает их и кладёт результат. Номера команд и названия зависят от версии CPython; идея неизменна.
- Результат `total = 17` для `price = 5`: `5 * 3 + 2`.
- Ошибка в синтаксисе (`price * ` без правого операнда) обнаружена при `compile`, до того как что-то выполнилось: это стадия разбора. `NameError` на неизвестное имя и `ZeroDivisionError` возникают только при выполнении: компилятор не знает значений. По тексту ошибки видно, какой стадии она принадлежит.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| быстрые итерации, скрипты, REPL | интерпретатор (Python, JavaScript) | компиляция с долгой сборкой |
| максимальная скорость и малая память | AOT-компиляция в машинный код (Rust, Go, C) | интерпретатор |
| переносимость между платформами | байт-код и виртуальная машина (Java, C#) | машинный код под каждую платформу |
| язык поверх существующей платформы | транспилятор (TypeScript → JavaScript) | собственный генератор машинного кода |
| встроить язык правил в продукт | небольшой интерпретатор дерева | полноценный компилятор |
| выполнять пользовательский код безопасно | интерпретатор с ограничениями, песочница | `eval` в основном процессе |

Сравнение с аналогами: [Python](../../../python/overview.ru.md) — интерпретатор поверх байт-кода; [Go](../../../golang/overview.ru.md) и [Rust](../../../rust/overview.ru.md) компилируются заранее (AOT, ahead-of-time) в машинный код; [C#](../../../csharp/overview.ru.md) и Java — в байт-код с JIT; [TypeScript](../../../typescript/overview.ru.md) транслируется в JavaScript. Для сравнения по критериям: время запуска (интерпретатор быстрее стартует), скорость в установившемся режиме (AOT и JIT быстрее), переносимость (байт-код выигрывает), диагностика ошибок (компиляция ловит часть ошибок до запуска). Теоретические основы — автоматы и грамматики в [теории вычислений](../../../theory-of-computation/modules/07-context-free-languages/overview.ru.md); исполнение машинного кода — [архитектура компьютера](../../../computer-architecture/overview.ru.md).

## Попробуйте сами

1. Замените исходную строку на `total = price * (3 + 2)`. Как изменится дерево и байт-код?
2. Передайте в `exec` пространство имён без `price`. На какой стадии возникнет ошибка?
3. Добавьте в список ошибок строку `total = price *` (без пробела в конце). Изменится ли тип ошибки?

<details>
<summary>Ответы</summary>

1. Дерево получит вложенный `BinOp(3 + 2)` внутри умножения, но в байт-коде вместо двух команд `LOAD_CONST` и сложения будет одна константа `5`: компилятор вычислил `3 + 2` заранее (свёртка констант). Получается `LOAD_NAME price; LOAD_CONST 5; BINARY_OP *; STORE_NAME total`.
2. Ошибка `NameError` возникнет при выполнении, а не при `compile`: компиляция прошла бы успешно, так как синтаксис верный. Имена проверяются, когда виртуальная машина доходит до `LOAD_NAME`.
3. Тип не изменится: останется `SyntaxError`. Пробел в конце не влияет на разбор, а выражение обрывается после `*` в любом случае. Ошибка находится на стадии парсера и сообщает позицию.

</details>

## Итоги

- Конвейер: лексер → парсер → анализ → генерация кода → выполнение; каждая стадия принимает результат предыдущей.
- Компилятор переводит программу, интерпретатор выполняет; на практике системы совмещают обе роли (байт-код, JIT).
- AST отражает структуру программы и приоритет операций; байт-код — линейный порядок их выполнения.
- Синтаксические ошибки находятся до запуска, ошибки значений и имён — при выполнении.
- Выбор между интерпретатором, AOT и JIT — компромисс между скоростью старта, скоростью работы и переносимостью.

**Дальше:** как лексер превращает поток символов в токены — в [модуле 02](../02-lexing/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Рекурсия](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md), [платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [Python: модуль ast](https://docs.python.org/3/library/ast.html)
- [Python: модуль tokenize](https://docs.python.org/3/library/tokenize.html)
- [Python: встроенная функция compile](https://docs.python.org/3/library/functions.html#compile)
