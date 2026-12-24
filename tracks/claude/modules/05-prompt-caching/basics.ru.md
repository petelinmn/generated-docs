---
title: "Prompt caching: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 05-prompt-caching
part: 1
tags: [claude, prompt-caching, cache-control, usage, cost-optimization]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Prompt caching: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Если каждый запрос начинается с одного и того же большого текста — инструкций, справочника, документа, описания инструментов, — платить за его обработку каждый раз расточительно. Кэширование промптов хранит обработанный префикс и читает его за малую долю цены и времени. Модуль разбирает работу префикса, автоматическое и явное кэширование, чтение `usage`, цену записи и чтения; сквозной сценарий на Python моделирует кэш префиксов с временем жизни (TTL) и считает, когда кэширование окупается. Опирается на [модуль 02](../02-messages-api/basics.ru.md) (структура запроса: инструменты, `system`, `messages` и `usage`) и [модуль 04](../04-structured-output/basics.ru.md) (схема тоже часть повторяющегося префикса).

К концу модуля читатель умеет:

- объяснить, что кэшируется префикс и что нужно полное совпадение;
- расположить неизменяемую часть в начале, а меняющуюся — в конце;
- прочитать поля `usage` о записи и чтении кэша;
- прикинуть окупаемость кэша по множителям цены.

## Как проверялся код

Ключа API при подготовке не было, поэтому код запускался против **локального мок-сервера** (как в [модуле 02](../02-messages-api/basics.ru.md)): он принимает запросы SDK `anthropic` 2.13.0, сохраняет тело и возвращает заранее заданное поле `usage` (с записью или чтением кэша). Проверены форма запросов, разбор `usage` и расчёты; **настоящее кэширование на стороне сервиса, попадания и промахи на реальных моделях не проверялись**. Правила и цены взяты со страницы документации «Prompt caching».

## Зачем это нужно

Если каждый запрос начинается с одного и того же большого текста (инструкции, справочник, документ, описание инструментов), его можно обрабатывать один раз, а потом дёшево читать из кэша. Выигрыш — в стоимости и задержке повторных запросов.

## Как работает префикс

Кэшируется **префикс** запроса: всё до блока с `cache_control` включительно, в порядке `tools` → `system` → `messages`. Попадание возможно только при **полном совпадении** префикса (весь текст и изображения). Это значит:

- кэш помогает, когда **общая часть стоит в начале**, а меняющаяся — в конце;
- любое изменение внутри префикса делает недействительным всё, что после него;
- кэширование не меняет результат ответа, только стоимость и скорость.

## Автоматическое кэширование

Простейший способ — `cache_control` на верхнем уровне запроса: точка ставится на последний кэшируемый блок и сама сдвигается по мере роста диалога.

```python
r = client.messages.create(
    model="claude-opus-5-5", max_tokens=1024,
    cache_control={"type": "ephemeral"},
    system=BIG,  # длинный неизменный текст
    messages=[{"role": "user", "content": "Summarize"}],
)
u = r.usage
print(u.input_tokens, u.cache_creation_input_tokens, u.cache_read_input_tokens, u.cache_creation.ephemeral_5m_input_tokens, u.cache_creation.ephemeral_1h_input_tokens)
```

```text
20 2048 0 2048 0
```

В опыте SDK отправил `"cache_control": {"type": "ephemeral"}` в теле запроса, а мок вернул запись 2048 токенов (`cache_creation_input_tokens`), 5-минутную часть (`ephemeral_5m_input_tokens`) и 20 некэшированных токенов в `input_tokens`.

## Явные точки

Для точного контроля `cache_control` ставят на конкретные блоки. TTL по умолчанию — 5 минут; для часа добавляют `"ttl": "1h"`:

```python
r = client.messages.create(
    model="claude-opus-5-5", max_tokens=1024,
    system=[{"type": "text", "text": "You are an expert.", "cache_control": {"type": "ephemeral", "ttl": "1h"}}],
    messages=[{"role": "user", "content": "Q"}],
)
print(r.usage.cache_read_input_tokens)
```

```text
2048
```

(В опыте мок вернул чтение 2048 токенов; тело запроса содержало `{"type": "ephemeral", "ttl": "1h"}` в блоке `system`.) Для инструментов `cache_control` ставят на **последний** инструмент: все инструменты до него и он сам кэшируются как один префикс (в опыте в запросе был `cache_control` только у второго инструмента). Максимум — **4 точки** в запросе; автоматический режим занимает одну.

## Читаем usage

Эффект виден в `usage`:

| Поле | Смысл |
|---|---|
| `input_tokens` | токены **после** последней точки: не кэшируются |
| `cache_creation_input_tokens` | записано в кэш |
| `cache_read_input_tokens` | прочитано из кэша |
| `cache_creation.ephemeral_5m_input_tokens` / `ephemeral_1h_input_tokens` | запись с разбивкой по TTL (сумма равна `cache_creation_input_tokens`) |

