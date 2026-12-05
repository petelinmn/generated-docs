---
title: "Квиз: Классы"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Классы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сообщит компилятор для поля `name: string` без инициализации в конструкторе (в `strict`)?

- A) Поле станет `undefined`
- B) Ошибку: свойство не инициализировано
- C) Ничего
- D) Предупреждение

<details><summary>Ответ</summary>

**B.** `strictPropertyInitialization`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где доступен `protected` член?

- A) Только в классе
- B) Только в модуле
- C) В классе и подклассах
- D) Везде

<details><summary>Ответ</summary>

**C.** `private` — только в самом классе.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даёт `abstract` метод?

- A) Быстрый метод
- B) Приватный метод
- C) Статический метод
- D) Объявление без реализации: подкласс обязан его реализовать

<details><summary>Ответ</summary>

**D.** Экземпляр абстрактного класса создать нельзя.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Можно ли использовать `this` в конструкторе подкласса до `super()`?

- A) Нет: ошибка
- B) Да
- C) Только поля
- D) Только методы

<details><summary>Ответ</summary>

**A.** Сначала инициализируется базовая часть.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Виден ли TypeScript-`private` во время выполнения?

- A) Только для методов
- B) Да: он стирается, поле доступно
- C) Нет: защищён
- D) Только в Node.js

<details><summary>Ответ</summary>

**B.** Для защиты нужен `#field`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт при `override missing()` без такого метода в базовом классе?

- A) Ничего
- B) Предупреждение во время выполнения
- C) Ошибка компиляции
- D) Метод добавится

<details><summary>Ответ</summary>

**C.** Так ловят опечатки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Совместимы ли `class A { x = 1 }` и `class B { x = 1 }`?

- A) Нет: разные классы
- B) Только через `implements`
- C) Только с `as`
- D) Да: структурная типизация

<details><summary>Ответ</summary>

**D.** С `private` членом — нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт метод `add(p): this` в подклассе?

- A) Тип подкласса
- B) Тип базового класса
- C) `any`
- D) `void`

<details><summary>Ответ</summary>

**A.** Полиморфный `this`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что напечатает `new Child()`, если метод `hook`, вызванный в конструкторе базового класса, читает поле `value = 1` подкласса?

- A) `null`
- B) `undefined`: поле ещё не инициализировано
- C) `1`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Поля подкласса задаются после `super()`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `erasableSyntaxOnly` запрещает свойства-параметры?

- A) Они небезопасны
- B) Они замедляют
- C) Они порождают код времени выполнения
- D) Они устарели

<details><summary>Ответ</summary>

**C.** Нужно для запуска `.ts` стиранием типов.
→ [Экспертная теория](expert.ru.md)

</details>
