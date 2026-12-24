---
title: "Structured outputs: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 04-structured-output
part: 1
tags: [claude, structured-outputs, json-schema, pydantic, output-config, stop-reason]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Structured outputs: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md), [Python](../../../python/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Просьба «верни JSON» в тексте промпта срабатывает не всегда: в ответ попадают пояснения, лишние поля или оборванный JSON. Структурированный вывод переносит требование из текста в параметр запроса `output_config.format`, и программа получает ответ заданной формы. Модуль разбирает схему в запросе, помощник `messages.parse` с Pydantic, ручной разбор через `json.loads` и проверку `stop_reason`; сквозной сценарий на Python строит строгую схему из класса, проверяет ответы на соответствие схеме и показывает, почему оборванный ответ нельзя разбирать. Опирается на [модуль 02](../02-messages-api/basics.ru.md) (блоки ответа и `stop_reason`) и [модуль 03](../03-prompt-engineering/basics.ru.md) (теги в тексте дают структуру без гарантии — здесь она закреплена API).

К концу модуля читатель умеет:

- задать схему ответа в `output_config.format`;
- построить схему из класса и объяснить `additionalProperties: false`;
- проверить ответ второй линией защиты — валидацией;
- не разбирать ответ, оборванный по `max_tokens` или отказом.

## Как проверялся код

Ключа API при подготовке не было, поэтому код запускался против **локального мок-сервера** (как в [модуле 02](../02-messages-api/basics.ru.md)): он принимает запросы SDK `anthropic` 2.13.0, сохраняет тело и возвращает JSON, соответствующий схеме. Проверены то, что делает SDK (построение и преобразование схемы, форма запроса, разбор в Pydantic) и ваш код; **ответы реальных моделей и работа настоящего ограничения декодирования не проверялись**. Факты о схемах и ограничениях взяты из страниц документации «Structured outputs» и «Strict tool use»; часть этих страниц прочитана в сокращённом пересказе.

## Зачем это нужно

Просьба «верни JSON» в промпте работает не всегда: ответ может содержать пояснение, лишние поля или битый JSON. Structured outputs переносят требование из текста в параметр запроса и дают ответ в заданной форме, который можно сразу разбирать кодом.

## Схема в output_config.format

Формат ответа задаёт параметр `output_config.format` с типом `json_schema` и самой схемой:

```json
"output_config": {"format": {"type": "json_schema", "schema": {"type": "object", "properties": {...}, "required": [...], "additionalProperties": false}}}
```

Старый параметр `output_format` объявлен устаревшим: используйте `output_config.format` (бета-заголовок больше не нужен).

## messages.parse и Pydantic

В Python SDK удобнее всего описать структуру моделью Pydantic и вызвать `client.messages.parse(...)`:

```python
from pydantic import BaseModel
import anthropic

class ContactInfo(BaseModel):
    name: str
    email: str
    plan_interest: str
    demo_requested: bool

client = anthropic.Anthropic()
r = client.messages.parse(
    model="claude-opus-5-5", max_tokens=1024,
    messages=[{"role": "user", "content": "Extract: John Smith (john@example.com) wants Enterprise and a demo."}],
    output_format=ContactInfo,
)
print(type(r.parsed_output).__name__, r.parsed_output, r.stop_reason)
```

```text
ContactInfo name='John Smith' email='john@example.com' plan_interest='Enterprise' demo_requested=True end_turn
```

- Класс передаётся как **`output_format=ContactInfo`** (именно этот аргумент `parse`), а результат читается из **`r.parsed_output`** — это уже объект `ContactInfo`, а не словарь.
- SDK сам построил схему и отправил её в `output_config.format`: в опыте в теле запроса был `{"format": {"schema": {"type": "object", "title": "ContactInfo", "properties": {…}, "additionalProperties": false, "required": ["name", "email", "plan_interest", "demo_requested"]}, …}}`; поля `output_format` в теле не было.
- В схему добавлены `"additionalProperties": false` и список `required` со всеми полями модели: SDK приводит схему к допустимому виду.

## messages.create и json.loads

Без помощника схему передают словарём, а JSON приходит **текстом** в блоке `text`; его разбирают и проверяют сами:

```python
import json
schema = {"type": "object",
          "properties": {"name": {"type": "string"}, "email": {"type": "string"},
                         "plan_interest": {"type": "string"}, "demo_requested": {"type": "boolean"}},
          "required": ["name", "email", "plan_interest", "demo_requested"],
          "additionalProperties": False}
m = client.messages.create(model="claude-opus-5-5", max_tokens=1024,
                           messages=[{"role": "user", "content": "x"}],
                           output_config={"format": {"type": "json_schema", "schema": schema}})
text = next(b.text for b in m.content if b.type == "text")
print(json.loads(text)["name"], ContactInfo.model_validate_json(text))
```

```text
John Smith name='John Smith' email='john@example.com' plan_interest='Enterprise' demo_requested=True
```

`ContactInfo.model_validate_json(text)` не только разбирает JSON, но и проверяет типы и ограничения модели: это второй рубеж защиты после схемы.

## Проверяйте stop_reason

Гарантия соответствия схеме действует для **завершённого** ответа. Если генерация оборвана `max_tokens` или модель отказала (`refusal`), текст может быть неполным и не подойти схеме:

```python
m = client.messages.create(model="claude-opus-5-5", max_tokens=5, messages=[{"role": "user", "content": "x"}],
                           output_config={"format": {"type": "json_schema", "schema": schema}})
print(m.stop_reason)
```

```text
max_tokens
```

В опыте мок вернул для малого лимита обрезанный текст `{"name": "John"`: `json.loads` дал `JSONDecodeError`, а `model_validate_json` — `ValidationError`. Поэтому порядок такой: проверить `stop_reason`, затем разобрать и провалидировать. При `max_tokens` повторите запрос с большим лимитом (структурированные ответы нужно закладывать с запасом), при `refusal` ответ не годится для разбора, хотя HTTP-код 200.

## Ошибки новичков

- ❌ Просить «только JSON» в промпте вместо схемы → ✅ `output_config.format`.
- ❌ Читать `content[0].text` как готовый объект → ✅ `json.loads` или `parse` + `parsed_output`.
- ❌ Не проверять `stop_reason` → ✅ `max_tokens` и `refusal`.
- ❌ Считать «валидный JSON» «правильным смыслом» → ✅ проверять значения (Pydantic, правила предметной области).
- ❌ Передавать `output_format` словарём → ✅ `output_config.format` (словарь `output_format` устарел).
- ❌ Слишком малый `max_tokens` → ✅ запас под полный JSON.

## Аналогия: бланк вместо свободного письма

Свободное письмо можно написать как угодно, а потом приходится выискивать нужные цифры. Бланк с графами заставляет заполнить именно эти поля, и в канцелярии его сразу вносят в базу. Но если бланк оборван на середине (ручка закончилась), вносить его нельзя: сначала проверяют, что он дописан до конца.

```mermaid
flowchart LR
  C[class ContactInfo] --> S[strict JSON schema]
  S --> R[request: output_config.format]
  R --> A[reply text]
  A --> K{stop_reason == end_turn?}
  K -->|no| X[do not parse]
  K -->|yes| V[json.loads + validate] --> O[typed object]
```

## Сценарий: схема из класса и проверка ответов

`schema_of` строит строгую схему из `dataclass` (как это делает помощник SDK с Pydantic): все поля обязательны, а лишние запрещены. `validate` — упрощённая проверка соответствия, `handle` сначала смотрит на `stop_reason`, затем разбирает JSON и проверяет его. Настоящая гарантия формата обеспечивается сервером при ограниченной генерации, а валидация на клиенте — вторая линия защиты. Скрипт `schema.py` использует только стандартную библиотеку (Python 3.13):

```python
import json
from dataclasses import dataclass, fields

@dataclass
class ContactInfo:
    name: str
    email: str
    plan_interest: str
    demo_requested: bool

TYPES = {str: "string", bool: "boolean", int: "integer", float: "number"}

def schema_of(cls):
    """What an SDK helper does: build a strict schema from a class."""
    return {"type": "object", "title": cls.__name__,
            "properties": {f.name: {"type": TYPES[f.type]} for f in fields(cls)},
            "required": [f.name for f in fields(cls)], "additionalProperties": False}

PY = {"string": str, "boolean": bool, "integer": int, "number": (int, float)}

def validate(data, schema):
    errors = [f"missing: {k}" for k in schema["required"] if k not in data]
    if not schema.get("additionalProperties", True):
        errors += [f"unexpected: {k}" for k in data if k not in schema["properties"]]
    for k, spec in schema["properties"].items():
        if k in data:
            ok = isinstance(data[k], PY[spec["type"]]) and not (spec["type"] != "boolean" and isinstance(data[k], bool))
            if not ok:
                errors.append(f"{k}: expected {spec['type']}")
    return errors

def handle(text, stop_reason, schema):
    """Guarantee applies only to a FINISHED reply: check stop_reason before parsing."""
    if stop_reason != "end_turn":
        return f"not parsed: stop_reason={stop_reason}"
    data = json.loads(text)
    return validate(data, schema) or ContactInfo(**data)

schema = schema_of(ContactInfo)
print(json.dumps(schema)[:100], "...")
good = '{"name": "John Smith", "email": "john@example.com", "plan_interest": "Enterprise", "demo_requested": true}'
print("good     :", handle(good, "end_turn", schema))
print("truncated:", handle(good[:50], "max_tokens", schema))
print("refusal  :", handle("", "refusal", schema))
print("bad type :", handle(good.replace("true", '"yes"'), "end_turn", schema))
print("extra key:", handle(good[:-1] + ', "vip": true}', "end_turn", schema))
print("missing  :", handle('{"name": "A"}', "end_turn", schema))
try: json.loads(good[:50])
except json.JSONDecodeError as e: print("parsing the truncated text fails:", type(e).__name__)
```

```text
{"type": "object", "title": "ContactInfo", "properties": {"name": {"type": "string"}, "email": {"typ ...
good     : ContactInfo(name='John Smith', email='john@example.com', plan_interest='Enterprise', demo_requested=True)
truncated: not parsed: stop_reason=max_tokens
refusal  : not parsed: stop_reason=refusal
bad type : ['demo_requested: expected boolean']
extra key: ['unexpected: vip']
missing  : ['missing: email', 'missing: plan_interest', 'missing: demo_requested']
parsing the truncated text fails: JSONDecodeError
```

### Разбор

- Схема: из четырёх полей класса получен объект со свойствами, списком обязательных полей и `additionalProperties: false`; такую схему SDK отправляет в `output_config.format`. Правильный ответ превратился в типизированный объект `ContactInfo`.
- Незавершённые ответы: при `max_tokens` и `refusal` текст не разбирается (`not parsed`) — гарантия схемы относится только к завершённому ответу, а обрезанная строка вызывает `JSONDecodeError`. Проверять `stop_reason` нужно до `json.loads`.
- Валидация: неверный тип (`"yes"` вместо булева), лишний ключ `vip` и пропущенные поля дают список ошибок. На практике сервер соблюдает схему, но клиентская проверка защищает от смены схемы, от ручных тестов и от ответов, полученных другими путями.

## Когда что использовать

| Способ | Подходит | Не подходит, лучше |
|---|---|---|
| структурированный вывод (`output_config.format`) | результат разбирает программа | свободный текст для человека |
| теги в промпте ([модуль 03](../03-prompt-engineering/basics.ru.md)) | хватает мягкой структуры | строгий формат с типами |
| инструмент с `input_schema` ([модуль 07](../07-tool-use/basics.ru.md)) | нужно действие, а не только данные | только извлечение данных |
| `messages.parse` + Pydantic | типизированный результат в Python | другие языки: схема словарём |

Сравнение: схема гарантирует форму, но не истинность содержания: модель может заполнить поле неверным значением, поэтому значения (например, диапазоны и перечисления) проверяют бизнес-правилами и [оценками](../14-evals/basics.ru.md). Схемы JSON Schema описаны в общем виде в треке [«LLM»](../../../llm/modules/04-structured-output/basics.ru.md).

## Попробуйте сами

1. Измените в `good` тип `demo_requested` на строку `"true"`. Что вернёт `handle`?
2. Вызовите `handle(good, "max_tokens", schema)`, подав полный текст. Разберётся ли он?
3. Что даёт `additionalProperties: false`?

<details>
<summary>Ответы</summary>

1. Список с ошибкой `demo_requested: expected boolean`: строка не булево значение.
2. Нет: функция сначала смотрит на `stop_reason` и отказывается разбирать любой ответ, не завершённый как `end_turn`, даже если текст полный. Решение осознанное: полный текст при `max_tokens` не означает конца JSON.
3. Запрещает любые поля, не описанные в схеме: ответ нельзя «расширить» неожиданными ключами, а парсер не получает лишнего.

</details>

## Итоги

- Структурированный вывод требует форму ответа параметром запроса, а не просьбой в тексте.
- Схема строгая: все поля обязательны, лишние запрещены.
- Гарантия относится к завершённому ответу: сначала проверяют `stop_reason`.
- Клиентская валидация — вторая линия защиты; смысл значений проверяют отдельно.

**Дальше:** структура гарантирует формат данных; как кэшировать повторяющуюся часть запроса, чтобы не платить за неё каждый раз, — в модуле [«Кэширование промптов»](../05-prompt-caching/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — ограничения схем, `enum`, `strict` у инструментов, кэш схемы
- Ранее: [03 · Prompt engineering](../03-prompt-engineering/basics.ru.md#формат-вывода)
- Параллели: [Python](../../../python/overview.ru.md) · [LLM](../../../llm/overview.ru.md)

## Источники

- [Structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Strict tool use](https://platform.claude.com/docs/en/agents-and-tools/tool-use/strict-tool-use)
- [Python SDK](https://platform.claude.com/docs/en/cli-sdks-libraries/sdks/python)
