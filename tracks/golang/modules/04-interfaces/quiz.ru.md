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
updated: 2026-12-08
---

# Квиз: 04 · Интерфейсы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Тип имеет все методы интерфейса. Нужно ли что-то объявлять?

- A) Регистрацию в `init`
- B) Нет
- C) `implements`
- D) Аннотацию в комментарии

<details><summary>Ответ</summary>

**B.** Реализация неявная.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `any` — это:

- A) Тип без значения
- B) Указатель
- C) Псевдоним `interface{}`
- D) Динамический тип как в Python

<details><summary>Ответ</summary>

**C.** Тип по-прежнему статический.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чтобы `fmt.Println` печатал ваш тип по-своему:

- A) Метод `Print()`
- B) Тег структуры
- C) Функция `ToString`
- D) Метод `String() string`

<details><summary>Ответ</summary>

**D.** Это `fmt.Stringer`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `n, ok := v.(int)` при строке внутри:

- A) `0 false`
- B) Паника
- C) Преобразует строку
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Проверенная форма не паникует.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `var p *T; var i I = p; i == nil`:

- A) Ошибка компиляции
- B) `false`
- C) `true`
- D) Паника

<details><summary>Ответ</summary>

**B.** Тип в интерфейсе задан.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Метод объявлен на `*T`. Интерфейс реализует:

- A) Только `T`
- B) Ни один
- C) Только `*T`
- D) `T` и `*T`

<details><summary>Ответ</summary>

**C.** Так устроены наборы методов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `var _ I = (*T)(nil)` нужно для:

- A) Создания объекта
- B) Регистрации типа
- C) Инициализации `nil`
- D) Проверки реализации при компиляции

<details><summary>Ответ</summary>

**D.** Если метода не хватит, сборка упадёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Type switch: `case any` стоит первым. Остальные ветки:

- A) Не выполнятся для не-nil значений
- B) Выполнятся все
- C) Имеют приоритет
- D) Вызывают панику

<details><summary>Ответ</summary>

**A.** Берётся первая подходящая.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `var a, b any = []int{}, []int{}; a == b`:

- A) Ошибка компиляции
- B) Паника во время выполнения
- C) `true`
- D) `false`

<details><summary>Ответ</summary>

**B.** Срезы несравнимы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Интерфейс `interface{ ~int | ~float64 }` можно использовать:

- A) Как получатель метода
- B) Как ключ map
- C) Только как ограничение типа
- D) Как тип переменной

<details><summary>Ответ</summary>

**C.** Объединения — для дженериков.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Новый метод в опубликованном интерфейсе:

- A) Совместимое
- B) Добавится реализациям автоматически
- C) Влияет только на тесты
- D) Несовместимое изменение

<details><summary>Ответ</summary>

**D.** Чужой код перестанет компилироваться.
→ [Экспертная теория](expert.ru.md)

</details>
