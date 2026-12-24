---
title: "Работа с API LLM: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-24
---

# Работа с API LLM: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/overview.ru.md) и [модуль 02](../02-prompt-engineering/overview.ru.md). Код запускался на Python 3.15 без сети.

## О чём этот модуль

Модель обычно работает не в вашей программе, а на сервере провайдера: программа отправляет HTTP-запрос с сообщениями и получает ответ с текстом и сведениями об использовании. Модуль разбирает форму такого запроса, то, что сервер не помнит предыдущих вызовов, роль ключа доступа, ограничения по частоте и обрезание ответа по `max_tokens`. Сквозной пример — клиент чата поддержки, который говорит с локальной заглушкой сервера. Опирается на [модуль 01](../01-how-llms-work/basics.ru.md) (токены и окно контекста) и [модуль 02](../02-prompt-engineering/basics.ru.md) (сообщения и роли); HTTP-клиент и потоки Python — из [трека Python](../../../python/modules/11-files-and-io/basics.ru.md).

К концу модуля читатель умеет:

- составить запрос к API сообщений и прочитать ответ и `usage`;
- объяснить, почему клиент сам хранит историю диалога;
- обращаться с ключом доступа как с секретом;
- повторять запрос при `429` и `5xx` и не повторять при `401`;
- распознать обрезанный ответ по `stop_reason`.

## Форма запроса

