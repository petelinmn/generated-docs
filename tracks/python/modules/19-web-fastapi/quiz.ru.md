---
title: "Квиз: Веб на FastAPI"
lang: ru
track: python
kind: module
doc: quiz
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Веб на FastAPI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В `@app.get("/items/{item_id}")` функция имеет параметры `item_id: int, q: str | None = None`. Откуда берётся `q`?

- A) Из заголовка
- B) Из строки запроса
- C) Из пути
- D) Из тела

<details><summary>Ответ</summary>

**B.** Простой тип не из пути → query.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт FastAPI на `GET /items/abc`, если `item_id: int`?

- A) 404
- B) 200 с `item_id: "abc"`
- C) 422 с описанием ошибки
- D) 500

<details><summary>Ответ</summary>

**C.** Ошибка валидации.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как не отдать `password_hash` клиенту?

- A) Удалить поле в БД
- B) `HTTPException`
- C) Это делается автоматически всегда
- D) Модель ответа без этого поля

<details><summary>Ответ</summary>

**D.** Модель ответа фильтрует поля.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где интерактивная документация приложения?

- A) `/docs`
- B) `/swagger.json`
- C) `/api`
- D) Её нужно писать вручную

<details><summary>Ответ</summary>

**A.** И схема — `/openapi.json`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Как вернуть 404 из обработчика?

- A) `abort(404)`
- B) `raise HTTPException(status_code=404)`
- C) `return 404`
- D) `raise KeyError`

<details><summary>Ответ</summary>

**B.** `abort` — это Flask.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Обработчик вызывает синхронную библиотеку `requests`. Как его объявить?

- A) Неважно
- B) Только через `BackgroundTasks`
- C) `def` — выполнится в пуле потоков
- D) `async def` — так быстрее

<details><summary>Ответ</summary>

**C.** Блокировка в `async def` останавливает цикл.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Где закрыть сессию БД, открытую на запрос?

- A) В middleware всегда
- B) В `__del__`
- C) Она закрывается сама
- D) После `yield` в зависимости

<details><summary>Ответ</summary>

**D.** Зависимость с `yield`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как подменить внешний сервис в тестах?

- A) `app.dependency_overrides`
- B) Изменить код маршрута
- C) `monkeypatch` всегда
- D) Никак

<details><summary>Ответ</summary>

**A.** Подмена зависимости.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему в тесте `app.state.pool` не существует?

- A) Lifespan выполняется после ответа
- B) `TestClient` создан без `with` и lifespan не выполнен
- C) `state` работает только в production
- D) Нужен `async` тест

<details><summary>Ответ</summary>

**B.** `with TestClient(app) as client:`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Для чего подходит `BackgroundTasks`?

- A) Задачи по расписанию
- B) Распределённые вычисления
- C) Короткие действия после ответа
- D) Часовые задачи с повторами

<details><summary>Ответ</summary>

**C.** Тот же процесс, нет надёжности.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Маршрут `/users/me` объявлен после `/users/{user_id}`. Что вернёт `GET /users/me`?

- A) Ответ `me`
- B) Ошибку конфликта
- C) 404
- D) Ответ `get_user` с `user_id="me"`

<details><summary>Ответ</summary>

**D.** Порядок объявления важен.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Зависимость `settings` нужна обработчику и вложенной зависимости. Сколько раз она вызовется за запрос?

- A) Один
- B) Два
- C) Ни разу
- D) Зависит от `async`

<details><summary>Ответ</summary>

**A.** Кэш зависимостей в пределах запроса.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Как в PATCH отличить «поле не прислали» от «прислали null»?

- A) Никак
- B) `model_dump(exclude_unset=True)`
- C) `exclude_none=True`
- D) Проверить `is None`

<details><summary>Ответ</summary>

**B.** `exclude_none` выбросит и явный null.
→ [Экспертная теория](expert.ru.md)

</details>
