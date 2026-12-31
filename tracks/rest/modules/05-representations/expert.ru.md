---
title: "05 · Представления: экспертная теория"
lang: ru
track: rest
kind: module
doc: expert
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 05 · Представления: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

## Под капотом

Согласование в RFC 9110 бывает **упреждающим** (proactive: сервер выбирает по заголовкам `Accept-*`) и **ответным** (reactive: сервер предлагает варианты, выбирает клиент). API почти всегда используют первое. Стандарт оставляет серверу свободу: при отсутствии подходящего формата можно ответить `406` или отдать формат по умолчанию.

Свои типы называют с суффиксом структуры: `application/problem+json`, `application/merge-patch+json`. Префикс `vnd.` отмечает тип конкретного поставщика: `application/vnd.shop.order+json`.

## Справочник

| Тип | Назначение |
|---|---|
| `application/json` | обычное представление |
| `application/problem+json` | ошибка |
| `application/merge-patch+json`, `application/json-patch+json` | тела `PATCH` |
| `application/x-www-form-urlencoded`, `multipart/form-data` | формы и файлы |
| `application/x-ndjson` | поток объектов по строке; не зарегистрирован в IANA |
| `text/event-stream` | поток событий сервера |

| Тип JSON | Тонкость |
|---|---|
| number | нет `NaN` и `Infinity`; точность определяет получатель |
| string | только Unicode; двоичные данные — base64 |
| object | имена должны быть уникальны (SHOULD) |
| — | дат, множеств и денег нет |

## Подвохи

### Python пишет NaN

```python
import json

print(json.dumps(float("nan")))
```

```text
NaN
```

Это не JSON, и строгий разборщик на другой стороне отклонит весь документ. Помогает `json.dumps(value, allow_nan=False)`, который бросает исключение.

### Повторяющиеся ключи

```python
print(json.loads('{"a":1,"a":2}'))
```

```text
{'a': 2}
```

RFC 8259 не определяет поведение. Если шлюз читает первое значение, а приложение — последнее, проверку можно обойти.

### undefined исчезает

```javascript
console.log(JSON.stringify({x: undefined, y: null, d: new Date(Date.UTC(2026, 11, 31, 9, 30))}));
```

```text
{"y":null,"d":"2026-12-31T09:30:00.000Z"}
```

Поле `x` пропало, а дата превратилась в строку с миллисекундами. Обратно `JSON.parse` датой её не сделает.

### Целое в Python и в браузере

Python прочитает `9007199254740993` точно, а `float()` от него даст `9007199254740992.0`. Тесты на Python не найдут ошибку, которую увидит браузер.

## Чек-лист code review

- [ ] Идентификаторы и большие целые — строки.
- [ ] Деньги без двоичных дробей и с валютой.
- [ ] Время с поясом, дата без времени — отдельно.
- [ ] Перечисления — строки, клиент переживёт новое значение.
- [ ] `Vary` перечисляет заголовки, по которым выбран ответ.
- [ ] Наружу не попадают лишние поля модели.
- [ ] Сериализатор не пропускает `NaN`.

## Компромиссы и альтернативы

JSON удобен и неточен в типах: всё, кроме чисел, строк и логических значений, — договорённость, которую надо описать. Двоичные форматы со схемой снимают часть договорённостей и хуже читаются при отладке. Несколько представлений удобны клиентам и умножают тесты.

## Вопросы с собеседований

**1. Чем Accept отличается от Content-Type?**

<details><summary>Ответ</summary>

`Accept` — что клиент готов получить; `Content-Type` — формат тела, которое передаётся.

</details>

**2. Когда 406, а когда 415?**

<details><summary>Ответ</summary>

`406` — не могу отдать в запрошенном формате, `415` — не принимаю присланный.

</details>

**3. Как передать деньги?**

<details><summary>Ответ</summary>

Целым в минимальных единицах или десятичной строкой, с кодом валюты.

</details>

**4. Почему идентификатор строкой?**

<details><summary>Ответ</summary>

Чтобы клиент с числами двойной точности не исказил его; заодно идентификатор остаётся непрозрачным.

</details>

**5. Что означает q=0?**

<details><summary>Ответ</summary>

Формат неприемлем.

</details>

**6. null или отсутствие поля?**

<details><summary>Ответ</summary>

Разные вещи, особенно в Merge Patch; правило выбирают и описывают.

</details>

**7. Как записать момент времени?**

<details><summary>Ответ</summary>

RFC 3339 с поясом, обычно UTC.

</details>

**8. Вопрос с подвохом: является ли сжатый ответ другим представлением?**

<details><summary>Ответ</summary>

`Content-Encoding` меняет байты представления, поэтому кэшу нужен `Vary: Accept-Encoding`, а сильные `ETag` у сжатого и несжатого различаются.

</details>

**9. Чем плох массив на верхнем уровне?**

<details><summary>Ответ</summary>

В него нельзя добавить метаданные без ломающего изменения.

</details>

**10. Обязателен ли 406?**

<details><summary>Ответ</summary>

Нет: сервер вправе отдать формат по умолчанию.

</details>

## Шпаргалка

```text
id        "9007199254740993"
money     {"amount": "1290.00", "currency": "RUB"}
instant   "2026-12-31T09:30:00Z"
date      "2026-12-31"
empty     [] for collections, null for a missing value
```

## Связанные материалы

- [gRPC и Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md)

## Источники

- [RFC 8259: JSON](https://www.rfc-editor.org/rfc/rfc8259.html)
- [RFC 9110: согласование содержимого](https://www.rfc-editor.org/rfc/rfc9110.html#name-content-negotiation)
- [MDN: Number.MAX_SAFE_INTEGER](https://developer.mozilla.org/docs/Web/JavaScript/Reference/Global_Objects/Number/MAX_SAFE_INTEGER)
