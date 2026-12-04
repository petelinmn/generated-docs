---
title: "Исключения и контекстные менеджеры: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Исключения и контекстные менеджеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

Иерархия верхнего уровня:

```python
def tree(cls, depth=0, max_depth=1):
    print("  " * depth + cls.__name__)
    if depth < max_depth:
        for sub in sorted(cls.__subclasses__(), key=lambda c: c.__name__):
            if sub.__module__ == "builtins":
                tree(sub, depth + 1, max_depth)


tree(BaseException)
```

```text
BaseException
  BaseExceptionGroup
  Exception
  GeneratorExit
  KeyboardInterrupt
  SystemExit
```

| Класс | Особенность |
|---|---|
| `BaseException` | корень; напрямую наследуют только системные исключения |
| `SystemExit` | `sys.exit()`; не ловится `except Exception` |
| `KeyboardInterrupt` | Ctrl+C; не ловится `except Exception` |
| `GeneratorExit` | закрытие генератора |
| `BaseExceptionGroup` / `ExceptionGroup` | группы исключений; `ExceptionGroup` — только из `Exception` |
| `Exception` | база для всех обычных и своих исключений |

| Атрибут или функция | Назначение |
|---|---|
| `e.args` | аргументы конструктора |
| `e.__cause__`, `e.__context__`, `e.__suppress_context__` | явная причина, неявный контекст, флаг `from None` |
| `e.__traceback__` | объект traceback |
| `e.add_note(s)`, `e.__notes__` | заметки (3.11+) |
| `e.with_traceback(tb)` | заменить traceback |
| `sys.exception()` | текущее обрабатываемое исключение (3.11+) |
| `traceback.format_exception(e)`, `traceback.print_exc()` | traceback в виде текста |
| `eg.exceptions`, `eg.split(T)`, `eg.subgroup(pred)`, `eg.derive(excs)` | работа с группой |

| Протокол | Методы |
|---|---|
| Контекстный менеджер | `__enter__()`, `__exit__(exc_type, exc, tb)` → истина подавляет |
| Асинхронный | `__aenter__()`, `__aexit__(...)`; `async with` |

## Внутреннее устройство

- **Таблица исключений.** С Python 3.11 `try` почти ничего не стоит, если исключения нет: компилятор строит таблицу диапазонов байт-кода и обработчиков, а поиск по ней идёт только при `raise` («zero-cost» исключения).
- **Раскрутка стека.** Исключение поднимается из кадра в кадр; каждый кадр добавляется в traceback, выполняются `finally` и `__exit__` по пути.
- **`with`** компилируется в вызов `__enter__`, блок и `__exit__` в обработчике, который вызывается при любом выходе: обычном, `return`, `break` или исключении.
- **Текущее исключение** доступно через `sys.exception()` внутри обработчика; вне его — `None`:

```python
import sys
import traceback

try:
    {}["key"]
except KeyError:
    exc = sys.exception()            # the exception being handled (3.11+)
    print(type(exc).__name__, exc.__traceback__.tb_lineno)
    print(traceback.format_exception_only(exc)[-1].strip())
print(sys.exception())
```

```text
KeyError 5
KeyError: 'key'
None
```

- `__exit__` получает тип, объект и traceback исключения:

```python
class Show:
    def __enter__(self):
        return "resource"

    def __exit__(self, exc_type, exc, tb):
        print(exc_type, repr(exc), type(tb).__name__)
        return True


with Show() as r:
    print(r)
with Show():
    raise ValueError("oops")
```

```text
resource
None None NoneType
<class 'ValueError'> ValueError('oops') traceback
```

## Подвохи

### Имя исключения удаляется

```python
try:
    1 / 0
except ZeroDivisionError as e:
    pass

try:
    print(e)
except NameError as err:
    print("NameError:", err)
```

```text
NameError: name 'e' is not defined
```

В конце `except … as e` Python выполняет `del e`, чтобы разорвать цикл ссылок исключение → traceback → кадр → исключение. Нужное сохраните в другую переменную.

### return в finally

```python
def risky() -> str:
    try:
        raise RuntimeError("lost")
    finally:
        return "finally wins"   # swallows the exception


print(risky())
```

```text
finally wins
snippet.py:5: SyntaxWarning: 'return' in a 'finally' block
  return "finally wins"   # swallows the exception
```

