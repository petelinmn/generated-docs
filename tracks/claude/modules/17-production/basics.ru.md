---
title: "Развёртывание и production: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 17-production
part: 3
tags: [claude, deployment, production, retries, bedrock, vertex-ai, foundry]
versions: "Claude 5.5 family; anthropic 2.14.0; Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Развёртывание и production: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md), [14 · Batch, evals и надёжность](../14-evals/overview.ru.md)

## О чём этот модуль

Модель, которая хорошо отвечает в ноутбуке, ещё не готова к работе у пользователей: нужно выбрать платформу, где она запускается, настроить повторы и таймауты и проверить готовность. Claude доступен через API Anthropic и через облака AWS, Google Cloud и Microsoft Foundry с разными клиентами и идентификаторами модели. Модуль даёт обзор платформ, один путь кода для нескольких платформ, настройки клиента и список проверок перед запуском; сквозной сценарий на Python моделирует выбор клиента и повторы. Опирается на весь трек: клиент и ошибки ([модуль 02](../02-messages-api/basics.ru.md)), ключи и права ([модуль 16](../16-security/basics.ru.md)), журнал запросов ([модуль 15](../15-observability/basics.ru.md)) и оценку качества ([модуль 14](../14-evals/basics.ru.md)).

К концу модуля читатель умеет:

- выбрать платформу по контракту, данным и нужным функциям;
- написать один путь кода для нескольких платформ;
- назвать настройки клиента: повторы, таймаут, потоковый ответ;
- пройти список проверок перед запуском.

## Как проверялся материал

Клиенты SDK `anthropic` 2.14.0 для платформ из таблицы ниже (кроме `AnthropicGoogleCloud`) запускались против локального сервера с фиктивными ключами: проверены адреса, пути, тела запросов, повторы и ошибки. Claude Code 2.1.332 запускался в режимах Foundry, Bedrock (mantle) и Claude Platform on AWS против локальной имитации. **К настоящим облакам и API запросов не было**: доступность моделей, цены, квоты и регионы взяты из документации на 25 ноября 2026.

## Где можно запустить Claude

| Платформа | Кто управляет | Клиент Python | ID модели |
|---|---|---|---|
| Claude API | Anthropic | `Anthropic` | `claude-opus-5-5` |
| Claude Platform on AWS | Anthropic, оплата через AWS | `AnthropicAWS` | `claude-opus-5-5` |
| Claude in Amazon Bedrock | AWS | `AnthropicBedrockMantle` | `anthropic.claude-opus-5-5` |
| Google Cloud (Google managed, Vertex AI) | Google | `AnthropicVertex` | `claude-opus-5-5` |
| Google Cloud (Anthropic managed) | Anthropic | `AnthropicGoogleCloud` | `claude-opus-5-5` |
| Microsoft Foundry | Anthropic, на Azure или у себя | `AnthropicFoundry` | имя deployment |

Выбор обычно диктуют договор и инфраструктура: где уже есть биллинг и IAM, где должны обрабатываться данные, какие функции нужны.

## Один код, разные платформы

```python
# platforms.py
import os

import anthropic

MODEL = "claude-opus-5-5"


def make_client(platform=None, **options):
    """Return (client, model_id). Credentials and regions come from the environment."""
    platform = platform or os.environ.get("CLAUDE_PLATFORM", "anthropic")
    if platform == "anthropic":
        return anthropic.Anthropic(**options), MODEL
    if platform == "aws":                       # Claude Platform on AWS
        return anthropic.AnthropicAWS(**options), MODEL
    if platform == "bedrock":                   # Claude in Amazon Bedrock
        return anthropic.AnthropicBedrockMantle(**options), f"anthropic.{MODEL}"
    if platform == "vertex":                    # Claude on Google Cloud
        return anthropic.AnthropicVertex(**options), MODEL
    if platform == "foundry":                   # the request names your deployment
        return anthropic.AnthropicFoundry(**options), os.environ.get("CLAUDE_DEPLOYMENT", MODEL)
    raise ValueError(f"unknown platform: {platform}")
```

Расширения SDK: `pip install "anthropic[bedrock,vertex,aws]"`. Переменные окружения, которые клиенты прочитали при проверке:

| Клиент | Переменные |
|---|---|
| `AnthropicAWS` | `AWS_REGION`, `ANTHROPIC_AWS_WORKSPACE_ID`, `ANTHROPIC_AWS_API_KEY` или обычные учётные данные AWS |
| `AnthropicBedrockMantle` | `AWS_REGION`, `AWS_BEARER_TOKEN_BEDROCK` или учётные данные AWS |
| `AnthropicVertex` | `CLOUD_ML_REGION`, `ANTHROPIC_VERTEX_PROJECT_ID`, учётные данные Google |
| `AnthropicFoundry` | `ANTHROPIC_FOUNDRY_API_KEY`, `ANTHROPIC_FOUNDRY_RESOURCE` |

