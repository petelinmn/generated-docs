---
title: "Тестирование с pytest: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-24
---

# Тестирование с pytest: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Модули и пакеты](../04-modules-and-packages/basics.ru.md), [06 · Исключения и контекстные менеджеры](../06-exceptions-and-context-managers/basics.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Магазин из прошлых модулей уже умеет считать заказы, резервировать товар и пересчитывать цены. Каждое изменение рискует сломать то, что работало: поправили скидку — съехал итог; изменили склад — перестало работать резервирование. Проверять вручную весь функционал после каждой правки долго и ненадёжно. Автоматический тест — это маленькая программа, которая вызывает код и сравнивает результат с ожидаемым; набор тестов запускается одной командой за секунды.

К концу модуля читатель умеет:

- писать тесты в pytest и читать отчёт о падении;
- проверять исключения и приближённые числа;
- готовить данные через фикстуры и временные файлы (`tmp_path`);
- размножать тесты через `parametrize` и подменять зависимости.

## Как устроен тест

Аналогия: тест — контрольный образец на заводе. У образца известный правильный результат; после каждой смены оборудования его прогоняют через станок и сравнивают. Расхождение — сигнал, что в станке что-то сломали, причём в тот же день, а не через месяц.

Каждый тест следует схеме «подготовить — выполнить — проверить» (arrange — act — assert):

```mermaid
flowchart LR
    A["Подготовить: создать заказ, заполнить склад"] --> B["Выполнить: вызвать проверяемый код"]
    B --> C["Проверить: assert результат == ожидаемому"]
```

Определения:

- **Тест** — функция `test_*`, в которой `assert` проверяет ожидание; если условие ложно, тест падает.
- **Фикстура (fixture)** — функция, готовящая данные или окружение для теста.
- **Подмена (fake, mock)** — упрощённая замена настоящей зависимости (сеть, время), делающая тест быстрым и повторяемым.


## Первый тест

`calc.py`:

```python
def add(a: float, b: float) -> float:
    return a + b


def divide(a: float, b: float) -> float:
    if b == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a / b
```

`test_calc.py`:

```python
from calc import add, divide


def test_add():
    assert add(2, 3) == 5


def test_divide():
    assert divide(10, 4) == 2.5
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

pytest собирает файлы `test_*.py` (или `*_test.py`), в них — функции `test_*` и методы `test_*` классов `Test*`. Точка — пройденный тест, `F` — упавший, `E` — ошибка в подготовке, `s` — пропущенный, `x` — ожидаемое падение.

## Когда тест падает

`calc.py`:

```python
def add(a: float, b: float) -> float:
    return a - b  # bug


def divide(a: float, b: float) -> float:
    if b == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a / b
```

`test_calc.py`:

```python
from calc import add


def test_add():
    assert add(2, 3) == 5


def test_dict():
    got = {"name": "ann", "age": 31, "city": "Paris"}
    assert got == {"name": "ann", "age": 32, "city": "Paris"}
```

```console
$ uv run pytest -q
FF                                                                       [100%]
================================== FAILURES ===================================
__________________________________ test_add ___________________________________

    def test_add():
>       assert add(2, 3) == 5
E       assert -1 == 5
E        +  where -1 = add(2, 3)

test_calc.py:5: AssertionError
__________________________________ test_dict __________________________________

    def test_dict():
        got = {"name": "ann", "age": 31, "city": "Paris"}
>       assert got == {"name": "ann", "age": 32, "city": "Paris"}
E       AssertionError: assert {'name': 'ann...ity': 'Paris'} == {'name': 'ann...ity': 'Paris'}
E         
E         Omitting 2 identical items, use -vv to show
E         Differing items:
E         {'age': 31} != {'age': 32}
E         Use -v to get more diff

