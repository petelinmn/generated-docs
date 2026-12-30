---
title: "Квиз: 01 · Engine и соединения"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 01 · Engine и соединения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда `create_engine` открывает соединение?

- A) сразу
- B) при первом использовании
- C) при `dispose`
- D) никогда

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что произойдёт с `UPDATE` внутри `engine.connect()` без `commit()`?

- A) зафиксируется
- B) откатится
- C) ошибка
- D) зависит от длины блока

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как правильно передать значение?

- A) `text(f"... = '{name}'")`
- B) `text("... = :name")` и словарь
- C) `text("... = " + name)`
- D) `text("... = %s" % name)`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Исключение внутри `engine.begin()`:

- A) изменения сохранятся
- B) транзакция откатится, исключение пойдёт дальше
- C) исключение проглотится
- D) соединение останется открытым

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Запрос вернул две строки, вызван `scalar_one()`:

- A) первая строка
- B) `MultipleResultsFound`
- C) `None`
- D) список

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что делает `begin_nested()`?

- A) новое соединение
- B) savepoint
- C) вторую базу
- D) фиксацию

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Повторный `result.all()` вернёт:

- A) те же строки
- B) пустой список
- C) ошибку соединения
- D) `None`

<details>
<summary>Ответ</summary>


**B.** Курсор уже прочитан. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `conn.begin()` после `conn.execute(...)`:

<details>
<summary>Ответ</summary>


Ошибка `InvalidRequestError`: транзакция уже начата неявно. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Что делает `close()` соединения из пула? (несколько ответов)

- A) откатывает незавершённую транзакцию
- B) возвращает соединение в пул
- C) всегда закрывает сокет
- D) уничтожает engine

<details>
<summary>Ответ</summary>


**A, B.** → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 `pool_size=1, max_overflow=0`, взяты два соединения одновременно:

<details>
<summary>Ответ</summary>


Второй запрос ждёт `pool_timeout` и получает `TimeoutError`. → [Экспертная теория](expert.ru.md)


</details>