У клиентов AWS и Bedrock региона по умолчанию нет: без него конструктор бросает `AnthropicError`.

## Настройки клиента для production

| Настройка | По умолчанию | Что сделать |
|---|---|---|
| `max_retries` | 2 (три попытки) | согласовать с повторами вашей очереди |
| `timeout` | чтение 600 с, соединение 5 с | задать по SLA вызывающего |
| стриминг | выключен | включать для длинных ответов |
| ID модели | — | в конфигурации, а не в коде |

Нестриминговый запрос с `max_tokens=128000` SDK отклоняет сам (`ValueError`), не отправляя. Сохраняйте `request-id` каждого ответа (`response._request_id`) — он нужен поддержке; в Foundry добавьте `apim-request-id`.

## Перед запуском

- Ключи и роли с минимальными правами ([16 · Безопасность](../16-security/basics.ru.md)).
- Обработка ошибок, отказов и `max_tokens` ([14](../14-evals/advanced.ru.md)).
- Лог расхода и задержек, лимит расходов ([15](../15-observability/basics.ru.md)).
- Eval, который проходит на **той платформе и модели**, что в production.

## Аналогия: одна машина, несколько заправок

Машина одна, а заправок несколько: у каждой свой шланг, свои карты оплаты и своё название топлива. Водитель выбирает ту, где у него уже есть карта и где удобно по пути. Так и с платформами: модель одна, клиенты и идентификаторы моделей различаются, поэтому различия собирают в одном месте — функции создания клиента.

```mermaid
flowchart TD
  CFG[configuration: CLAUDE_PLATFORM, region, deployment] --> F[make_client]
  F --> A[Anthropic]
  F --> B[AnthropicAWS / BedrockMantle]
  F --> V[AnthropicVertex]
  F --> Z[AnthropicFoundry]
  A --> APP[application code: same calls]
  B --> APP
  V --> APP
  Z --> APP
```

## Сценарий: выбор клиента и повторы

`PLATFORMS` сопоставляет платформу с именем клиента и правилом построения идентификатора модели по таблице модуля; настоящие классы SDK заменены их именами, чтобы сценарий работал без пакета, ключей и сети (код с настоящими классами приведён в модуле). Для `aws` и `bedrock` нужен регион: без него конструктор настоящего клиента выбрасывает ошибку, сценарий воспроизводит это правило из модуля. `call_with_retries` показывает, что `max_retries=2` даёт три попытки. Облако Google под управлением Anthropic (`AnthropicGoogleCloud`) в сценарий не включено. Скрипт `platforms.py` использует только стандартную библиотеку (Python 3.13):

```python
"""Platform choice and retry settings, modelled with the table from the module (no SDK, no network)."""
import os

MODEL = "claude-opus-5-5"

# platform -> (client class name, model id builder)
PLATFORMS = {
    "anthropic": ("Anthropic", lambda m, env: m),
    "aws": ("AnthropicAWS", lambda m, env: m),
    "bedrock": ("AnthropicBedrockMantle", lambda m, env: f"anthropic.{m}"),
    "vertex": ("AnthropicVertex", lambda m, env: m),
    "foundry": ("AnthropicFoundry", lambda m, env: env.get("CLAUDE_DEPLOYMENT", m)),
}
NEEDS_REGION = {"aws", "bedrock"}      # no default region: the constructor raises AnthropicError

def make_client(platform=None, env=None):
    env = os.environ if env is None else env
    platform = platform or env.get("CLAUDE_PLATFORM", "anthropic")
    if platform not in PLATFORMS:
        raise ValueError(f"unknown platform: {platform}")
    if platform in NEEDS_REGION and "AWS_REGION" not in env:
        raise RuntimeError(f"{platform}: AWS_REGION is not set")
    cls, build = PLATFORMS[platform]
    return cls, build(MODEL, env)

def call_with_retries(fn, max_retries=2):
    """max_retries=2 means three attempts in total."""
    attempts = 0
    while True:
        attempts += 1
        try:
            return fn(), attempts
        except ConnectionError:
            if attempts > max_retries:
                raise

def flaky_factory(failures):
    state = {"left": failures}
    def fn():
        if state["left"] > 0:
            state["left"] -= 1
            raise ConnectionError("temporary")
        return "ok"
    return fn

for p in PLATFORMS:
    env = {"AWS_REGION": "us-east-1", "CLAUDE_DEPLOYMENT": "my-opus"}
    print(f"{p:10}", make_client(p, env))
for env in ({}, {"CLAUDE_PLATFORM": "vertex"}):
    try:
        print(make_client(env=env))
    except RuntimeError as e:
        print("error:", e)
try:
    make_client("bedrock", {})
except RuntimeError as e:
    print("error:", e)
print(call_with_retries(flaky_factory(2)))
try:
    call_with_retries(flaky_factory(3))
except ConnectionError:
    print("gave up after 3 attempts")
```

