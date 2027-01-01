---
title: "Квиз: 12 · Устройство реактивности"
lang: ru
track: vue
kind: module
doc: quiz
slug: 12-reactivity-internals
part: 3
tags: [vue, reactivity, proxy, dependency-tracking, scheduler]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Квиз: 12 · Устройство реактивности

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда эффект подписывается на свойство?

- A) при объявлении свойства
- B) когда читает его во время выполнения
- C) при записи
- D) при импорте

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем `ref` свойство `value`?

- A) для красоты
- B) чтение и запись переменной перехватить нельзя, а свойства — можно
- C) так быстрее
- D) для TypeScript

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `watchEffect(() => open.value ? text.value : '')`, `open` ложно. Запустит ли эффект изменение `text`?

- A) да
- B) нет
- C) один раз
- D) только с `deep`

<details>
<summary>Ответ</summary>


**B.** `text` не читался. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 В `ref(2)` записали 2. Что произойдёт?

- A) обновится страница
- B) ничего
- C) ошибка
- D) сработает `watch`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему `const { price } = reactive({ price: 5 })` не обновляется?

<details>
<summary>Ответ</summary>


Свойство прочитано один раз, `price` — обычное число. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `count` изменён три раза подряд. Сколько раз сработает обычный `watch`?

- A) три
- B) один
- C) ноль
- D) зависит от типа

<details>
<summary>Ответ</summary>


**B.** Если итоговое значение отличается от начального. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Нужно прокрутить список к новому элементу. Какой `flush`?

- A) `pre`
- B) `post`
- C) `sync`
- D) любой

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `computed` пересчитан, но результат прежний. Запустятся ли его подписчики?

- A) да
- B) нет
- C) только шаблон
- D) только `watch`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Список из 200 000 строк обновляется целиком раз в минуту. Что выбрать?

<details>
<summary>Ответ</summary>


`shallowRef`: без обёртки и подписки на каждое поле. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что выведет `reactive(obj) === obj` и `reactive(obj) === reactive(obj)`?

- A) `true`, `true`
- B) `false`, `true`
- C) `false`, `false`
- D) `true`, `false`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `reactive({ at: new Date() })`, затем `state.at.setHours(0)`. Обновится ли страница?

<details>
<summary>Ответ</summary>


Нет: `Date` не оборачивается. Запишите новую дату. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 `watch` создан внутри `setTimeout`. Остановится ли он вместе с компонентом?

<details>
<summary>Ответ</summary>


Нет: он вне области компонента. Сохраните функцию остановки и вызовите её в `onUnmounted`. → [Экспертная теория](expert.ru.md)


</details>
