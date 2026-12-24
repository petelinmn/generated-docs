---
title: "Компактизация и длинный контекст: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 13-long-context
part: 3
tags: [claude, context-window, compaction, context-editing, token-counting]
versions: "Claude 5.5 family; anthropic 2.14.0; beta compact-2026-09-04, compact-2026-01-12, context-management-2025-06-27; Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Компактизация и длинный контекст: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md), [05 · Prompt caching](../05-prompt-caching/overview.ru.md)

## О чём этот модуль

История разговора с API растёт с каждым запросом: клиент отправляет её заново, а окно контекста ограничено. Модуль объясняет, что входит в окно, как заранее посчитать токены, что происходит при переполнении и как самым простым способом обрезать историю, не сломав пары «вызов инструмента — результат». Сквозной сценарий на Python показывает, чем наивная обрезка отличается от безопасной. Опирается на [модуль 02](../02-messages-api/basics.ru.md) (история сообщений и отсутствие состояния на стороне API), [модуль 05](../05-prompt-caching/basics.ru.md) (кэш не освобождает место в окне) и [модуль 07](../07-tool-use/basics.ru.md) (пары `tool_use` и `tool_result`).

К концу модуля читатель умеет:

- перечислить, что занимает место в окне;
- посчитать токены запроса до отправки;
- объяснить, что произойдёт при переполнении;
- обрезать историю, не оставив `tool_result` без `tool_use`.

## Как проверялся материал

Ключа API нет. Код запускался с SDK `anthropic` 2.14.0 против локальной заглушки: проверены формы запросов и логика на стороне клиента, но не качество сводок и не реальные счётчики токенов. `/compact` проверен в Claude Code 2.1.332 тем же способом. Пределы и поведение сервиса взяты из документации.

## Контекстное окно

Окно — это всё, что модель видит в одном запросе, вместе с ответом: системный промпт, все сообщения, результаты инструментов, картинки, документы, описания инструментов и вывод, включая thinking. API без состояния: историю вы присылаете заново каждый раз, и она растёт.

| Модели | Окно |
|---|---|
| Fable 5–5.2, Mythos 5–5.2, Mythos Preview, Opus 4.6–5.5, Sonnet 4.6–5.5, Haiku 5.5 | 1M токенов |
| остальные | 200k |

Для моделей с окном 1M оно включено по умолчанию по обычной цене; исключение — Haiku 5.5, где запросы длиннее 100 000 токенов дороже. Больше контекста — не значит лучше: качество падает по мере роста.

## Посчитать заранее

```python
import anthropic

client = anthropic.Anthropic()
count = client.messages.count_tokens(model="claude-opus-5-5", messages=messages, system=system, tools=tools)
print(count.input_tokens)          # an estimate; counting itself is free
```

## Что будет при переполнении

| Ситуация | Результат |
|---|---|
| вход один больше окна | 400 `invalid_request_error`, `prompt is too long` |
| вход + `max_tokens` больше окна (модели 4.5 и новее) | запрос принят; при достижении предела `stop_reason: "model_context_window_exceeded"` |

## Простейший способ: обрезать историю

```python
# history.py
def trim(messages, keep_last):
    """Keep the last `keep_last` messages without starting on an orphaned tool_result."""
    start = max(0, len(messages) - keep_last)
    while start > 0 and is_tool_result(messages[start]):
        start -= 1
    return messages[start:]


def is_tool_result(message):
    content = message["content"]
    return isinstance(content, list) and any(block.get("type") == "tool_result" for block in content)
```

Резать вслепую нельзя: `tool_result` без своего `tool_use` даёт ошибку. Функция отступает назад до начала пары. Обрезка теряет информацию и сбивает кэш — [следующий уровень](advanced.ru.md) показывает лучшие способы.

## Частые ошибки новичков

- Думать, что кэширование освобождает место: кэшированные токены занимают окно так же.
- Складывать в историю огромные результаты инструментов.
- Обрабатывать только `end_turn`.

## Аналогия: рабочий стол ограниченного размера

Окно контекста — рабочий стол: на нём помещаются все бумаги, с которыми идёт работа, включая лист для ответа. Когда стол заполнен, часть бумаг приходится убрать. Убирать можно только целыми комплектами: письмо без приложенного к нему документа бессмысленно, как результат инструмента без самого вызова.

```mermaid
flowchart TD
  H[history grows every turn] --> C{fits in the window?}
  C -->|yes| OK[send the request]
  C -->|input alone too big| E[400 prompt is too long]
  C -->|input fits, output does not| S[stop_reason model_context_window_exceeded]
  E --> T[trim or summarize the history]
  S --> T
  T --> OK
```

## Сценарий: безопасная обрезка истории

`trim` — функция из модуля: отступает назад, пока сообщение с `tool_result` не окажется внутри пары. `naive` просто берёт последние сообщения. `orphans` ищет результаты без вызова. `approx_tokens` — грубая оценка «4 символа на токен», правило самого скрипта; настоящий подсчёт делает `count_tokens` API. Скрипт `trim.py` использует только стандартную библиотеку (Python 3.13):

