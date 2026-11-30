---
title: "Квиз: Redux Toolkit"
lang: ru
track: react
kind: library
doc: quiz
slug: redux
part: 2
tags: [redux,redux-toolkit,react,state-management,rtk-query]
versions: "Redux Toolkit 2.16, react-redux 9.3, React 19.3"
status: verified
updated: 2026-11-30
---

# Квиз: Redux Toolkit

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как меняют состояние Redux?

- A) Присваиванием из компонента
- B) Отправкой действия
- C) Через `localStorage`
- D) Вызовом селектора

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему `state.push` в редьюсере RTK допустим?

- A) Redux разрешает мутации
- B) Это черновик Immer
- C) Массив копируется React
- D) Это ошибка всегда

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт тип действия `todos.actions.added('x')`?

<details><summary>Ответ</summary>

`{"type":"todos/added","payload":"x"}`: имя среза и ключ редьюсера. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Найдите ошибку: `reset(state) { state = initial; }`

<details><summary>Ответ</summary>

Переприсваивается локальная переменная, состояние не меняется. Нужно `return initial`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем плох `useSelector(s => s.todos.filter(...))`?

- A) Новый массив каждый раз и лишние рендеры
- B) `filter` запрещён
- C) Мутирует состояние
- D) Ничем

<details><summary>Ответ</summary>

**A.** Решение — `createSelector`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `await dispatch(load(-1))` при `rejectWithValue`

- A) Бросает исключение
- B) Возвращает действие `rejected`
- C) Возвращает `undefined`
- D) Зависает

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Два компонента вызывают `usePostsQuery()`. Сколько запросов?

- A) 2
- B) 1
- C) 0
- D) По одному на рендер

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что связывает мутацию и повторную загрузку в RTK Query?

- A) Теги
- B) Имена файлов
- C) `setTimeout`
- D) `useEffect`

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `addOne` с существующим `id`

- A) Заменяет
- B) Ничего не делает
- C) Объединяет
- D) Ошибка

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что станет с `tags: {a:1}` после `upsertOne` с `tags: {b:2}`?

<details><summary>Ответ</summary>

`{b:2}`: объединение поверхностное. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: что из состояния интернет-магазина положить в Redux?

<details><summary>Ключевые пункты ответа</summary>

- Корзина, сессия — клиентское общее состояние.
- Каталог и заказы — серверные данные: RTK Query.
- Черновики форм и открытость меню — локально.

→ [Экспертная теория](expert.ru.md)

</details>
