---
title: "Квиз: SQLAlchemy"
lang: ru
track: postgresql
kind: library
doc: quiz
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Квиз: SQLAlchemy

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `create_all`?

- A) Мигрирует схему
- B) Создаёт отсутствующие таблицы
- C) Удаляет всё
- D) Заполняет данными

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `with s.begin()`?

- A) Только читает
- B) Фиксирует при успехе, откатывает при ошибке
- C) Всегда откатывает
- D) Создаёт engine

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой URL явно указывает psycopg 3?

- A) `postgresql+asyncpg://`
- B) `postgresql+psycopg://`
- C) `postgresql+psycopg2://`
- D) `pg://`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Три автора, ленивая загрузка книг. Сколько запросов?

- A) 1
- B) 2
- C) 4
- D) 3

<details><summary>Ответ</summary>

**C.** Один за авторами и по одному на каждого. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `joinedload` коллекции без `unique()`

- A) Дубликаты молча
- B) `InvalidRequestError`
- C) Пустой результат
- D) N+1

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После ошибки `flush` следующий запрос

- A) Выполнится
- B) `PendingRollbackError`
- C) Закроет engine
- D) Сделает commit

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку

```python
with engine.connect() as c:
    c.execute(insert(Author).values(name="x"))
```

<details><summary>Ответ</summary>

Нет `commit`: вставка откатится. Используйте `engine.begin()`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Значение `expire_on_commit` по умолчанию

- A) `True`
- B) `False`
- C) Зависит от базы
- D) Нет такого

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `flush` — это

- A) Фиксация
- B) Отправка SQL в открытой транзакции
- C) Очистка кэша без SQL
- D) Откат

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: удаление через `delete(Author)` не удалило книги так, как ожидалось. Почему?

<details><summary>Ключевые пункты ответа</summary>

- Массовая операция не выполняет каскады ORM.
- Нужен `ON DELETE CASCADE` в базе или удаление объектов через сессию.

→ [Экспертная теория](expert.ru.md)

</details>
