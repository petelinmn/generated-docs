---
title: "Квиз: Работа с БД"
lang: ru
track: python
kind: module
doc: quiz
slug: 20-databases
part: 3
tags: [databases,sql,sqlite,sqlalchemy,orm,alembic,migrations,transactions]
versions: "SQLAlchemy 2.1, Alembic 1.20, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Работа с БД

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как безопасно подставить ввод пользователя в запрос `sqlite3`?

- A) `execute("..." % name)`
- B) `execute("... WHERE name = ?", (name,))`
- C) `execute(f"... WHERE name = '{name}'")`
- D) Экранировать кавычки вручную

<details><summary>Ответ</summary>

**B.** Параметр передаётся отдельно от SQL.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `with conn:` для соединения `sqlite3`?

- A) Открывает новое соединение
- B) Ничего
- C) Фиксирует или откатывает транзакцию, но не закрывает соединение
- D) Закрывает соединение

<details><summary>Ответ</summary>

**C.** Закрыть — `conn.close()`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как в SQLAlchemy 2.x объявить столбец, допускающий NULL?

- A) `name: Mapped[str]`
- B) `name = Column(Nullable)`
- C) `name: str = None`
- D) `name: Mapped[str | None]`

<details><summary>Ответ</summary>

**D.** Тип `Mapped` задаёт NULL.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Когда изменения объектов ORM попадают в БД?

- A) При `flush`/`commit` сессии
- B) Сразу при присваивании
- C) При закрытии программы
- D) Только при `session.add`

<details><summary>Ответ</summary>

**A.** Unit of Work.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Как получить список объектов `User` в стиле 2.x?

- A) `select(User).all()`
- B) `session.scalars(select(User)).all()`
- C) `session.query(User).all()` — единственный способ
- D) `User.objects.all()`

<details><summary>Ответ</summary>

**B.** `objects` — это Django.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Цикл по 100 пользователям обращается к `user.posts`. Сколько запросов при ленивой загрузке?

- A) 2
- B) 100
- C) 101
- D) 1

<details><summary>Ответ</summary>

**C.** N+1; `selectinload` даст 2.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какая стратегия подходит для загрузки коллекции?

- A) `raiseload`
- B) `lazyload`
- C) `noload`
- D) `selectinload`

<details><summary>Ответ</summary>

**D.** Второй запрос с `IN`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что сделать с миграцией, созданной `--autogenerate`?

- A) Прочитать и поправить перед применением
- B) Сразу применить в production
- C) Удалить
- D) Ничего, она всегда верна

<details><summary>Ответ</summary>

**A.** Переименования выглядят как удаление.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему обращение к `user.posts` в `AsyncSession` без жадной загрузки падает?

- A) Не падает
- B) Ленивая загрузка — неявный ввод-вывод вне `await`
- C) Связи не поддерживаются в async
- D) Нужен `commit`

<details><summary>Ответ</summary>

**B.** `selectinload` или `awaitable_attrs`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как изолировать тесты, если код вызывает `commit()`?

- A) Запрещать `commit` в коде
- B) Никак
- C) Внешняя транзакция с откатом и сессия с точками сохранения
- D) Удалять таблицы руками

<details><summary>Ответ</summary>

**C.** `join_transaction_mode="create_savepoint"`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Две выборки одного `User` в одной сессии. `a is b`?

- A) `False`
- B) Зависит от драйвера
- C) Ошибка
- D) `True` — identity map

<details><summary>Ответ</summary>

**D.** Один объект на строку в сессии.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему после закрытия сессии `user.email` даёт `DetachedInstanceError`?

- A) `expire_on_commit=True` пометил атрибуты устаревшими
- B) Объект удалён из БД
- C) Пул соединений закрыт
- D) Неверный тип

<details><summary>Ответ</summary>

**A.** Перечитать некому.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Чем сделать «вставить или обновить» в PostgreSQL через SQLAlchemy?

- A) Два запроса без транзакции
- B) `postgresql.insert(...).on_conflict_do_update(...)`
- C) `session.merge` всегда
- D) `session.upsert`

<details><summary>Ответ</summary>

**B.** Конструкция диалекта.
→ [Экспертная теория](expert.ru.md)

</details>