Общий размер входа: `cache_read_input_tokens + cache_creation_input_tokens + input_tokens` (в опыте `0 + 2048 + 20 = 2068`). Если `cache_creation_input_tokens` и `cache_read_input_tokens` оба равны `0`, префикс не кэшировался: он короче минимума модели или точка не поставлена.

## Сколько это стоит

Относительно базовой цены входных токенов:

| Операция | Множитель |
|---|---|
| Запись на 5 минут | 1,25× |
| Запись на 1 час | 2× |
| Чтение из кэша | 0,1× (на ряде моделей ниже; см. [экспертную теорию](expert.ru.md#справочник)) |
| Обычный вход без кэша | 1× |

Расчёт на условной базовой цене 5 $/млн токенов (число для примера, не цена конкретной модели):

```python
def cost(usage, base=5.0, mult_write5=1.25, mult_write1h=2.0, mult_read=0.1):
    per = base / 1_000_000
    cc = usage.cache_creation
    w5 = cc.ephemeral_5m_input_tokens if cc else usage.cache_creation_input_tokens
    w1 = cc.ephemeral_1h_input_tokens if cc else 0
    return per * (usage.input_tokens + w5 * mult_write5 + w1 * mult_write1h + usage.cache_read_input_tokens * mult_read)
```

```python
w, h = usage_of_write_request, usage_of_read_request   # usage из опыта на моке
nocache = 5.0 / 1_000_000 * (20 + 2048)
print(round(cost(w), 6), round(cost(h), 6), round(nocache, 6), round(cost(h) / nocache, 3))
```

```text
0.0129 0.001124 0.01034 0.109
```

Числа — стоимость записи, стоимость чтения, стоимость без кэша и отношение «чтение / без кэша». Для 2048 кэшируемых токенов и 20 обычных первая отправка (запись) дороже запроса без кэша примерно на четверть, зато каждое чтение стоит около 11% от обычной цены. Кэш окупается со второго запроса при совпадении префикса. Расчёт показывает порядок величин: настоящие цены берите из прайса.

## Ошибки новичков

- ❌ Кэшировать префикс короче минимума модели → ✅ проверить минимальную длину и `usage`.
- ❌ Ставить меняющийся текст (время, UUID) в начало → ✅ стабильное — в начало, переменное — в конец.
- ❌ Менять инструменты или `system` между запросами → ✅ держать их неизменными.
- ❌ Ждать экономию с первого запроса → ✅ запись дороже; выигрыш — на повторах.
- ❌ Не смотреть `usage` → ✅ проверять `cache_read_input_tokens`.
- ❌ Больше 4 точек → ✅ 400.

## Аналогия: заготовка на кухне

Повар заранее нарезает овощи для всех блюд смены: первое блюдо дороже, потому что включает заготовку, а следующие берут готовое. Но если рецепт изменился в самом начале (другой нож, другая нарезка), заготовку приходится делать заново, и если смена закончилась, заготовку выбрасывают. Так и кэш: выигрыш только от одинакового начала и пока заготовка свежая.

```mermaid
sequenceDiagram
  participant C as client
  participant K as cache
  C->>K: prefix P + question 1
  K-->>C: miss: write P (1.25x)
  C->>K: prefix P + question 2 (within 5 min)
  K-->>C: hit: read P (0.1x)
  C->>K: prefix P changed by one character
  K-->>C: miss: write again
```

## Сценарий: кэш префикса с TTL

Класс `PrefixCache` хранит префиксы и время их истечения: попадание возможно только при полном совпадении префикса и живом TTL (пять минут по умолчанию). Множители цены взяты из этого модуля (запись на 5 минут — 1,25×, на час — 2×, чтение — 0,1×), а базовая цена — условная, только для примера. Скрипт `cache.py` использует только стандартную библиотеку (Python 3.13); подсчёт токенов — по словам, настоящий подсчёт делает API:

```python
BASE = 5.0 / 1_000_000                 # a conventional price per input token, for the example only
WRITE_5M, WRITE_1H, READ = 1.25, 2.0, 0.1

class PrefixCache:
    """Model of prompt caching: a hit needs a FULL match of the prefix and a live TTL."""
    def __init__(self): self.entries = {}          # prefix -> expires_at (seconds)

    def request(self, prefix, rest, now, ttl=300):
        n_prefix, n_rest = len(prefix.split()), len(rest.split())
        live = self.entries.get(prefix, -1) >= now
        if live:
            usage = dict(read=n_prefix, write=0, plain=n_rest)
        else:
            usage = dict(read=0, write=n_prefix, plain=n_rest)
        self.entries[prefix] = now + ttl            # a read refreshes the TTL; a write creates the entry
        mult = READ if live else (WRITE_5M if ttl == 300 else WRITE_1H)
        usage["cost"] = round((usage["plain"] + (usage["read"] + usage["write"]) * mult) * BASE, 8)
        return usage

doc = "reference " * 2000                       # a long unchanging text (2000 tokens)
cache = PrefixCache()
for label, prefix, rest, t in (
    ("first request", doc, "Summarize", 0),
    ("30 s later", doc, "List the risks", 30),
    ("one char changed in the prefix", "X" + doc, "List the risks", 60),
    ("after the 5 min TTL expired", doc, "Summarize", 500),
):
    u = cache.request(prefix, rest, t)
    print(f"{label:32} read={u['read']:5} write={u['write']:5} plain={u['plain']:2} cost=${u['cost']:.5f}")

no_cache = (2000 + 2) * BASE
print(f"without caching one request costs ${no_cache:.5f}")

# break-even: a 5-minute write pays 1.25x once; each hit pays 0.1x instead of 1x.
def total(requests, cached):
    return requests * 2000 * BASE if not cached else (1.25 + 0.1 * (requests - 1)) * 2000 * BASE
for n in (1, 2, 5):
    print(f"{n} request(s): cached ${total(n, True):.4f} vs plain ${total(n, False):.4f}")
```

```text
first request                    read=    0 write= 2000 plain= 1 cost=$0.01251
30 s later                       read= 2000 write=    0 plain= 3 cost=$0.00102
one char changed in the prefix   read=    0 write= 2000 plain= 3 cost=$0.01252
after the 5 min TTL expired      read=    0 write= 2000 plain= 1 cost=$0.01251
without caching one request costs $0.01001
1 request(s): cached $0.0125 vs plain $0.0100
2 request(s): cached $0.0135 vs plain $0.0200
5 request(s): cached $0.0165 vs plain $0.0500
```

### Разбор

- Первый запрос записывает 2000 токенов префикса (`write=2000`) и стоит дороже безкэшевого (`$0.01251` против `$0.01001`). Второй, через 30 секунд, читает префикс (`read=2000`) и стоит в десять раз дешевле — `$0.00102`.
- Третий запрос изменил один символ в начале префикса: полного совпадения нет, снова запись (`write=2000`). Четвёртый пришёл после истечения TTL — тоже запись. Поэтому изменяемые данные (время, имя пользователя) нельзя размещать в начале запроса.
- Окупаемость: один запрос с кэшем дороже (1,25×), но уже второй дешевле (`$0.0135` против `$0.0200`), а на пяти запросах расход втрое меньше. Если запросы редки (реже TTL) или префикс короче минимума модели, выигрыша нет.

## Когда что использовать

| Решение | Подходит | Не подходит, лучше |
|---|---|---|
| автоматическое кэширование | диалог, где префикс растёт | нужен точный контроль точек |
| явные точки (`cache_control`) | несколько стабильных частей: инструменты, инструкция, документ | всё меняется при каждом запросе |
| TTL 5 минут | частые запросы | редкие запросы: час |
| TTL 1 час | сессии с паузами, дорогой префикс | запросы раз в несколько секунд: хватит 5 минут |

Сравнение: кэширование не меняет ответ, только цену и задержку, в отличие от сокращения контекста, которое меняет ответ. Для длинных диалогов его сочетают с сокращением старой части истории ([модуль 13](../13-long-context/basics.ru.md)). Кэш приложения (ответы целиком) — другой уровень, описан в треке [«LLM»](../../../llm/modules/15-production/basics.ru.md).

## Попробуйте сами

1. Вызовите запрос с `ttl=3600` для первого запроса. Как изменится цена записи?
2. Отправьте второй запрос через 400 секунд вместо 30. Что получится?
3. Где в запросе размещать текущую дату?

<details>
<summary>Ответы</summary>

1. Цена записи вырастет до 2×: `(1 + 2000 × 2) × BASE`; час окупается только при достаточном числе чтений в пределах часа.
2. Запись вместо чтения: TTL в 300 секунд истёк.
3. В конце, после кэшируемого префикса (например, в сообщении пользователя): любая правка внутри префикса сбрасывает кэш для всего, что идёт после неё.

</details>

## Итоги

- Кэшируется префикс запроса в порядке `tools` → `system` → `messages`, и нужно полное совпадение.
- Неизменяемое ставят в начало, меняющееся — в конец.
- Запись дороже обычного входа (1,25× на 5 минут), чтение намного дешевле (0,1×), поэтому кэш окупается со второго запроса.
- Эффект виден в `usage`: запись, чтение и необработанный вход.

**Дальше:** кэшировать можно и большие документы; как передать документ так, чтобы ответ ссылался на источники, — в модуле [«Документы и цитаты»](../06-documents-and-citations/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — TTL, прогрев, параллельные запросы, архитектура префикса
- Ранее: [02 · Messages API](../02-messages-api/basics.ru.md)
- Параллели: [LLM](../../../llm/overview.ru.md)

## Источники

- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Cache diagnostics](https://platform.claude.com/docs/en/build-with-claude/cache-diagnostics)
