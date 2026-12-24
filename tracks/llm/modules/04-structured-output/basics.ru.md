---
title: "Структурированный вывод: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-24
---

# Структурированный вывод: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 02](../02-prompt-engineering/overview.ru.md). Код запускался на Python 3.15, только стандартная библиотека; библиотеки схем (Pydantic и подобные) здесь не запускались.

## О чём этот модуль

Программе нужны поля, а не абзац: номер заказа, статус, список товаров. Свободный текст приходится разбирать эвристиками, которые ломаются. Структурированный вывод — просьба к модели вернуть JSON по описанной схеме и обязательная проверка результата в коде. Модуль показывает, как описать схему, достать JSON из ответа, проверить его и, если проверка не прошла, вернуть модели список ошибок для исправления. Сквозной пример — извлечение данных заказа из текста обращения. Опирается на [модуль 02](../02-prompt-engineering/basics.ru.md) (формат ответа в промпте) и [модуль 03](../03-llm-apis/basics.ru.md) (история сообщений и повторы); JSON и исключения — из [трека Python](../../../python/modules/06-exceptions-and-context-managers/basics.ru.md).

К концу модуля читатель умеет:

- описать схему ответа: поля, типы, допустимые значения, «нет данных»;
- достать JSON из ответа с лишним текстом или блоком кода;
- проверить данные и собрать все ошибки в список;
- построить цикл «запрос — проверка — исправление» с ограничением попыток;
- объяснить, почему проверка в коде нужна даже при гарантии формата.

## Зачем

Программе нужны поля, а не абзац. Свободный текст приходится разбирать эвристиками, они ломаются. JSON с описанной схемой разбирается стандартным парсером.

## Схема

Схема перечисляет поля, их типы и обязательность. Её дают модели в промпте (с примером) и используют для проверки в коде:

```python
import json

SCHEMA = {"name": str, "age": int, "tags": list}

def validate(raw):
    try:
        data = json.loads(raw)
    except json.JSONDecodeError as e:
        return None, [f"invalid JSON: {e.msg}"]
    if not isinstance(data, dict):
        return None, ["top level must be an object"]
    errors = []
    for key, typ in SCHEMA.items():
        if key not in data:
            errors.append(f"missing: {key}")
        elif not isinstance(data[key], typ) or isinstance(data[key], bool):
            errors.append(f"{key}: expected {typ.__name__}")
    return (data if not errors else None), errors

for raw in ['{"name": "Ann", "age": 30, "tags": ["a"]}',
            '{"name": "Ann", "age": "30"}',
            'Sure! Here is the JSON: {"name": "Ann"}',
            '[1, 2]']:
    print(validate(raw))
```

```text
({'name': 'Ann', 'age': 30, 'tags': ['a']}, [])
(None, ['age: expected int', 'missing: tags'])
(None, ['invalid JSON: Expecting value'])
(None, ['top level must be an object'])
```

Четыре случая показывают типичные сбои: неверный тип (`age` строкой), пропущенное поле, текст вокруг JSON и неверный корневой тип. Все ошибки собираются списком, чтобы их можно было показать модели целиком.

## Правила описания

- Назовите поля и типы, дайте один пример.
- Скажите, что вернуть **только** JSON.
- Задайте значения для «нет данных» (`null` или пустой список).
- Для перечислений укажите допустимые значения.

## Типичные ошибки новичков

- ❌ Доверять JSON без проверки → ✅ валидировать.
- ❌ Огромная вложенная схема → ✅ минимальная.
- ❌ Не описать «нет данных» → ✅ явное значение.

## Аналогия: бланк заявки с приёмщиком

Схема — бланк с графами: «номер — число», «статус — одно из четырёх слов», «товары — список». Модель заполняет бланк, а приёмщик (проверка в коде) принимает его только заполненным правильно. Если ошибки есть, приёмщик возвращает бланк с пометками: «номер написан словами, статус "payed" — такого слова нет». Заявитель исправляет, и так до трёх раз; после этого заявку отклоняют. Приёмщик нужен, даже если заявитель обещает заполнять правильно.

```mermaid
flowchart TD
    Q[question + schema] --> M[model]
    M --> X[extract_json]
    X -->|JSON error| E[error list]
    X --> V[validate]
    V -->|errors| E
    E -->|attempts left| R["repair request: 'Fix these problems...'"]
    R --> M
    E -->|no attempts| F[fail]
    V -->|ok| D[data for the program]
```

