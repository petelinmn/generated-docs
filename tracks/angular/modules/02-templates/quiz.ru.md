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
updated: 2026-12-08
---

# Квиз: 02 · Шаблоны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем отличается `[disabled]="x"` от `disabled="x"`?

- A) Добавляет обработчик
- B) Вычисляет выражение `x`
- C) Ничем
- D) Задаёт атрибут строкой

<details><summary>Ответ</summary>

**B.** Квадратные скобки — привязка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет `{{ null }}`?

- A) `undefined`
- B) Ошибку
- C) Пустую строку
- D) `null`

<details><summary>Ответ</summary>

**C.** Пустые значения не печатаются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Без `track` блок `@for`:

- A) Отслеживает по индексу
- B) Отслеживает по ссылке
- C) Перерисовывает всё
- D) Не компилируется

<details><summary>Ответ</summary>

**D.** Обязательно.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Номер текущего элемента:

- A) `$index`
- B) `$i`
- C) `index()`
- D) `$position`

<details><summary>Ответ</summary>

**A.** Контекстная переменная.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Список переставляют и редактируют. Ключ `track`:

- A) Случайное число
- B) Уникальный `id`
- C) `$index`
- D) `$count`

<details><summary>Ответ</summary>

**B.** Стабильная идентичность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `@let x = 1;` и `(click)="x = 2"`:

- A) Изменится только в блоке
- B) Ошибка в runtime
- C) Ошибка компиляции
- D) Значение изменится

<details><summary>Ответ</summary>

**C.** `@let` неизменяем.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `#box` на компоненте даёт:

- A) DOM-элемент
- B) Строку
- C) `TemplateRef`
- D) Экземпляр компонента

<details><summary>Ответ</summary>

**D.** Для компонента — инстанс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что допустимо в интерполяции?

- A) `items.filter((i) => i > 0)`
- B) `new Date()`
- C) `a = b`
- D) `1 | 2` как побитовое ИЛИ

<details><summary>Ответ</summary>

**A.** Стрелки с выражением разрешены.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что даёт `user.address?.city` без адреса в v22?

- A) Ошибку
- B) `undefined`
- C) `null`
- D) Пустую строку как значение

<details><summary>Ответ</summary>

**B.** Как в JavaScript; на экране пусто.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `[class]="list"`, затем `list.push('x')`:

- A) Ошибка
- B) Все классы пропадут
- C) DOM не обновится
- D) Класс добавится

<details><summary>Ответ</summary>

**C.** Сравнение по ссылке.
→ [Экспертная теория](expert.ru.md)

</details>