`return` (а также `break` и `continue`) в `finally` подавляет исключение. С Python 3.14 это `SyntaxWarning` (PEP 765); в коде так писать нельзя.

### Голый except

```python
import sys

for attempt in range(1, 4):
    try:
        if attempt == 2:
            sys.exit(0)         # raises SystemExit
        print(f"attempt {attempt}: ok")
    except:                     # catches SystemExit and KeyboardInterrupt too
        print(f"attempt {attempt}: swallowed")
print("the program did not exit")
```

```text
attempt 1: ok
attempt 2: swallowed
attempt 3: ok
the program did not exit
```

`except:` поймал `SystemExit` — программа не завершилась. То же будет с Ctrl+C (`KeyboardInterrupt`). Пишите `except Exception:`, а лучше — конкретные типы.

### assert исчезает с -O

```python
def price(p: float) -> float:
    assert p >= 0, "price must be non-negative"
    return p


print(price(-1))
```

```console
$ python check.py
Traceback (most recent call last):
  File "check.py", line 6, in <module>
    print(price(-1))
          ~~~~~^^^^
  File "check.py", line 2, in price
    assert p >= 0, "price must be non-negative"
           ^^^^^^
AssertionError: price must be non-negative
$ python -O check.py
-1
```

С `-O` проверки `assert` удаляются, и некорректное значение проходит. Для входных данных — явный `if … raise ValueError`.

### Разбор вложенных групп

`split` и `subgroup` сохраняют структуру вложенных групп:

```python
eg = ExceptionGroup("batch", [
    ValueError("a"),
    TypeError("b"),
    ExceptionGroup("nested", [ValueError("c"), KeyError("d")]),
])
match, rest = eg.split(ValueError)
print(repr(match))
print(repr(rest))
print(eg.subgroup(lambda e: isinstance(e, KeyError)))
```

```text
ExceptionGroup('batch', [ValueError('a'), ExceptionGroup('nested', [ValueError('c')])])
ExceptionGroup('batch', [TypeError('b'), ExceptionGroup('nested', [KeyError('d')])])
batch (1 sub-exception)
```

### Стоимость исключений

```python
import timeit

d = {"a": 1}

def lbyl():
    return d["b"] if "b" in d else 0

def eafp():
    try:
        return d["b"]
    except KeyError:
        return 0

def eafp_hit():
    try:
        return d["a"]
    except KeyError:
        return 0

t = {f.__name__: min(timeit.repeat(f, number=200_000, repeat=5)) for f in (lbyl, eafp, eafp_hit)}
print("eafp (key missing) slower than lbyl:", t["eafp"] > t["lbyl"])
print("eafp (key missing) slower than eafp (key found):", t["eafp"] > t["eafp_hit"])
```

```text
eafp (key missing) slower than lbyl: True
eafp (key missing) slower than eafp (key found): True
```

Пока исключение не возникает, `try` почти бесплатен (`eafp_hit`). Дорого само возбуждение и раскрутка стека (`eafp`, когда ключа нет). Если «ошибка» — частый нормальный случай, проверка `if` или `dict.get` быстрее и понятнее.

### Слишком широкий try

```python
try:
    user = load_user(uid)
    send_email(user)          # a KeyError here will be reported as "user not found"
except KeyError:
    print("user not found")
```

Оставляйте в `try` только строку, ошибку которой обрабатываете; остальное — в `else`.

## Компромиссы и альтернативы

- **Исключения или коды возврата**: исключения нельзя случайно проигнорировать, и они отделяют обработку от логики; коды возврата (`None`, `Result`-объекты) явнее для ожидаемых исходов.
- **Свои типы или встроенные**: свои — для ошибок предметной области; встроенные (`ValueError`, `TypeError`) — для нарушения контракта функции.
- **Класс-менеджер или `@contextmanager`**: класс — когда нужно состояние и повторное использование; генератор — короче для простых случаев.
- **`ExceptionGroup`** — когда ошибки действительно независимы и важны все; иначе — первое исключение.

## Вопросы с собеседований

<details><summary>1. Когда выполняется блок `else` у `try`?</summary>

Только если в `try` не было исключения. В нём пишут код, который не должен попасть под `except`, — так обработчик не перехватит чужие ошибки.

