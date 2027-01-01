---
title: "Квиз: 05 · Жизненный цикл и composables"
lang: ru
track: vue
kind: module
doc: quiz
slug: 05-lifecycle-and-composables
part: 1
tags: [vue, lifecycle, composables, template-refs]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Квиз: 05 · Жизненный цикл и composables

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где впервые можно обратиться к элементу из шаблона?

- A) в начале `<script setup>`
- B) в `onMounted`
- C) в `onUnmounted`
- D) в `computed`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что нужно убрать вручную?

- A) обработчик `@click` из шаблона
- B) `computed`
- C) `setInterval`
- D) `watch` из `setup`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Два компонента вызвали `useCounter()`. Общий ли у них счётчик?

- A) да
- B) нет, если `ref` создан внутри функции
- C) только в разработке
- D) зависит от имени

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Функция форматирует цену: `250` → `250 ₽`. Что это должно быть?

- A) composable
- B) обычная функция
- C) компонент
- D) хук

<details>
<summary>Ответ</summary>


**B.** Состояния нет. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 `open.value = true; input.value.focus()` падает с ошибкой. Почему?

<details>
<summary>Ответ</summary>


Поле появится только после обновления страницы. Перед `focus` нужен `await nextTick()`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем отличается `useX(id.value)` от `useX(id)`?

- A) ничем
- B) первый передаёт снимок значения, второй — источник, за которым можно следить
- C) второй медленнее
- D) первый — ошибка

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `ref` объявлен в модуле вне функции `useCart`. Что это даёт?

- A) состояние каждому компоненту
- B) одно состояние на приложение
- C) ошибку
- D) сохранение в браузере

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Порядок `mounted`:

- A) родитель, затем ребёнок
- B) ребёнок, затем родитель
- C) случайный
- D) одновременно

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Зачем `readonly(items)` в возвращаемом объекте?

<details>
<summary>Ответ</summary>


Чтобы состояние менялось только через функции composable: изменения проще отследить. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `onMounted` вызван после `await` внутри обычной функции. Что будет?

- A) сработает позже
- B) предупреждение, хук не зарегистрирован
- C) сработает дважды
- D) ошибка компиляции

<details>
<summary>Ответ</summary>


**B.** Текущий экземпляр уже неизвестен. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Как не дать сбою одного блока сломать страницу?

<details>
<summary>Ответ</summary>


Обернуть его компонентом с `onErrorCaptured`, вернуть `false` и показать запасное содержимое. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Какие хуки не вызываются на сервере?

<details>
<summary>Ответ</summary>


`onMounted`, `onUpdated`, `onUnmounted` и их пары «before»: DOM там нет. Поэтому таймеры запускают именно в `onMounted`. → [Экспертная теория](expert.ru.md)


</details>
