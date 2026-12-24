---
title: "Pydantic: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: pydantic
part: 2
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-24
---

# Pydantic: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Аннотации типов](../../modules/09-type-hints/basics.ru.md), [06 · Исключения](../../modules/06-exceptions-and-context-managers/basics.ru.md) · **Время:** ~1,5 ч

## О чём эта библиотека

Данные приходят снаружи: JSON от платёжного сервиса, тело запроса к API, конфигурация, строки CSV. Снаружи они всегда «сырые»: число может прийти строкой, поле — отсутствовать, дата — быть бессмысленной. Если проверять всё вручную, код обрастает `if`-ами, а часть ошибок обнаруживается глубоко в программе, далеко от места, где данные попали внутрь. Pydantic решает задачу иначе: структура данных описывается классом с аннотациями типов, а библиотека сама проверяет и преобразует вход, собирая все ошибки в одном понятном отчёте. На ней построен [FastAPI](../../modules/19-web-fastapi/basics.ru.md).

К концу материала читатель умеет:

- описывать модели, вложенные структуры и ограничения полей;
- читать отчёт `ValidationError` и понимать поля `loc`, `type`, `msg`;
- добавлять собственные проверки через `field_validator`;
- сериализовать модели в словари и JSON и настраивать строгость.

## Как работает проверка данных

Аналогия: контроль на входе склада. Каждая партия сверяется с накладной: нужные поля заполнены, количества положительные, артикулы в правильном формате. Подходящее по смыслу приводится к стандарту (строка `"17"` становится числом 17), неподходящее отклоняется с перечнем всех замечаний сразу, а не по одному.

```mermaid
flowchart LR
    A["Сырые данные: JSON, dict"] --> B["Модель: типы и ограничения"]
    B -->|все поля верны| C["Объект модели: типизированные атрибуты"]
    B -->|есть нарушения| D["ValidationError: список всех ошибок"]
    C --> E["model_dump / model_dump_json"]
```

Новые термины:

- **Валидация** — проверка данных на соответствие правилам.
- **Приведение (coercion)** — автоматическое преобразование значения к нужному типу, например строки в число. В обычном (lax) режиме оно включено, в строгом (strict) — выключено.
- **Модель** — класс-наследник `BaseModel` с аннотированными полями.
- **Сериализация** — превращение объекта в словарь или JSON; обратное действие — разбор.
- **Валидатор** — функция, добавляющая собственное правило к полю или модели.

Установка: `pip install pydantic`. Примеры запускались на Python 3.15.2, Pydantic 2.14.

## Модели

```python
from datetime import date

from pydantic import BaseModel


class User(BaseModel):
    id: int
    name: str
    birthday: date | None = None
    tags: list[str] = []


u = User(id="42", name="Ann", birthday="2000-05-17")    # strings are converted (lax mode)
print(u)
print(u.id + 1, u.birthday.year, u.tags)
```

```text
id=42 name='Ann' birthday=datetime.date(2000, 5, 17) tags=[]
43 2000 []
```

Модель — подкласс `BaseModel` с аннотированными полями. Поле без значения по умолчанию обязательно. Входные данные приводятся к типам: строка `"42"` стала `int`, строка даты — `date`.

## Ошибки валидации

```python
from pydantic import BaseModel, ValidationError


class User(BaseModel):
    id: int
    email: str
    age: int


try:
    User(id="abc", age=-1.5)
except ValidationError as e:
    print(e.error_count(), "errors")
    for err in e.errors():
        print(err["loc"], err["type"], "-", err["msg"])
```

```text
3 errors
('id',) int_parsing - Input should be a valid integer, unable to parse string as an integer
('email',) missing - Field required
('age',) int_from_float - Input should be a valid integer, got a number with a fractional part
```

Pydantic проверяет все поля и сообщает обо всех ошибках сразу: `loc` — путь к полю, `type` — машинный код ошибки, `msg` — текст.

## Field и ограничения

```python
from typing import Annotated

from pydantic import BaseModel, EmailStr, Field, ValidationError


class Product(BaseModel):
    name: Annotated[str, Field(min_length=1, max_length=50)]
    price: float = Field(gt=0, description="Price in EUR")
    qty: int = Field(default=0, ge=0)
    sku: str = Field(pattern=r"^[A-Z]{3}-\d{3}$")
    owner: EmailStr


p = Product(name="Pen", price=1.5, sku="PEN-001", owner="ann@example.com")
print(p.qty, p.owner)
try:
    Product(name="", price=0, sku="pen", owner="not-an-email")
except ValidationError as e:
    print([err["type"] for err in e.errors()])
```

