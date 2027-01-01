---
title: "Квиз: 10 · TypeScript"
lang: ru
track: vue
kind: module
doc: quiz
slug: 10-typescript
part: 2
tags: [vue, typescript, generics, type-checking, vue-tsc]
versions: "Vue 3.5; TypeScript 6.0; vue-tsc 3.4"
status: draft
updated: 2027-01-01
---

# Квиз: 10 · TypeScript

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что найдёт ошибку `price="5"` у числового prop?

- A) Vite
- B) `vue-tsc`
- C) браузер
- D) никто

<details>
<summary>Ответ</summary>


**B.** Vue во время разработки тоже предупредит в консоли, но лишь когда страница откроется. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как описать событие `buy` с номером товара?

- A) `defineEmits(['buy: number'])`
- B) `defineEmits<{ buy: [id: number] }>()`
- C) `defineProps<{ buy: number }>()`
- D) `emit<number>('buy')`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Где нужен явный тип?

- A) `ref(0)`
- B) `ref('tea')`
- C) `ref([])`
- D) `computed(() => 5)`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему `input.value?.focus()` с вопросительным знаком?

- A) так быстрее
- B) до появления элемента там `null`
- C) `focus` асинхронный
- D) требование Vite

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Откроется ли страница в режиме разработки при ошибке типов?

<details>
<summary>Ответ</summary>


Да: сборщик удаляет типы, не проверяя. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Таблица должна знать тип строк. Что использовать?

- A) `any[]`
- B) `generic="Row"` у `<script setup>`
- C) отдельный компонент на каждый тип
- D) `unknown[]`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 У ссылки обязателен `href`, у кнопки его быть не должно. Как выразить?

- A) оба поля необязательны
- B) размеченное объединение
- C) два `defineProps`
- D) комментарий

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `const data = (await response.json()) as Product`. Что гарантировано?

- A) поля проверены
- B) ничего: это утверждение разработчика
- C) лишние поля удалены
- D) будет исключение при несовпадении

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Какой тип у параметра composable, принимающего строку, `ref` или функцию?

<details>
<summary>Ответ</summary>


`MaybeRefOrGetter<string>`; читают через `toValue`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `defineProps<{ kind: 'new' | 'sale' }>()`. Проверит ли Vue значение `'old'` во время работы?

- A) да, бросит ошибку
- B) нет: останется только `String`
- C) да, предупредит
- D) только в рабочей сборке

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `open?: boolean` не передан. Чему равен `open`?

<details>
<summary>Ответ</summary>


`false`: логические props Vue приводит сам. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как получить тип отданных методов обобщённого компонента?

<details>
<summary>Ответ</summary>


`ComponentExposed<typeof C>`: `InstanceType` с обобщёнными не работает. → [Экспертная теория](expert.ru.md)


</details>