test_calc.py:10: AssertionError
=========================== short test summary info ===========================
FAILED test_calc.py::test_add - assert -1 == 5
FAILED test_calc.py::test_dict - AssertionError: assert {'name': 'ann...ity':...
2 failed in …s
```

pytest показывает значения подвыражений (`add(2, 3)` вернул `-1`) и разницу между словарями. Читайте отчёт снизу: `short test summary` перечисляет упавшие тесты.

## Исключения и приближённое сравнение

`calc.py`:

```python
def add(a: float, b: float) -> float:
    return a + b


def divide(a: float, b: float) -> float:
    if b == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a / b
```

`test_raises.py`:

```python
import pytest

from calc import add, divide


def test_divide_by_zero():
    with pytest.raises(ZeroDivisionError, match="divide by zero"):
        divide(1, 0)


def test_float():
    assert add(0.1, 0.2) != 0.3                      # binary floating point
    assert add(0.1, 0.2) == pytest.approx(0.3)


def test_approx_collections():
    assert [0.1 + 0.2, 1 / 3] == pytest.approx([0.3, 0.3333333], rel=1e-6)
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 3 items

test_raises.py::test_divide_by_zero PASSED                               [ 33%]
test_raises.py::test_float PASSED                                        [ 66%]
test_raises.py::test_approx_collections PASSED                           [100%]

============================== 3 passed in …s ==============================
```

- `pytest.raises(Тип, match=...)` — тест пройдёт, только если исключение возникло; `match` — регулярное выражение по тексту.
- `pytest.approx` — сравнение чисел с плавающей точкой с допуском (по умолчанию относительный `1e-6`).

## Фикстуры

`cart.py`:

```python
class Cart:
    def __init__(self) -> None:
        self.items: dict[str, int] = {}

    def add(self, name: str, qty: int = 1) -> None:
        if qty <= 0:
            raise ValueError("qty must be positive")
        self.items[name] = self.items.get(name, 0) + qty

    def total_qty(self) -> int:
        return sum(self.items.values())
```

`test_cart.py`:

```python
import pytest

from cart import Cart


@pytest.fixture
def cart() -> Cart:
    c = Cart()                 # a fresh object for every test
    c.add("pen", 2)
    return c


def test_add_new(cart):
    cart.add("book")
    assert cart.total_qty() == 3


def test_add_existing(cart):
    cart.add("pen", 3)
    assert cart.items == {"pen": 5}


def test_invalid_qty(cart):
    with pytest.raises(ValueError):
        cart.add("pen", 0)
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 3 items

test_cart.py::test_add_new PASSED                                        [ 33%]
test_cart.py::test_add_existing PASSED                                   [ 66%]
test_cart.py::test_invalid_qty PASSED                                    [100%]

============================== 3 passed in …s ==============================
```

Фикстура объявляется `@pytest.fixture`, а тест получает её результат, назвав параметр так же. Каждый тест получает **новый** объект — тесты не влияют друг на друга.

## tmp_path

`report.py`:

```python
from pathlib import Path


def save_report(path: Path, rows: list[str]) -> int:
    path.write_text("\n".join(rows) + "\n", encoding="utf-8")
    return len(rows)
```

`test_report.py`:

```python
from report import save_report


def test_save_report(tmp_path):            # a unique temporary directory per test
    target = tmp_path / "out.txt"
    assert save_report(target, ["a", "b"]) == 2
    assert target.read_text(encoding="utf-8") == "a\nb\n"
```

```console
$ uv run pytest -q
.                                                                        [100%]
1 passed in …s
```

`tmp_path` — встроенная фикстура: уникальный временный каталог (`pathlib.Path`) для каждого теста.

## parametrize

`text.py`:

```python
def slugify(text: str) -> str:
    return "-".join(text.lower().split())
```

`test_text.py`:

```python
import pytest

from text import slugify


@pytest.mark.parametrize(
    ("raw", "expected"),
    [
        ("Hello World", "hello-world"),
        ("  many   spaces ", "many-spaces"),
        ("UPPER", "upper"),
        ("", ""),
    ],
)
def test_slugify(raw, expected):
    assert slugify(raw) == expected
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 4 items

test_text.py::test_slugify[Hello World-hello-world] PASSED               [ 25%]
test_text.py::test_slugify[  many   spaces -many-spaces] PASSED          [ 50%]
test_text.py::test_slugify[UPPER-upper] PASSED                           [ 75%]
test_text.py::test_slugify[-] PASSED                                     [100%]

============================== 4 passed in …s ==============================
```

Один тест — четыре случая, у каждого свой идентификатор в отчёте. Добавить случай — добавить строку в таблицу.

## Структура проекта

```text
my-project/
├── pyproject.toml
├── src/
│   └── shop/
│       ├── __init__.py
│       └── cart.py
└── tests/
    ├── conftest.py        shared fixtures
    ├── test_cart.py
    └── test_prices.py
```

С `src`-раскладкой пакет устанавливается в окружение (`uv sync`), и тесты импортируют его так же, как пользователи ([04 · Модули и пакеты](../04-modules-and-packages/advanced.ru.md)).

## Запуск

| Команда | Что делает |
|---|---|
| `uv run pytest` | все тесты |
| `uv run pytest tests/test_cart.py` | один файл |
| `uv run pytest tests/test_cart.py::test_add_new` | один тест |
| `uv run pytest -k cart` | тесты, в имени которых есть `cart` |
| `uv run pytest -v` / `-q` | подробно / кратко |
| `uv run pytest -x` | остановиться на первом падении |

## Сценарий: тесты для заказа и склада

Код магазина (`shop.py`):

```python
from dataclasses import dataclass, field


class OutOfStock(Exception):
    pass


@dataclass
class Order:
    items: list[tuple[str, float, int]] = field(default_factory=list)
    discount_pct: float = 0.0

    def add(self, name: str, price: float, qty: int = 1) -> None:
        if qty < 1:
            raise ValueError("qty must be >= 1")
        self.items.append((name, price, qty))

    def total(self) -> float:
        raw = sum(p * q for _, p, q in self.items)
        return round(raw * (1 - self.discount_pct / 100), 2)


def reserve(stock: dict[str, int], name: str, qty: int) -> None:
    if stock.get(name, 0) < qty:
        raise OutOfStock(name)
    stock[name] -= qty


def price_in(currency: str, amount: float, get_rate) -> float:
    return round(amount * get_rate(currency), 2)
```

Тесты (`test_shop.py`):

```python
import pytest
from shop import Order, OutOfStock, price_in, reserve


@pytest.fixture
def order():
    o = Order()
    o.add("mouse", 12.5, 2)
    o.add("cable", 3.0)
    return o


def test_total_without_discount(order):
    assert order.total() == 28.0


def test_total_with_discount(order):
    order.discount_pct = 10
    assert order.total() == 25.2


@pytest.mark.parametrize("qty", [0, -1])
def test_add_rejects_bad_qty(qty):
    with pytest.raises(ValueError, match="qty"):
        Order().add("pen", 1.0, qty)


def test_reserve_reduces_stock():
    stock = {"mouse": 5}
    reserve(stock, "mouse", 2)
    assert stock == {"mouse": 3}


def test_reserve_out_of_stock():
    stock = {"mouse": 1}
    with pytest.raises(OutOfStock):
        reserve(stock, "mouse", 2)
    assert stock == {"mouse": 1}


def test_price_in_uses_rate():
    fake_rate = lambda currency: {"USD": 1.1}[currency]
    assert price_in("USD", 100.0, fake_rate) == 110.0


def test_price_in_calls_rate_provider():
    calls = []

    def fake(currency):
        calls.append(currency)
        return 2.0

    assert price_in("EUR", 10.0, fake) == 20.0
    assert calls == ["EUR"]
```

```console
$ pytest -v
test_shop.py::test_total_without_discount PASSED
test_shop.py::test_total_with_discount PASSED
test_shop.py::test_add_rejects_bad_qty[0] PASSED
test_shop.py::test_add_rejects_bad_qty[-1] PASSED
test_shop.py::test_reserve_reduces_stock PASSED
test_shop.py::test_reserve_out_of_stock PASSED
test_shop.py::test_price_in_uses_rate PASSED
test_shop.py::test_price_in_calls_rate_provider PASSED
============================== 8 passed in 0.15s ==============================
```

### Разбор

- Фикстура `order` создаётся заново для каждого теста, который её запрашивает параметром. Тесты не влияют друг на друга: изменённая в одном скидка не видна в другом.
- `parametrize` превращает один тест в два с идентификаторами `[0]` и `[-1]`: вывод показывает, какой вариант упал.
- `pytest.raises(ValueError, match="qty")` проверяет и тип исключения, и текст сообщения (регулярное выражение).
- В `test_reserve_out_of_stock` после ошибки проверяется ещё и **неизменность** склада — тест защищает не только от отсутствия ошибки, но и от побочных эффектов.
- `price_in` принимает функцию получения курса: вместо обращения в сеть тест передаёт подмену. Благодаря этому тест быстр, не зависит от интернета и результат всегда одинаков. Приём называется внедрением зависимости: код получает зависимость параметром и потому поддаётся тестированию. Список `calls` позволяет проверить не только результат, но и то, как зависимость вызвали.
- Имена тестов описывают поведение (`test_reserve_out_of_stock`), поэтому в отчёте о падении сразу понятно, что сломалось.

## Проверка побочных эффектов: вывод, логи, переменные окружения

Не всякая функция возвращает значение: одни печатают, другие пишут в лог, третьи читают настройки из окружения. Для таких случаев в pytest есть встроенные фикстуры.

```python
import logging
import os


def greet(name):
    print(f"hello, {name}")
    logging.getLogger("shop").warning("greeted %s", name)


def config_dir():
    return os.environ.get("SHOP_DIR", "/default")


def test_prints(capsys):
    greet("ann")
    out = capsys.readouterr().out
    assert out == "hello, ann\n"


def test_logs(caplog):
    with caplog.at_level(logging.WARNING, logger="shop"):
        greet("bob")
    assert "greeted bob" in caplog.text


def test_env(monkeypatch):
    monkeypatch.setenv("SHOP_DIR", "/tmp/x")
    assert config_dir() == "/tmp/x"


def test_env_restored():
    assert config_dir() == "/default"
```

```console
$ pytest -q
....                                                                     [100%]
4 passed in 0.05s
```

- `capsys` перехватывает всё, что тест напечатал; `readouterr()` возвращает накопленное в `.out` и `.err`.
- `caplog` собирает записи логирования, чтобы проверить, что нужное предупреждение было записано.
- `monkeypatch` временно меняет переменную окружения, атрибут объекта или словарь и **автоматически возвращает** прежнее значение после теста: поэтому `test_env_restored` видит исходные данные. Менять `os.environ` напрямую в тесте нельзя: изменение осталось бы и повлияло на соседей.

## Что и сколько тестировать

Тестов нужно столько, чтобы при поломке хотя бы один упал, но не столько, чтобы любое безобидное изменение ломало десятки. Практические ориентиры:

1. Для каждой функции — типичный случай, граничные значения (ноль, пусто, максимум) и ошибочные входы.
2. Проверяйте поведение, а не устройство: тест `total() == 28.0` переживёт переписывание реализации, а тест, который проверяет, какие внутренние методы вызваны, сломается при каждом рефакторинге.
3. Один тест — одна причина падения. Тест с десятью `assert` скрывает, какой из них важнее.
4. Тест, найденный падающим при исправлении ошибки, — лучший: сначала пишут тест, воспроизводящий баг, затем исправляют код, и ошибка не вернётся незамеченной.
5. Тесты должны быть быстрыми и независимыми от порядка запуска, времени, сети: тогда их запускают на каждое изменение.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| один тест с несколькими входами | `@pytest.mark.parametrize` | не копировать код |
| общие данные для нескольких тестов | `@pytest.fixture` | подготовка в одном месте |
| проверить исключение | `pytest.raises` | тест падает, если ошибки нет |
| числа с плавающей точкой | `pytest.approx` | сравнение с допуском |
| временные файлы | `tmp_path` | изолированный каталог |
| внешний сервис, время, случайность | подмена зависимости | тест быстрый и повторяемый |
| проверить логику без интерпретатора под рукой | отладочный `print` | временно, не как тест |

Сравнение с другими языками: pytest использует обычный `assert` и функции, тогда как xUnit в C# опирается на классы и методы `Assert.Equal`; `parametrize` соответствует `[Theory]` с `[InlineData]` ([C#: тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md)). Встроенный `unittest` Python похож на xUnit, но требует больше шаблонного кода.

## Попробуйте сами

1. Замените в `test_total_with_discount` ожидаемое `25.2` на `25.3` и запустите тест. Как читать отчёт?
2. Добавьте тест, что скидка 100 % даёт итог `0.0`.
3. Как проверить, что `price_in` вызывается ровно один раз?
4. Что произойдёт с фикстурой `order`, если сделать её `scope="module"`, а один тест изменит `discount_pct`?

<details>
<summary>Ответы</summary>

1. Отчёт покажет строку `>` с упавшим `assert`, затем `E AssertionError: assert 25.2 == 25.3` и `where 25.2 = total()`: слева фактическое значение, справа ожидаемое, ниже — вызов, который его дал. Для чисел с плавающей точкой в тестах используют `pytest.approx`.
2. `order.discount_pct = 100; assert order.total() == 0.0`.
3. В функции-подмене считать вызовы (как список `calls`) и проверять `len(calls) == 1`.
4. Фикстура создаётся один раз на весь модуль, и изменение `discount_pct` в одном тесте влияет на следующие — тесты теряют независимость. Разделяемые фикстуры должны быть неизменяемыми.

</details>

## Частые ошибки

- Файл или функция названы не по шаблону (`check_add`) — pytest их не находит.
- Тесты зависят друг от друга или от порядка запуска.
- `assert` с кортежем: `assert (x, "msg")` всегда истинен — правильно `assert x, "msg"`.
- Сравнение `float` через `==`.
- Тест проверяет реализацию (вызовы внутренних методов), а не поведение.

## Итоги

- Тест — функция `test_*` с `assert`; схема «подготовить — выполнить — проверить».
- pytest находит тесты по именам, а при падении показывает ожидаемое и фактическое значения.
- Фикстуры готовят данные, `parametrize` размножает тест, `pytest.raises` проверяет исключения, `tmp_path` даёт временный каталог.
- Зависимости (сеть, время) передают параметром, чтобы подменять в тестах.
- Тестируют поведение, а не устройство; один тест — одна причина падения.

**Дальше:** базовые приёмы позволяют проверить функции и классы, но реальные приложения требуют сложных сценариев: случайные входные данные, асинхронный код, интеграция с базой. [Модуль 13](../13-testing-advanced/overview.ru.md) разбирает продвинутое тестирование; следом в [модуле 14](../14-asyncio/overview.ru.md) начинается работа с асинхронным кодом, который такие тесты проверяют.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): фикстуры, маркеры, monkeypatch, конфигурация
- [C#: модульное тестирование](../../../csharp/modules/16-testing-unit/basics.ru.md)

## Источники

- [pytest: Get Started](https://docs.pytest.org/en/stable/getting-started.html)
- [pytest: How to write and report assertions](https://docs.pytest.org/en/stable/how-to/assert.html)
- [pytest: About fixtures](https://docs.pytest.org/en/stable/explanation/fixtures.html)
- [pytest: How to parametrize](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [pytest: Good Integration Practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
