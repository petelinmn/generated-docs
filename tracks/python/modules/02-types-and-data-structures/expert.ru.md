---
title: "Типы и структуры данных: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 02-types-and-data-structures
part: 1
tags: [data-model, object-identity, mutability, hashing, references, garbage-collection]
versions: "Python 3.15 (most of it 3.12+)"
status: verified
updated: 2027-01-02
---

# Типы и структуры данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [продвинутую теорию](advanced.ru.md). Справочник методов встроенных типов, устройство списка, словаря и строки в CPython, подвохи и вопросы с собеседований.

## Справочник типов

| Тип | Изменяемый | Хешируемый | Литерал | Пустое значение |
|---|---|---|---|---|
| `int`, `float`, `complex`, `bool` | нет | да | `42`, `1.5`, `2j`, `True` | `0`, `0.0`, `0j`, `False` |
| `str` | нет | да | `"text"`, `f"{x}"`, `r"\d"`, `t"{x}"` (3.14) | `""` |
| `bytes` | нет | да | `b"abc"` | `b""` |
| `bytearray` | да | нет | — | `bytearray()` |
| `tuple` | нет | если хешируемы элементы | `(1, 2)`, `(1,)` | `()` |
| `list` | да | нет | `[1, 2]` | `[]` |
| `dict` | да | нет | `{"a": 1}` | `{}` |
| `frozendict` (3.15) | нет | если хешируемы значения | — | `frozendict()` |
| `set` | да | нет | `{1, 2}` | `set()` |
| `frozenset` | нет | да | — | `frozenset()` |
| `range` | нет | да | — | `range(0)` |
| `NoneType` | нет | да | `None` | — |

Всё из последнего столбца, а также `None` ложно в логическом контексте. Свои объекты истинны, пока не определят `__bool__` или `__len__`.

### Методы списка

| Метод | Действие | Сложность |
|---|---|---|
| `append(x)` | в конец | O(1) амортизированно |
| `extend(it)`, `+=` | дописать все элементы | O(k) |
| `insert(i, x)` | вставить перед `i` | O(n) |
| `pop()` / `pop(i)` | удалить и вернуть | O(1) / O(n) |
| `remove(x)` | удалить первое вхождение, `ValueError` если нет | O(n) |
| `index(x[, start, stop])`, `count(x)` | найти, посчитать | O(n) |
| `sort(key=None, reverse=False)` | сортировка на месте, возвращает `None` | O(n log n) |
| `reverse()`, `copy()`, `clear()` | развернуть, поверхностная копия, очистить | O(n) |

У кортежа из них есть только `index` и `count`.

### Методы словаря

| Метод | Действие |
|---|---|
| `d[k]`, `d.get(k, default=None)` | значение; `KeyError` или значение по умолчанию |
| `d.setdefault(k, v)` | значение, при отсутствии сначала записать `v` |
| `d.pop(k[, default])` | удалить и вернуть |
| `d.popitem()` | удалить и вернуть последнюю вставленную пару |
| `d.update(other)`, `d \|= other` | дополнить на месте |
| `d \| other` | новый словарь |
| `dict.fromkeys(it, value=None)` | ключи из `it` с одним общим значением |
| `d.keys()`, `d.values()`, `d.items()` | живые представления |
| `reversed(d)` | ключи в обратном порядке вставки |

Равенство словарей не учитывает порядок. Если важен и он, есть `OrderedDict` с методом `move_to_end`.

### Операции множеств

| Оператор | Метод | На месте |
|---|---|---|
| `a \| b` | `union` | `\|=`, `update` |
| `a & b` | `intersection` | `&=`, `intersection_update` |
| `a - b` | `difference` | `-=`, `difference_update` |
| `a ^ b` | `symmetric_difference` | `^=`, `symmetric_difference_update` |
| `a <= b`, `a < b` | `issubset`, строгое подмножество | — |
| — | `isdisjoint` | — |

Операторам нужны множества с обеих сторон, методы принимают любой итерируемый объект. `remove` отсутствующего элемента даёт `KeyError`, `discard` молчит.

### Методы строк

