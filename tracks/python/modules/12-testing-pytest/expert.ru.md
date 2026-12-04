---
title: "Тестирование с pytest: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Тестирование с pytest: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Python 3.15.2, pytest 9.2.0.

## Справочник

Полезные опции командной строки:

```text
-x / --exitfirst          stop after the first failure
--lf / --ff               rerun only last failures / run them first
-k "add and not slow"     select by name expression
-m "not integration"      select by markers
-s                        do not capture output
--pdb                     open the debugger on failure
--durations=10            the slowest tests
-n auto                   parallel run (pytest-xdist)
--tb=short|line|no        traceback format
```

| Встроенная фикстура | Назначение |
|---|---|
| `tmp_path`, `tmp_path_factory` | временный каталог (на тест / на сессию) |
| `monkeypatch` | временные подмены |
| `capsys`, `capfd`, `caplog` | перехват вывода и логов |
| `request` | информация о текущем тесте и параметре фикстуры |
| `recwarn` | перехват предупреждений (`pytest.warns` — проверка) |
| `pytestconfig` | доступ к конфигурации |

| Функция | Назначение |
|---|---|
| `pytest.raises`, `pytest.RaisesGroup`, `pytest.warns` | ожидаемые исключения и предупреждения |
| `pytest.approx` | приближённое сравнение |
| `pytest.skip()`, `pytest.fail()`, `pytest.xfail()` | управление из кода теста |
| `pytest.importorskip("mod")` | пропустить, если пакета нет |
| `pytest.param` | отдельный набор в `parametrize` |

## Внутреннее устройство

- **Сбор (collection).** pytest обходит `testpaths`, импортирует тестовые модули и строит дерево узлов: сессия → пакет → модуль → класс → функция. Каждый узел имеет `nodeid` (`tests/test_cart.py::test_add_new`).
- **Переписывание assert.** Перед импортом тестового модуля (и `conftest.py`) pytest переписывает AST: каждый `assert` превращается в код, который запоминает промежуточные значения и формирует сообщение. Поэтому подробные сообщения есть только в тестовых модулях; во вспомогательных — `pytest.register_assert_rewrite`.
- **Фикстуры** разрешаются по имени параметра: pytest строит граф зависимостей и кэширует результат в пределах области видимости.
- **Плагины и хуки.** Почти всё в pytest — плагины на хуках `pluggy` (`pytest_collection_modifyitems`, `pytest_addoption`…); свои хуки пишут в `conftest.py`.

## Подвохи

### Переписывание assert

`test_rewrite.py`:

```python
def double(x):
    return x * 2


def test_values():
    items = [1, 2, 3]
    assert double(len(items)) == len(items) + 2
```

```console
$ uv run pytest -q
F                                                                        [100%]
================================== FAILURES ===================================
_________________________________ test_values _________________________________

    def test_values():
        items = [1, 2, 3]
>       assert double(len(items)) == len(items) + 2
E       assert 6 == (3 + 2)
E        +  where 6 = double(3)
E        +    where 3 = len([1, 2, 3])
E        +  and   3 = len([1, 2, 3])

test_rewrite.py:7: AssertionError
=========================== short test summary info ===========================
FAILED test_rewrite.py::test_values - assert 6 == (3 + 2)
1 failed in …s
```

### Поиск и переопределение фикстур

`conftest.py`:

```python
import pytest


@pytest.fixture(autouse=True)          # used by every test in scope
def log_test(request):
    print(f"\n[start {request.node.name}]")
    yield
    print(f"[end {request.node.name}]")


@pytest.fixture
def config():
    return {"env": "test"}
```

`test_order.py`:

```python
import pytest


@pytest.fixture
def config():                          # overrides the conftest fixture here
    return {"env": "override"}


def test_env(config):
    print("config:", config["env"])
```

```console
$ uv run pytest -q -s

[start test_env]
config: override
.[end test_env]

1 passed in …s
```

Фикстура ищется от теста вверх: класс → модуль → ближайший `conftest.py` → … → встроенные и плагины. Побеждает ближайшая. `autouse=True` применяет фикстуру ко всем тестам её области.

### Общее состояние между тестами

`test_state.py`:

```python
import pytest

CACHE = []


@pytest.fixture(scope="module")
def items():
    return []                          # one list for the whole module


def test_a(items):
    items.append("a")
    assert items == ["a"]


def test_b(items):
    items.append("b")
    assert items == ["b"]              # fails: state leaked from test_a
```

```console
$ uv run pytest -q --tb=line
.F                                                                       [100%]
================================== FAILURES ===================================
E   AssertionError: assert ['a', 'b'] == ['b']
      
      At index 0 diff: 'a' != 'b'
      Left contains one more item: 'b'
      Use -v to get more diff
test_state.py:18: AssertionError: assert ['a', 'b'] == ['b']
=========================== short test summary info ===========================
FAILED test_state.py::test_b - AssertionError: assert ['a', 'b'] == ['b']
1 failed, 1 passed in …s
```

Фикстура `scope="module"` вернула один список на весь модуль — второй тест увидел данные первого. Широкую область видимости используйте для неизменяемых или дорогих в создании ресурсов, а состояние сбрасывайте в function-фикстуре.

### Группы исключений и ExceptionInfo

`test_group.py`:

