---
title: "Квиз: 05 · Фреймворки интерфейса"
lang: ru
track: rust-wasm
kind: module
doc: quiz
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# Квиз: 05 · Фреймворки интерфейса

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько раз вызовется функция `Counter` после трёх щелчков?

- A) один
- B) три
- C) четыре
- D) зависит от браузера

<details>
<summary>Ответ</summary>


**A.** Обновляются только замыкания. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Текст не меняется: `<p>{count.get() * 450}</p>`. Что исправить?

<details>
<summary>Ответ</summary>


Дать замыкание: `{move || count.get() * 450}`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что лучше взять ключом строки корзины?

- A) номер в списке
- B) код товара
- C) случайное число
- D) цену

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Итог читают два места. Чем посчитать?

- A) `Effect`
- B) `Memo`
- C) глобальной переменной
- D) дважды руками

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Кто освободит обработчик `on:click`?

- A) никто
- B) Leptos вместе с компонентом
- C) нужен `forget`
- D) сборщик мусора

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает `LocalResource`, когда меняется сигнал, прочитанный внутри?

- A) ничего
- B) запускает загрузку снова
- C) ошибку
- D) перезагружает страницу

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Где должна лежать `check`, чтобы её использовал и сервер?

<details>
<summary>Ответ</summary>


В отдельном crate без зависимостей от браузера. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Форма проверена в браузере. Нужна ли проверка на сервере?

- A) нет
- B) да, запрос можно послать в обход страницы
- C) только для JavaScript
- D) только без HTTPS

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Зачем `into_any()`?

- A) для скорости
- B) ветви `match` имеют разные типы
- C) для сети
- D) чтобы скрыть ошибку

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 В одном обработчике изменили два сигнала. Сколько раз сработает эффект, который читает оба?

- A) 0
- B) 1
- C) 2
- D) 3

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `Memo` посчитал то же самое число. Что с читателями?

<details>
<summary>Ответ</summary>


Их не разбудят. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 После hydration страница ведёт себя странно, в HTML — текущее время. Почему?

<details>
<summary>Ответ</summary>


Сервер и браузер нарисовали разное, а разметка должна совпасть. → [Экспертная теория](expert.ru.md)


</details>
