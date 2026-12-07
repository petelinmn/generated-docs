---
title: "Квиз: 02 · Шаблоны"
lang: ru
track: angular
kind: module
doc: quiz
slug: 02-templates
part: 1
tags: [angular, templates, control-flow, data-binding]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 02 · Шаблоны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выведет `{{ null }}`?

- A) Ошибку
- B) Пустую строку
- C) `null`
- D) `undefined`

<details><summary>Ответ</summary>

**B.** Пустые значения не печатаются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Без `track` блок `@for`:

- A) Отслеживает по ссылке
- B) Перерисовывает всё
- C) Не компилируется
- D) Отслеживает по индексу

<details><summary>Ответ</summary>

**C.** Обязательно.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Номер текущего элемента:

- A) `$i`
- B) `index()`
- C) `$position`
- D) `$index`

<details><summary>Ответ</summary>

**D.** Контекстная переменная.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Список переставляют и редактируют. Ключ `track`:

- A) Уникальный `id`
- B) `$index`
- C) `$count`
- D) Случайное число

<details><summary>Ответ</summary>

**A.** Стабильная идентичность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `@let x = 1;` и `(click)="x = 2"`:

- A) Ошибка в runtime
- B) Ошибка компиляции
- C) Значение изменится
- D) Изменится только в блоке

<details><summary>Ответ</summary>

**B.** `@let` неизменяем.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `#box` на компоненте даёт:

- A) Строку
- B) `TemplateRef`
- C) Экземпляр компонента
- D) DOM-элемент

<details><summary>Ответ</summary>

**C.** Для компонента — инстанс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Что допустимо в интерполяции?

- A) `new Date()`
- B) `a = b`
- C) `1 | 2` как побитовое ИЛИ
- D) `items.filter((i) => i > 0)`

<details><summary>Ответ</summary>

**D.** Стрелки с выражением разрешены.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что даёт `user.address?.city` без адреса в v22?

- A) `undefined`
- B) `null`
- C) Пустую строку как значение
- D) Ошибку

<details><summary>Ответ</summary>

**A.** Как в JavaScript; на экране пусто.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `[class]="list"`, затем `list.push('x')`:

- A) Все классы пропадут
- B) DOM не обновится
- C) Класс добавится
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Сравнение по ссылке.
→ [Экспертная теория](expert.ru.md)

</details>
