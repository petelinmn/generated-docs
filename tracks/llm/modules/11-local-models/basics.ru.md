---
title: "Локальные модели: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 11-local-models
part: 2
tags: [llm,local-models,ollama,llama-cpp,quantization,open-weight,gguf]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no model runtime"
status: draft
updated: 2026-12-24
---

# Локальные модели: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-llm-apis/overview.ru.md). Рантаймы и модели не запускались: код показывает расчёты и форму запроса; запускался на Python 3.15. Команды и порты инструментов сверяйте с их документацией.

## О чём этот модуль

Облачный API удобен, но у него есть цена за токен, зависимость от сети и данные, которые уходят за пределы компании. Локальная модель работает на своей машине. Чтобы выбрать модель и железо, нужно оценить, поместится ли она в память, а чтобы приложение не зависело от поставщика, клиент должен отличаться от облачного только адресом. Модуль показывает оценку памяти (веса и KV-кэш), влияние квантизации и контекста, клиент для сервера с совместимым маршрутом и поведение при недоступном сервере. Сквозной пример — справочная магазина, которая должна работать без отправки обращений наружу. Опирается на [модуль 03](../03-llm-apis/basics.ru.md) (запрос к чат-API и история сообщений) и [модуль 01](../01-how-llms-work/basics.ru.md) (параметры, токены, контекстное окно); сервер на `http.server` — из [трека Python](../../../python/modules/19-web-fastapi/basics.ru.md) по аналогии с веб-приложением.

К концу модуля читатель умеет:

- назвать причины выбрать локальную модель и причины этого не делать;
- оценить память под веса и KV-кэш;
- объяснить, как квантизация и длина контекста меняют требования;
- написать клиент, который переключается между серверами сменой адреса;
- обработать недоступный сервер.

## Зачем

- Данные не покидают машину.
- Нет платы за токен, но есть стоимость железа и электричества.
- Работа без сети.
- Полный контроль над версией: модель не изменится «снаружи».

## Сколько памяти нужно

Веса занимают `параметры × биты / 8` байт; сверху идут KV-кэш и активации, растущие с длиной контекста:

```python
def weights_gb(params_billion, bits):
    # weights only; the KV cache and activations come on top
    return params_billion * 1e9 * bits / 8 / 1e9

for bits in (16, 8, 4):
    print(f"7B model at {bits}-bit: {weights_gb(7, bits):.1f} GB")
```

```text
7B model at 16-bit: 14.0 GB
7B model at 8-bit: 7.0 GB
7B model at 4-bit: 3.5 GB
```

Это оценка только весов: на практике нужен запас.

## Как запускают

- **Ollama** — менеджер и сервер локальных моделей: скачивает модели и отдаёт API.
- **llama.cpp** — рантайм на C/C++ для запуска моделей, в том числе на обычном процессоре; использует формат GGUF.
- Другие серверы (vLLM и подобные) ориентированы на производительность.

## Клиент

Многие локальные серверы предоставляют маршрут, совместимый с форматом облачных чат-API; тогда меняется только адрес:

```python
import json

def chat_request(model, messages, base_url="http://localhost:11434"):
    # many local servers expose an OpenAI-compatible route; the host and port are configuration
    return {"url": f"{base_url}/v1/chat/completions",
            "body": {"model": model, "messages": messages}}

req = chat_request("<local-model>", [{"role": "user", "content": "Hi"}])
print(req["url"])
print(json.dumps(req["body"]))
print(chat_request("<local-model>", [], base_url="http://gpu-box:8000")["url"])
```

```text
http://localhost:11434/v1/chat/completions
{"model": "<local-model>", "messages": [{"role": "user", "content": "Hi"}]}
http://gpu-box:8000/v1/chat/completions
```

Порт и путь — конфигурация конкретного сервера: проверьте документацию. Запрос здесь только собран, сеть не вызывалась.

## Типичные ошибки новичков

- ❌ Считать только веса → ✅ учесть KV-кэш.
- ❌ Выбрать самую большую модель, не влезающую в память → ✅ сначала бюджет памяти.
- ❌ Не проверять лицензию → ✅ читать условия.

## Аналогия: своя кухня и доставка

Облачный API — доставка еды: быстро начать, платишь за порцию, но состав меню и цены определяет сервис, а адрес и заказ он знает. Локальная модель — своя кухня: нужны плита и холодильник (память), разовые вложения и время, зато готовишь что хочешь и никому ничего не сообщаешь. Размер холодильника ограничивает меню: большая модель в маленькую память не помещается, а сжатие (квантизация) — как заморозка в мелкую упаковку: места меньше, вкус немного хуже.

