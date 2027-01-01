---
title: "Квиз: 02 · Реактивность"
lang: ru
track: vue
kind: module
doc: quiz
slug: 02-reactivity
part: 1
tags: [vue, reactivity, computed, watchers]
versions: "Vue 3.5"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · Реактивность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Итог корзины зависит от товаров. Как его хранить?

- A) `ref`, обновлять в каждом обработчике
- B) `computed`
- C) `watch`, который пишет в `ref`
- D) обычная переменная

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `const open = ref(false); if (open) { … }`. Что не так?

- A) всё верно
- B) условие всегда истинно: `open` — объект
- C) условие всегда ложно
- D) ошибка компиляции

<details>
<summary>Ответ</summary>


**B.** Нужно `open.value`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `computed` прочитан в шаблоне пять раз. Сколько раз выполнится функция?

- A) пять
- B) один
- C) ни разу
- D) зависит от браузера

<details>
<summary>Ответ</summary>


**B.** Результат хранится до изменения источников. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Нужно сохранять корзину в `localStorage`. Чем?

- A) `computed`
- B) `watch`
- C) `reactive`
- D) `ref`

<details>
<summary>Ответ</summary>


**B.** Это действие, а не значение. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что лишнее: `ref` или обычная переменная для ставки налога, которая не меняется?

<details>
<summary>Ответ</summary>


`ref` лишний: следить не за чем. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Как следить за полем `filter.text` объекта `reactive`?

- A) `watch(filter.text, f)`
- B) `watch(() => filter.text, f)`
- C) `watch('filter.text', f)`
- D) нельзя

<details>
<summary>Ответ</summary>


**B.** A передаёт текущее значение. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `count.value++` выполнено три раза подряд. Сколько раз обновится страница?

- A) три
- B) один
- C) ноль до нажатия
- D) четыре

<details>
<summary>Ответ</summary>


**B.** Изменения объединяются. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `const { text } = reactive({ text: 'tea' })`. Что такое `text`?

- A) `ref`
- B) обычная строка без связи с объектом
- C) прокси
- D) `computed`

<details>
<summary>Ответ</summary>


**B.** Для связи — `toRefs`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Поиск показывает результаты для старого слова. Что исправить?

<details>
<summary>Ответ</summary>


Ответы приходят не по порядку. Отменять прошлый запрос в `onWatcherCleanup`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Таблица на 50 000 строк заменяется целиком раз в минуту. Что выбрать?

- A) `reactive`
- B) `ref`
- C) `shallowRef`
- D) `watch` с `deep`

<details>
<summary>Ответ</summary>


**C.** Глубокое отслеживание не нужно. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `computed(() => list.value.sort())`. В чём ошибка?

<details>
<summary>Ответ</summary>


`sort` меняет исходный массив внутри вычисления. Нужен `toSorted` или копия. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Наблюдатель создан внутри `setTimeout`. Что будет после удаления компонента?

<details>
<summary>Ответ</summary>


Он продолжит работать: к компоненту привязываются только созданные синхронно в `setup`. Его нужно остановить вручную. → [Экспертная теория](expert.ru.md)


</details>