| Группа | Методы |
|---|---|
| поиск | `find`, `rfind` (−1, если нет), `index`, `rindex` (`ValueError`), `count`, `startswith`, `endswith` (принимают кортеж) |
| разбиение | `split`, `rsplit`, `splitlines`, `partition`, `rpartition`, `join` |
| края | `strip`, `lstrip`, `rstrip`, `removeprefix`, `removesuffix` |
| регистр | `lower`, `upper`, `title`, `capitalize`, `swapcase`, `casefold` |
| замена | `replace(old, new, count=-1)`, `translate` с `str.maketrans` |
| выравнивание | `ljust`, `rjust`, `center`, `zfill`, `expandtabs` |
| проверки | `isalpha`, `isdigit`, `isdecimal`, `isnumeric`, `isalnum`, `isspace`, `isidentifier`, `isascii`, `isprintable`, `islower`, `isupper`, `istitle` |
| прочее | `format`, `format_map`, `encode` |

### Числа

| Операция | Результат |
|---|---|
| `n.bit_length()`, `n.bit_count()` | длина в битах, число единиц |
| `n.to_bytes(length, byteorder)`, `int.from_bytes(b, byteorder)` | двоичное представление |
| `int("ff", 16)`, `int("0b101", 0)` | разбор по основанию; `0` — по префиксу |
| `x.is_integer()`, `x.as_integer_ratio()` | целое ли, точная дробь |
| `x.hex()`, `float.fromhex(s)` | точная запись без потерь |
| `pow(a, b, mod)` | степень по модулю |
| `divmod(a, b)` | `(a // b, a % b)` |

`float` — число двойной точности IEEE 754: около 15–17 значащих десятичных цифр. Для точных дробей есть `fractions.Fraction`, для денег — `decimal.Decimal`.

## Новое в Python 3.15

```python
defaults = frozendict(currency="EUR", limit=20)
print(defaults | {"limit": 50}, isinstance(defaults, dict))
print({defaults: "cached"}[frozendict(limit=20, currency="EUR")])
try:
    defaults["limit"] = 1
except TypeError as error:
    print("TypeError:", error)

MISSING = sentinel("MISSING")


def set_discount(value=MISSING):
    return "unchanged" if value is MISSING else f"set to {value}"


print(MISSING, set_discount(), set_discount(None))
```

```text
frozendict({'currency': 'EUR', 'limit': 50}) False
cached
TypeError: 'frozendict' object does not support item assignment
MISSING unchanged set to None
```

- `frozendict` — неизменяемый словарь. Его можно сделать ключом или значением по умолчанию. Подклассом `dict` он не является, поэтому общая проверка — `isinstance(x, collections.abc.Mapping)`.
- `sentinel` создаёт уникальный объект-метку для случая, когда `None` — допустимое значение. До 3.15 писали `MISSING = object()`, что хуже читается в сообщениях и не работает в аннотациях.

## Внутреннее устройство

### Список

Список хранит массив ссылок с запасом. Когда место кончается, выделяется новый массив примерно на 1/8 больше, и ссылки копируются:

```python
import sys

items, last = [], 0
for n in range(18):
    size = sys.getsizeof(items)
    if size != last:
        print(f"{n:>2} elements: {size} bytes")
        last = size
    items.append(n)
```

```text
 0 elements: 56 bytes
 1 elements: 88 bytes
 5 elements: 120 bytes
 9 elements: 184 bytes
17 elements: 248 bytes
```

Копирование случается всё реже, поэтому `append` в среднем стоит O(1). `getsizeof` считает только массив ссылок, а не сами элементы.

### Словарь и множество

Словарь — хеш-таблица из двух частей: разрежённый массив индексов и плотный массив записей «хеш, ключ, значение» в порядке вставки. Отсюда гарантированный порядок (с 3.7).

```mermaid
flowchart LR
    K["ключ"] --> H["hash(key)"] --> S["ячейка = hash и маска"]
    S --> I["массив индексов"]
    I -->|пусто| N["KeyError"]
    I -->|номер записи| E["массив записей"]
    E -->|"тот же объект или равный хеш и =="| V["значение"]
    E -->|другой ключ| S2["следующая ячейка"] --> I
```

Ключ ищется так: сравнить идентичность, затем сохранённый хеш, затем `==`. Таблица растёт, когда занята на две трети. Множество устроено похоже, но порядка вставки не хранит.