## Сценарий: извлечение заказа с исправлением ошибок

Схема задаёт поля `order_id`, `status` (одно из четырёх значений), `items` и `note` (строка или `null`). `extract_json` достаёт объект из ответа, `validate` собирает все ошибки сразу, а `ask` повторяет запрос, добавляя в историю неверный ответ и список ошибок. Вместо модели — `ScriptedModel`, которая возвращает заранее заданные ответы: так запуск воспроизводим без сети. Скрипт `extract.py` использует только стандартную библиотеку (Python 3.13):

```python
import json
import re

SCHEMA = {"order_id": int, "status": str, "items": list, "note": (str, type(None))}
STATUSES = {"new", "paid", "shipped", "cancelled"}


class ScriptedModel:
    """A stand-in for a model: returns prepared replies in turn and records what it was sent."""

    def __init__(self, replies):
        self.replies = iter(replies)
        self.received = []

    def __call__(self, messages):
        self.received.append(messages[-1]["content"])
        return next(self.replies)


def extract_json(text):
    """Take the first JSON object from a reply that may contain prose or a code fence."""
    fenced = re.search(r"```(?:json)?\s*(\{.*?\})\s*```", text, re.S)
    candidate = fenced.group(1) if fenced else text[text.find("{"): text.rfind("}") + 1]
    return json.loads(candidate)


def validate(data):
    errors = []
    for key, typ in SCHEMA.items():
        if key not in data:
            errors.append(f"missing field: {key}")
        elif not isinstance(data[key], typ) or (typ is int and isinstance(data[key], bool)):
            errors.append(f"{key}: wrong type {type(data[key]).__name__}")
    if "status" in data and data["status"] not in STATUSES:
        errors.append(f"status: {data['status']!r} is not one of {sorted(STATUSES)}")
    return errors


def ask(model, question, max_attempts=3):
    messages = [{"role": "user", "content": question}]
    for attempt in range(1, max_attempts + 1):
        reply = model(messages)
        try:
            errors = validate(data := extract_json(reply))
        except json.JSONDecodeError as e:
            errors = [f"not valid JSON ({e.msg})"]
        if not errors:
            return data, attempt
        print(f"  attempt {attempt} rejected: {errors}")
        messages += [{"role": "assistant", "content": reply},
                     {"role": "user", "content": "Fix these problems and return only JSON: " + "; ".join(errors)}]
    raise ValueError(f"no valid answer after {max_attempts} attempts")


GOOD = '{"order_id": 1042, "status": "paid", "items": ["mug"], "note": null}'
cases = {
    "prose around JSON": [f"Sure! Here is the JSON you asked for: {GOOD} Hope it helps."],
    "fixed on the 2nd attempt": ['```json\n{"order_id": "1042", "status": "payed", "items": ["mug"]}\n```', GOOD],
    "never valid": ["I cannot say.", "{broken", '{"order_id": 1}'],
}
for name, replies in cases.items():
    model = ScriptedModel(replies)
    print(name)
    try:
        data, attempt = ask(model, "Extract the order from: 'Order 1042 is paid, one mug.'")
        print(f"  ok on attempt {attempt}: {data}")
    except ValueError as e:
        print("  failed:", e)
print("the repair request:", model.received[1][:60])
```

```text
prose around JSON
  ok on attempt 1: {'order_id': 1042, 'status': 'paid', 'items': ['mug'], 'note': None}
fixed on the 2nd attempt
  attempt 1 rejected: ['order_id: wrong type str', 'missing field: note', "status: 'payed' is not one of ['cancelled', 'new', 'paid', 'shipped']"]
  ok on attempt 2: {'order_id': 1042, 'status': 'paid', 'items': ['mug'], 'note': None}
never valid
  attempt 1 rejected: ['not valid JSON (Expecting value)']
  attempt 2 rejected: ['not valid JSON (Expecting value)']
  attempt 3 rejected: ['missing field: status', 'missing field: items', 'missing field: note']
  failed: no valid answer after 3 attempts
the repair request: Fix these problems and return only JSON: not valid JSON (Exp
```

### Разбор