```text
0 ann@example.com
['string_too_short', 'greater_than', 'string_pattern_mismatch', 'value_error']
```

| Ограничение | Для |
|---|---|
| `gt`, `ge`, `lt`, `le`, `multiple_of` | чисел |
| `min_length`, `max_length`, `pattern` | строк и коллекций |
| `default`, `default_factory` | значения по умолчанию |
| `alias`, `description`, `examples` | имена и документация |

Специальные типы: `EmailStr` (extra `pydantic[email]`), `HttpUrl`, `SecretStr`, `PositiveInt`, `UUID4`, `Literal[...]`.

## Сериализация

```python
from datetime import datetime

from pydantic import BaseModel, Field


class Event(BaseModel):
    title: str
    at: datetime
    secret: str = Field(exclude=True)
    note: str | None = None


e = Event(title="Release", at="2026-12-04T10:00:00", secret="s3")
print(e.model_dump())
print(e.model_dump(mode="json", exclude_none=True))
print(e.model_dump_json())
print(Event.model_validate_json('{"title": "x", "at": "2026-01-01T00:00:00", "secret": "y"}').at.year)
```

```text
{'title': 'Release', 'at': datetime.datetime(2026, 12, 4, 10, 0), 'note': None}
{'title': 'Release', 'at': '2026-12-04T10:00:00'}
{"title":"Release","at":"2026-12-04T10:00:00","note":null}
2026
```

`model_dump()` возвращает Python-объекты, `mode="json"` — JSON-совместимые (даты — строки); `exclude`, `include`, `exclude_none`, `exclude_unset` управляют составом. `model_validate` и `model_validate_json` — создание из dict и JSON.

## Строгость и настройки модели

```python
from pydantic import BaseModel, ConfigDict, ValidationError


class Lax(BaseModel):
    n: int
    flag: bool


class Strict(BaseModel):
    model_config = ConfigDict(strict=True, extra="forbid", frozen=True)
    n: int


print(Lax(n="5", flag="yes"))
for data in [{"n": "5"}, {"n": 5, "extra": 1}]:
    try:
        Strict(**data)
    except ValidationError as e:
        print(e.errors()[0]["type"])
s = Strict(n=1)
try:
    s.n = 2
except ValidationError as e:
    print(e.errors()[0]["type"])
```

```text
n=5 flag=True
int_type
extra_forbidden
frozen_instance
```

`model_config = ConfigDict(...)`: `strict=True` — без приведения типов, `extra="forbid"` — запрет лишних полей (по умолчанию они игнорируются), `frozen=True` — неизменяемая и хешируемая модель.

## Сценарий: событие заказа от внешнего сервиса

Сервис получает событие в JSON: номер заказа, статус, время и строки заказа. Требуется принять только корректные события, посчитать сумму без ошибок округления и при отказе показать все проблемы сразу. Деньги хранятся в `Decimal`, а не в `float`, статус ограничен тремя значениями (`Literal`), строки не должны повторять артикул.

