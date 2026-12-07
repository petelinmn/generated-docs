---
title: "Квиз: 04 · Интерфейсы"
lang: ru
track: golang
kind: module
doc: quiz
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Квиз: 04 · Интерфейсы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `any` — это:

- A) Указатель
- B) Псевдоним `interface{}`
- C) Динамический тип как в Python
- D) Тип без значения

<details><summary>Ответ</summary>

**B.** Тип по-прежнему статический.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чтобы `fmt.Println` печатал ваш тип по-своему:

- A) Тег структуры
- B) Функция `ToString`
- C) Метод `String() string`
- D) Метод `Print()`

<details><summary>Ответ</summary>

**C.** Это `fmt.Stringer`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `n, ok := v.(int)` при строке внутри:

- A) Паника
- B) Преобразует строку
- C) Ошибка компиляции
- D) `0 false`

<details><summary>Ответ</summary>

**D.** Проверенная форма не паникует.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `var p *T; var i I = p; i == nil`:

- A) `false`
- B) `true`
- C) Паника
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Тип в интерфейсе задан.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Метод объявлен на `*T`. Интерфейс реализует:

- A) Ни один
- B) Только `*T`
- C) `T` и `*T`
- D) Только `T`

<details><summary>Ответ</summary>

**B.** Так устроены наборы методов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `var _ I = (*T)(nil)` нужно для:

- A) Регистрации типа
- B) Инициализации `nil`
- C) Проверки реализации при компиляции
- D) Создания объекта

<details><summary>Ответ</summary>

**C.** Если метода не хватит, сборка упадёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Type switch: `case any` стоит первым. Остальные ветки:

- A) Выполнятся все
- B) Имеют приоритет
- C) Вызывают панику
- D) Не выполнятся для не-nil значений

<details><summary>Ответ</summary>

**D.** Берётся первая подходящая.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `var a, b any = []int{}, []int{}; a == b`:

- A) Паника во время выполнения
- B) `true`
- C) `false`
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Срезы несравнимы.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Интерфейс `interface{ ~int | ~float64 }` можно использовать:

- A) Как ключ map
- B) Только как ограничение типа
- C) Как тип переменной
- D) Как получатель метода

<details><summary>Ответ</summary>

**B.** Объединения — для дженериков.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Новый метод в опубликованном интерфейсе:

- A) Добавится реализациям автоматически
- B) Влияет только на тесты
- C) Несовместимое изменение
- D) Совместимое

<details><summary>Ответ</summary>

**C.** Чужой код перестанет компилироваться.
→ [Экспертная теория](expert.ru.md)

</details>