Контракт ключа: если `a == b`, то `hash(a) == hash(b)`, и хеш не меняется, пока объект лежит в таблице. Объект, у которого хеш изменился, теряется:

```python
class Sku:
    def __init__(self, code):
        self.code = code

    def __hash__(self):
        return hash(self.code)

    def __eq__(self, other):
        return isinstance(other, Sku) and self.code == other.code


sku = Sku(1001)
stock = {sku: 9}
print(stock[Sku(1001)])         # equal key, another object
sku.code = 1002                  # the hash changed after insertion
print(sku in stock, Sku(1001) in stock, len(stock))
```

```text
9
False False 1
```

Запись осталась (`len` равен 1), но по новому хешу ищут не в той ячейке, а по старому находят объект, который уже не равен искомому. По умолчанию объекты своих классов хешируются по идентичности; класс, определивший только `__eq__`, получает `__hash__ = None` и ключом быть не может.

Хеши `str` и `bytes` зависят от случайной добавки, своей у каждого процесса: это защита от атак, подбирающих ключи с одинаковым хешем. Поэтому порядок обхода множества строк меняется между запусками, а хеш нельзя сохранять в базе. Для опытов добавку фиксирует `PYTHONHASHSEED`, для устойчивых отпечатков есть `hashlib`.

### Строка

Символы строки хранятся по 1, 2 или 4 байта — по самому широкому из них (PEP 393). Индексация стоит O(1) для любого текста, но один эмодзи увеличивает расход памяти всей строки вчетверо по сравнению с ASCII. Короткие строки-идентификаторы из исходного кода хранятся в одном экземпляре (интернирование); принудительно это делает `sys.intern`.

### Байты без копирования

```python
data = bytearray(b"order:0042")
view = memoryview(data)
view[6:10] = b"0043"             # no copy: the bytearray itself changes
print(data, data[0], data[:1])
print((1042).to_bytes(4, "big"), int.from_bytes(b"\x00\x00\x04\x12", "big"))
```

```text
bytearray(b'order:0043') 111 bytearray(b'o')
b'\x00\x00\x04\x12' 1042
```

`memoryview` открывает доступ к памяти `bytes`, `bytearray` или массива без копии: срез представления не дублирует данные. Один элемент `bytes` — число, срез — снова `bytes`.

Счётчик ссылок и сборщик циклов разобраны в [модуле 17](../17-data-model-internals/overview.ru.md).

## Подвохи

### 1. `+=` с элементом кортежа

```python
record = (["mouse"], 2)
try:
    record[0] += ["cable"]
except TypeError as error:
    print("TypeError:", error)
print(record)
```

```text
TypeError: 'tuple' object does not support item assignment
(['mouse', 'cable'], 2)
```

Список изменился, и всё равно возникла ошибка. `record[0] += x` — это два шага: `+=` дополняет список на месте, затем результат записывается в кортеж, и падает второй шаг.

### 2. Размножение вложенного списка

```python
bad = [[0] * 3] * 2
bad[0][0] = 1
good = [[0] * 3 for _ in range(2)]
good[0][0] = 1
print(bad, good)
```

```text
[[1, 0, 0], [1, 0, 0]] [[1, 0, 0], [0, 0, 0]]
```

`* 2` повторяет ссылку на один и тот же внутренний список.

### 3. Удаление при обходе

```python
queue = [1, 2, 2, 3]
for x in queue:
    if x == 2:
        queue.remove(x)
print(queue)
```

```text
[1, 2, 3]
```

После удаления элементы сдвигаются влево, а индекс обхода идёт дальше: вторая двойка пропущена.

### 4. Разные литералы — один ключ

```python
d = {1: "int", 1.0: "float", True: "bool"}
print(d)
print(hash(1) == hash(1.0) == hash(True), hash(-1) == hash(-2))
```

```text
{1: 'bool'}
True True
```

`1`, `1.0` и `True` равны и имеют один хеш, поэтому это один ключ. Остаётся первый ключ и последнее значение. Хеши `-1` и `-2` совпадают случайно: −1 в CPython обозначает ошибку.

### 5. `NaN`

