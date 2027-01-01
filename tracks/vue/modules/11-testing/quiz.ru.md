---
title: "Квиз: 11 · Тестирование"
lang: ru
track: vue
kind: module
doc: quiz
slug: 11-testing
part: 2
tags: [vue, testing, vitest, vue-test-utils, e2e]
versions: "Vue 3.5; Vitest 5; Vue Test Utils 2.6"
status: draft
updated: 2027-01-01
---

# Квиз: 11 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 После `wrapper.get('button').trigger('click')` текст прежний. Чего не хватает?

- A) `key`
- B) `await`
- C) `deep`
- D) `mount`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что лучше проверить после покупки?

- A) `wrapper.vm.count`
- B) отправленное событие и текст
- C) число вызовов `render`
- D) имя класса кнопки

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `emitted('buy')` равно `[[3]]`, а не `3`?

- A) ошибка библиотеки
- B) внешний список — отправки, внутренний — данные каждой
- C) число превращено в массив
- D) событие ушло дважды

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем `get` отличается от `find`?

- A) ничем
- B) `get` падает, если элемента нет
- C) `find` быстрее
- D) `get` ищет компоненты

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Покажет ли тест в jsdom, что кнопка ушла за край экрана?

<details>
<summary>Ответ</summary>


Нет: раскладки там нет. Нужен браузерный тест. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем дождаться ответа подменённого `fetch`?

- A) `setTimeout(500)`
- B) `flushPromises()`
- C) `nextTick()` всегда достаточно
- D) ничем

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Тесты хранилища проходят по одному, но падают вместе. Причина?

- A) нехватка памяти
- B) общий экземпляр Pinia
- C) нет `await`
- D) версия Vitest

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как проверить задержку 300 мс?

- A) подождать 300 мс
- B) поддельными часами
- C) уменьшить задержку в коде
- D) никак

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Зачем в тесте страницы настоящий маршрутизатор с историей в памяти?

<details>
<summary>Ответ</summary>


Проверяются и шаблон адреса, и передача параметра в props, а браузер не нужен. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Сообщение показано через `Teleport`, `wrapper.find` его не видит. Почему?

- A) его нет
- B) оно вне обёртки, в `document.body`
- C) нужен `shallowMount`
- D) `Teleport` не работает в тестах

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Покрытие 100 %. Можно ли считать, что всё проверено?

<details>
<summary>Ответ</summary>


Нет: строки выполнены, но проверок может не быть. Сломайте код и посмотрите, упадёт ли тест. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Тест падает раз в двадцать запусков. Помогает повтор. Что делать?

<details>
<summary>Ответ</summary>


Искать источник: время, порядок, сеть, общее состояние. Повтор скрывает ошибку — возможно, и в приложении. → [Экспертная теория](expert.ru.md)


</details>