```python
"""Trim a conversation without orphaning a tool_result (the trim from the module)."""

def is_tool_result(message):
    content = message["content"]
    return isinstance(content, list) and any(b.get("type") == "tool_result" for b in content)

def trim(messages, keep_last):
    start = max(0, len(messages) - keep_last)
    while start > 0 and is_tool_result(messages[start]):
        start -= 1
    return messages[start:]

def naive(messages, keep_last):
    return messages[-keep_last:]

def orphans(messages):
    """Return tool_result ids that have no tool_use earlier in the list."""
    seen, bad = set(), []
    for m in messages:
        if not isinstance(m["content"], list):
            continue
        for b in m["content"]:
            if b.get("type") == "tool_use":
                seen.add(b["id"])
            if b.get("type") == "tool_result" and b["tool_use_id"] not in seen:
                bad.append(b["tool_use_id"])
    return bad

def approx_tokens(messages):
    """Rough estimate: 4 characters per token (the script's own rule of thumb)."""
    return sum(len(str(m["content"])) for m in messages) // 4

history = [
    {"role": "user", "content": "Find the bug"},
    {"role": "assistant", "content": [{"type": "tool_use", "id": "t1", "name": "read", "input": {}}]},
    {"role": "user", "content": [{"type": "tool_result", "tool_use_id": "t1", "content": "x" * 4000}]},
    {"role": "assistant", "content": "It is in line 3."},
    {"role": "user", "content": "Thanks, now fix it"},
]
for keep in (2, 3, 4):
    a, b = naive(history, keep), trim(history, keep)
    print(f"keep_last={keep}: naive len={len(a)} orphans={orphans(a)} | trim len={len(b)} orphans={orphans(b)}")
print("tokens before:", approx_tokens(history), "after trim(3):", approx_tokens(trim(history, 3)))
```

```text
keep_last=2: naive len=2 orphans=[] | trim len=2 orphans=[]
keep_last=3: naive len=3 orphans=['t1'] | trim len=4 orphans=[]
keep_last=4: naive len=4 orphans=[] | trim len=4 orphans=[]
tokens before: 1042 after trim(3): 1039
```

### Разбор

- При `keep_last=3` наивная обрезка начинается с сообщения `tool_result`: `orphans=['t1']`, API вернуло бы ошибку. `trim` отступает на одно сообщение и берёт всю пару (`len=4`), сирот нет. При 2 и 4 оба варианта совпадают, потому что граница не режет пару.
- Последняя строка: обрезка до трёх сообщений почти не уменьшила оценку (1042 → 1039), потому что большой результат инструмента остался внутри пары. Обрезка по числу сообщений плохо управляет размером; поэтому большие результаты не кладут в историю.

## Когда что использовать

| Способ | Подходит | Не подходит, лучше |
|---|---|---|
| обрезка последних сообщений | короткие диалоги, важна простота | нужна ранняя информация: суммаризация, [продвинутый уровень](advanced.ru.md) |
| расчёт `count_tokens` до отправки | проверка бюджета | оценка «на глаз» для критичных запросов |
| хранение больших документов в окне | один документ на запрос | много запросов с одним документом: [кэш](../05-prompt-caching/basics.ru.md) |
| 1M-окно | большие входные данные | если хватает 200k: качество падает с ростом контекста |

Сравнение: RAG ([LLM, модуль 07](../../../llm/modules/07-rag/basics.ru.md)) кладёт в окно только найденные фрагменты, длинный контекст — весь материал. RAG дешевле на больших корпусах, длинный контекст проще, когда нужен весь документ.

## Попробуйте сами

1. Какой `keep_last` даст четыре сообщения и ноль сирот, кроме 4?
2. Что произойдёт, если заменить в истории `x * 4000` на `x * 40`?
3. Освободит ли кэширование промпта место в окне?

<details>
<summary>Ответы</summary>

1. Любое значение выше 4, например 10: `start` равен нулю и берётся вся история.
2. Оценка токенов упадёт примерно до нескольких десятков, обрезка перестанет быть нужной; размер определяют содержимое сообщений, а не их число.
3. Нет: кэшированные токены занимают окно так же, кэш снижает цену и задержку.

</details>

## Итоги

- Окно — всё, что модель обрабатывает за запрос, включая вывод; API не хранит состояние, история растёт.
- Токены считает `count_tokens` до отправки.
- Переполнение входа даёт ошибку 400, переполнение с выводом — `stop_reason` `model_context_window_exceeded`.
- Обрезка не должна разрывать пару `tool_use` и `tool_result`; большие результаты в историю не кладут.

**Дальше:** как проверить, что изменения промпта и обрезки не ухудшили качество — в модуле [«Оценка качества»](../14-evals/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Документы](../06-documents-and-citations/overview.ru.md)

## Источники

- [Context windows](https://platform.claude.com/docs/en/build-with-claude/context-windows)
- [Token counting](https://platform.claude.com/docs/en/build-with-claude/token-counting)
