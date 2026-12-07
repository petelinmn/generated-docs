---
title: "Чат-бот с историей: продвинутая теория"
lang: ru
track: llm
kind: recipe
doc: advanced
slug: chat-with-history
part: 1
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# Чат-бот с историей: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Бюджет токенов

```python
# budget.py
from transformers import AutoTokenizer

tokenizer = AutoTokenizer.from_pretrained("HuggingFaceTB/SmolLM2-135M-Instruct")


def count(messages):
    return len(tokenizer.apply_chat_template(messages, return_dict=True)["input_ids"])


def fit(system, history, budget):
    """Keep the newest turns that fit; always keep the new question."""
    kept = list(history)
    while len(kept) > 1 and count([system, *kept]) > budget:
        del kept[:2]
    return kept
```

```python
from budget import count, fit

system = {"role": "system", "content": "You are a concise assistant."}
history = []
for i in range(1, 5):
    history += [{"role": "user", "content": f"Question number {i}?"}, {"role": "assistant", "content": "Answer."}]
history.append({"role": "user", "content": "And the last one?"})
for budget in (200, 70):
    kept = fit(system, history, budget)
    print(budget, "->", len(kept), "messages,", count([system, *kept]), "tokens; first:", kept[0]["content"])
```

```text
200 -> 9 messages, 93 tokens; first: Question number 1?
70 -> 5 messages, 57 tokens; first: Question number 3?
```

Считайте токенизатором той модели, к которой обращаетесь (или средствами её API); оставляйте запас под ответ.

## Суммаризация старого

```python
def summarise(old):
    """A real implementation asks the model to summarise; here the facts are picked by hand."""
    facts = [m["content"] for m in old if m["role"] == "user"]
    return "Earlier the user said: " + " ".join(facts)


def compact(history, keep_last=2):
    if len(history) <= keep_last:
        return None, history
    return summarise(history[:-keep_last]), history[-keep_last:]


history = [{"role": "user", "content": "My name is Ann."}, {"role": "assistant", "content": "Hi."},
           {"role": "user", "content": "I live in Oslo."}, {"role": "assistant", "content": "Nice."},
           {"role": "user", "content": "Recommend a walk."}, {"role": "assistant", "content": "The fjord."}]
summary, recent = compact(history)
print(summary)
print([m["content"] for m in recent])
```

```text
Earlier the user said: My name is Ann. I live in Oslo.
['Recommend a walk.', 'The fjord.']
```

Резюме добавляют к системному промпту или первым сообщением. Оно может исказить факты, поэтому важное (имя, настройки) надёжнее хранить отдельными полями.

## Хранение сессий

```python
# store.py
import sqlite3


class Store:
    def __init__(self, path):
        self.db = sqlite3.connect(path)
        self.db.execute("""CREATE TABLE IF NOT EXISTS messages(
            id INTEGER PRIMARY KEY, session TEXT, owner TEXT, role TEXT, content TEXT)""")

    def add(self, session, owner, role, content):
        with self.db:   # one transaction per message
            self.db.execute("INSERT INTO messages(session, owner, role, content) VALUES (?,?,?,?)",
                            (session, owner, role, content))

    def history(self, session, owner):
        rows = self.db.execute("SELECT role, content FROM messages WHERE session=? AND owner=? ORDER BY id",
                               (session, owner))
        return [{"role": r, "content": c} for r, c in rows]
```

```python
from store import Store

Store("chat.db").add("s1", "ann", "user", "My name is Ann.")
store = Store("chat.db")                      # another process after a restart
store.add("s1", "ann", "assistant", "Hi Ann!")
print(store.history("s1", "ann"))
print("someone else:", store.history("s1", "bob"))
```

```text
[{'role': 'user', 'content': 'My name is Ann.'}, {'role': 'assistant', 'content': 'Hi Ann!'}]
someone else: []
```

Условие по владельцу — защита: идентификатор сессии из запроса клиента не доказывает право на неё.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Работа с API](../../modules/03-llm-apis/overview.ru.md)
- [12 · Контекст-инжиниринг](../../modules/12-context-engineering/overview.ru.md)
- [SDK провайдеров](../../libraries/provider-sdks/overview.ru.md)
- [Чат с Claude](../../../claude/recipes/chat-with-history/overview.ru.md)

## Источники

- [OpenAI conversation state](https://platform.openai.com/docs/guides/conversation-state)
- [Anthropic Messages API](https://platform.claude.com/docs/en/api/messages)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Python sqlite3](https://docs.python.org/3/library/sqlite3.html)
