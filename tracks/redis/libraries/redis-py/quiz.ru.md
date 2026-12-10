---
title: "Квиз: redis-py"
lang: ru
track: redis
kind: library
doc: quiz
slug: redis-py
part: 2
tags: [redis-py, redis, python, pipeline, transactions]
status: draft
updated: 2026-12-10
---

# Квиз: redis-py

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами. Метка: 🟢 [базовый](basics.ru.md) · 🟡 [продвинутый](advanced.ru.md) · 🔴 [экспертный](expert.ru.md).

## 1. 🟢 Что выведет код?

```python
r = redis.Redis(host="127.0.0.1")
r.set("k", "v")
print(r.get("k") == "v")
```

- A) `True`
- B) `False`
- C) `DataError`
- D) `None`

<details><summary>Ответ</summary>

**B.** Без `decode_responses=True` клиент возвращает `bytes`: `b"v" == "v"` ложно.
→ [Базовая теория](basics.ru.md#байты-или-строки-decode_responses)

</details>

## 2. 🟢 Что вернёт `r.set("lock", "you", nx=True)`, если ключ `lock` уже существует?

- A) `False`
- B) `None`
- C) `0`
- D) исключение `ResponseError`

<details><summary>Ответ</summary>

**B.** `SET ... NX` при неудаче отвечает `nil`, а `nil` в redis-py — `None`.
→ [Базовая теория](basics.ru.md#команды-и-типы-результатов)

</details>

## 3. 🟢 `r.hset("user:1", mapping={"age": 30})`. Что вернёт `r.hget("user:1", "age")` при `decode_responses=True`?

- A) `30`
- B) `'30'`
- C) `30.0`
- D) `b'30'`

<details><summary>Ответ</summary>

**B.** Redis хранит строки; число превратилось в строку при отправке и вернулось строкой. Нужен `int(...)`.
→ [Базовая теория](basics.ru.md#команды-и-типы-результатов)

</details>

## 4. 🟢 Найдите ошибку

```python
r.set("feature:dark-mode", True)
```

<details><summary>Ответ</summary>

`DataError`: клиент не отправляет `bool` (и `None`, `list`, `dict`). Храните `"1"`/`"0"` или сериализуйте значение (`json.dumps`).
→ [Базовая теория](basics.ru.md#ошибки)

</details>

## 5. 🟢 Как правильно использовать клиента в веб-приложении?

- A) Создавать `redis.Redis(...)` в каждом обработчике запроса
- B) Создать один клиент на процесс и использовать его везде
- C) Открывать и закрывать сокет вручную для каждой команды
- D) Один клиент на каждый поток, без пула

<details><summary>Ответ</summary>

**B.** Внутри клиента пул подключений, и он потокобезопасен. Клиент на каждый запрос — это новый пул и новое TCP-подключение каждый раз.
→ [Базовая теория](basics.ru.md#закрытие-клиента)

</details>

## 6. 🟡 Что выведет код? (`c` — строка `"text"`)

```python
pipe = r.pipeline()
pipe.set("c", "text").incr("c").set("d", "after")
try:
    pipe.execute()
except redis.ResponseError:
    pass
print(r.get("d"))
```

- A) `None` — транзакция откатилась
- B) `after`
- C) `text`
- D) исключение не перехвачено

<details><summary>Ответ</summary>

**B.** Redis выполняет все команды из `MULTI`/`EXEC`, даже если одна завершилась ошибкой; отката нет. Клиент выбрасывает первую ошибку уже после выполнения.
→ [Продвинутая теория](advanced.ru.md#конвейер-pipeline)

</details>

## 7. 🟡 Чем `r.pipeline(transaction=False)` отличается от `r.pipeline()`?

- A) Ничем
- B) Без `MULTI`/`EXEC`: команды отправляются пакетом, но другие клиенты могут вклиниться между ними
- C) Команды отправляются по одной
- D) Ответы не возвращаются

<details><summary>Ответ</summary>

**B.** Оба режима экономят сетевые обмены; по умолчанию команды ещё и выполняются как транзакция.
→ [Продвинутая теория](advanced.ru.md#конвейер-pipeline)

</details>

## 8. 🟡 Что делает объект из `register_script`, если сервер ответил `NOSCRIPT`?

- A) Выбрасывает `NoScriptError`
- B) Загружает скрипт и повторяет вызов
- C) Возвращает `None`
- D) Выполняет скрипт на клиенте

<details><summary>Ответ</summary>

**B.** Вызов идёт через `EVALSHA`; при `NOSCRIPT` (например, после `SCRIPT FLUSH` или перезапуска) скрипт загружается заново.
→ [Продвинутая теория](advanced.ru.md#скрипты-lua)

</details>

## 9. 🟡 Почему первый `ps.get_message(timeout=1)` после `subscribe` не вернул опубликованное сообщение?

<details><summary>Ответ</summary>

Первым приходит подтверждение подписки (`type: 'subscribe'`). С `ignore_subscribe_messages=True` оно скрыто, но вызов всё равно возвращает `None`. Сообщения читают в цикле или через `listen()`.
→ [Продвинутая теория](advanced.ru.md#pubsub)

</details>

## 10. 🟡 Какие ошибки по умолчанию повторяет `Retry`? (несколько верных)

- A) `ConnectionError`
- B) `TimeoutError`
- C) `ResponseError`
- D) `DataError`

<details><summary>Ответ</summary>

**A и B.** Повторяются только сетевые сбои; ошибки сервера и данных повтором не исправить.
→ [Продвинутая теория](advanced.ru.md#тайм-ауты-и-повторные-попытки)

</details>

## 11. 🔴 Клиент создан как `redis.Redis(host=..., decode_responses=True)` без других параметров. Что верно? (несколько верных)

- A) По сети используется RESP3
- B) `zrange(..., withscores=True)` возвращает список кортежей
- C) По сети используется RESP2
- D) С `protocol=3` тот же вызов вернёт список списков

<details><summary>Ответ</summary>

**A, B и D.** В redis-py 8 по умолчанию RESP3 на проводе, но `legacy_responses=True` сохраняет прежнюю форму ответов. Явное `protocol=3` (или `legacy_responses=False`) включает новую форму.
→ [Экспертная теория](expert.ru.md#resp3-по-умолчанию-и-форма-ответов)

</details>

## 12. 🔴 Функция в `r.transaction(func, "balance")` отправляет письмо. Что может пойти не так?

<details><summary>Ответ</summary>

При конфликте (`WatchError`) помощник вызывает функцию снова, и письмо уйдёт несколько раз. В функции должны быть только чтения и постановка команд в очередь; побочные эффекты — после успешного `transaction()`.
→ [Экспертная теория](expert.ru.md#3-функция-transaction-выполняется-больше-одного-раза)

</details>
