---
title: "Чат-бот с историей: экспертная теория"
lang: ru
track: llm
kind: recipe
doc: expert
slug: chat-with-history
part: 1
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# Чат-бот с историей: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Параллельные запросы одной сессии

```python
import asyncio
from collections import defaultdict

locks = defaultdict(asyncio.Lock)


async def turn(session, history, question, delay, lock):
    async def body():
        history.append(question)
        await asyncio.sleep(delay)              # the model call
        history.append("re:" + question)
    if lock:
        async with locks[session]:
            await body()
    else:
        await body()


async def main(lock):
    history = []
    await asyncio.gather(turn("s", history, "a", 0.02, lock), turn("s", history, "b", 0.01, lock))
    return history


print("without lock:", asyncio.run(main(False)))
locks.clear()
print("with lock:   ", asyncio.run(main(True)))
```

```text
without lock: ['a', 'b', 're:b', 're:a']
with lock:    ['a', 're:a', 'b', 're:b']
```

Без блокировки ходы перемешались, и ответ оказался после чужого вопроса. На нескольких экземплярах нужна распределённая блокировка или проверка версии сессии при записи.

## Стратегии памяти

| Стратегия | Плюсы | Минусы |
|---|---|---|
| Вся история | точность | растут цена и задержка |
| Скользящее окно | просто | забывает начало |
| Резюме и окно | дёшево хранит суть | лишний вызов, искажения |
| Факты в БД | точные поля | нужно извлечение |
| Поиск по прошлым сообщениям | большая память | может вытащить не то |

## Production

- Лимиты на длину ввода и частоту запросов на пользователя.
- Срок хранения и удаление по просьбе пользователя.
- Не писать содержимое разговоров в обычные логи.
- Тайм-аут и отмена стрима при уходе клиента.
- Метрики: токены, стоимость, задержка до первого токена.
- Модерация и защита от инъекций в соответствии с задачей.

## Подвохи

- Обрезка посреди пары «вызов инструмента — результат» ломает запрос.
- Часто меняющийся системный промпт (например, с текущим временем в начале) мешает кэшированию префикса.
- Подсчёт «по символам» сильно ошибается для разных языков.
- Ответ, обрезанный лимитом, нужно помечать, а не выдавать за полный.
- Повтор запроса после тайм-аута может дважды записать реплику.

## Вопросы с собеседований

<details><summary>1. Где живёт память чата?</summary>

В вашем приложении.

→ [основы](basics.ru.md#история)

</details>

<details><summary>2. Что добавлять в историю при стриминге?</summary>

Только законченный ответ.

→ [основы](basics.ru.md#стриминг)

</details>

<details><summary>3. Куда нельзя класть ввод пользователя?</summary>

В `system`.

→ [основы](basics.ru.md#роли)

</details>

<details><summary>4. Чем считать токены?</summary>

Токенизатором или API целевой модели.

→ [продвинутая](advanced.ru.md#бюджет-токенов)

</details>

<details><summary>5. Минус суммаризации?</summary>

Искажения и лишний вызов.

→ [продвинутая](advanced.ru.md#суммаризация-старого)

</details>

<details><summary>6. Зачем фильтр по владельцу?</summary>

Чтобы не отдать чужую сессию.

→ [продвинутая](advanced.ru.md#хранение-сессий)

</details>

<details><summary>7. Что случится без блокировки сессии?</summary>

Ходы перемешаются.

→ [эксперт](expert.ru.md#параллельные-запросы-одной-сессии)

</details>

<details><summary>8. Что ограничивать на пользователя?</summary>

Частоту и размер запросов.

→ [эксперт](expert.ru.md#production)

</details>

<details><summary>9. Почему время в начале системного промпта вредно?</summary>

Префикс меняется и кэш не срабатывает.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Как не записать реплику дважды?</summary>

Идентификатор запроса и уникальность в БД.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Работа с API](../../modules/03-llm-apis/overview.ru.md)
- [12 · Контекст-инжиниринг](../../modules/12-context-engineering/overview.ru.md)
- [SDK провайдеров](../../libraries/provider-sdks/overview.ru.md)
- [Чат с Claude](../../../claude/recipes/chat-with-history/overview.ru.md)

## Источники

- [OpenAI conversation state](https://platform.openai.com/docs/guides/conversation-state)
- [Anthropic Messages API](https://platform.claude.com/docs/en/api/messages)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Python sqlite3](https://docs.python.org/3/library/sqlite3.html)
