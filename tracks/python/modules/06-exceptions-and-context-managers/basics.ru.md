---
title: "Исключения и контекстные менеджеры: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Исключения и контекстные менеджеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [05 · ООП](../05-oop/basics.ru.md) — исключения это классы. Все примеры запускались на Python 3.15.2.

## try/except/else/finally

```python
def parse_age(text: str) -> int:
    try:
        age = int(text)
    except ValueError:
        print(f"  not a number: {text!r}")
        return -1
    else:                       # runs only if there was no exception
        print(f"  parsed {age}")
        return age
    finally:                    # always runs: success, exception or return
        print("  done")


for s in ("42", "abc"):
    print(s, "->", parse_age(s))
```

```text
  parsed 42
  done
42 -> 42
  not a number: 'abc'
  done
abc -> -1
```

| Блок | Когда выполняется |
|---|---|
| `try` | всегда, до первого исключения |
| `except T` | если в `try` возникло исключение типа `T` или его подкласса |
| `else` | если в `try` исключения не было |
| `finally` | всегда — даже после `return` в `try` или `except` |

`finally` выполнился и после `return`: функция сначала запоминает результат, потом выполняет `finally`.

## Несколько типов

```python
def safe_div(a, b):
    try:
        return a / b
    except ZeroDivisionError:
        return float("inf")
    except (TypeError, ValueError) as e:
        return f"bad input: {type(e).__name__}: {e}"


print(safe_div(1, 2), safe_div(1, 0))
print(safe_div("1", 2))
```

```text
0.5 inf
bad input: TypeError: unsupported operand type(s) for /: 'str' and 'int'
```

Обработчики проверяются сверху вниз — первым ставьте более конкретный тип. `except (A, B) as e` ловит любой из перечисленных.

## raise

```python
def withdraw(balance: int, amount: int) -> int:
    if amount <= 0:
        raise ValueError(f"amount must be positive, got {amount}")
    if amount > balance:
        raise RuntimeError("insufficient funds")
    return balance - amount


print(withdraw(100, 30))
for amount in (-5, 500):
    try:
        withdraw(100, amount)
    except (ValueError, RuntimeError) as e:
        print(type(e).__name__, "|", e, "|", e.args)
```

```text
70
ValueError | amount must be positive, got -5 | ('amount must be positive, got -5',)
RuntimeError | insufficient funds | ('insufficient funds',)
```

Поднимайте исключение того типа, который описывает проблему: `ValueError` — неверное значение, `TypeError` — неверный тип, `KeyError`/`IndexError` — нет ключа или индекса, `RuntimeError` — общая ошибка выполнения. `e.args` — аргументы конструктора.

## Свои исключения

```python
class ShopError(Exception):
    """Base class for all errors of the shop."""


class OutOfStock(ShopError):
    def __init__(self, item: str, wanted: int, left: int) -> None:
        super().__init__(f"{item}: wanted {wanted}, only {left} left")
        self.item, self.wanted, self.left = item, wanted, left


class PaymentDeclined(ShopError):
    pass


def buy(item: str, qty: int, stock: dict[str, int]) -> None:
    if stock.get(item, 0) < qty:
        raise OutOfStock(item, qty, stock.get(item, 0))


try:
    buy("pen", 5, {"pen": 2})
except ShopError as e:          # one handler for the whole family
    print(type(e).__name__, "-", e)
    print(e.left, isinstance(e, Exception))
```

```text
OutOfStock - pen: wanted 5, only 2 left
2 True
```

- Наследуйте от `Exception`, а не от `BaseException`.
- Базовый класс библиотеки позволяет поймать все её ошибки одним `except`.
- Данные об ошибке храните в атрибутах — вызывающий код сможет на них реагировать.

## Как читать traceback

```python
def load(config: dict) -> int:
    return int(config["port"])


def start(config: dict) -> None:
    port = load(config)
    print("listening on", port)


start({"port": "8000"})
start({"host": "localhost"})
```

```text
listening on 8000
Traceback (most recent call last):
  File "snippet.py", line 11, in <module>
    start({"host": "localhost"})
    ~~~~~^^^^^^^^^^^^^^^^^^^^^^^
  File "snippet.py", line 6, in start
    port = load(config)
  File "snippet.py", line 2, in load
    return int(config["port"])
               ~~~~~~^^^^^^^^
KeyError: 'port'
```

Traceback читают снизу вверх: последняя строка — тип и сообщение, над ней — место, где исключение возникло, выше — цепочка вызовов, которая туда привела. `^^^^` указывает на выражение. Первый вызов отработал, второй упал внутри `load`.

## EAFP и LBYL

```python
settings = {"theme": "dark"}

# LBYL: look before you leap
if "lang" in settings:
    lang = settings["lang"]
else:
    lang = "en"

# EAFP: easier to ask forgiveness than permission
try:
    lang2 = settings["lang"]
except KeyError:
    lang2 = "en"

print(lang, lang2, settings.get("lang", "en"))
```

```text
en en en
```

Python поощряет EAFP — «проще попросить прощения»: попробовать и обработать исключение. Для словарей часто лучше всего `dict.get(key, default)`.

## with и файлы

```python
from pathlib import Path

path = Path("notes.txt")
with open(path, "w", encoding="utf-8") as f:
    f.write("first line\n")
print(f.closed)                         # closed even though we did not call close()

try:
    with open(path, encoding="utf-8") as f:
        print(f.readline().strip())
        raise RuntimeError("boom")
except RuntimeError as e:
    print("caught:", e, "| closed:", f.closed)
```

```text
True
first line
caught: boom | closed: True
```

`with` закрывает файл при выходе из блока — и при нормальном завершении, и при исключении. Не открывайте файлы без `with`.

## Встроенные исключения

| Исключение | Когда |
|---|---|
| `ValueError` | значение правильного типа, но недопустимое (`int("x")`) |
| `TypeError` | операция для неподходящего типа (`"1" + 1`) |
| `KeyError`, `IndexError` | нет ключа в словаре, индекс вне списка |
| `AttributeError` | нет атрибута у объекта |
| `NameError` | имя не определено |
| `ZeroDivisionError` | деление на ноль |
| `FileNotFoundError`, `PermissionError` | ошибки файловой системы (`OSError`) |
| `ImportError`, `ModuleNotFoundError` | ошибка импорта |
| `StopIteration` | итератор исчерпан |
| `NotImplementedError` | метод должен быть переопределён |
| `TimeoutError`, `ConnectionError` | тайм-аут, сеть |

## Частые ошибки

- `except:` или `except Exception: pass` — ошибки исчезают бесследно.
- Слишком большой `try`: под обработчик попадает чужой код.
- Сообщение без контекста: `raise ValueError("bad")` вместо значения и причины.
- Исключения для обычного ветвления логики.
- Файл без `with`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): цепочки, группы, контекстные менеджеры
- [C#: исключения](../../../csharp/modules/08-exceptions/basics.ru.md) — сравните `try/catch/finally` и `using`

## Источники

- [Python Tutorial: Errors and Exceptions](https://docs.python.org/3/tutorial/errors.html)
- [Built-in Exceptions](https://docs.python.org/3/library/exceptions.html)
- [The try statement](https://docs.python.org/3/reference/compound_stmts.html#the-try-statement)
- [Glossary: EAFP](https://docs.python.org/3/glossary.html#term-EAFP)
