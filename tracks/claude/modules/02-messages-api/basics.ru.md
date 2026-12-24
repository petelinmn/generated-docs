---
title: "Messages API: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 02-messages-api
part: 1
tags: [claude, messages-api, system-prompt, stop-reason, max-tokens, api-errors, anthropic-sdk]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Messages API: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Семейство Claude и выбор модели](../01-models/overview.ru.md), [Python](../../../python/overview.ru.md) · **Время:** ~1.5 ч

## Как проверялся код

Ключа API при подготовке материала не было, поэтому код запускался против **локального мок-сервера**: он принимает запросы SDK `anthropic` 2.13.0, сохраняет тело и заголовки и возвращает заранее заданные ответы. Так проверено то, что делает ваш код и SDK: форма запроса, разбор ответа, исключения, повторы, потоковые события. Тексты ответов в выводе (`Paris.` и т. п.) условные: ответы реальных моделей не проверялись.

## О чём этот модуль

Любая интеграция с Claude начинается с вызова Messages API. Он не хранит историю: клиент каждый раз отправляет модель, лимит `max_tokens`, системную инструкцию и все предыдущие сообщения, а в ответ получает список блоков разных типов. Модуль разбирает запрос и ответ, заголовки и версию API, системную инструкцию, диалог и чтение блоков; сквозной сценарий на Python моделирует хранение истории, рост числа входных токенов и безопасное чтение ответа с блоками `thinking`, `text` и `tool_use`. Опирается на [модуль 01](../01-models/basics.ru.md): идентификатор модели и окно контекста определяют, что можно отправить.

К концу модуля читатель умеет:

- составить минимальный запрос и объяснить каждое обязательное поле;
- вести диалог, храня историю на стороне клиента;
- читать ответ по типам блоков, а не по `content[0]`;
- понимать, почему стоимость запроса растёт с историей.

## Зачем это нужно

Любая интеграция с Claude начинается с вызова Messages API. Если понимать, что именно уходит в запросе и что приходит в ответе, остальные возможности (инструменты, кэширование, структурированный вывод) оказываются добавками к тому же запросу.

## Запрос и ответ

Минимальный запрос содержит три обязательных поля: `model`, `max_tokens`, `messages`.

```python
import anthropic

client = anthropic.Anthropic()  # ключ берётся из переменной ANTHROPIC_API_KEY

message = client.messages.create(
    model="claude-opus-5-5",
    max_tokens=1024,
    messages=[{"role": "user", "content": "What is the capital of France?"}],
)
print(type(message).__name__, message.role, message.stop_reason, [b.type for b in message.content], message.content[0].text, message.usage.input_tokens, message.usage.output_tokens)
```

```text
Message assistant end_turn ['text'] Paris. 14 6
```

SDK отправил такое тело запроса (`POST /v1/messages`):

```json
{"max_tokens": 1024, "messages": [{"role": "user", "content": "What is the capital of France?"}], "model": "claude-opus-5-5"}
```

- **`model`** — идентификатор модели (например, `claude-opus-5-5`, см. [модуль 01](../01-models/basics.ru.md)).
- **`max_tokens`** — максимум токенов в ответе; это потолок, а не цель.
- **`messages`** — список сообщений; у каждого `role` (`user` или `assistant`) и `content` (строка или список блоков).
- Ответ — объект `Message`: `id`, `role` (всегда `assistant`), `content` (список блоков), `model`, `stop_reason`, `usage` (`input_tokens`, `output_tokens`).
- Строка в `content` — сокращённая запись: `"content": "Hi"` равносильно списку из одного блока `{"type": "text", "text": "Hi"}`.

**Чтение ответа.** `content` — список блоков разных типов, поэтому перед обращением к `.text` проверяйте `block.type`:

```python
for block in message.content:
    if block.type == "text":
        print(block.text)
```

В простом запросе без инструментов и мышления блок один, но код, рассчитанный только на `content[0].text`, ломается, как только в ответе появляются блоки `thinking` или `tool_use`.

## Заголовки и версия API

Каждый запрос несёт заголовки `anthropic-version`, `content-type: application/json` и ключ. SDK выставляет их сам: в опыте SDK 2.13.0 отправил `anthropic-version: 2026-10-21` и `content-type: application/json`, а ключ передал в заголовке `authorization` (детали аутентификации SDK берёт на себя). Если вы вызываете API без SDK, используйте заголовки из документации (`x-api-key`, `anthropic-version`, `content-type`):

```bash
curl -sS https://api.anthropic.com/v1/messages \
  -H "x-api-key: $ANTHROPIC_API_KEY" \
  -H "anthropic-version: 2026-10-21" \
  -H "content-type: application/json" \
  -d '{"model": "claude-opus-5-5", "max_tokens": 1024,
       "messages": [{"role": "user", "content": "Hello, Claude"}]}'
```