→ [basics](basics.ru.md#tryexceptelsefinally)

</details>

<details><summary>2. Чем `except Exception` отличается от голого `except:`?</summary>

Голый `except:` ловит и `BaseException`: `KeyboardInterrupt`, `SystemExit`, `GeneratorExit` — программа перестаёт реагировать на Ctrl+C и `sys.exit`. `except Exception` их пропускает.

→ [expert](expert.ru.md#голый-except)

</details>

<details><summary>3. Зачем свои исключения и как их строить?</summary>

Чтобы вызывающий код ловил ошибки вашей предметной области по типу. Базовый класс библиотеки (`ShopError(Exception)`) и конкретные подклассы с данными в атрибутах.

→ [basics](basics.ru.md#свои-исключения)

</details>

<details><summary>4. Чем `raise X from e` отличается от `raise X` внутри `except`?</summary>

`from e` задаёт явную причину (`__cause__`, «The above exception was the direct cause…»). Без `from` Python сохраняет неявный контекст (`__context__`, «During handling … another exception occurred»). `from None` скрывает контекст.

→ [advanced](advanced.ru.md#цепочки-исключений)

</details>

<details><summary>5. Что делает голый `raise`?</summary>

Повторно поднимает текущее обрабатываемое исключение с исходным traceback — для логирования и проброса дальше.

→ [advanced](advanced.ru.md#повторный-raise-и-логирование)

</details>

<details><summary>6. Что такое `ExceptionGroup` и `except*`?</summary>

Группа из нескольких исключений (Python 3.11+) — например, ошибки параллельных задач. `except*` обрабатывает подходящие исключения из группы, остальные продолжают распространяться.

→ [advanced](advanced.ru.md#exceptiongroup-и-except)

</details>

<details><summary>7. Как работает `with`?</summary>

Вызывает `__enter__` (результат — в переменную после `as`), выполняет блок и в любом случае вызывает `__exit__(exc_type, exc, tb)`. Если `__exit__` возвращает истину, исключение подавляется.

→ [advanced](advanced.ru.md#свой-контекстный-менеджер)

</details>

<details><summary>8. Как написать контекстный менеджер функцией?</summary>

`@contextlib.contextmanager` и генератор с одним `yield`: код до `yield` — вход, после — выход; `try/finally` вокруг `yield`, чтобы выход выполнился и при ошибке.

→ [advanced](advanced.ru.md#contextmanager)

</details>

<details><summary>9. Что будет при `return` в `finally`?</summary>

Он заменяет результат `try` и молча подавляет исключение. С Python 3.14 компилятор выдаёт `SyntaxWarning` (PEP 765).

→ [expert](expert.ru.md#return-в-finally)

</details>

<details><summary>10. Почему после `except E as e` имя `e` недоступно?</summary>

Python удаляет его в конце обработчика, чтобы разорвать цикл ссылок «исключение → traceback → кадр → исключение». Нужное значение сохраните в другую переменную.

→ [expert](expert.ru.md#имя-исключения-удаляется)

</details>

<details><summary>11. Почему нельзя проверять входные данные через `assert`?</summary>

`assert` удаляется при запуске с `-O`; это инструмент отладки внутренних инвариантов, а не валидации.

→ [expert](expert.ru.md#assert-исчезает-с--o)

</details>

<details><summary>12. EAFP или LBYL?</summary>

EAFP (`try/except`) идиоматичен в Python и избегает гонок «проверил — а уже изменилось»; LBYL (`if`) понятнее, когда ошибка — частый, ожидаемый случай. Исключение дороже обычной проверки, только когда оно действительно возникает.

→ [expert](expert.ru.md#стоимость-исключений)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: исключения](../../../csharp/modules/08-exceptions/expert.ru.md)
- [14 · Asyncio](../14-asyncio/overview.ru.md)

## Источники

- [Built-in Exceptions: exception hierarchy](https://docs.python.org/3/library/exceptions.html#exception-hierarchy)
- [The try statement](https://docs.python.org/3/reference/compound_stmts.html#the-try-statement)
- [PEP 765: Disallow return/break/continue that exit a finally block](https://peps.python.org/pep-0765/)
- [sys.exception](https://docs.python.org/3/library/sys.html#sys.exception)
- [traceback](https://docs.python.org/3/library/traceback.html)
- [The assert statement](https://docs.python.org/3/reference/simple_stmts.html#the-assert-statement)
