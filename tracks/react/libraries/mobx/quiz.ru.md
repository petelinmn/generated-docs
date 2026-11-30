---
title: "Квиз: MobX"
lang: ru
track: react
kind: library
doc: quiz
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Квиз: MobX

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `observer`?

- A) Делает компонент реактивным к прочитанным observable
- B) Создаёт хранилище
- C) Заменяет `useState` везде
- D) Отправляет действие

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем становится геттер при `makeAutoObservable`?

- A) action
- B) computed
- C) observable
- D) ничем

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Два изменения в одном action вызовут реакцию

- A) Дважды
- B) Один раз
- C) Ни разу
- D) Трижды

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Компонент без `observer` после изменения

- A) Обновится сам
- B) Покажет старое значение
- C) Упадёт
- D) Размонтируется

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что не так?

```ts
const name = store.user.name;
autorun(() => console.log(name));
```

<details><summary>Ответ</summary>

Значение прочитано вне реакции: зависимости нет. Читайте `store.user.name` внутри. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После `await` изменять observable нужно

- A) Как обычно
- B) В `runInAction` (или использовать `flow`)
- C) Через `setState`
- D) Нельзя вовсе

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Ненаблюдаемое computed при двух чтениях вычислится

- A) 0 раз
- B) 1 раз
- C) 2 раза
- D) Бесконечно

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что запускается только при изменении результата выражения?

- A) `autorun`
- B) `reaction`
- C) `runInAction`
- D) `toJS`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как в MobX 7 пишется бывшее `observable.ref`?

- A) `observableRef`
- B) `observable.reference`
- C) `ref()`
- D) Без изменений

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Свойство, добавленное объекту после `makeAutoObservable`

- A) Наблюдаемо
- B) Не наблюдаемо
- C) Вызывает ошибку
- D) Становится computed

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: MobX или Redux для вашего проекта?

<details><summary>Ключевые пункты ответа</summary>

- Модель домена и производные значения — в пользу MobX.
- Явный поток, журнал, большая команда — Redux.
- Серверные данные решаются отдельно.

→ [Экспертная теория](expert.ru.md)

</details>