```python
from datetime import datetime
from decimal import Decimal
from typing import Literal

from pydantic import BaseModel, Field, ValidationError, field_validator


class Line(BaseModel):
    sku: str = Field(pattern=r"^[a-z]+-\d+$")
    qty: int = Field(gt=0)
    price: Decimal = Field(gt=0, decimal_places=2)


class OrderEvent(BaseModel):
    order_id: int
    status: Literal["new", "paid", "shipped"]
    created_at: datetime
    lines: list[Line] = Field(min_length=1)

    @field_validator("lines")
    @classmethod
    def unique_skus(cls, lines: list[Line]) -> list[Line]:
        skus = [line.sku for line in lines]
        if len(skus) != len(set(skus)):
            raise ValueError("duplicate sku in lines")
        return lines

    @property
    def total(self) -> Decimal:
        return sum((line.qty * line.price for line in self.lines), Decimal("0"))


good = '{"order_id": "17", "status": "paid", "created_at": "2026-12-01T10:30:00", "lines": [{"sku": "pen-1", "qty": 3, "price": "1.50"}, {"sku": "ink-2", "qty": 1, "price": "3.00"}]}'
event = OrderEvent.model_validate_json(good)
print(event.order_id, event.status, event.created_at.date(), event.total)

bad = '{"order_id": 18, "status": "lost", "created_at": "yesterday", "lines": [{"sku": "PEN", "qty": 0, "price": "1.505"}]}'
try:
    OrderEvent.model_validate_json(bad)
except ValidationError as e:
    for err in e.errors():
        print(".".join(str(p) for p in err["loc"]), "->", err["type"])

dup = {"order_id": 19, "status": "new", "created_at": "2026-12-02T09:00:00",
       "lines": [{"sku": "pen-1", "qty": 1, "price": "1.5"}, {"sku": "pen-1", "qty": 2, "price": "1.5"}]}
try:
    OrderEvent.model_validate(dup)
except ValidationError as e:
    print(e.errors()[0]["type"], "|", e.errors()[0]["msg"])
print(event.model_dump(mode="json")["lines"][0])
```

```text
17 paid 2026-12-01 7.50
status -> literal_error
created_at -> datetime_from_date_parsing
lines.0.sku -> string_pattern_mismatch
lines.0.qty -> greater_than
lines.0.price -> decimal_max_places
value_error | Value error, duplicate sku in lines
{'sku': 'pen-1', 'qty': 3, 'price': '1.50'}
```

### Разбор

- Корректное событие: `"17"` превратилось в число `17`, строка времени — в `datetime`, цены `"1.50"` — в `Decimal`. Сумма `3 × 1.50 + 1 × 3.00 = 7.50` посчитана точно.
- Плохое событие дало **пять** замечаний сразу, и каждая строка вывода указывает путь к полю: `status` не из допустимых (`literal_error`), `created_at` не разобралась как дата, а вложенные ошибки получили путь `lines.0.sku`, `lines.0.qty`, `lines.0.price`: цифра — индекс элемента списка.
- Цена `1.505` отклонена из-за `decimal_places=2` (`decimal_max_places`): деньги с долями копейки на входе — повод для проверки, а не для молчаливого округления.
- Дубликат артикула ловит собственный `field_validator`: исключение `ValueError` внутри превращается в запись типа `value_error`, а текст сообщения сохраняется.
- `model_dump(mode="json")` возвращает данные, совместимые с JSON: `Decimal` становится строкой `'1.50'` с сохранением двух знаков.
- Вычисляемое свойство `total` — обычный `@property` модели: логика, зависящая только от полей, живёт рядом с данными.

## Где проходит граница доверия

Модель нужна на границе системы — там, где данные входят: обработчик запроса, чтение файла, ответ внешнего API, переменные окружения. Внутри программы, после проверки, объекты модели можно передавать дальше, не перепроверяя: тип и ограничения уже гарантированы. Это сокращает число защитных проверок в бизнес-логике и переносит ошибки к месту входа данных, где их легче объяснить пользователю.

Режим по умолчанию — мягкий: он преобразует то, что допускает преобразование. Для внешних API это удобно (JSON не различает числа и строки в некоторых системах), но для внутренних данных иногда нужна строгость: `strict=True` в `model_config` или в вызове `model_validate`. Проверка показала: при `strict=True` вход со строкой `"17"` вместо числа даёт `int_type`, а строка вместо `datetime` — `datetime_type`. Лишние поля по умолчанию **игнорируются**; чтобы получать ошибку, задают `extra="forbid"`.

Присваивание полям уже созданной модели по умолчанию **не проверяется**: `event.status = "lost"` пройдёт молча. Включить проверку при присваивании можно через `validate_assignment=True`; для неизменяемых данных удобнее `frozen=True`.

## Как показывать ошибки пользователю