```python
import pytest


def validate():
    raise ExceptionGroup("invalid", [ValueError("name"), TypeError("age")])


def test_group():
    with pytest.RaisesGroup(ValueError, TypeError):   # pytest 8.4+
        validate()


def test_info():
    with pytest.raises(ValueError) as exc_info:
        int("x")
    assert exc_info.type is ValueError
    assert "invalid literal" in str(exc_info.value)
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

### Импорт тестов с одинаковыми именами

Два файла `tests/a/test_utils.py` и `tests/b/test_utils.py` без `__init__.py` конфликтуют в режиме импорта по умолчанию (`prepend`). Решения: `__init__.py` в каталогах тестов или `--import-mode=importlib` (рекомендуется для новых проектов).

## Компромиссы и альтернативы

- **pytest или unittest**: `unittest` в стандартной библиотеке и похож на xUnit (классы, `setUp`, `assertEqual`); pytest короче, мощнее и запускает тесты `unittest` тоже.
- **Фикстура или вспомогательная функция**: фикстура — для подготовки и очистки ресурсов; фабрика данных — обычная функция или фикстура-фабрика.
- **monkeypatch или внедрение зависимостей**: monkeypatch быстро решает проблему, но связывает тест с деталями; параметр-зависимость (часы, клиент) делает код проще для тестирования.
- **Покрытие как метрика**: полезно как индикатор пробелов, вредно как цель («100% любой ценой»).

## Вопросы с собеседований

<details><summary>1. Почему в pytest обычный `assert`, а не методы вроде `assertEqual`?</summary>

pytest переписывает байт-код `assert` в тестовых модулях при импорте и при падении показывает значения подвыражений. Так тесты короче и читаемее.

→ [expert](expert.ru.md#переписывание-assert)

</details>

<details><summary>2. Как pytest находит тесты?</summary>

Файлы `test_*.py` или `*_test.py`, функции `test_*` и методы `test_*` в классах `Test*` без `__init__`. Пути задаются `testpaths`.

→ [basics](basics.ru.md#первый-тест)

</details>

<details><summary>3. Что такое фикстура?</summary>

Функция с `@pytest.fixture`, которая готовит данные или ресурсы; тест получает её результат, указав имя в параметрах. Код после `yield` — очистка.

→ [basics](basics.ru.md#фикстуры)

</details>

<details><summary>4. Какие бывают области видимости фикстур?</summary>

`function` (по умолчанию), `class`, `module`, `package`, `session` — как часто фикстура создаётся заново.

→ [advanced](advanced.ru.md#области-видимости-и-yield-фикстуры)

</details>

<details><summary>5. Чем опасна фикстура с широкой областью видимости?</summary>

Изменяемое состояние переходит из теста в тест; тесты начинают зависеть от порядка. Делайте её неизменяемой или сбрасывайте состояние.

→ [expert](expert.ru.md#общее-состояние-между-тестами)

</details>

<details><summary>6. Зачем `conftest.py`?</summary>

Общие фикстуры и хуки для каталога и вложенных каталогов; импортировать его не нужно — pytest находит его сам.

→ [advanced](advanced.ru.md#области-видимости-и-yield-фикстуры)

</details>

<details><summary>7. Как проверить исключение?</summary>

`with pytest.raises(Type, match="regex")`; для групп — `pytest.RaisesGroup`.

→ [basics](basics.ru.md#исключения-и-приближённое-сравнение)

</details>

<details><summary>8. Как сравнивать числа с плавающей точкой?</summary>

`pytest.approx`: `0.1 + 0.2 == approx(0.3)`; работает и для списков и словарей.

→ [basics](basics.ru.md#исключения-и-приближённое-сравнение)

</details>

<details><summary>9. Что делает `monkeypatch`?</summary>

Временно подменяет атрибуты, переменные окружения, элементы словарей и `sys.path`; всё откатывается после теста.

→ [advanced](advanced.ru.md#monkeypatch)

</details>

<details><summary>10. Чем `skip` отличается от `xfail`?</summary>

`skip` — тест не запускается; `xfail` — запускается, ожидается падение. С `strict=True` неожиданный успех (XPASS) — ошибка.

→ [advanced](advanced.ru.md#маркеры)

</details>

<details><summary>11. Как запустить только упавшие тесты?</summary>

`pytest --lf` (last failed) или `--ff` (сначала упавшие).

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>12. Как переопределить фикстуру для одного модуля?</summary>

Объявить фикстуру с тем же именем в модуле или ближнем `conftest.py`: побеждает ближайшая.

→ [expert](expert.ru.md#поиск-и-переопределение-фикстур)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [13 · Продвинутое тестирование](../13-testing-advanced/overview.ru.md)
- [C#: модульное тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md)

## Источники

- [pytest: Assertion rewriting](https://docs.pytest.org/en/stable/how-to/assert.html#assertion-introspection-details)
- [pytest: Fixture availability and overriding](https://docs.pytest.org/en/stable/reference/fixtures.html)
- [pytest: Import modes](https://docs.pytest.org/en/stable/explanation/pythonpath.html)
- [pytest: Writing hook functions](https://docs.pytest.org/en/stable/how-to/writing_hook_functions.html)
- [pytest: API reference (RaisesGroup)](https://docs.pytest.org/en/stable/reference/reference.html#pytest.RaisesGroup)
- [pytest: Command-line flags](https://docs.pytest.org/en/stable/reference/reference.html#command-line-flags)