Против мок-сервера эта команда вернула JSON с теми же полями, что и SDK (`id`, `type: "message"`, `role`, `content`, `stop_reason`, `usage`), а сервер получил все три заголовка.

> Версия API `2026-10-21` — текущая на момент подготовки материала; список изменений и правила совместимости — на странице [версий API](https://platform.claude.com/docs/en/api/versioning).

## System prompt

Инструкции верхнего уровня — роль, правила, формат — передают отдельным параметром `system`, а не сообщением пользователя:

```python
client.messages.create(
    model="claude-opus-5-5", max_tokens=1024,
    system="You are terse.",
    messages=[{"role": "user", "content": "What is the capital of France?"}],
)
```

`system` может быть строкой или списком текстовых блоков (`[{"type": "text", "text": "Answer in French."}]`): список понадобится, когда к блокам добавляют `cache_control` ([модуль 05](../../overview.ru.md) дорожной карты). Подробно о том, что писать в `system`, — в [модуле 03 дорожной карты](../03-prompt-engineering/overview.ru.md).

## Диалог: API не помнит историю

API **не хранит состояние**. Чтобы продолжить разговор, каждый раз отправляют всю историю, дописывая ответ ассистента и новое сообщение пользователя:

```python
history = [
    {"role": "user", "content": "My name is Alice."},
    {"role": "assistant", "content": "Hello Alice!"},
    {"role": "user", "content": "What is my name?"},
]
client.messages.create(model="claude-opus-5-5", max_tokens=1024, system="You are terse.", messages=history)
```

Все три сообщения ушли в одном теле запроса (в опыте: `"messages": [{"role": "user", …}, {"role": "assistant", …}, {"role": "user", …}]`). Следствия:

- стоимость запроса растёт с историей: прошлые сообщения тоже входят в `input_tokens`;
- первым в списке идёт сообщение `user`;
- в историю добавляют **весь** `message.content` ответа, а не только текст: блоки `thinking` и `tool_use` нужны модели при продолжении (подробнее — в [модуле 07 дорожной карты](../07-tool-use/overview.ru.md));
- длинные диалоги упираются в окно контекста: для них нужна компактизация ([модуль 13 дорожной карты](../13-long-context/overview.ru.md)).

> ⚠️ Проверить: правило объединения подряд идущих сообщений одной роли и точные ограничения на их порядок взяты из документации и руководства SDK, на реальном API не запускались.

## max_tokens и stop_reason

`stop_reason` показывает, **почему** модель остановилась:

| Значение | Смысл |
|---|---|
| `end_turn` | модель закончила ответ сама |
| `max_tokens` | достигнут лимит `max_tokens`: ответ обрезан |
| `stop_sequence` | встретилась одна из ваших `stop_sequences` |
| `tool_use` | модель просит вызвать инструмент ([модуль 07](../../overview.ru.md) дорожной карты) |
| `pause_turn` | ход приостановлен и его можно продолжить |
| `refusal` | модель отказалась по соображениям безопасности; подробности в `stop_details` |

```python
m = client.messages.create(model="claude-opus-5-5", max_tokens=5, messages=[{"role": "user", "content": "Capital of France?"}])
print(m.stop_reason)
```

```text
max_tokens
```

(Мок вернул `max_tokens` для малого лимита, как это сделала бы настоящая модель при обрезании.) Если вы видите `max_tokens`, ответ **неполный**: увеличьте лимит или переходите на стриминг. Для обычных запросов без стриминга разумный лимит — порядка десятков тысяч токенов, а не сотни: слишком маленькое значение приводит к обрыву ответа и повторам.

Всегда проверяйте `stop_reason` до чтения `content`. Для `refusal` поле `stop_details` содержит категорию и пояснение; запрос при этом завершается кодом 200, а не ошибкой.

## Ошибки

Ошибка API приходит HTTP-кодом и JSON-телом с полями `type: "error"`, `error.type`, `error.message` и `request_id`. SDK превращает её в исключение:

```python
try:
    client.messages.create(model="claude-opus-5-5", max_tokens=1, messages=[{"role": "user", "content": "x"}])
except anthropic.BadRequestError as e:
    print(type(e).__name__, e.status_code, e.body["error"]["type"], e.request_id)
```

```text
BadRequestError 400 invalid_request_error req_mock123
```

(Ошибку вернул мок для проверки разбора.) Основные коды:

| Код | `error.type` | Исключение SDK (Python) |
|---|---|---|
| 400 | `invalid_request_error` | `BadRequestError` |
| 401 | `authentication_error` | `AuthenticationError` |
| 403 | `permission_error` | `PermissionDeniedError` |
| 404 | `not_found_error` | `NotFoundError` |
| 413 | `request_too_large` | `RequestTooLargeError` |
| 429 | `rate_limit_error` | `RateLimitError` |
| 500 | `api_error` | `InternalServerError` |
| 529 | `overloaded_error` | `OverloadedError` (подкласс `InternalServerError`) |

Все они наследуют `anthropic.APIStatusError` ← `anthropic.APIError` (в опыте `issubclass(RateLimitError, APIStatusError)` и `issubclass(APIStatusError, APIError)` — `True`); ошибки сети — `APIConnectionError`, таймаут — `APITimeoutError`. Ловите сначала частные классы, затем общие, и не разбирайте текст сообщений.

SDK **автоматически повторяет** временные сбои (сеть, 429, 5xx) с экспоненциальной паузой, по умолчанию два раза: в опыте после двух ответов 429 третий запрос прошёл, и код ничего не заметил (сервер увидел три вызова). Число повторов задаёт `max_retries` (в опыте у клиента по умолчанию `2`).

## Ошибки новичков

- ❌ `message.content[0].text` без проверки типа блока → ✅ цикл по блокам с `if block.type == "text"`.
- ❌ Ждать, что модель помнит прошлый запрос → ✅ отправлять историю в `messages`.
- ❌ Не смотреть на `stop_reason` → ✅ проверять `max_tokens` и `refusal`.
- ❌ Слишком маленький `max_tokens` → ✅ запас, стриминг для больших ответов.
- ❌ Система инструкций в сообщении пользователя → ✅ параметр `system`.
- ❌ Передавать `temperature`/`top_p`/`top_k` в новом коде → ✅ при версии API `2026-10-21` они дают 400 (подробнее в [продвинутой теории](advanced.ru.md)).
- ❌ Разбирать текст исключения → ✅ типизированные классы SDK и `status_code`.

## Аналогия: переписка с консультантом без памяти

Консультант каждый день приходит на работу, ничего не помня о вчерашнем. Чтобы продолжить разговор, вы кладёте на стол папку с перепиской и прибавляете новое письмо. Чем толще папка, тем дольше он её читает и тем дороже это стоит. Ответ приходит не одной строкой, а набором листов: заметки для себя, текст для вас, заявка на справку у коллеги — читать их нужно по меткам.

```mermaid
sequenceDiagram
  participant C as client (holds history)
  participant A as Messages API (stateless)
  C->>A: model, max_tokens, system, messages 1..n
  A-->>C: message: content blocks, stop_reason, usage
  C->>C: append assistant reply and the next user message
  C->>A: model, max_tokens, system, messages 1..n+2
```

## Сценарий: история диалога и чтение блоков

Класс `Conversation` хранит историю и собирает тело запроса; функция `input_tokens` приблизительно считает входные токены (по одному на слово — настоящий подсчёт выполняет API). Функция `reply_text` читает только блоки типа `text`. Правило чередования ролей в `add` — собственное правило сценария, а не утверждение об API (см. отметку «Проверить» ниже в модуле). Сетевых вызовов нет. Скрипт `conv.py` использует только стандартную библиотеку (Python 3.13):

```python
import json

def tokens(text: str) -> int:
    """Rough stand-in for a tokenizer: one token per word (real counts come from the API)."""
    return len(text.split())

class Conversation:
    """The API is stateless: the client keeps the history and resends all of it every time."""
    def __init__(self, system=None):
        self.system, self.messages = system, []

    def add(self, role, content):
        if role not in ("user", "assistant"):
            raise ValueError(f"bad role: {role}")
        if self.messages and self.messages[-1]["role"] == role:
            raise ValueError("this client keeps roles alternating (its own rule)")
        self.messages.append({"role": role, "content": content})

    def request(self, model="claude-sonnet-5-5", max_tokens=1024):
        body = {"model": model, "max_tokens": max_tokens, "messages": self.messages}
        if self.system:
            body["system"] = self.system
        return body

def input_tokens(body):
    sys_t = tokens(body.get("system", ""))
    return sys_t + sum(tokens(m["content"]) if isinstance(m["content"], str)
                       else sum(tokens(b.get("text", "")) for b in m["content"]) for m in body["messages"])

def reply_text(message):
    """Read the content blocks by type; never assume content[0] is text."""
    return " ".join(b["text"] for b in message["content"] if b["type"] == "text")

chat = Conversation(system="You are terse.")
sizes = []
for question, answer in (("My name is Alice.", "Hello Alice!"), ("What is the capital of France?", "Paris."), ("What is my name?", "Alice.")):
    chat.add("user", question)
    sizes.append(input_tokens(chat.request()))        # what the next request costs as input
    chat.add("assistant", answer)
print("input tokens per request:", sizes)
print("body keys:", sorted(chat.request()))
try: chat.add("assistant", "again")
except ValueError as e: print("rejected:", e)

# A reply with several block types: text, a thinking block and a tool call.
message = {"role": "assistant", "stop_reason": "tool_use", "content": [
    {"type": "thinking", "thinking": "..."},
    {"type": "text", "text": "Let me look it up."},
    {"type": "tool_use", "id": "toolu_1", "name": "get_weather", "input": {"city": "Paris"}}]}
print("text only:", reply_text(message), "| types:", [b["type"] for b in message["content"]], "| stop_reason:", message["stop_reason"])
try: print(message["content"][0]["text"])
except KeyError as e: print("content[0].text breaks:", e)
print(json.dumps(chat.request())[:70], "...")
```

```text
input tokens per request: [7, 15, 20]
body keys: ['max_tokens', 'messages', 'model', 'system']
rejected: this client keeps roles alternating (its own rule)
text only: Let me look it up. | types: ['thinking', 'text', 'tool_use'] | stop_reason: tool_use
content[0].text breaks: 'text'
{"model": "claude-sonnet-5-5", "max_tokens": 1024, "messages": [{"role ...
```

### Разбор

- История: размер входа растёт с каждым шагом — `[7, 15, 20]`, потому что прежние вопросы и ответы отправляются снова. Поэтому в длинном диалоге история становится главной статьёй расходов, и её сокращают или кэшируют ([модуль 05](../05-prompt-caching/basics.ru.md)). В теле запроса присутствуют `model`, `max_tokens`, `messages` и необязательный `system`.
- Чтение ответа: сообщение содержит три блока — `thinking`, `text` и `tool_use`, а `stop_reason` равен `tool_use`, то есть модель просит выполнить инструмент ([модуль 07](../07-tool-use/basics.ru.md)). `reply_text` собрал только текст, а прямое обращение к `content[0].text` упало с `KeyError`, потому что первым пришёл блок `thinking`. Код, который читает блоки по типам, не ломается, когда в ответе появляются новые виды блоков.

## Когда что использовать

| Решение | Подходит | Не подходит, лучше |
|---|---|---|
| хранить историю в клиенте и отправлять целиком | короткие и средние диалоги | очень длинные: сокращение, суммаризация, кэш |
| системная инструкция в `system` | роль, правила, формат | данные пользователя: сообщения |
| чтение блоков по типу | любой код, который может получить инструменты и рассуждения | единственный известный тип ответа без инструментов |
| SDK | типовая интеграция | нестандартная среда: прямые HTTP-запросы с теми же заголовками |

Сравнение: интерфейс чата большинства поставщиков устроен так же — без состояния на сервере и со списком сообщений; различаются названия полей и типы блоков. Для длинных диалогов альтернатива полной отправке — суммаризация старой части и [кэширование префикса](../05-prompt-caching/basics.ru.md).

## Попробуйте сами

1. Добавьте ещё одну пару вопрос-ответ в сценарий. Как изменится список `sizes`?
2. Уберите `system` из `Conversation`. Что останется в ключах тела?
3. Как получить вызовы инструментов из `message`, а не текст?

<details>
<summary>Ответы</summary>

1. Появится ещё одно, большее число: каждый запрос включает все прежние сообщения плюс новое, поэтому рост идёт нарастающим итогом.
2. `['max_tokens', 'messages', 'model']`: поле `system` необязательно и добавляется только при наличии.
3. Отобрать блоки с `type == "tool_use"` и взять `name` и `input`; результат инструмента затем отправляют обратно сообщением пользователя (подробно — в модуле о tool use).

</details>

## Итоги

- Messages API не хранит историю: клиент отправляет все сообщения каждый раз.
- Обязательные поля запроса — `model`, `max_tokens`, `messages`; системная инструкция идёт отдельно в `system`.
- Ответ — список блоков разных типов; читать нужно по `type`, а не по позиции.
- Стоимость растёт с длиной истории, поэтому её сокращают или кэшируют.

**Дальше:** запрос отправлен и прочитан; как писать сами инструкции, чтобы ответ получался нужным, — в модуле [«Инженерия промптов»](../03-prompt-engineering/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — стриминг, `stop_sequences`, мышление, повторы, `count_tokens`
- Ранее: [01 · Семейство Claude и выбор модели](../01-models/basics.ru.md)
- Параллели: [Python](../../../python/overview.ru.md) · [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/basics.ru.md)

## Источники

- [Messages API](https://platform.claude.com/docs/en/api/messages)
- [Ошибки API](https://platform.claude.com/docs/en/api/errors)
- [Версии API](https://platform.claude.com/docs/en/api/versioning)
- [Python SDK](https://platform.claude.com/docs/en/cli-sdks-libraries/sdks/python)