| Поле | Смысл |
|---|---|
| `model` | идентификатор модели |
| `messages` | история: роли `user` и `assistant` |
| системное сообщение | постоянные правила (у разных провайдеров по-разному) |
| `max_tokens` | предел длины ответа |
| `temperature` и др. | параметры выборки ([модуль 01](../01-how-llms-work/basics.ru.md#выборка-и-температура)) |

Сравнение двух стилей (идентификатор модели здесь условный):

```python
import json

def anthropic_style(model, system, user, max_tokens):
    # system is a top-level field; max_tokens is required
    return {"model": model, "max_tokens": max_tokens, "system": system,
            "messages": [{"role": "user", "content": user}]}

def openai_style(model, system, user):
    # system is just the first message
    return {"model": model,
            "messages": [{"role": "system", "content": system},
                         {"role": "user", "content": user}]}

a = anthropic_style("<model>", "Be brief.", "Hi", 256)
o = openai_style("<model>", "Be brief.", "Hi")
print(json.dumps(a))
print(json.dumps(o))
print("same messages count:", len(a["messages"]), len(o["messages"]))
```

```text
{"model": "<model>", "max_tokens": 256, "system": "Be brief.", "messages": [{"role": "user", "content": "Hi"}]}
{"model": "<model>", "messages": [{"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}]}
same messages count: 1 2
```

В стиле Anthropic Messages API системная инструкция — отдельное поле верхнего уровня, а `max_tokens` обязателен; в стиле OpenAI Chat Completions система — первое сообщение. Точные поля сверяйте с документацией ([Claude](../../../claude/modules/02-messages-api/overview.ru.md)).

## Без состояния

Сервер не помнит предыдущих запросов: вы отправляете всю историю заново, ответ ассистента добавляете в неё сами. Поэтому длинный диалог дорожает ([экономика токенов](../01-how-llms-work/advanced.ru.md#экономика-токенов)).

## Ключи и безопасность

- Ключ — секрет: переменная окружения или менеджер секретов, не код и не репозиторий.
- Не отправляйте ключ в браузер: вызывайте API с сервера.
- Ограничивайте права и бюджет ключа.

## SDK или сырой HTTP

SDK провайдера берёт на себя аутентификацию, повторы, типы и потоковый вывод. Сырой HTTP нужен для понимания и редких случаев.

## Типичные ошибки новичков

- ❌ Ключ в коде → ✅ переменная окружения.
- ❌ Ждать, что сервер помнит диалог → ✅ слать историю.
- ❌ Не задать лимит ответа → ✅ задать `max_tokens` осознанно.
- ❌ Вызывать настоящий API в тестах → ✅ заглушка.

## Аналогия: запрос в справочную по телефону

Вызов API — звонок в справочную службу, где оператор не помнит предыдущих звонков: каждый раз нужно назвать себя (ключ) и пересказать всю суть разговора (историю сообщений). Если линия занята (`429`), перезвонить через паузу. Если вы назвали неверный номер (`401`), повторять бессмысленно. А оператору можно сказать: «отвечайте не длиннее трёх слов» (`max_tokens`), и если ответ не уложился, он оборвёт его на полуслове — об этом сообщит пометка `max_tokens`.

```mermaid
sequenceDiagram
    participant C as Chat client
    participant S as API server
    C->>S: POST messages (key + full history)
    S-->>C: 429 Retry-After
    C->>S: the same POST again
    S-->>C: 200 text + stop_reason + usage
    C->>C: append the answer to the history
    C->>S: POST messages (history + new question)
    S-->>C: 200
```

## Сценарий: клиент чата с повтором при `429`

Локальный сервер в потоке подражает форме конечной точки сообщений: проверяет заголовок ключа, один раз отвечает `429`, считает «токены» словами и обрезает ответ по `max_tokens`. Класс `Chat` хранит историю, отправляет запрос через `urllib` и повторяет его при `429`, `500` и `503`. Это не настоящий провайдер, а заглушка той же формы: код запускается без сети и ключа, а ключ клиент берёт из переменной окружения. Скрипт `client.py` (Python 3.13):

```python
import json
import os
import threading
import time
import urllib.error
import urllib.request
from http.server import BaseHTTPRequestHandler, HTTPServer

API_KEY = "test-key-123"          # the fake server's expected key; the client reads its own from the environment
state = {"requests": 0}


class FakeApi(BaseHTTPRequestHandler):
    """A tiny fake of a messages endpoint. It is NOT a real provider: it only mimics the shape."""

    def do_POST(self):
        state["requests"] += 1
        body = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
        if self.headers.get("x-api-key") != API_KEY:
            return self.reply(401, {"error": "invalid api key"})
        if state["requests"] == 2:                      # the second call is rate limited once
            return self.reply(429, {"error": "rate limited"}, {"Retry-After": "0"})
        words = sum(len(m["content"].split()) for m in body["messages"])
        text = f"I see {len(body['messages'])} message(s) in this request."
        out_tokens = len(text.split())
        stop = "end_turn"
        if out_tokens > body["max_tokens"]:
            text, out_tokens, stop = " ".join(text.split()[: body["max_tokens"]]), body["max_tokens"], "max_tokens"
        self.reply(200, {"content": [{"type": "text", "text": text}], "stop_reason": stop,
                         "usage": {"input_tokens": words, "output_tokens": out_tokens}})

    def reply(self, status, payload, headers=None):
        data = json.dumps(payload).encode()
        self.send_response(status)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(data)))
        for k, v in (headers or {}).items():
            self.send_header(k, v)
        self.end_headers()
        self.wfile.write(data)

    def log_message(self, *args):                       # keep the output clean
        pass


class Chat:
    def __init__(self, url, key, max_tokens=64):
        self.url, self.key, self.max_tokens = url, key, max_tokens
        self.history = []                               # the server is stateless: we keep the history

    def send(self, user_text):
        self.history.append({"role": "user", "content": user_text})
        payload = {"model": "<model>", "max_tokens": self.max_tokens, "messages": self.history}
        for attempt in range(1, 4):
            req = urllib.request.Request(self.url, json.dumps(payload).encode(),
                                         {"x-api-key": self.key, "Content-Type": "application/json"})
            try:
                with urllib.request.urlopen(req) as resp:
                    data = json.load(resp)
                break
            except urllib.error.HTTPError as e:
                if e.code in (429, 500, 503) and attempt < 3:
                    print(f"  attempt {attempt}: HTTP {e.code}, retrying")
                    time.sleep(float(e.headers.get("Retry-After", "0")))
                    continue
                raise
        text = data["content"][0]["text"]
        self.history.append({"role": "assistant", "content": text})
        return text, data["stop_reason"], data["usage"]


server = HTTPServer(("127.0.0.1", 0), FakeApi)
threading.Thread(target=server.serve_forever, daemon=True).start()
url = f"http://127.0.0.1:{server.server_port}/v1/messages"

os.environ["SHOP_LLM_KEY"] = API_KEY                    # in real life the key is set outside the program
chat = Chat(url, os.environ["SHOP_LLM_KEY"])

print("wrong key:", end=" ")
try:
    Chat(url, "oops").send("Hi")
except urllib.error.HTTPError as e:
    print("HTTP", e.code)

print(chat.send("Where is my order 1042?"))             # this is the 2nd server request: 429, then a retry
print(chat.send("And can I change the address?"))
print("history length:", len(chat.history))
print(Chat(url, API_KEY, max_tokens=3).send("Hello there"))
server.shutdown()
```

```text
wrong key: HTTP 401
  attempt 1: HTTP 429, retrying
('I see 1 message(s) in this request.', 'end_turn', {'input_tokens': 5, 'output_tokens': 7})
('I see 3 message(s) in this request.', 'end_turn', {'input_tokens': 18, 'output_tokens': 7})
history length: 4
('I see 1', 'max_tokens', {'input_tokens': 2, 'output_tokens': 3})
```

### Разбор

- Первая строка вывода `wrong key: HTTP 401` — сервер отверг неверный ключ. Повтор в этом случае бессмыслен, поэтому клиент пробрасывает ошибку (`raise`): повторяют только временные ошибки. В реальной программе ключ читается из окружения (`os.environ[...]`), не лежит в коде и не попадает в репозиторий; здесь он задан в скрипте только потому, что сервер тоже локальный.
- Строка `attempt 1: HTTP 429, retrying` — второй запрос к серверу получил `429`. Клиент подождал время из заголовка `Retry-After` и повторил запрос; вторая попытка прошла, и первый ответ вернул `I see 1 message(s)`. Такой цикл с ограниченным числом попыток нужен для `429` и `5xx`, а в реальных программах паузу делают растущей (экспоненциальная задержка с небольшим случайным разбросом), чтобы клиенты не повторяли запросы одновременно ([модуль 15 «Продакшен»](../15-production/basics.ru.md)).
- Второй вызов вернул `I see 3 message(s)`: сервер ничего не помнит, и клиент сам отправил всю историю — вопрос, ответ и новый вопрос. В `usage` число входных токенов выросло с 5 до 18, хотя новый вопрос короткий: каждый ход оплачивается заново вместе со всей историей. Поэтому длинный диалог дорожает быстрее, чем растёт, и историю приходится сжимать ([модуль 12](../12-context-engineering/basics.ru.md)). Если не добавлять ответ ассистента в историю (проверено в «Попробуйте сами»), модель «забудет» собственные слова.
- В последней строке `max_tokens=3`: ответ оборван на третьем слове (`I see 1`), а `stop_reason` равен `max_tokens`, а не `end_turn`. Программа обязана проверять эту пометку: обрезанный ответ выглядит как законченный, но может обрываться на середине JSON или фразы. Поэтому `max_tokens` выбирают с запасом под ожидаемую длину ответа и обрабатывают случай обрезания.
- Формы запросов у провайдеров различаются (где лежит системное сообщение, обязателен ли `max_tokens`, как называются поля в ответе), поэтому в реальных программах пользуются SDK провайдера: он берёт на себя аутентификацию, повторы, типы и потоковую выдачу. Сырой HTTP, как здесь, полезен, чтобы понимать, что происходит под SDK, и для редких случаев.

## Когда что использовать

| Задача | Решение | Заметка |
|---|---|---|
| диалог из нескольких ходов | клиент хранит и отправляет историю | сервер без состояния |
| ключ доступа | переменная окружения, менеджер секретов | не в коде, не в браузере |
| `429`, `5xx` | повтор с паузой и лимитом попыток | учитывать `Retry-After` |
| `401`, `400` | не повторять | исправить запрос или ключ |
| ответ оборван | проверить `stop_reason` | увеличить `max_tokens` |
| стоимость | `usage` в ответе | входные и выходные токены отдельно |
| ответ по мере генерации | потоковая выдача (streaming) | ниже задержка до первого токена |
| тесты | заглушка сервера или клиента | без сети и ключа |

Сравнение: обращение к LLM похоже на любой внешний HTTP-сервис (платёжный шлюз, почтовый API): ключ, лимиты частоты, повторы, таймауты ([Python: HTTP-клиенты](../../../python/modules/19-web-fastapi/basics.ru.md)). Особенности LLM — оплата по токенам, длинные ответы (поэтому потоковая выдача), недетерминированность и то, что ответ может оказаться неполным, но «успешным» по коду состояния. Альтернатива облачному API — локальная модель ([модуль 11](../11-local-models/basics.ru.md)): нет платы за токены и передачи данных наружу, но нужны ресурсы и обслуживание.

## Попробуйте сами

1. Не добавляйте ответ ассистента в `self.history` и отправьте два вопроса подряд. Что сообщит сервер о числе сообщений во втором запросе?
2. Сделайте так, чтобы клиент не повторял запрос при `429`. Чем кончится запуск?
3. Поставьте `max_tokens=64` вместо `3` в последнем запросе. Что изменится в `stop_reason`?

<details>
<summary>Ответы</summary>

1. Сервер увидит 2 сообщения (`I see 2 message(s)`) вместо 3: оба — вопросы пользователя, ответа ассистента в истории нет, и модель не знает, что говорила раньше.
2. Исключение `urllib.error.HTTPError: HTTP Error 429: Too Many Requests`: временная ошибка превращается в сбой программы. Поэтому `429` и `5xx` повторяют ограниченное число раз.
3. `stop_reason` станет `end_turn`, а ответ — полным (`I see 1 message(s) in this request.`).

</details>

## Итоги

- Запрос содержит модель, сообщения и ограничения; ответ — текст, причину остановки и `usage`.
- Сервер без состояния: историю хранит и отправляет клиент, поэтому каждый ход оплачивается заново.
- Ключ — секрет: окружение или менеджер секретов, не код и не браузер.
- Временные ошибки (`429`, `5xx`) повторяют с паузой, остальные — нет.
- Ответ с `stop_reason = max_tokens` обрезан и требует обработки.

**Дальше:** пока ответ был свободным текстом, и программе пришлось бы разбирать его самой. Как потребовать от модели ответ по схеме и надёжно проверить его — в модуле [«Структурированный вывод»](../04-structured-output/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Промпт-инжиниринг](../02-prompt-engineering/overview.ru.md)

## Источники

- [Messages API — Anthropic](https://docs.anthropic.com/en/api/messages)
- [Chat Completions — OpenAI API reference](https://platform.openai.com/docs/api-reference/chat)
