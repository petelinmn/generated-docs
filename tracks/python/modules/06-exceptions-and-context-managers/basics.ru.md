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
updated: 2026-12-24
---

# Исключения и контекстные менеджеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · ООП](../05-oop/overview.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

В [модуле 05](../05-oop/basics.ru.md) методы заказа проверяли правила и выбрасывали `ValueError`. Но ошибка — не конец программы: нужно решить, кто её обработает, как сообщить причину и как гарантированно освободить ресурсы (файл, соединение, резерв товара), если что-то пошло не так на полпути. Для этого служат исключения и контекстные менеджеры.

К концу модуля читатель умеет:

- перехватывать ошибки через `try`/`except`/`else`/`finally` и выбирать нужный тип;
- выбрасывать исключения и создавать иерархию собственных;
- читать трассировку (traceback) и объяснять, как исключение «всплывает» по стеку вызовов;
- применять `with` и писать собственные контекстные менеджеры.

## Как работают исключения

Аналогия: исключение — сигнал тревоги на производстве. Работник (функция) нажимает кнопку, если не может продолжать. Если у него нет инструкции (`except`), сигнал уходит вышестоящему, и так вверх по цепочке вызовов, пока кто-то не обработает его или не остановит всё предприятие (программа завершается с сообщением).

```mermaid
flowchart TD
    A["level1: try ... except KeyError"] --> B["level2"]
    B --> C["level3: raise KeyError"]
    C -. "всплывает вверх" .-> B
    B -. "нет обработчика" .-> A
    A --> D["except перехватил: работа продолжается"]
```

Определения:

- **Исключение (exception)** — объект-ошибка; все они — подклассы `BaseException`, а пользовательские — подклассы `Exception`.
- **Стек вызовов (call stack)** — цепочка функций, вызванных одна из другой; исключение идёт от самой глубокой вверх.
- **Контекстный менеджер** — объект для `with`: он выполняет подготовку при входе и очистку при выходе, даже если внутри случилась ошибка.

## Как исключение проходит по стеку

```python
def level3():
    raise KeyError("sku-9")


def level2():
    print("level2 start")
    level3()
    print("level2 end")        # never runs


def level1():
    try:
        level2()
    except KeyError as e:
        print("caught", repr(e))
    print("level1 continues")


level1()
```

```text
level2 start
caught KeyError('sku-9')
level1 continues
```

### Разбор

- `level3` выбрасывает исключение; код после `raise` не выполняется ни в `level3`, ни в `level2` (строки `level2 end` нет в выводе).
- В `level2` нет `try`, поэтому исключение идёт выше. Обработчик в `level1` перехватил его, после чего выполнение продолжилось: `level1 continues`.
- Перехватывать нужно там, где известно, **что делать** с ошибкой: повторить, подставить значение по умолчанию, показать сообщение пользователю. Если на этом уровне делать нечего, исключение лучше пропустить выше, а не глотать.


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

## Сценарий: резервирование товара с откатом

При оформлении заказа магазин резервирует позиции на складе. Если на второй позиции товара не хватило, резерв первой нужно снять, иначе товар «зависнет» зарезервированным. Это задача на «подготовка — действие — очистка при любом исходе», то есть для контекстного менеджера.

```python
from contextlib import contextmanager


class OutOfStock(Exception):
    pass


class Warehouse:
    def __init__(self, stock):
        self.stock = dict(stock)
        self.reserved = {}

    def reserve(self, item, qty):
        if self.stock.get(item, 0) < qty:
            raise OutOfStock(f"{item}: need {qty}, have {self.stock.get(item, 0)}")
        self.stock[item] -= qty
        self.reserved[item] = self.reserved.get(item, 0) + qty

    def rollback(self):
        for item, qty in self.reserved.items():
            self.stock[item] += qty
        self.reserved.clear()


@contextmanager
def reservation(wh):
    try:
        yield wh
    except Exception:
        wh.rollback()
        raise
    else:
        wh.reserved.clear()       # commit


wh = Warehouse({"mouse": 5, "cable": 1})
with reservation(wh):
    wh.reserve("mouse", 2)
print(wh.stock)

try:
    with reservation(wh):
        wh.reserve("mouse", 1)
        wh.reserve("cable", 3)
except OutOfStock as e:
    print("failed:", e)
print(wh.stock)
```

```text
{'mouse': 3, 'cable': 1}
failed: cable: need 3, have 1
{'mouse': 3, 'cable': 1}
```

### Разбор

- Первый блок `with` прошёл без ошибок: остаток мышей уменьшился с 5 до 3, резерв «закоммичен» (очищен без возврата).
- Во втором блоке `reserve("mouse", 1)` успешно сняла ещё одну мышь, а `reserve("cable", 3)` выбросила `OutOfStock`. Менеджер перехватил исключение, вызвал `rollback()` (мышь вернулась) и поднял исключение дальше через `raise`: итоговый остаток прежний — `{'mouse': 3, 'cable': 1}`.
- Функция `reserve` не знает ни про откат, ни про `with`: очистка вынесена в одно место, и вызывающий код не может её забыть.
- `raise` без аргументов повторно выбрасывает текущее исключение. Если обработчик перехватил ошибку и не поднял её снова, ошибка считается обработанной и вызывающий код о ней не узнает.

### Менеджер как класс

