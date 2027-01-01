---
title: "Квиз: 08 · Общее состояние"
lang: ru
track: vue
kind: module
doc: quiz
slug: 08-state
part: 2
tags: [vue, state-management, pinia, provide-inject, store]
versions: "Vue 3.5; Pinia 4.1"
status: draft
updated: 2027-01-01
---

# Квиз: 08 · Общее состояние

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где хранить признак «подсказка открыта»?

- A) в Pinia
- B) в `ref` компонента
- C) в адресе
- D) в `provide`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Три компонента вызвали `useCartStore()`. Сколько экземпляров?

- A) три
- B) один
- C) зависит от props
- D) ни одного

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `const { count } = useCartStore()` — число на странице не меняется. Почему?

- A) нужно `await`
- B) значение скопировано, связь потеряна
- C) `count` приватное
- D) нужен `deep`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем представлена сумма корзины в хранилище?

- A) `ref`, обновляемым в каждом действии
- B) `computed`
- C) `watch`
- D) параметром

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Тема нужна кнопке на пять уровней ниже. Как передать без props?

<details>
<summary>Ответ</summary>


`provide` у предка и `inject` у кнопки. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Зачем проверять прочитанное из `localStorage`?

- A) оно медленное
- B) данные могут быть старыми или испорченными
- C) оно шифруется
- D) чтобы сработал `watch`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делать при сбое оптимистичного обновления?

- A) ничего
- B) вернуть своё изменение и сообщить
- C) очистить хранилище
- D) повторять бесконечно

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `const user = useUserStore()` на верхнем уровне `router.ts` падает. Почему?

- A) маршрутизатор несовместим
- B) Pinia ещё не подключена в момент импорта
- C) нужен `async`
- D) ошибка имени

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Почему в сохранённой корзине не хранят цены?

<details>
<summary>Ответ</summary>


Они могли измениться; актуальные берут с сервера по `id`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 В форме с функцией не вернули один `ref`. Последствие?

- A) никакого
- B) его нет в `$state`, инструментах и серверном состоянии
- C) ошибка компиляции
- D) хранилище не создаётся

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Чем опасен `export const cart = ref([])` при серверном рендеринге?

<details>
<summary>Ответ</summary>


Он один на все запросы: посетители увидят чужую корзину. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 `$reset()` в хранилище-функции бросает ошибку. Что делать?

<details>
<summary>Ответ</summary>


Написать своё действие сброса или плагин, который запоминает начальное состояние. → [Экспертная теория](expert.ru.md)


</details>