Отчёт `ValidationError` рассчитан на программиста: в нём коды типов (`greater_than`) и английские сообщения. Для пользователя API ответ собирают из `e.errors()`: путь `loc` указывает, какое поле подсветить в форме, `type` служит стабильным кодом для клиента (по нему можно подобрать перевод), а `msg` годится для журнала. В FastAPI это делается автоматически: ответ `422` содержит тот же список ошибок. Не показывайте пользователю необработанный текст исключения целиком, если в модели есть секретные поля: значение, вызвавшее ошибку, попадает в `input` каждой записи, поэтому пароли и токены из такого отчёта нужно убирать.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| проверка JSON/запроса на границе системы | Pydantic `BaseModel` | типы, ограничения, отчёт об ошибках |
| простой контейнер данных без проверок | `dataclass` ([модуль 05](../../modules/05-oop/basics.ru.md)) | легче, быстрее, без зависимости |
| неизменяемая запись из пары полей | `NamedTuple` | минимум кода |
| настройки из переменных окружения | `pydantic-settings` | модель + источники |
| проверка в API-слое | FastAPI + модели ([модуль 19](../../modules/19-web-fastapi/basics.ru.md)) | проверка и документация автоматически |
| схема для обмена между языками | JSON Schema / Protobuf ([трек](../../../grpc-and-protobuf/overview.ru.md)) | формат не зависит от Python |

Сравнение: в C# аналог — атрибуты проверки (`[Required]`, `[Range]`) на классах и библиотека FluentValidation; идея схожая, но Pydantic берёт правила из аннотаций типов и сразу выполняет преобразование.

## Попробуйте сами

1. Проверьте то же событие с `strict=True`. Какие типы ошибок появятся?
2. Добавьте в JSON лишнее поле `coupon`. Что произойдёт по умолчанию и при `extra="forbid"`?
3. Присвойте готовой модели `status = "lost"`. Сработает ли проверка? А с `validate_assignment=True`?
4. Если задать поле `tags: list[str] = []`, разделят ли два экземпляра один список?

<details>
<summary>Ответы</summary>

1. `['int_type', 'datetime_type', 'is_instance_of']`: строка `"17"` не принимается как `int`, строка времени — как `datetime`, а словарь строки заказа — как экземпляр `Line` (в строгом режиме словарь не превращается в модель при проверке из Python-объекта).
2. По умолчанию поле игнорируется (атрибута `coupon` у модели нет); при `extra="forbid"` приходит ошибка `extra_forbidden`.
3. По умолчанию нет: значение `"lost"` присваивается молча. С `validate_assignment=True` приходит `literal_error`.
4. Нет: Pydantic копирует изменяемое значение по умолчанию для каждого экземпляра, поэтому `b.tags` остаётся `[]`. (В обычном классе или функции такой список был бы общим — [ошибка из модуля 03](../../modules/03-control-flow-and-functions/basics.ru.md).)

</details>

## Частые ошибки

- Стиль Pydantic 1 (`.dict()`, `.parse_obj()`, `class Config`) — в v2 `model_dump`, `model_validate`, `model_config`.
- Ожидать ошибку на лишние поля без `extra="forbid"`.
- Полагаться на приведение типов там, где важна точность (`"1.9"` в `int` — ошибка, а `1.0` — нет).
- Ловить `ValueError` вместо `ValidationError` и терять подробности.

## Итоги

- Модель — класс с аннотациями; Pydantic проверяет вход, приводит типы и собирает все ошибки в один `ValidationError`.
- Ограничения задают через `Field(...)`, `Literal`, `Annotated`; собственные правила — через `field_validator`.
- Модели нужны на границе системы: после проверки внутри программы данным можно доверять.
- Режим по умолчанию мягкий; `strict`, `extra="forbid"`, `frozen`, `validate_assignment` настраивают строгость.
- Сериализация — `model_dump` (объекты Python, `mode="json"` для JSON-совместимых) и `model_dump_json`.

**Дальше:** [продвинутый уровень](advanced.ru.md) — собственные валидаторы моделей, объединения типов и настройки приложения; на моделях строятся API из [FastAPI](../../modules/19-web-fastapi/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): валидаторы, объединения, настройки

## Источники

- [Pydantic: Models](https://docs.pydantic.dev/latest/concepts/models/)
- [Pydantic: Fields](https://docs.pydantic.dev/latest/concepts/fields/)
- [Pydantic: Serialization](https://docs.pydantic.dev/latest/concepts/serialization/)
- [Pydantic: Strict Mode](https://docs.pydantic.dev/latest/concepts/strict_mode/)
- [Pydantic: Validation Errors](https://docs.pydantic.dev/latest/errors/validation_errors/)
