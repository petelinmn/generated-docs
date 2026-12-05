---
title: "Квиз: Декораторы"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Декораторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужен ли флаг компилятора для стандартных декораторов TypeScript 5+?

- A) Да, `emitDecoratorMetadata`
- B) Нет
- C) Да, `experimentalDecorators`
- D) Да, `strictDecorators`

<details><summary>Ответ</summary>

**B.** Флаг нужен только для старого механизма.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что возвращает декоратор метода, чтобы заменить метод?

- A) Строку с именем
- B) Класс
- C) Новую функцию
- D) `void`

<details><summary>Ответ</summary>

**C.** Возвращённая функция заменяет метод.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Можно ли декорировать параметр метода стандартным декоратором?

- A) Да
- B) Только в `strict`
- C) Только в конструкторе
- D) Нет, ошибка TS1206

<details><summary>Ответ</summary>

**D.** Параметры поддерживает только старый механизм.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что описывает объект контекста?

- A) Вид элемента, имя и признаки (`static`, `private`)
- B) Только тип значения
- C) Файл с классом
- D) Версию TypeScript

<details><summary>Ответ</summary>

**A.** А также `addInitializer` и `metadata`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 В каком порядке выполнятся `@factory("A") @factory("B") m() {}`?

- A) Случайно
- B) Вызовы factory: A, B; применение: B, A
- C) Всё: B, A
- D) Всё: A, B

<details><summary>Ответ</summary>

**B.** Выражения сверху вниз, применение снизу вверх.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что получает декоратор поля в качестве первого аргумента?

- A) Класс
- B) Экземпляр
- C) `undefined`
- D) Значение поля

<details><summary>Ответ</summary>

**C.** Значение появится при создании экземпляра.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `accessor` перед полем?

- A) Делает поле публичным
- B) Делает поле `static`
- C) Ничего
- D) Создаёт автоаксессор с приватным хранилищем

<details><summary>Ответ</summary>

**D.** Декоратор может перехватить `get` и `set`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Для чего `context.addInitializer`?

- A) Выполнить код при создании экземпляра
- B) Добавить метод в класс
- C) Задать значение по умолчанию
- D) Запретить наследование

<details><summary>Ответ</summary>

**A.** Например, привязка `this`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что вернёт `Api[Symbol.metadata]` для двух методов с `context.metadata[name] = method`?

- A) Ошибку
- B) Объект с записями обоих методов
- C) `undefined`
- D) Только последний метод

<details><summary>Ответ</summary>

**B.** Метаданные общие для всех декораторов класса.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем `emitDecoratorMetadata` связан со стандартными декораторами?

- A) Включает их
- B) Не существует
- C) Это опция экспериментальных декораторов; в стандартных используют `context.metadata`
- D) Обязательна

<details><summary>Ответ</summary>

**C.** Механизмы несовместимы.
→ [Экспертная теория](expert.ru.md)

</details>