```python
nan = float("nan")
print(nan == nan, nan in [nan], [nan] == [nan])
print(sorted([3, nan, 1]))
```

```text
False True True
[3, nan, 1]
```

`nan` не равен себе, но контейнеры сначала сравнивают идентичность, поэтому `in` находит тот же объект. Сортировка с `nan` не имеет смысла: сравнения с ним всегда ложны. Проверяют через `math.isnan`.

### 6. `is` для чисел

```python
a, b = int("1000"), int("1000")
c, d = int("5000"), int("5000")
print(a is b, c is d, c == d)
```

```text
True False True
```

CPython заранее создаёт небольшие целые числа: до 3.15 — от −5 до 256, в 3.15 — до 1024. Поэтому `is` «работает» на малых числах и ломается на больших. Результат зависит от версии и от того, сложены ли литералы в одну константу компилятором. Числа сравнивают через `==`.

### 7. Строковые методы не о том

```python
print("www.w3.org".strip("w."), "www.w3.org".removeprefix("www."))
print("a  b".split(" "), "a  b".split(), "".split(","), "".split())
print("straße".upper(), "straße".casefold() == "STRASSE".casefold())
print("²".isdigit(), "²".isdecimal())
```

```text
3.org w3.org
['a', '', 'b'] ['a', 'b'] [''] []
STRASSE True
True False
```

- `strip("w.")` удаляет любые символы из набора, а не подстроку: исчезла и `w` из `w3`.
- `split(" ")` и `split()` — разные алгоритмы: без аргумента повторы пробелов схлопываются.
- `isdigit` истинен для `²`, но `int("²")` завершится ошибкой: для проверки перед `int` подходит `isdecimal`.

### 8. Одинаковый на вид текст

```python
import unicodedata

one, two = "é", "e\u0301"
print(one == two, len(one), len(two))
print(unicodedata.normalize("NFC", two) == one)
```

```text
False 1 2
True
```

Букву с диакритикой можно записать одним символом или буквой со знаком. Перед сравнением и поиском текст нормализуют.

### 9. Границы чисел

```python
print(round(2.675, 2), round(2.5), divmod(-7, 2), int(-3.5))
print(float("1e400"), 1e16 + 1, (0.1).as_integer_ratio())
try:
    int("9" * 5000)
except ValueError as error:
    print(str(error).split(";")[0])
```

```text
2.67 2 (-4, 1) -3
inf 1e+16 (3602879701896397, 36028797018963968)
Exceeds the limit (4300 digits) for integer string conversion: value has 5000 digits
```

- `round(2.675, 2)` даёт `2.67`: в двоичном виде число чуть меньше 2.675.
- `float` переполняется в `inf` без исключения, а после 2⁵³ теряет единицы.
- Преобразование строки длиннее 4300 цифр в `int` запрещено: алгоритм медленный, и без предела он открывал дорогу атакам.

## Вопросы с собеседований

<details>
<summary>1. Чем <code>==</code> отличается от <code>is</code>?</summary>

`==` вызывает `__eq__` и сравнивает значения, `is` проверяет, что это один объект. `is` применяют к `None`, `True`/`False` в редких случаях, перечислениям и меткам.

</details>

<details>
<summary>2. Почему список не может быть ключом словаря?</summary>

Он изменяемый: после изменения хеш перестал бы соответствовать ячейке, и запись потерялась бы. Поэтому у `list` `__hash__` равен `None`.

</details>

<details>
<summary>3. Всегда ли кортеж хешируем?</summary>

Нет. Хеш кортежа складывается из хешей элементов; `hash(([1],))` даёт `TypeError`.

</details>

<details>
<summary>4. Какова сложность поиска в словаре в худшем случае?</summary>

O(n): если все ключи попали в одну цепочку проб. В среднем O(1). Случайная добавка к хешам строк не даёт подобрать такие ключи извне.

</details>

<details>
<summary>5. Почему словарь сохраняет порядок, а множество нет?</summary>

Записи словаря лежат в отдельном плотном массиве в порядке добавления; с 3.7 это часть языка. Множество хранит элементы прямо в разрежённой таблице, порядок определяется хешами.

</details>

<details>
<summary>6. Почему <code>append</code> — O(1), если массив приходится копировать?</summary>