То же поведение можно записать классом с методами `__enter__` и `__exit__`:

```python
class Timer:
    def __enter__(self):
        print("enter")
        return self

    def __exit__(self, exc_type, exc, tb):
        print("exit", exc_type.__name__ if exc_type else None)
        return False


with Timer():
    print("body")
try:
    with Timer():
        1 / 0
except ZeroDivisionError:
    print("propagated")
```

```text
enter
body
exit None
enter
exit ZeroDivisionError
propagated
```

`__exit__` получает тип, значение и трассировку исключения (или `None`, если ошибки не было). Возврат `False` означает «исключение не обработано, пропусти его дальше»; `True` подавил бы его — это делают редко и осознанно.

## Цепочки исключений

Если при обработке одной ошибки нужно сообщить о другой, причину сохраняют через `raise ... from ...`:

```python
try:
    try:
        int("x")
    except ValueError as e:
        raise RuntimeError("cannot parse order") from e
except RuntimeError as e:
    print(e, "| cause:", repr(e.__cause__))
```

```text
cannot parse order | cause: ValueError("invalid literal for int() with base 10: 'x'")
```

Верхнеуровневая ошибка говорит о бизнес-проблеме («заказ не разобран»), а исходная остаётся в `__cause__` и показывается в трассировке. Так не теряется информация для отладки.

## Когда что использовать

| Ситуация | Решение | Почему |
|---|---|---|
| ожидаемая ошибка ввода (плохое число) | `try/except ValueError` рядом с местом ошибки | можно восстановиться |
| ошибка вызывающего кода (неверный аргумент) | `raise ValueError(...)` | проблема не здесь |
| ресурс нужно закрыть при любом исходе | `with` | гарантирует очистку |
| «всё или ничего» (резервы, транзакции) | свой менеджер с откатом | откат в одном месте |
| ошибка своей предметной области | своё исключение от общего базового | один `except ShopError` на всё семейство |
| проверка допустимости до действия | `if` (LBYL) | когда проверка дёшева и не гоночна |
| попытка и обработка неудачи | `try` (EAFP) | когда проверка сложна или гоночна |

Сравнение с другими языками: исключения Python — аналог `try/catch/finally` в C# и JavaScript; блок `else` у `try` и контекстные менеджеры `with` соответствуют `using` в C#. В Python исключения применяются и для обычного управления потоком (например, `StopIteration` в итераторах — [модуль 07](../07-iterators-and-generators/overview.ru.md)), поэтому стиль EAFP здесь привычнее, чем в C#.

## Попробуйте сами

1. Что произойдёт, если в `reservation` убрать `raise` после `rollback()`? Что увидит вызывающий код?
2. Замените `raise RuntimeError("cannot parse order") from e` на `raise RuntimeError("cannot parse order")`. Чем изменится `e.__cause__` и что покажет трассировка?
3. Сделайте так, чтобы `Timer.__exit__` подавлял `ZeroDivisionError`. Что выведет программа?

<details>
<summary>Ответы</summary>

1. Исключение будет подавлено: `rollback` выполнится, но вызывающий код продолжит работу, как будто ошибки не было, и не узнает о нехватке товара.
2. Без `from` `__cause__` будет `None`, но Python всё равно сохранит исходную ошибку в `__context__` и в трассировке покажет обе: «During handling of the above exception, another exception occurred». С `from e` формулировка другая: «The above exception was the direct cause of the following exception».
3. Если вернуть `True` из `__exit__` при `exc_type is ZeroDivisionError`, исключение не выйдет наружу: напечатается `enter`, `exit ZeroDivisionError`, а `propagated` — нет.

</details>

## Частые ошибки

- `except:` или `except Exception: pass` — ошибки исчезают бесследно.
- Слишком большой `try`: под обработчик попадает чужой код.
- Сообщение без контекста: `raise ValueError("bad")` вместо значения и причины.
- Исключения для обычного ветвления логики.
- Файл без `with`.

## Итоги

- Исключение идёт вверх по стеку вызовов до первого подходящего `except`; перехватывать нужно там, где известно, что делать.
- `try`/`except`/`else`/`finally`: `else` — если ошибки не было, `finally` — всегда.
- Свои исключения строят иерархией от общего базового класса; `raise ... from ...` сохраняет причину.
- `with` гарантирует очистку при любом исходе; свой менеджер пишут через `@contextmanager` или `__enter__`/`__exit__`.
- Исключение нельзя глотать молча: либо обработать осмысленно, либо пропустить выше.

**Дальше:** `for` перебирает коллекции, а `with` и исключения управляют ресурсами — но как устроен сам перебор и как обрабатывать данные, которые не помещаются в память? [Следующий модуль](../07-iterators-and-generators/basics.ru.md) объясняет итераторы и генераторы.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): цепочки, группы, контекстные менеджеры
- [C#: исключения](../../../csharp/modules/08-exceptions/basics.ru.md) — сравните `try/catch/finally` и `using`

## Источники

- [Python Tutorial: Errors and Exceptions](https://docs.python.org/3/tutorial/errors.html)
- [Built-in Exceptions](https://docs.python.org/3/library/exceptions.html)
- [The try statement](https://docs.python.org/3/reference/compound_stmts.html#the-try-statement)
- [Glossary: EAFP](https://docs.python.org/3/glossary.html#term-EAFP)