- Первый случай: модель добавила слова вокруг JSON («Sure! Here is the JSON...»). `extract_json` берёт текст от первой `{` до последней `}`, и ответ принят с первой попытки. Блок кода в обратных кавычках обрабатывается регулярным выражением. Без такого извлечения ответ с вежливым вступлением не разобрал бы `json.loads`.
- Второй случай: на первой попытке в одном ответе три ошибки: `order_id` — строка, нет поля `note`, статус `payed` не из списка. `validate` вернула все три сразу — модель получает полный список и исправляет за один раз. После запроса «Fix these problems and return only JSON: ...» вторая попытка успешна (`ok on attempt 2`). Показывать модели собственную ошибку надёжнее, чем просто повторять запрос.
- Третий случай: модель трижды не справляется (`I cannot say.`, `{broken`, неполный объект), и после трёх попыток `ask` выбрасывает `ValueError`. Ограничение попыток обязательно: иначе цикл стоит денег бесконечно, а программа должна иметь запасной путь (передать обращение человеку, записать в очередь для разбора). Последняя строка вывода — текст запроса на исправление, который ушёл модели в этом случае.
- Проверка типов делает исключение для `bool`: в Python `True` — это `int`, и без особой проверки поле `order_id: true` прошло бы. Это пример того, почему схему пишут и проверяют внимательно. В реальных проектах такую проверку отдают библиотекам (в Python — Pydantic, в TypeScript — Zod: [модуль 13](../../../typescript/modules/13-errors-and-validation/basics.ru.md)), а некоторые API умеют сами ограничивать генерацию схемой. Но и тогда проверку на стороне программы оставляют: схема гарантирует форму, но не смысл (номер заказа может быть формально верным, но несуществующим).

## Когда что использовать

| Подход | Надёжность формата | Когда |
|---|---|---|
| просьба «верни JSON» в промпте | средняя, нужна проверка | прототипы |
| пример в промпте + проверка и повтор | высокая при ограничении попыток | основной способ |
| ограничение генерации схемой на стороне API | форма гарантирована | где поддерживается |
| вызов инструмента со схемой аргументов | форма гарантирована для аргументов | извлечение данных, [модуль 05](../05-tool-use/basics.ru.md) |
| регулярные выражения по свободному тексту | низкая | не использовать для ответа модели |

Сравнение: проверка и повтор — тот же приём, что валидация формы на сервере с возвратом ошибок пользователю, только «пользователь» здесь модель. Регулярные выражения подходят для строго фиксированных форматов, но не для текста, который модель формулирует каждый раз по-новому. Для обмена между сервисами лучше строгие схемы (JSON Schema, Protobuf), а модель использовать там, где вход — неструктурированный текст.

## Попробуйте сами

1. Подайте в `validate` статус `"PAID"` и `order_id: True`. Что вернётся?
2. Поставьте `max_attempts=1` для случая «fixed on the 2nd attempt». Чем кончится?
3. Передайте `note: 5` вместо строки или `null`. Что покажет `validate`?

<details>
<summary>Ответы</summary>

1. `['order_id: wrong type bool', "status: 'PAID' is not one of [...]"]`: `bool` отвергается явно, а сравнение значений чувствительно к регистру.
2. Будет `attempt 1 rejected: ['order_id: wrong type str']` и `ValueError: no valid answer after 1 attempts`: исправление не успевает произойти.
3. `['note: wrong type int']`: поле допускает только `str` или `None`.

</details>

## Итоги

- Схема перечисляет поля, типы, допустимые значения и представление «нет данных».
- JSON из ответа достают извлечением, а затем проверяют: модели нельзя доверять форму без проверки.
- Все ошибки собирают списком и возвращают модели; число попыток ограничено.
- Нужен запасной путь, когда валидного ответа нет.
- Схема гарантирует форму, а не смысл.

**Дальше:** до сих пор модель только возвращала данные. Как дать ей возможность действовать — вызывать функции программы (искать заказ, считать сумму) и получать их результат — в модуле [«Вызов инструментов»](../05-tool-use/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- В треке Claude: [Структурированный вывод](../../../claude/modules/04-structured-output/overview.ru.md)

## Источники

- [JSON Schema — Understanding JSON Schema](https://json-schema.org/understanding-json-schema)
- [json — Python documentation](https://docs.python.org/3/library/json.html)