Массив растёт пропорционально размеру, поэтому n добавлений вызывают суммарно O(n) копирований. Отдельный вызов может стоить O(n), средний — O(1).

</details>

<details>
<summary>7. Что выведет <code>{1: "a", True: "b"}</code>?</summary>

`{1: 'b'}`: ключи равны, остаётся первый ключ и последнее значение.

</details>

<details>
<summary>8. Чем <code>copy.copy</code> отличается от <code>copy.deepcopy</code> и что будет с циклическими ссылками?</summary>

Первая копирует только внешний контейнер, вторая — весь граф. `deepcopy` запоминает уже скопированные объекты, поэтому циклы и общие ссылки сохраняются, а бесконечной рекурсии нет.

</details>

<details>
<summary>9. Чем <code>range(10**12)</code> отличается от списка тех же чисел?</summary>

`range` хранит три числа и вычисляет элементы. Индексация, `len` и проверка `in` для целых выполняются за O(1).

</details>

<details>
<summary>10. Как удалить повторы, сохранив порядок?</summary>

`list(dict.fromkeys(items))`. `set` порядок потеряет, а если элементы не хешируемы, остаётся поиск по списку за O(n²) или ключ, построенный из элемента.

</details>

<details>
<summary>11. Почему <code>0.1 + 0.2 != 0.3</code> и как с этим жить?</summary>

Эти дроби не представимы конечным двоичным числом. Деньги — `Decimal` или целые; измерения — `math.isclose`.

</details>

<details>
<summary>12. Сколько памяти занимает список из миллиона чисел?</summary>

Около 8 МБ на ссылки и примерно 28 байт на каждый объект `int` вне кэша, то есть ещё около 28 МБ. `array.array("q")` или массив NumPy хранят сами значения: 8 МБ.

</details>

<details>
<summary>13. Почему класс с <code>__eq__</code> перестал помещаться в множество?</summary>

Определение `__eq__` без `__hash__` обнуляет `__hash__`. Нужно определить хеш по тем же полям и не менять их, или взять `@dataclass(frozen=True)`.

</details>

## Компромиссы и альтернативы

| Нужно | Стандартный выбор | Альтернатива и причина |
|---|---|---|
| запись с полями | `dataclass` | `namedtuple` — если нужен кортеж; `TypedDict` — если данные остаются словарём из JSON |
| миллионы чисел | `list` | `array.array`, NumPy — меньше памяти и быстрые операции |
| очередь | `deque` | `queue.Queue` — между потоками; `heapq` — с приоритетами |
| отсортированный набор с вставками | `bisect` + `list` | пакет `sortedcontainers` — при частых вставках |
| неизменяемые настройки | `frozendict` (3.15) | `types.MappingProxyType` — представление только для чтения в старых версиях |

## Связанные материалы

- [Продвинутая теория](advanced.ru.md); следующий модуль — [управление потоком и функции](../03-control-flow-and-functions/overview.ru.md).
- Память и протоколы объектов: [модуль 17](../17-data-model-internals/expert.ru.md).
- Хеш-таблицы как структура данных: [стеки, очереди и хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md).
- Двоичное представление чисел и текста: [представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md).
- Аналог в JavaScript: [типы и значения](../../../javascript/modules/02-types-and-values/overview.ru.md).

## Источники

- [Built-in Types](https://docs.python.org/3/library/stdtypes.html)
- [Data model](https://docs.python.org/3/reference/datamodel.html)
- [What's New In Python 3.15](https://docs.python.org/3/whatsnew/3.15.html)
- [PEP 814: Add frozendict built-in type](https://peps.python.org/pep-0814/)
- [PEP 661: Sentinel Values](https://peps.python.org/pep-0661/)
- [PEP 393: Flexible String Representation](https://peps.python.org/pep-0393/)
- [Floating-Point Arithmetic: Issues and Limitations](https://docs.python.org/3/tutorial/floatingpoint.html)
- [Integer string conversion length limitation](https://docs.python.org/3/library/stdtypes.html#integer-string-conversion-length-limitation)
- [CPython: dictobject.c](https://github.com/python/cpython/blob/main/Objects/dictobject.c)