```mermaid
flowchart LR
    A[application] --> C[chat client]
    C -->|base_url| L[local server: Ollama, llama.cpp]
    C -->|base_url| K[cloud API]
    L --> W[weights + KV cache in memory]
```

## Сценарий: помещается ли модель и как её вызвать

Часть 1 считает память для гипотетической модели на 8 млрд параметров (число слоёв, голов ключей и значений и размер головы — предположения для расчёта, а не данные конкретной модели): `weights_gb` — веса, `kv_cache_gb` — кэш ключей и значений, растущий с контекстом, `fits` — сравнение с бюджетом 12 ГБ с запасом 20%. Часть 2 поднимает на свободных портах `127.0.0.1` два одинаковых по формату сервера («локальный» и «облачный») и показывает, что клиент `chat` различает их только по `base_url`. Часть 3 останавливает сервер и показывает ошибку. Реальные Ollama и llama.cpp не запускались: адреса, порты и маршруты нужно сверять с их документацией. Скрипт `local.py` использует только стандартную библиотеку (Python 3.13):

```python
import json
import threading
import urllib.request
from http.server import BaseHTTPRequestHandler, HTTPServer

# 1. Will it fit? Weights plus KV cache for a hypothetical 8B model
# (32 layers, 8 KV heads, head size 128 are assumed numbers).
def weights_gb(params_b, bits):
    return params_b * 1e9 * bits / 8 / 1e9

def kv_cache_gb(layers, kv_heads, head_dim, context, bytes_per=2):
    # 2 = keys and values; grows linearly with the context length
    return 2 * layers * kv_heads * head_dim * context * bytes_per / 1e9

def fits(budget_gb, params_b, bits, context, margin=1.2):
    need = (weights_gb(params_b, bits) + kv_cache_gb(32, 8, 128, context)) * margin
    return round(need, 1), need <= budget_gb

for bits in (16, 8, 4):
    for ctx in (4_096, 32_768):
        need, ok = fits(12, 8, bits, ctx)
        print(f"8B, {bits:2}-bit, context {ctx:6}: need ~{need:5} GB of 12 -> {'fits' if ok else 'too big'}")

# 2. One client, two servers: only the address is configuration.
class FakeServer(BaseHTTPRequestHandler):
    name = "local"
    def do_POST(self):
        body = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
        reply = {"choices": [{"message": {"role": "assistant",
                 "content": f"[{self.server.label}] {body['model']} saw {len(body['messages'])} message(s)"}}]}
        data = json.dumps(reply).encode()
        self.send_response(200); self.send_header("Content-Length", str(len(data))); self.end_headers()
        self.wfile.write(data)
    def log_message(self, *a): pass

def start(label):
    srv = HTTPServer(("127.0.0.1", 0), FakeServer)
    srv.label = label
    threading.Thread(target=srv.serve_forever, daemon=True).start()
    return srv, f"http://127.0.0.1:{srv.server_port}"

def chat(base_url, model, messages):
    req = urllib.request.Request(f"{base_url}/v1/chat/completions",
                                 data=json.dumps({"model": model, "messages": messages}).encode(),
                                 headers={"Content-Type": "application/json"})
    with urllib.request.urlopen(req, timeout=5) as r:
        return json.load(r)["choices"][0]["message"]["content"]

local, local_url = start("local")
cloud, cloud_url = start("cloud")
msgs = [{"role": "user", "content": "Hi"}]
print(chat(local_url, "small-local", msgs))
print(chat(cloud_url, "big-cloud", msgs))

# 3. Nothing listening: the failure the application must handle.
local.shutdown(); local.server_close()
try:
    chat(local_url, "small-local", msgs)
except Exception as e:
    print("server down:", type(e).__name__)
cloud.shutdown(); cloud.server_close()
```

```text
8B, 16-bit, context   4096: need ~ 19.8 GB of 12 -> too big
8B, 16-bit, context  32768: need ~ 24.4 GB of 12 -> too big
8B,  8-bit, context   4096: need ~ 10.2 GB of 12 -> fits
8B,  8-bit, context  32768: need ~ 14.8 GB of 12 -> too big
8B,  4-bit, context   4096: need ~  5.4 GB of 12 -> fits
8B,  4-bit, context  32768: need ~ 10.0 GB of 12 -> fits
[local] small-local saw 1 message(s)
[cloud] big-cloud saw 1 message(s)
server down: URLError
```