```text
anthropic  ('Anthropic', 'claude-opus-5-5')
aws        ('AnthropicAWS', 'claude-opus-5-5')
bedrock    ('AnthropicBedrockMantle', 'anthropic.claude-opus-5-5')
vertex     ('AnthropicVertex', 'claude-opus-5-5')
foundry    ('AnthropicFoundry', 'my-opus')
('Anthropic', 'claude-opus-5-5')
('AnthropicVertex', 'claude-opus-5-5')
error: bedrock: AWS_REGION is not set
('ok', 3)
gave up after 3 attempts
```

### Разбор

- Bedrock добавляет к идентификатору префикс `anthropic.`, Foundry берёт имя вашего развёртывания (`my-opus`), остальные платформы используют `claude-opus-5-5`. Остальной код приложения не зависит от платформы.
- Без переменной `CLAUDE_PLATFORM` выбирается `Anthropic`, с значением `vertex` — `AnthropicVertex`; `bedrock` без региона отвергается понятной ошибкой до запроса. Функция повторов успешно завершается на третьей попытке (`('ok', 3)`), а при трёх сбоях подряд сдаётся: две повторные попытки и всё.

## Когда что использовать

| Платформа | Подходит | Не подходит, лучше |
|---|---|---|
| Claude API | все новые функции сразу, простой старт | если счёт и доступы уже в облаке |
| Amazon Bedrock или Claude Platform on AWS | AWS-биллинг и IAM | нужен весь набор функций API: проверьте доступность |
| Google Cloud | Vertex AI и биллинг Google | то же: проверьте набор функций |
| Microsoft Foundry | Azure-контракты | то же: проверьте набор функций |

Сравнение: размещение приложения в Kubernetes ([Kubernetes](../../../kubernetes/overview.ru.md)) и выбор облака для модели — независимые решения. Для самого приложения полезны [CI/CD](../../../cicd/overview.ru.md) и [наблюдаемость](../15-observability/basics.ru.md).

## Попробуйте сами

1. Что вернёт `make_client("foundry", {})`?
2. Вызовите `call_with_retries(flaky_factory(2), max_retries=0)`. Что произойдёт?
3. Почему платформу и развёртывание берут из переменных окружения, а не из кода?

<details>
<summary>Ответы</summary>

1. `('AnthropicFoundry', 'claude-opus-5-5')`: переменной `CLAUDE_DEPLOYMENT` нет, берётся значение по умолчанию. В реальной Foundry запрос называет ваше развёртывание, поэтому переменную задают.
2. Первая же ошибка `ConnectionError` выбрасывается наружу: повторов нет, попытка одна.
3. Идентификатор модели и платформа меняются без правки и пересборки кода, а секреты не попадают в git.

</details>

## Итоги

- Claude доступен через API Anthropic и облака AWS, Google Cloud и Foundry; выбирают по контрактам, данным и функциям.
- Различия клиентов и идентификаторов собирают в одной функции создания клиента.
- Повторы (по умолчанию два), таймаут, потоковый ответ и идентификатор модели настраивают явно.
- Перед запуском: минимальные права, обработка ошибок, журнал и лимит расходов, оценка на той платформе и модели, что идут в продакшен.

**Дальше:** основы трека пройдены; дальше — [продвинутый уровень](advanced.ru.md) этого модуля и квизы по модулям.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [16 · Безопасность](../16-security/basics.ru.md)

## Источники

- [Claude in Amazon Bedrock](https://platform.claude.com/docs/en/build-with-claude/claude-in-amazon-bedrock)
- [Claude Platform on AWS](https://platform.claude.com/docs/en/build-with-claude/claude-platform-on-aws)
- [Claude on Google Cloud](https://platform.claude.com/docs/en/build-with-claude/claude-on-vertex-ai)
- [Claude in Microsoft Foundry](https://platform.claude.com/docs/en/build-with-claude/claude-in-microsoft-foundry)