### Разбор

- В 16-битном виде восьмимиллиардная модель не помещается ни при каком контексте: веса 16 ГБ превышают бюджет ещё до кэша. В 8-битном виде она помещается при контексте 4096 (около 10,2 ГБ), но не при 32 768 (14,8 ГБ): растёт KV-кэш. В 4-битном виде помещается и с длинным контекстом (около 10 ГБ). Квантизация — главный способ втиснуть модель в память, но она снижает качество, и этот эффект измеряют оценкой ([модуль 10](../10-evals/basics.ru.md)).
- KV-кэш растёт линейно с длиной контекста: при 32 768 токенов он занимает около 4,3 ГБ, при 65 536 — около 8,6 ГБ (см. «Попробуйте сами»). Поэтому длинный контекст «дорог» памятью, даже если веса малы, и это одна из причин ограничивать контекст ([модуль 12](../12-context-engineering/basics.ru.md)).
- Часть 2: оба сервера отвечают в одном формате, клиент вызывается дважды с разными `base_url` и моделями, и ответы помечены `[local]` и `[cloud]`. Весь код приложения остаётся прежним; меняется адрес в конфигурации. Так можно держать локальную модель для чувствительных данных и облачную для сложных задач. Совместимость касается маршрута и формата, но не качества: одинаковые запросы к разным моделям дадут разные ответы.
- Часть 3: после остановки сервера клиент получает `URLError`. Для локального сервера это обычная ситуация — процесс не запущен или модель ещё загружается. Приложение обрабатывает её явно: понятное сообщение, повтор или переход на запасной сервер (как в [модуле 03](../03-llm-apis/basics.ru.md)).

## Когда что использовать

| Вариант | Подходит | Не подходит |
|---|---|---|
| локальная модель | данные нельзя отправлять наружу, офлайн, фиксированная версия | нужна лучшая из возможных модель и нет железа |
| облачный API | быстрый старт, сильные модели, мало запросов | строгие требования к данным, очень большой объём запросов |
| арендованный GPU-сервер со своей моделью | свои данные и большая модель | нет команды эксплуатации |
| малая модель на CPU | простая классификация и извлечение | сложное рассуждение |

Сравнение: выбор между локальной моделью и API похож на выбор между своим сервером и облачной СУБД. Свой сервер даёт контроль и предсказуемость при стабильной нагрузке, но требует эксплуатации; облако выгодно при малой или скачущей нагрузке. Решение принимают по данным: стоимость запросов в месяц против стоимости железа и людей, и результат оценки качества обеих моделей на своём датасете.

## Попробуйте сами

1. Вызовите `fits(12, 8, 4, 131_072)`. Поместится ли 4-битная модель при контексте 131 072?
2. Сравните `kv_cache_gb(32, 8, 128, 32768)` и то же для 65 536.
3. Что вернёт `fits(8, 8, 8, 4096, margin=1.0)`?

<details>
<summary>Ответы</summary>

1. `(25.4, False)`: даже в 4 бита веса малы (4 ГБ), но KV-кэш при таком контексте занимает около 17 ГБ — длинный контекст перевешивает.
2. 4,29 и 8,59 ГБ: кэш удваивается вместе с контекстом.
3. `(8.5, False)`: 8 ГБ весов плюс около 0,5 ГБ кэша — даже без запаса на практике впритык не запускают.

</details>

## Итоги

- Локальная модель даёт приватность, независимость от сети и контроль версии, но требует железа и эксплуатации.
- Память — веса плюс KV-кэш; кэш растёт с длиной контекста.
- Квантизация уменьшает веса и ухудшает качество; влияние измеряют на своих данных.
- Совместимый маршрут позволяет переключаться между серверами сменой адреса.
- Недоступность локального сервера обрабатывают явно.

**Дальше:** контекст — самый дорогой ресурс и локально, и в облаке. Что именно класть в окно и как не переполнить его — в модуле [«Контекстная инженерия»](../12-context-engineering/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [10 · Evals](../10-evals/overview.ru.md)

## Источники

- [Ollama documentation](https://github.com/ollama/ollama/tree/main/docs)
- [llama.cpp repository](https://github.com/ggml-org/llama.cpp)
